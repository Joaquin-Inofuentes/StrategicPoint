// Piezas 3D que el juego arma por codigo: mundo y cuerpos del MOBA (portados de VistaMoba.cs) y banderas
import * as THREE from 'three';
const M=(c,e=0)=>new THREE.MeshStandardMaterial({color:c,flatShading:true,roughness:.85,emissive:e?c:0,emissiveIntensity:e?e*.55:0,side:THREE.DoubleSide});
const add=(g,geo,m,x=0,y=0,z=0,rx=0,ry=0,rz=0)=>{const o=new THREE.Mesh(geo,m);o.position.set(x,y,z);o.rotation.set(rx*Math.PI/180,ry*Math.PI/180,rz*Math.PI/180,'YXZ');o.castShadow=o.receiveShadow=true;g.add(o);return o};
const box=(x,y,z)=>new THREE.BoxGeometry(x,y,z), ball=r=>new THREE.IcosahedronGeometry(r,1), cone=(r,h)=>new THREE.ConeGeometry(r,h,8), cyl=(r,h,r2=r)=>new THREE.CylinderGeometry(r2,r,h,7),
 ring=(R,r,n)=>{const g=new THREE.TorusGeometry(R,r,6,n);g.rotateX(Math.PI/2);return g}, lathe=(n,...p)=>new THREE.LatheGeometry(p.map(([x,y])=>new THREE.Vector2(x,y)),n);
const HERO=[0xff801f,0x8ca8b8,0x9e59d9,0x59bf59,0x33d99e,0xf2e633,0x268c99,0xcc5275], BANDO=[0x3aa0ff,0xff5236];
const P=[[[14,14],[14,126],[24,136],[136,136]],[[14,14],[136,136]],[[14,14],[126,14],[136,24],[136,136]]];
let world;
function mundo(){if(world)return world;const g=new THREE.Group();let s=5;const rnd=()=>(s=(s*16807)%2147483647)/2147483647,R=(a,b)=>a+rnd()*(b-a);
 const n=600,c=document.createElement('canvas');c.width=c.height=n;const x=c.getContext('2d'),k=n/150,px=v=>v*k,py=v=>n-v*k;
 x.fillStyle='#1c3821';x.fillRect(0,0,n,n);
 const path=(w,col)=>{x.strokeStyle=col;x.lineWidth=px(w);x.lineCap=x.lineJoin='round';for(const r of P){x.beginPath();r.forEach(([a,b],i)=>i?x.lineTo(px(a),py(b)):x.moveTo(px(a),py(b)));x.stroke()}};
 path(28,'#33542b');x.strokeStyle='#215773';x.lineWidth=px(12);x.beginPath();x.moveTo(px(0),py(150));x.lineTo(px(150),py(0));x.stroke();path(10,'#806645');
 [[14,14],[136,136]].forEach(([a,b],i)=>{x.fillStyle='#666973';x.beginPath();x.arc(px(a),py(b),px(16),0,7);x.fill();x.strokeStyle=i?'#ff5236':'#3aa0ff';x.lineWidth=px(1.2);for(const r of[15.8,9.8]){x.beginPath();x.arc(px(a),py(b),px(r),0,7);x.stroke()}});
 for(let i=0;i<9000;i++){x.fillStyle=rnd()<.5?'#ffffff0c':'#00000018';x.fillRect(rnd()*n,rnd()*n,3,3)}
 const t=new THREE.CanvasTexture(c);t.colorSpace=THREE.SRGBColorSpace;t.anisotropy=8;
 // eje z negado: (x,y) del juego pasa a (x,-y)
 add(g,new THREE.PlaneGeometry(150,150),new THREE.MeshStandardMaterial({map:t,roughness:1}),75,0,-75,-90);add(g,box(340,1,340),M(0x0f1714),75,-.65,-75);
 const hojas=[0x143d24,0x214f26,0x42541c],arbol=(a,b,k)=>{add(g,cyl(.22*k,1.2*k,.16*k),M(0x3d291a),a,.6*k,-b);add(g,lathe(7,[1,0],[.55,.9],[.75,.9],[0,2.1]),M(hojas[Math.floor(rnd()*3)]),a,k,-b).scale.setScalar(k*R(.9,1.3))};
 const near=(a,b)=>P.some(r=>r.slice(1).some((q,i)=>{const[ax,ay]=r[i],[bx,by]=q,dx=bx-ax,dy=by-ay,u=Math.max(0,Math.min(1,((a-ax)*dx+(b-ay)*dy)/(dx*dx+dy*dy)));return Math.hypot(ax+u*dx-a,ay+u*dy-b)<9}))||Math.hypot(a-14,b-14)<20||Math.hypot(a-136,b-136)<20||Math.abs(a+b-150)<9;
 for(let i=0;i<420;i++){const a=R(2,148),b=R(2,148);if(near(a,b))continue;if(i%3==0)arbol(a,b,R(.8,1.5));else add(g,lathe(6,[1,0],[.85,.7],[.35,1.15],[0,1.25]),M(0x575961),a,0,-b,0,R(0,360)).scale.set(R(.8,2),R(.6,2),R(.8,2))}
 for(let i=0;i<650;i++){const a=R(-30,180),b=R(-30,180);if(a>.5&&a<149.5&&b>.5&&b<149.5)continue;arbol(a,b,R(1.1,2))}
 return world=g}
