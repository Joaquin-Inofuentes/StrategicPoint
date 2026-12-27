// Une el soldado pintado al esqueleto del juego (lego.fbx) y lo posa con las animaciones Mixamo del repo
import * as THREE from 'three';import {FBXLoader} from 'three/addons/loaders/FBXLoader.js';import * as SU from 'three/addons/utils/SkeletonUtils.js';
const DIR='/repo/Assets/ARTS/Slim%20Shooter%20Pack/',L=new FBXLoader(),C={},K=1.8/5.5,ZOFF=0,V=THREE.Vector3,Q=THREE.Quaternion;
const get=async f=>C[f]||(C[f]=await L.loadAsync(f));
export const CLIPS={aim:['rifle aiming idle',.2],ready:['idle aiming',.3],fire:['firing rifle',.3],run:['rifle run',.15],sprint:['sprint forward',.4],walk:['walk forward',.3],crouch:['idle crouching aiming',.2],sneak:['walk crouching forward',.3],reload:['reloading',.45],idle:['idle',.3],jump:['jump loop',.3],strafe:['strafe',.4],hit:['death from the front',.25]};
const bonesOf=o=>{const m={};o.traverse(c=>{if(c.isBone&&!m[c.name])m[c.name]=c});return m};
const wp=b=>b.getWorldPosition(new V()),wq=b=>b.getWorldQuaternion(new Q());
const kid=(m,n)=>{const pref={mixamorigHips:'mixamorigSpine',mixamorigSpine2:'mixamorigNeck'};return pref[n]?m[pref[n]]:m[n].children.find(c=>c.isBone)};
const NOMBRE={Fusilero:'Fusilero',Medico:'Medico',Comando:'Asalto',Francotirador:'Francotirador',Explorador:'Flanqueador',Pesado:'Pesado',Civil:'Civil'};
const J={},M=K/.3; // la malla del juego mide 0.3 por unidad de lego
async function gameMesh(role,mat,B){const d=J[role]||(J[role]=await (await fetch('/mesh/'+NOMBRE[role]+'.json')).json());
 const names=Object.keys(B),bp=names.map(n=>wp(B[n]));
 // Unity es zurdo: se espeja X y se invierte el orden de los triangulos
 const map=d.bones.map(p=>{const q=new V(-p[0]*M,p[1]*M,p[2]*M);let best=0,bd=1e9;bp.forEach((r,i)=>{const e=r.distanceToSquared(q);if(e<bd){bd=e;best=i}});return best});
 const g=new THREE.BufferGeometry(),P=d.pos.slice();for(let i=0;i<P.length;i+=3){P[i]*=-M;P[i+1]*=M;P[i+2]*=M}
 g.setAttribute('position',new THREE.Float32BufferAttribute(P,3));g.setAttribute('uv',new THREE.Float32BufferAttribute(d.uv,2));
 g.setAttribute('skinIndex',new THREE.Uint16BufferAttribute(d.bi.map(i=>map[i]),4));g.setAttribute('skinWeight',new THREE.Float32BufferAttribute(d.w,4));
 const I=d.idx.slice();for(let i=0;i<I.length;i+=3){const t=I[i+1];I[i+1]=I[i+2];I[i+2]=t}g.setIndex(I);
 const s=new THREE.SkinnedMesh(g,mat);s.castShadow=s.receiveShadow=true;s.frustumCulled=false;s.bind(new THREE.Skeleton(names.map(n=>B[n])),new THREE.Matrix4());return s}
