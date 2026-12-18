using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Editor-only orthographic previews. No scene objects or camera/URP settings are touched.
public static class PinebayTiles
{
    const string Output = "Assets/Editor/PinebayTiles.png";
    const int Columns = 10, Rows = 8, Tile = 96, Width = Columns * Tile, Height = Rows * Tile;
    const int Samples = 2, Size = Tile * Samples;

    [MenuItem(PinebayLibrary.Menu + "Bake thumbnails")]
    public static void Bake()
    {
        var paths = AssetDatabase.FindAssets("t:Prefab", new[] { PinebayLibrary.Root })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(s => s.EndsWith(".prefab", StringComparison.Ordinal))
            .OrderBy(s => s, StringComparer.Ordinal).ToArray();
        if (paths.Length == 0 || paths.Length > Columns * Rows)
            throw new InvalidOperationException($"Expected 1–{Columns * Rows} Pinebay prefabs, found {paths.Length}.");

        var tiles = new Color32[Width * Height];
        var atlas = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
        var textures = new Dictionary<string, Texture2D>();
        try {
            for (int i = 0; i < paths.Length; ++i)
                Render(AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]), i, tiles, textures);
            atlas.SetPixels32(tiles);
            atlas.Apply(false);
            File.WriteAllBytes(Output, atlas.EncodeToPNG());
        } finally {
            foreach (var tex in textures.Values) UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.DestroyImmediate(atlas);
        }

        AssetDatabase.ImportAsset(Output, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(Output);
        importer.textureType = TextureImporterType.Default;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = 1024;
        importer.mipmapEnabled = false;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        Debug.Log($"Pinebay thumbnails • {paths.Length} meshes, {Width} × {Height} → {Output}");
    }

    // Load the source PNG separately so the foliage import settings remain untouched.
    static Texture2D Foliage(Material material, Dictionary<string, Texture2D> textures)
    {
        if (!material || !material.HasProperty("_BaseMap")) return null;
        var source = material.GetTexture("_BaseMap");
        if (!source) return null;
        string path = AssetDatabase.GetAssetPath(source);
        if (textures.TryGetValue(path, out var cached)) return cached;
        var image = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        textures.Add(path, image);
        if (!image.LoadImage(File.ReadAllBytes(path))) throw new IOException(path);
        return image;
    }

    static void Render(GameObject prefab, int tile, Color32[] atlas, Dictionary<string, Texture2D> textures)
    {
        var filter = prefab.GetComponentInChildren<MeshFilter>(true);
        if (!filter || !filter.sharedMesh) throw new InvalidOperationException("Missing mesh on " + prefab.name);
        var mesh = filter.sharedMesh;
        var materials = filter.GetComponent<MeshRenderer>().sharedMaterials;
        var vertices = mesh.vertices;
        var colors = mesh.colors32;
        var uv = mesh.uv;
        bool longAxis = mesh.bounds.size.z > mesh.bounds.size.x * 1.35f;
        var camera = Quaternion.Inverse(Quaternion.Euler(23f, longAxis ? -57f : -29f, 0));
        var view = Matrix4x4.Rotate(camera) * prefab.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
        var bounds = new Bounds(view.MultiplyPoint3x4(vertices[0]), Vector3.zero);
        for (int i = 0; i < vertices.Length; ++i) {
            vertices[i] = view.MultiplyPoint3x4(vertices[i]);
            bounds.Encapsulate(vertices[i]);
        }
        float scale = Size * .89f / Max(.0001f, Max(bounds.size.x, bounds.size.y));
        var center = new Vector3(Size * .5f, Size * .5f, 0);
        for (int i = 0; i < vertices.Length; ++i)
            vertices[i] = (vertices[i] - bounds.center) * scale + center;

        var depth = new float[Size * Size];
        Array.Fill(depth, float.PositiveInfinity);
        var pixels = new Color[Size * Size];
        Vector3 light = new Vector3(-.5f, .8f, -.55f).normalized;
        for (int part = 0; part < mesh.subMeshCount; ++part) {
            var tex = Foliage(materials[part], textures);
            var ids = mesh.GetTriangles(part);
            for (int i = 0; i < ids.Length; i += 3) {
                int ia = ids[i], ib = ids[i + 1], ic = ids[i + 2];
                Vector3 a = vertices[ia], b = vertices[ib], c = vertices[ic];
                Vector3 u = b - a, v = c - a, n = Vector3.Cross(u, v);
                if (Abs(n.z) < .00001f) continue;
                float inv = 1f / n.z;
                n = n.z > 0 ? -n.normalized : n.normalized;
                float shade = .73f + .42f * Max(0, Vector3.Dot(n, light)) + .07f * n.y;
                var tint = colors.Length == vertices.Length ? (Color)colors[ia] : Color.white;
                int x0 = Max(0, FloorToInt(Min(a.x, Min(b.x, c.x))));
                int y0 = Max(0, FloorToInt(Min(a.y, Min(b.y, c.y))));
                int x1 = Min(Size - 1, CeilToInt(Max(a.x, Max(b.x, c.x))));
                int y1 = Min(Size - 1, CeilToInt(Max(a.y, Max(b.y, c.y))));
                for (int y = y0; y <= y1; ++y)
                for (int x = x0; x <= x1; ++x) {
                    float dx = x + .5f - a.x, dy = y + .5f - a.y;
                    float s = (dx * v.y - dy * v.x) * inv, t = (dy * u.x - dx * u.y) * inv;
                    if (s < 0 || t < 0 || s + t > 1f) continue;
                    int k = y * Size + x;
                    float z = a.z + s * u.z + t * v.z;
                    if (z >= depth[k]) continue;
                    Color color = tint;
                    if (tex) {
                        Vector2 p = uv[ia] * (1f - s - t) + uv[ib] * s + uv[ic] * t;
                        color = tex.GetPixelBilinear(p.x, p.y);
                        if (color.a < .4f) continue;
                    }
                    depth[k] = z;
                    pixels[k] = new Color(color.r * shade + .04f, color.g * shade + .043f, color.b * shade + .05f, 1);
                }
            }
        }

        // Resolve coverage separately from RGB to avoid black fringes on transparent edges.
        int left = tile % Columns * Tile, bottom = Height - (1 + tile / Columns) * Tile;
        int visible = 0;
        for (int y = 0; y < Tile; ++y)
        for (int x = 0; x < Tile; ++x) {
            Color sum = Color.clear;
            for (int sy = 0; sy < Samples; ++sy)
            for (int sx = 0; sx < Samples; ++sx)
                sum += pixels[(y * Samples + sy) * Size + x * Samples + sx];
            if (sum.a == 0) continue;
            float coverage = sum.a / (Samples * Samples);
            sum /= sum.a;
            sum.a = coverage;
            atlas[(bottom + y) * Width + left + x] = sum;
            ++visible;
        }
        if (visible == 0) throw new InvalidOperationException("Empty thumbnail for " + prefab.name);
    }
}