function torre(o){const g=new THREE.Group(),c=BANDO[o.b],p=M(0x73737f);add(g,lathe(8,[2,0],[1.75,.6],[1.1,.9],[.85,4.2],[1.45,4.6],[1.45,5.1],[0,5.1]),p);add(g,ring(1.25,.18,14),M(c),0,2.6);for(let i=0;i<4;i++){const a=i*1.5708;add(g,box(.35,.7,.35),M(c),Math.cos(a)*1.2,5.35,Math.sin(a)*1.2)}add(g,lathe(4,[0,-.9],[.62,0],[0,.9]),M(c,2),0,6.2+Math.sin((o.t||0)*3)*.2);return g}
function nucleo(o){const g=new THREE.Group(),c=BANDO[o.b],p=M(0x73737f),osc=M(0x292b36);add(g,lathe(10,[4.2,0],[3.8,.8],[2.6,1],[2.4,1.8],[0,1.8]),p);add(g,lathe(6,[0,-2.2],[1.8,0],[0,2.6]),M(c,2),0,4.6,0,0,(o.t||0)*40);add(g,ring(2.7,.2,20),M(c),0,4,0,14,(o.t||0)*60);add(g,ring(3.2,.14,20),M(c),0,4.8,0,-18,-(o.t||0)*45);for(let i=0;i<6;i++){const a=i*1.0472;add(g,cone(.45,2.6),osc,Math.cos(a)*3.3,1.9,Math.sin(a)*3.3)}return g}
function tropa(o){const g=new THREE.Group(),c=BANDO[o.b],osc=M(0x292b36);add(g,cyl(.42,.75,.24),M(c),0,.38);add(g,ball(.22),osc,0,.95);add(g,box(.24,.07,.06),M(c,2),0,.97,.2);if(o.k){add(g,cyl(.04,1.3),osc,.34,.65);add(g,ball(.13),M(c,2),.34,1.35)}else{add(g,box(.5,.55,.08),M(0x73737f),-.3,.55,.3);add(g,box(.07,.07,.75),M(0x73737f),.38,.55,.35)}return g}
function heroe(o){const g=new THREE.Group(),i=o.h,col=HERO[i],c=M(col),luz=M(col,2),piel=M(0xc7946b),h=M(0x666e7a),cu=M(0x38261c),w=i===1||i===6?.95:i===2?.55:.68,sw=Math.sin((o.t||0)*11)*.22;
 add(g,box(.24,.7,.28),cu,-.2,.35,sw*.8,-sw*60);add(g,box(.24,.7,.28),cu,.2,.35,-sw*.8,sw*60);add(g,box(w,.8,.45),c,0,1.1);add(g,ball(.27),piel,0,1.76);add(g,box(.18,.66,.2),c,-w*.5-.11,1.12,-sw*.6,sw*50);add(g,box(.18,.66,.2),c,w*.5+.11,1.12,sw*.6,-sw*50);
 [()=>{add(g,cyl(.62,.9,.34),c,0,.5);add(g,cyl(.46,.07),cu,0,1.98);add(g,cone(.3,.75),c,0,2.36,-.05,-12);add(g,ball(.22),luz,.65,1.05,.3)},
 ()=>{add(g,box(.42,.3,.55),h,-.6,1.5);add(g,box(.42,.3,.55),h,.6,1.5);add(g,box(.46,.36,.46),h,0,1.92);add(g,box(1.05,1.45,.14),h,-.25,.95,.55);add(g,box(.2,.9,.06),luz,-.25,.95,.65)},
 ()=>{add(g,cone(.11,.34),c,-.17,2.08,0,0,0,14);add(g,cone(.11,.34),c,.17,2.08,0,0,0,-14);add(g,box(.7,1,.08),cu,0,.95,-.32,14);add(g,box(.06,.1,.95),luz,-.45,.85,.5,10);add(g,box(.06,.1,.95),luz,.45,.85,.5,10)},
 ()=>{add(g,cone(.36,.6),c,0,2.05,-.08,-20);add(g,box(.12,.14,1.5),cu,.3,1.15,.55);add(g,box(1.1,.08,.12),h,.3,1.18,1.15);add(g,ball(.09),luz,.3,1.18,1.34);add(g,cyl(.16,.7),cu,-.25,1.35,-.35,0,0,30)},
 ()=>{for(let k=0;k<5;k++){const a=k*1.2566;add(g,ball(.19),c,Math.cos(a)*.27,1.98,Math.sin(a)*.27)}add(g,cyl(.55,.7,.32),c,0,.55);add(g,cyl(.06,2.1),cu,.62,1.1,.1);add(g,ball(.24),luz,.62,2.25,.1)},
 ()=>{add(g,ring(.75,.07,16),luz,0,1.25,0,12);add(g,ring(.45,.05,14),luz,0,2.15,0,-10);add(g,cone(.14,.55),h,-.5,1.72,0,0,0,30);add(g,cone(.14,.55),h,.5,1.72,0,0,0,-30)},
 ()=>{add(g,cyl(.11,1.8),h,0,1.45,-.45);add(g,box(1.1,.16,.16),h,0,2.05,-.45);add(g,ring(.2,.06,10),h,0,2.55,-.45,90);add(g,box(.75,.18,.18),luz,-.25,.65,-.45,0,0,-35);add(g,box(.75,.18,.18),luz,.25,.65,-.45,0,0,35)},
 ()=>{add(g,box(.7,.7,.4),h,0,1.25,-.42);add(g,cyl(.09,.6),cu,-.22,1.85,-.45);add(g,ball(.11),luz,-.22,2.2,-.45);add(g,box(.44,.1,.12),luz,0,1.82,.24);add(g,cyl(.07,1.2),cu,.66,1.1,.35,40);add(g,box(.34,.34,.55),h,.66,1.55,.75,40)}][i]();
 add(g,ring(.8,.07,32),M(BANDO[o.b],2),0,.06);g.scale.setScalar(1.18);const G=new THREE.Group();G.add(g);return G}
