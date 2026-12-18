"""Extract only requested tracks from the local CC0 UAL v1/v2 GLB libraries.
Keep local transforms, the shared hierarchy and exact 30 Hz source sample times."""
from pathlib import Path
import struct,json
import numpy as np
project=Path(__file__).resolve().parents[1]
src=project.parent/'MODELE Z NETA'
def glb(i):
    f=next(src.rglob(f'UAL{i}_Standard.glb'))
    license=(f.parents[1]/'License.txt').read_text()
    assert "CC0" in license and "Quaternius" in license
    b=f.read_bytes()
    s=struct.unpack_from('<I',b,12)[0]
    return json.loads(b[20:20+s]),b[28+s:]
bones=[64,63,52,51,50,1,0,25,24,23,22,49,48,47,46,57,56,55,54,62,61,60,59]
clips=[('Idle_Loop','Idle_Talking_Loop','Walk_Loop','Walk_Formal_Loop','Jog_Fwd_Loop','Sprint_Loop','Sitting_Idle_Loop','Sitting_Talking_Loop','Dance_Loop','Fixing_Kneeling','PickUp_Table','Interact','Jump_Loop'),
       ('Idle_FoldArms_Loop','Idle_TalkingPhone_Loop','Walk_Carry_Loop','Yes','Idle_No_Loop')]
def poses(g,buf,name):
    def floats(i):
        a=g['accessors'][i];v=g['bufferViews'][a['bufferView']]
        n={'VEC3':3,'VEC4':4,'SCALAR':1}[a['type']]
        assert a['componentType']==5126 and 'byteStride' not in v
        return np.frombuffer(buf,dtype='<f4',count=a['count']*n,offset=v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,n)
    out={}
    a=next(x for x in g['animations'] if x['name']==name)
    for channel in a['channels']:
        node,path=channel['target']['node'],channel['target']['path']
        if node not in bones:continue
        sampler=a['samplers'][channel['sampler']]
        assert sampler['interpolation']=='LINEAR'
        timeline=floats(sampler['input'])
        assert np.allclose(timeline[:,0],np.arange(len(timeline))/30)
        data=floats(sampler['output'])
        if path=='scale':assert np.allclose(data,1,atol=.0002)
        out[(node,path)]=data
    return np.stack([np.hstack((out[(i,'translation')],out[(i,'rotation')])) for i in bones],axis=1)
def bake():
    def text(f,s):
        f.write(bytes([len(s)])+s.encode())
    with (project/'Assets/Resources/Residents.bytes').open('wb') as f:
        f.write(struct.pack('<ii',len(bones),sum(map(len,clips))))
        for idx,names in enumerate(clips,1):
            g,b=glb(idx)
            parents={c:p for p,n in enumerate(g['nodes']) for c in n.get('children',[])}
            for i in bones:
                n=g['nodes'][i]
                if idx==1:
                    text(f,n['name'])
                    f.write(struct.pack('<i7f',bones.index(parents[i]) if i!=64 else -1,*n.get('translation',[0]*3),*n['rotation']))
                else: assert n['name']==first['nodes'][i]['name']
            if idx==1:first=g
            for name in names:
                data=poses(g,b,name)
                text(f,name)
                f.write(struct.pack('<i',len(data)))
                f.write(data.astype('<f4').tobytes())
    credits=['PINEBAY   /   MOTION', 'Universal Animation Libraries 1 and 2, Standard edition by Quaternius',
        'https://quaternius.com/animviewer.html','CC0 1.0 Universal    https://creativecommons.org/publicdomain/zero/1.0/',
        'Adapted skeleton and animation samples. Retained 23 bones for the Pinebay outfits.']
    for i,c in enumerate(clips,1):credits+=['','UAL '+str(i),*c]
    (project/'MOTION-CREDITS.txt').write_text('\n'.join(credits)+'\n')
    print('Baked',sum(map(len,clips)),'motions')
if __name__=='__main__':bake()

