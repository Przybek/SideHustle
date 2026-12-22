using System;
using System.Collections.Generic;
using UnityEngine;

// An authored layer, independent of both Pinebay.unity and the player's save.
public sealed class PinebayLayout : ScriptableObject
{
    [Serializable]
    public sealed class Placement
    {
        public string id;
        public GameObject prefab;
        public Vector3 position;
        public float yaw;
        public float scale = 1;

        public Placement Copy() => new Placement {
            id = Guid.NewGuid().ToString("N"), prefab = prefab, position = position,
            yaw = yaw, scale = scale
        };

        public GameObject Spawn(Transform root)
        {
            var item = UnityEngine.Object.Instantiate(prefab, position, Quaternion.Euler(0, yaw, 0), root);
            item.transform.localScale *= scale;
            item.name = prefab.name;
            return item;
        }
    }

    public List<Placement> items = new List<Placement>();

    public void Populate(Transform root,Action<Placement,GameObject> dress=null)
    {
        var layer = new GameObject("Pinebay • Authored").transform;
        layer.SetParent(root, false);
        foreach (var item in items)
        {
            if (item.prefab) {
                var spawned=item.Spawn(layer);
                if(!Region.Keep(item))spawned.SetActive(false);
                else{spawned.transform.position=Region.LayoutPoint(item);dress?.Invoke(item,spawned);}
            }
            else Debug.LogError("Missing Pinebay prefab " + item.id, this);
        }
        Debug.Log("Pinebay layout loaded " + layer.childCount + " placements");
    }
}

public partial class Scenery
{
    PinebayLayout layout;
#if UNITY_EDITOR
    // First-time migration runs in an isolated play session and never writes a player save.
    public Action<string, Vector3, float, float> capture;
#endif
    bool Authored(string key, Vector3 pivot, float yaw, float scale)
    {
#if UNITY_EDITOR
        if (capture != null) { capture(key, pivot, yaw, scale); return true; }
#endif
        return layout != null;
    }
}