function bandera(o){const g=new THREE.Group(),c=BANDO[o.b];add(g,cyl(.9,.25,.75),M(0x6a6c74),0,.12);add(g,cyl(.05,3.2),M(0x3a3a40),0,1.7);const f=new THREE.PlaneGeometry(1.4,.85,10,1),v=f.attributes.position;for(let i=0;i<v.count;i++){const u=(v.getX(i)+.7)/1.4;v.setZ(i,Math.sin(u*7-(o.t||0)*9)*.14*u)}f.computeVertexNormals();add(g,f,M(c,1),.75,2.85);
 const beam=new THREE.Mesh(new THREE.CylinderGeometry(.35,.35,14,12,1,true),new THREE.MeshBasicMaterial({color:c,transparent:true,opacity:.18,depthWrite:false}));beam.position.y=7;g.add(beam);return g}
function capsula(o){const g=new THREE.Group();add(g,new THREE.RingGeometry(o.r-.18,o.r,48).rotateX(-Math.PI/2),new THREE.MeshBasicMaterial({color:o.c,side:2}),0,.07);const a=new THREE.Mesh(new THREE.CircleGeometry(o.r-.18,48).rotateX(-Math.PI/2),new THREE.MeshBasicMaterial({color:o.c,transparent:true,opacity:.22,depthWrite:false}));a.position.y=.05;g.add(a);return g}
// Infectado de Sal Negra (Infectado.cs): encorvado, piel palida, ropa oscura y costra de sal en la espalda
function infectado(o){const G=new THREE.Group(),g=new THREE.Group(),i=o.i||0,piel=M(0x8c9985),ropa=M(i%3===0?0x3d3330:0x333b45),bota=M(0x17181a),sal=M(0xebe6db,.7),w=(o.t||0)*5+i,sw=Math.sin(w)*28;
 for(const x of[-.15,.15]){const h=new THREE.Group();h.position.set(x,.9,0);h.rotation.x=(x<0?sw:-sw)*Math.PI/180;add(h,cyl(.1,.5,.13),ropa,0,-.24);add(h,cyl(.08,.42,.1),ropa,0,-.66);add(h,box(.19,.12,.3),bota,0,-.86,.05);g.add(h)}
 const t=new THREE.Group();t.position.y=.9;t.rotation.x=(18+Math.sin(w*2)*3)*Math.PI/180;g.add(t);add(t,lathe(7,[0,0],[.2,0],[.27,.5],[.2,.66],[0,.68]),ropa);
 add(t,ball(.19),piel,0,.88,.08,12,0,Math.sin(w)*9);add(t,box(.07,.035,.04),M(0xd8f4ff,2),-.07,.91,.25);add(t,box(.07,.035,.04),M(0xd8f4ff,2),.07,.91,.25);
 for(const x of[-.3,.3]){const b=new THREE.Group();b.position.set(x,.56,0);b.rotation.x=(-62+Math.sin(w+x*5)*16)*Math.PI/180;add(b,cyl(.065,.36,.08),ropa,0,-.18);add(b,cyl(.045,.34,.06),piel,0,-.5);add(b,ball(.075),piel,0,-.7);t.add(b)}
 for(const[x,y,z,rx,rz,h]of[[.12,.58,-.22,-60,-20,.42],[-.11,.42,-.25,-80,25,.36],[.02,.3,-.24,-100,-8,.3],[-.2,.66,-.12,-30,35,.26]])add(t,cone(.085,h),sal,x,y,z,rx,0,rz);
 g.scale.setScalar(.94+(i%5)*.03);G.add(g);return G}
