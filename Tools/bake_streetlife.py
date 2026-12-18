"""Bake local street props into the indexed Pinebay vertex format. Needs Pillow."""
import json
import math
from pathlib import Path
from struct import pack, unpack_from
from PIL import Image

project = Path(__file__).resolve().parents[1]
src = project.parent / 'MODELE Z NETA'
city = src / 'kit-cidade-lowpoly-main'
kay = src / 'KayKit_Restaurant_Bits_1.0_FREE'
food = src / 'Ultimate Food Pack - Oct 2019'
fish = src / 'Cute Fish Pack - Feb 2020'
selections = {
    city: ('Kayque Rotondo and Cláudia Dias Roxinol', 'https://github.com/kayquer/kit-cidade-lowpoly',
           'ponto_onibus bicicletario bicicleta lixeira_seletiva banco_praca vaso_planta bebedouro orelhao caminhao barco_pesca canoa boia_rio garca'),
    kay: ('Kay Lousberg', 'https://www.kaylousberg.com/',
          'crate_buns crate_lettuce crate_carrots crate_tomatoes crate_potatoes crate_onions chair_A chair_B table_round_A_small_decorated ketchup mustard menu pot_A_stew'),
    food: ('Quaternius', 'https://quaternius.com/', 'Hotdog Croissant Fries BurgerLarge Bottle2'),
    fish: ('Quaternius', 'https://quaternius.com/', 'Boat')
}

def linear_rgb(value):
    return tuple(round(min(255,255 * math.sqrt(q))) for q in value[:3])

class Mesh:
    def __init__(self):
        self.vertices = {}
        self.indices = []

    def triangle(self, points, rgb):
        # Match the OBJ and glTF right-handed axes to Unity while preserving normals.
        for i in [0,2,1]:
            (x,y,z),(a,b,c) = points[i]
            key = pack('<8f4B',-x,y,z,-a,b,c,0,0,*rgb,255)
            self.indices.append(self.vertices.setdefault(key,len(self.vertices)))

    def write(self,stream,key):
        key=key.encode('ascii')
        assert len(key)<128 and 0<len(self.vertices)<65536
        stream.write(bytes([len(key)])+key+pack('<ii',len(self.vertices),1))
        stream.write(b''.join(self.vertices.keys()))
        stream.write(pack('<Bi',0,len(self.indices)))
        stream.write(pack('<%dH'%len(self.indices),*self.indices))

def city_mesh(name):
    raw=next((city/'models').rglob(name+'.glb')).read_bytes()
    size=unpack_from('<I',raw,12)[0]
    doc=json.loads(raw[20:20+size])
    assert len(doc['nodes'])==1 and doc['nodes'][0].keys() <= {'mesh','name'}
    def read(index):
        a=doc['accessors'][index]
        view=doc['bufferViews'][a['bufferView']]
        off=28+size+view.get('byteOffset',0)+a.get('byteOffset',0)
        code,length={5123:('H',2),5125:('I',4),5126:('3f',12)}[a['componentType']]
        stride=view.get('byteStride',length)
        return [unpack_from('<'+code,raw,off+j*stride) for j in range(a['count'])]
    mesh=Mesh()
    for part in doc['meshes'][0]['primitives']:
        material=doc['materials'][part['material']]
        if name in ('barco_pesca','boia_rio','canoa','garca') and material['name'].startswith('agua'):
            continue  # water plates from the source tiles would overlap the East River
        tint=linear_rgb(material['pbrMetallicRoughness']['baseColorFactor'])
        attrs=part['attributes']
        points=list(zip(read(attrs['POSITION']),read(attrs['NORMAL'])))
        ix=read(part['indices'])
        for j in range(0,len(ix),3):
            mesh.triangle([points[q[0]] for q in ix[j:j+3]],tint)
    return mesh

def obj_mesh(folder,name):
    path=(folder/'Assets'/'obj' if folder==kay else folder/'OBJ')/name
    mtl={}
    for line in path.with_suffix('.mtl').read_text().splitlines():
        if line.startswith('newmtl '):mat=line.split()[1]
        if line.startswith('Kd '):mtl[mat]=linear_rgb(list(map(float,line.split()[1:4])))
    vs,normals,tex=[],[],[]
    mesh=Mesh()
    for line in path.with_suffix('.obj').read_text().splitlines():
        if line.startswith('v '):vs.append(tuple(map(float,line.split()[1:4])))
        if line.startswith('vn '):normals.append(tuple(map(float,line.split()[1:4])))
        if line.startswith('vt '):tex.append(tuple(map(float,line.split()[1:3])))
        if line.startswith('usemtl '):mat=line.split()[1]
        if not line.startswith('f '):continue
        face=[]
        samples=[]
        for slot in line.split()[1:]:
            a,b,c=slot.split('/')
            face.append((vs[int(a)-1],normals[int(c)-1]))
            if folder==kay:samples.append(tex[int(b)-1])
        tint=mtl[mat]
        if samples:
            # The KayKit atlas stores palette patches. Read the centre of each face.
            u,v=[sum(row)/len(samples) for row in zip(*samples)]
            tint=palette.getpixel((int((u%1)*palette.width),int((-v%1)*palette.height)))[:3]
        for j in range(2,len(face)):mesh.triangle([face[0],face[j-1],face[j]],tint)
    return mesh

palette=Image.open(kay/'Assets'/'obj'/'restaurantbits_texture.png').convert('RGB')
notes=['PINEBAY   /   STREET LIFE','', 'CC0 1.0 Universal    https://creativecommons.org/publicdomain/zero/1.0/',
       'Models converted, resized and recoloured for the game. Original water tiles removed.',
       'KayKit vertex colours sampled from restaurantbits_texture.png.','']
with (project/'Assets'/'Resources'/'StreetLife.bytes').open('wb') as stream:
    count=sum(len(v[2].split()) for v in selections.values())
    stream.write(pack('<i',count))
    for folder,(author,url,names) in selections.items():
        assert 'CC0' in (folder/('LICENSE' if folder==city else 'License.txt')).read_text(encoding='utf-8')
        notes.extend([folder.name,author,url,names,''])
        for name in names.split():
            mesh=city_mesh(name) if folder==city else obj_mesh(folder,name)
            mesh.write(stream,name)
(project/'LIFE-CREDITS.txt').write_text('\n'.join(notes),encoding='utf-8')
print('Baked',count,'models.')

