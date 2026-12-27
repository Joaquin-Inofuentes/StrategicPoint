# Convierte las mallas de soldado del juego (Unity .asset) a JSON: posiciones, UV, pesos y huesos
import re,struct,json,os,numpy as np
REPO=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../..'));D=REPO+'/Assets/_Project/Resources/Soldados/';os.makedirs('mesh',exist_ok=True)
for n in ['Asalto','Fusilero','Medico','Francotirador','Flanqueador','Pesado','Civil']:
    t=open(D+f'Mesh_{n}.asset').read()
    hexof=lambda k:bytes.fromhex(re.search(k+r': ([0-9a-f]+)',t).group(1))
    nv=int(re.search(r'm_VertexCount: (\d+)',t).group(1)); raw=hexof('_typelessdata'); idx=hexof('m_IndexBuffer')
    ch=[tuple(map(int,m)) for m in re.findall(r'- stream: (\d+)\n\s+offset: (\d+)\n\s+format: (\d+)\n\s+dimension: (\d+)',t.split('m_Channels:')[1])]
    size={0:4,10:4,11:4,2:1,1:2}; stride={}
    for s,o,f,d in ch:
        if d: stride[s]=max(stride.get(s,0),o+d*size[f])
    start={};p=0
    for s in sorted(stride): start[s]=p; p=(p+stride[s]*nv+15)//16*16
    def get(c,typ):
        s,o,f,d=ch[c]; return [list(struct.unpack_from('<%d%s'%(d,typ),raw,start[s]+i*stride[s]+o)) for i in range(nv)]
    pos=get(0,'f');uv=get(4,'f');w=get(12,'f');bi=get(13,'I')
    binds=[]
    for block in re.split(r'\n  - e00: ',t.split('m_BindPose:')[1].split('m_BoneNameHashes')[0])[1:]:
        v={k:float(x) for k,x in re.findall(r'(e\d\d): (\S+)','e00: '+block)}
        M=np.array([[v[f'e{r}{c}'] for c in range(4)] for r in range(4)]); binds.append(np.linalg.inv(M)[:3,3].tolist())
    ib=list(struct.unpack('<%dH'%(len(idx)//2),idx))
    json.dump(dict(pos=sum(pos,[]),uv=sum(uv,[]),w=sum(w,[]),bi=sum(bi,[]),idx=ib,bones=binds),open(f'mesh/{n}.json','w'))
    a=np.array(pos);print(n,nv,len(ib)//3,a.min(0).round(2),a.max(0).round(2),len(binds))
    if n=='Asalto':
        for i,b in enumerate(binds): print('  ',i,np.round(b,2),sum(1 for k in range(nv) if bi[k][0]==i))