const V3=(a)=>new THREE.Vector3(...a);
const glow=(c,op=1)=>new THREE.MeshBasicMaterial({color:c,toneMapped:false,transparent:op<1,opacity:op,depthWrite:op>=1});
function orient(o,dir){o.quaternion.setFromUnitVectors(new THREE.Vector3(0,0,1),dir.clone().normalize())}
// torre de vigilancia: plataforma a 6 m
function vigia(o){const g=new THREE.Group(),m=M(0x6b4a2c),d=M(0x3d291a),sac=M(0xcdb071),chapa=M(0x55603a);
 for(const x of[-1.3,1.3])for(const z of[-1.3,1.3]){add(g,box(.22,6,.22),d,x,3,z);add(g,box(.16,2.6,.16),m,x,7.3,z)}
 for(const y of[1.5,3.9])for(const s of[-1.3,1.3]){add(g,box(3.3,.1,.1),m,0,y,s,0,0,32);add(g,box(3.3,.1,.1),m,0,y,s,0,0,-32);add(g,box(.1,.1,3.3),m,s,y,0,32);add(g,box(.1,.1,3.3),m,s,y,0,-32)}
 add(g,box(3.3,.25,3.3),m,0,6,0);for(let i=0;i<6;i++){const x=-1.3+i*.52;add(g,box(.5,.26,.34),sac,x,6.28,1.5);if(i%3)add(g,box(.5,.26,.34),sac,x,6.54,1.5);add(g,box(.34,.26,.5),sac,-1.5,6.28,x);add(g,box(.34,.26,.5),sac,1.5,6.28,x)}
 add(g,cone(2.9,1),chapa,0,9.1,0,0,45);add(g,cyl(.04,1.2),d,0,10.1,0);add(g,box(.8,.45,.04),M(0x3aa0ff,1),.42,10.45,0);return g}