function setDir(G,bone,child,dir){G.updateMatrixWorld(true);const cur=wp(child).sub(wp(bone)).normalize(),q=new Q().setFromUnitVectors(cur,dir.clone().normalize()).multiply(wq(bone));bone.quaternion.copy(wq(bone.parent).invert().multiply(q))}
export async function soldier(model,o){
 const [clip,frac]=CLIPS[o.pose]||CLIPS.aim,G=new THREE.Group(),w=new THREE.Group(),rig=SU.clone(await get(DIR+'lego.fbx'));
 const kill=[];rig.traverse(c=>{if(c.isMesh)kill.push(c)});kill.forEach(c=>c.parent.remove(c));w.add(rig);w.scale.setScalar(K);w.position.z=ZOFF;G.add(w);G.updateMatrixWorld(true);
 const B=bonesOf(rig);
 model.updateMatrixWorld(true);const meshes=[];model.traverse(c=>{if(c.isMesh)meshes.push(c)});
 const gun=new THREE.Group();let mat;
 for(const m of meshes){mat=m.material;if(/Wpn_/.test(m.name)&&!/Cinto/.test(m.name)){const g=m.geometry.clone().applyMatrix4(m.matrixWorld);g.translate(-.325,-.9,-.13);const x=new THREE.Mesh(g,m.material);x.castShadow=true;gun.add(x)}}
 const body=await gameMesh(o.role,mat,B);
 // retargeting en espacio mundo: las animaciones parten de pose en T y lego de brazos caidos
 const af=await get(DIR+encodeURI(clip)+'.fbx'),a=SU.clone(af),ar=new THREE.Group();ar.add(a);ar.updateMatrixWorld(true);const A=bonesOf(a),rest={},lrest={},corr={};
 for(const n in B){if(!A[n])continue;rest[n]=wq(A[n]);lrest[n]=wq(B[n]);const kl=kid(B,n),ka=kid(A,n);corr[n]=kl&&ka?new Q().setFromUnitVectors(wp(kl).sub(wp(B[n])).normalize(),wp(ka).sub(wp(A[n])).normalize()):new Q()}
 const mix=new THREE.AnimationMixer(a),cl=af.animations[0];mix.clipAction(cl).play();mix.setTime(cl.duration*((o.t??frac)%1)*.999);ar.updateMatrixWorld(true);
 const hr=wp(B.mixamorigHips);
 rig.traverse(b=>{if(!b.isBone||!A[b.name]||B[b.name]!==b)return;const n=b.name;G.updateMatrixWorld(true);
  const t=wq(A[n]).multiply(rest[n].clone().invert()).multiply(corr[n]).multiply(lrest[n]);b.quaternion.copy(wq(b.parent).invert().multiply(t));
  if(n==='mixamorigHips'){const hy=wp(A[n]).y*K;b.position.copy(b.parent.worldToLocal(new V(hr.x,hy,hr.z)))}});
 G.updateMatrixWorld(true);
 if(o.chin){setDir(G,B.mixamorigNeck,B.mixamorigHead,new V(0,1,-.05));setDir(G,B.mixamorigHead,B.mixamorigHeadTop_End,new V(0,1,-.04))}
 if(o.zombie){for(const[s,x]of[['Left',.12],['Right',-.12]]){setDir(G,B['mixamorig'+s+'Arm'],B['mixamorig'+s+'ForeArm'],new V(x,-.15,1));setDir(G,B['mixamorig'+s+'ForeArm'],B['mixamorig'+s+'Hand'],new V(-x,.05,1))}}
 if(o.point){setDir(G,B.mixamorigLeftArm,B.mixamorigLeftForeArm,new V(.35,.25,1));setDir(G,B.mixamorigLeftForeArm,B.mixamorigLeftHand,new V(.15,.35,1))}
 // pies al piso
 G.updateMatrixWorld(true);if(o.pose!=='jump'){const low=Math.min(...['LeftToeBase','RightToeBase','LeftFoot','RightFoot'].map(n=>wp(B['mixamorig'+n]).y-(n.includes('Toe')?.02:.13)));const h=B.mixamorigHips,p=wp(h);p.y-=low;h.position.copy(h.parent.worldToLocal(p));G.updateMatrixWorld(true)}
 G.add(body);
 let muzzle=null;
 if(!o.nogun&&!o.zombie&&gun.children.length){const r=wp(B.mixamorigRightHand),l=wp(B.mixamorigLeftHand);let d=l.clone().sub(r);
  if(d.length()<.16||d.clone().normalize().z<.25||o.point)d=o.point?new V(-.1,-.5,1):new V(.12,-.18,1);d.normalize();
  gun.position.copy(r).add(new V(0,.02,.02));gun.quaternion.setFromRotationMatrix(new THREE.Matrix4().lookAt(d,new V(),new V(0,1,0)));G.add(gun);gun.updateMatrixWorld(true);
  const bb=new THREE.Box3();gun.children.forEach(c=>{c.geometry.computeBoundingBox();bb.union(c.geometry.boundingBox)});muzzle={p:gun.localToWorld(new V(0,.07,bb.max.z+.06)),q:gun.quaternion.clone()}}
 G.userData={head:wp(B.mixamorigHead),muzzle};return G}
