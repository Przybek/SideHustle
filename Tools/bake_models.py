"""Bake the curated local OBJ packs into compact, indexed vertex-colour meshes for Pinebay."""
from pathlib import Path
from zipfile import ZipFile
from struct import pack
import math
project = Path(__file__).resolve().parents[1]
src = project.parent / 'MODELE Z NETA'
out = project / 'Assets' / 'Resources'
packs = {
 'Realistic Car Pack - Nov 2018': 'NormalCar1 NormalCar2 SportsCar SUV Taxi Cop SportsCar2',
 'Ultimate Textured Building Pack - Dec 2019': '2Story_Balcony_Mat 2Story_Center_Mat 2Story_GableRoof_Mat 3Story_Balcony_Mat 4Story_Center_Mat 4Story_Wide_2Doors_Mat 4Story_Wide_2Doors_Roof_Mat 6Story_Stack_Mat 2Story_Wide_Mat 1Story_GableRoof_Mat 2Story_Columns_Mat',
 'Ultimate House Interior Pack - June 2020': 'Houseplant_6 Houseplant_8 Houseplant_4 Trashcan_Green Trashcan_Cylindric Couch_Medium1 Light_Chandelier Chair_1 Table_RoundSmall',
 'Ultimate Food Pack - Oct 2019': 'Bread Apple_Green Pizza Soda Donut1 Orange Burger Bottle1',
 'Stylized Nature MegaKit[Standard]': 'CommonTree_1 CommonTree_2 Pine_2 Pine_4 Bush_Common_Flowers Rock_Medium_1 Fern_1'
}
texture = {'Leaves_NormalTree':'Leaves_NormalTree_C','Leaves_Pine':'Leaf_Pine_C','Leaves':'Leaves','Flowers':'Flowers'}
nature = ZipFile(src / 'Stylized Nature MegaKit[Standard].zip')
for name in texture.values():
    (out / (name+'.png')).write_bytes(nature.read('Textures/'+name+'.png'))
log = ['SIDE HUSTLE   /   PINEBAY   /   3D ASSETS', '', 'All packs listed below were created by Quaternius (@Quaternius).', 'https://quaternius.com/', 'CC0 1.0 Universal    https://creativecommons.org/publicdomain/zero/1.0/', 'Adaptations include mesh conversion, colour, scale, placement and shaders.', '']
def string(f,s):
    data=s.encode()
    assert len(data)<128
    f.write(bytes([len(data)]) + data)
def convert(f,name,obj,mtl):
    cols={'Bark_NormalTree':(109,71,53),'Rocks':(127,122,116)}
    for line in mtl.splitlines():
        if line.startswith('newmtl '):key=line.split()[1]
        if line.startswith('Kd '):cols[key]=tuple(min(255,round(272*math.sqrt(float(x)))) for x in line.split()[1:4])
    v,uv,vn,vertices=[],[],[],[]
    indices={}; groups={}; mat=''
    for line in obj.splitlines():
        if line.startswith('v '):v.append(tuple(map(float,line.split()[1:4])))
        if line.startswith('vt '):uv.append(tuple(map(float,line.split()[1:3])))
        if line.startswith('vn '):vn.append(tuple(map(float,line.split()[1:4])))
        if line.startswith('usemtl '):mat=line[7:].strip()
        if not line.startswith('f '):continue
        tex=texture.get(mat,'')
        ind=groups.setdefault(tex,[])
        face=[]
        for part in line.split()[1:]:
            k=(mat,part)
            if k not in indices:
                a,b,c=(part+'//').split('/')[:3]
                x,y,z=v[int(a)-1];u,w=uv[int(b)-1] if b else (0,0)
                nx,ny,nz=vn[int(c)-1] if c else (0,1,0)
                col=cols.get(mat,(255,255,255))
                kind=2 if mat in ('Windows','Glass') else 1 if mat=='Bricks' else 0
                indices[k]=len(vertices)
                vertices.append(pack('<8f4B',-x,y,z,-nx,ny,nz,u if tex else kind,w if tex else 0,*col,255))
            face.append(indices[k])
        for i in range(2,len(face)):ind.extend((face[0],face[i],face[i-1]))
    string(f,name)
    assert len(vertices)<65535
    f.write(pack('<ii',len(vertices),len(groups)))
    f.write(b''.join(vertices))
    for tex,ids in groups.items():
        string(f,tex);f.write(pack('<i',len(ids)));f.write(pack('<%dH'%len(ids),*ids))
with (out/'Streets.bytes').open('wb') as f:
    count=sum(len(q.split()) for q in packs.values())
    f.write(pack('<i',count))
    for folder,names in packs.items():
        natural=folder.startswith('Stylized')
        source=src/folder
        if not natural and 'Building' in folder:source/='Models with Materials'
        license_text=nature.read('License_Standard.txt').decode() if natural else (src/folder/'License.txt').read_text()
        assert 'CC0' in license_text and 'Quaternius' in license_text
        log.extend([folder,names,''])
        for name in names.split():
            def read(ext):
                path='OBJ/'+name+'.'+ext
                return nature.read(path).decode() if natural else (source/path).read_text()
            convert(f,name,read('obj'),read('mtl'))
log+=['Stylized Nature MegaKit textures',', '.join(texture.values()),'','Fonts are covered by Barlow-OFL.txt and Lato-OFL.txt.']
(project/'CREDITS.txt').write_text('\n'.join(log)+'\n')
print('Baked',count,'meshes and',len(texture),'foliage textures.')