function camion(o){const g=new THREE.Group(),v=M(0x56663a),v2=M(0x3f4b2a),lona=M(0x8a7d52),r=M(0x17181a),vid=M(0x9fd0e8,1),sp=(o.t||0)*9;
 add(g,box(2.3,.35,6),v2,0,.95,0);add(g,box(2.3,1.35,1.7),v,0,1.8,2);add(g,box(2.34,.55,.06),vid,0,2.1,2.86);add(g,box(2.3,.7,.9),v,0,1.45,3.2);
 add(g,box(2.45,.7,3.7),v,0,1.45,-1.1);add(g,new THREE.CylinderGeometry(1.2,1.2,3.6,10,1,false,-Math.PI/2,Math.PI),lona,0,1.8,-1.1,-90,0,0);
 for(const x of[-1.2,1.2])for(const z of[2.6,-.9,-2.4]){const w=add(g,new THREE.CylinderGeometry(.62,.62,.42,10),r,x,.62,z,0,0,90);w.rotation.x=sp;add(g,box(.46,.5,.14),M(0x8d8f88),x,.62,z).rotation.x=sp}
 add(g,box(.3,.22,.1),glow(0xfff2b0),-.75,1.45,3.68);add(g,box(.3,.22,.1),glow(0xfff2b0),.75,1.45,3.68);return g}
// lanzacohetes al hombro (apunta a +z)
function lanzador(o){const g=new THREE.Group(),v=M(0x39442a);add(g,cyl(.09,1.25),v,0,0,0,90);add(g,cyl(.15,.22,.09),v,0,0,-.66,90);if(!o.vacio){add(g,cone(.15,.34),M(0x8a2a1c),0,0,.82,90);add(g,cyl(.11,.14),M(0x8a2a1c),0,0,.62,90)}return g}
// cohete en vuelo de a hasta b, con estela
function cohete(o){const g=new THREE.Group(),a=V3(o.a),b=V3(o.b),u=o.u;if(u<=0)return g;const k=Math.min(1,u),p=a.clone().lerp(b,k);p.y+=Math.sin(k*Math.PI)*(o.arc||0);
 const at=q=>{const r=a.clone().lerp(b,q);r.y+=Math.sin(q*Math.PI)*(o.arc||0);return r};
 if(u<1){const c=new THREE.Group();add(c,cyl(.1,.8),M(0x55603a),0,0,0,90);add(c,cone(.16,.34),M(0x8a2a1c),0,0,.55,90);add(c,cone(.13,.7),glow(0xffd040),0,0,-.75,-90);c.position.copy(p);orient(c,at(Math.min(1,k+.02)).sub(at(Math.max(0,k-.02))));g.add(c);const l=new THREE.PointLight(0xffa030,30,12,1.6);l.position.copy(p);g.add(l)}
 for(let i=1;i<34;i++){const q=k-i*.022;if(q<0)break;const age=(u-q),r=.1+age*.9;if(age>.75)break;const m=new THREE.Mesh(new THREE.IcosahedronGeometry(r,0),new THREE.MeshStandardMaterial({color:i<4?0xffb040:0xd9d4cc,flatShading:true,transparent:true,opacity:Math.max(0,.85-age),depthWrite:false}));m.position.copy(at(q));m.position.x+=Math.sin(i*7)*.12;m.position.y+=Math.cos(i*5)*.12;m.rotation.set(i,i*2,0);g.add(m)}return g}
// trazadora de a hasta b
function bala(o){const g=new THREE.Group();if(o.u<=0||o.u>=1.15)return g;const a=V3(o.a),b=V3(o.b),d=b.clone().sub(a),L=d.length(),h=Math.min(1,o.u),len=Math.min(o.len||3,L*h),m=new THREE.Mesh(new THREE.CylinderGeometry(o.g2||.04,o.g2||.04,len,6).rotateX(Math.PI/2),glow(o.c||0xffe27a));m.position.copy(a).addScaledVector(d.normalize(),L*h-len/2);orient(m,d);g.add(m);return g}
function rayo(o){const g=new THREE.Group(),a=V3(o.a),d=V3(o.b).sub(a),L=d.length(),m=new THREE.Mesh(new THREE.CylinderGeometry(o.r||.14,o.r||.14,L,8).rotateX(Math.PI/2),glow(o.c,.75));m.position.copy(a).addScaledVector(d,.5);orient(m,d);g.add(m);return g}
// palas girando sobre el rotor
function aspas(o){const g=new THREE.Group();for(let i=0;i<4;i++)add(g,box(.22,.03,3.6),M(0x1b1d22),0,0,0,0,(o.t||0)*900+i*45);add(g,new THREE.CircleGeometry(1.8,24).rotateX(-Math.PI/2),glow(0xcfd6e0,.14));return g}
// terreno pintado: base, caminos [[puntos],ancho,color], rio, manchas
function terreno(o){const g=new THREE.Group(),n=1024,S=o.size||90,c=document.createElement('canvas');c.width=c.height=n;const x=c.getContext('2d'),k=n/S;let s=11;const R=()=>(s=(s*16807)%2147483647)/2147483647;
 x.fillStyle=o.base;x.fillRect(0,0,n,n);
 for(let i=0;i<260;i++){x.fillStyle=o.tonos[i%o.tonos.length];x.beginPath();x.ellipse(R()*n,R()*n,10+R()*50,8+R()*34,R()*3,0,7);x.fill()}
 for(const[pts,w,col]of o.trazos||[]){x.strokeStyle=col;x.lineWidth=w*k;x.lineCap=x.lineJoin='round';x.beginPath();pts.forEach(([a,b],i)=>i?x.lineTo((a+S/2)*k,(b+S/2)*k):x.moveTo((a+S/2)*k,(b+S/2)*k));x.stroke()}
 for(let i=0;i<14000;i++){x.fillStyle=R()<.5?'#ffffff12':'#0000001c';x.fillRect(R()*n,R()*n,3,3)}
 const t=new THREE.CanvasTexture(c);t.colorSpace=THREE.SRGBColorSpace;t.anisotropy=8;const p=add(g,new THREE.PlaneGeometry(S,S),new THREE.MeshStandardMaterial({map:t,roughness:1}),0,.015,0,-90);p.castShadow=false;return g}
function letra(o){const c=document.createElement('canvas');c.width=c.height=128;const x=c.getContext('2d');x.fillStyle='#12060ae0';x.beginPath();x.arc(64,64,58,0,7);x.fill();x.lineWidth=10;x.strokeStyle=o.c;x.stroke();x.fillStyle='#fff';x.font='bold 74px sans-serif';x.textAlign='center';x.textBaseline='middle';x.fillText(o.l,64,69);const t=new THREE.CanvasTexture(c);t.colorSpace=THREE.SRGBColorSpace;const sp=new THREE.Sprite(new THREE.SpriteMaterial({map:t,toneMapped:false,depthTest:false,fog:false}));sp.scale.setScalar(o.w||1.6);const g=new THREE.Group();g.add(sp);return g}
function barra(o){const g=new THREE.Group(),w=o.w||1.8,sp=(c,sx,off,z)=>{const s=new THREE.Sprite(new THREE.SpriteMaterial({color:c,toneMapped:false,depthTest:false,fog:false}));s.center.set(off,.5);s.scale.set(sx,w*.13,1);s.renderOrder=z;g.add(s)};sp(0x12060a,w*1.06,.5,10);sp(o.c,w*Math.max(.02,o.v),.5/Math.max(.02,o.v),11);return g}
function carpa(o){const g=new THREE.Group();add(g,new THREE.ConeGeometry(2.3,2,4),M(o.c),0,1,0,0,45);add(g,box(.9,1.1,.06),M(0x1a1410),0,.55,1.55,-28);return g}
function puente(o){const g=new THREE.Group(),m=M(0x8a6a44),d=M(0x4a3420);for(let i=0;i<14;i++)add(g,box(.62,.18,4.4),i%2?m:M(0x7a5c3a),-4.2+i*.65,.2,0);for(const z of[-2.2,2.2]){for(let i=0;i<6;i++)add(g,box(.18,1,.18),d,-4.2+i*1.69,.75,z);add(g,box(8.9,.12,.12),d,0,1.2,z)}return g}
function diana(o){const g=new THREE.Group();add(g,cyl(.08,1.4),M(0x4a3420),0,.7);const t=new THREE.Group();t.position.y=1.7;[[.6,0xf4efe2],[.42,0xd8322a],[.24,0xf4efe2],[.1,0xd8322a]].forEach(([r,c],i)=>add(t,new THREE.CircleGeometry(r,20),M(c,1),0,0,i*.012));t.rotation.x=-(o.caida||0)*1.5;g.add(t);return g}
export const extra=o=>({infectado,mundo,torre,nucleo,tropa,heroe,bandera,zona:capsula,vigia,camion,lanzador,cohete,bala,rayo,aspas,terreno,letra,barra,carpa,puente,diana})[o.g](o);
