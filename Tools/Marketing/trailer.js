// Trailer: tomas 3D cuadro por cuadro + recreaciones animadas. node trailer.js [indice_de_trabajador total]
const {chromium}=require('playwright'),fs=require('fs'),{T,K}=require('./lib');
const FPS=30,W=1920,H=1080;
const lerp=(a,b,t)=>a+(b-a)*t,L=(a,b,t)=>a.map((v,i)=>lerp(v,b[i],t)),ease=t=>t*t*(3-2*t),cl=t=>Math.max(0,Math.min(1,t));
const S=(r,x,z,ry,o={})=>({m:'S:'+r,p:[x,0,z],ry,...o}),F=K.F,E=K.E,G=(g,p,o={})=>({g,p,ry:0,...o});
const cyc=(s,rate,off=0)=>(s*rate+off)%1;
const sc=(objs,cam,look,th,o={})=>({objs,cam,look,...T(th),fov:32,w:W,h:H,shadow:20,exposure:1.15,rim:1.8,glow:.45,...o});
const boom=(p,s,t0,seed=3)=>{const a=s-t0;return a<0||a>1.1?[]:[F('boom',p,{s:.3+Math.min(1,a*3)*.9+a*.2,seed})]};
const flashT=(s,k)=>((s*7+k)%3)<1.3?.95:.01;
const ROL=['Fusilero','Medico','Comando','Francotirador'];
const bosque=[...Array(26)].map((_,i)=>E(i%3?'ArbolA':'ArbolB',(i%2?1:-1)*(11+(i*7)%9),-i*2.3+8,i));
// Las tomas de campana y zombis ocurren dentro del nivel del juego (SM_Nivel_Completo): calle principal en x=0, cruces en z=-28, 4 y 36
const LV={m:'N:Completo',p:[0,0,0]},mv=(o,dx,dz)=>o.map(q=>({...q,p:[q.p[0]+dx,q.p[1],q.p[2]+dz]})),sh3=(v,dx,dz)=>[v[0]+dx,v[1],v[2]+dz];
// temblor de camara durante medio segundo despues de cada explosion
const shake=(s,ts,amp=.09)=>{let x=0,y=0;for(const t0 of ts){const a=s-t0;if(a>=0&&a<.5){const k=amp*(1-a/.5);x+=Math.sin(s*83)*k;y+=Math.cos(s*71)*k}}return[x,y]},shk=(v,s,ts,amp)=>{const[x,y]=shake(s,ts,amp);return[v[0]+x,v[1]+y,v[2]]};
const B=.387,LEAD=.35; // pulso de la musica (155 pulsos por minuto) y tiempo del primer pulso: cada toma dura un numero entero de pulsos
// --- tomas 3D: (s = segundos dentro de la toma, u = 0..1) -> escena
// ---- piezas de la cinematica
const TW=[-6.5,0,-2]; // torre de vigilancia
const torre=()=>G('vigia',TW);
const sniper=(s,o={})=>S('Francotirador',TW[0],TW[2]+.55,o.ry??.42,{p:[TW[0],6.12,TW[2]+.55],pose:'crouch',t:cyc(s,.35),...o});
const conv=(s,z0,v=2.6)=>{const z=z0+s*v;return[G('camion',[0,0,z],{t:s}),G('camion',[.4,0,z-8.5],{t:s+.3}),K.TANK(-.2,z-17,0),...[[-2.6,3],[2.7,1],[-2.8,-4],[2.9,-6],[-2.7,-11],[2.6,-13]].map(([x,dz],i)=>S(ROL[i%4],x,z+dz,0,{pose:'walk',t:cyc(s,.9,i*.17)}))]};
const RPG=[3.2,0,21];
const rpg=(s,o={})=>[S('Comando',RPG[0],RPG[2],Math.PI+.22,{pose:o.cae!=null?'hit':'crouch',t:o.cae!=null?Math.min(.92,o.cae*.9):cyc(s,.3),tint:0xff9a80,nogun:true}),...(o.cae==null?[G('lanzador',[RPG[0]-.22,1.12,RPG[2]-.1],{ry:Math.PI+.22})]:[G('lanzador',[RPG[0]+.5,.15,RPG[2]-.3],{ry:2.2})])];
const heli=(s,x,y,z,ry,o={})=>[K.HELI(x,y,z,ry,{tint:0xffb4a4,...o}),G('aspas',[x,y+1.75,z],{t:s})];
const amanecer={shadow:40,exposure:1.3,fill:.7};
const humos=[F('smoke',[11,0,-30]),F('smoke',[-12,0,24])];
// ---- campos de juego de los modos
const arbolado=(n,f,s0=1)=>{const o=[];let s=s0;const R=()=>(s=(s*16807)%2147483647)/2147483647;for(let i=0,k=0;k<n&&i<n*6;i++){const x=R()*80-40,z=R()*70-45;if(f(x,z))continue;o.push(E(i%3?'ArbolA':'ArbolB',x,z,R()*6,{s:.8+R()*.6}));k++}return o};
const muro=(m,x,z,ry=0)=>({m:'M:Muro_'+m,p:[x,0,z],ry});
const ruina=(x,z,a=0)=>{const c=Math.cos(a),s=Math.sin(a),at=(u,v)=>[x+u*c+v*s,z-u*s+v*c];return[['Ventana',-2,-2,0],['Recto',0,-2,0],['RotoAlto',2,-2,0],['Puerta',-3,-1,Math.PI/2],['RotoBajo',-3,1,Math.PI/2],['RotoBajo',3,-1,Math.PI/2]].map(([m,u,v,r])=>{const[px,pz]=at(u,v);return muro(m,px,pz,a+r)})};
const PTS=[['A',-15,8],['B',-13,-12],['C',0,0],['D',13,12],['E',15,-9]];
const mapaDom=()=>[G('terreno',[0,0,0],{base:'#7d8a45',tonos:['#6f7e3c55','#96934c55','#8a7a4855'],trazos:[[[[-45,0],[45,0]],5.5,'#b89a68'],[[[0,-45],[0,45]],5.5,'#b89a68'],[[[-15,8],[-13,-12],[15,-9],[13,12],[-15,8]],2.6,'#a68a5c']]}),
 ...ruina(-8,-7,.2),...ruina(9,-6,-.3),...ruina(-9,9,2.9),...ruina(10,8,3.3),E('Auto_Quemado',5,3,.8),E('Barricada_Sacos',-3.5,-3.5,.8),E('Barricada_Sacos',3.6,3.4,.8),E('Barricada_Erizo',-6,2),E('Caja_Madera',2.6,-3),E('Barril',-2.8,3.2),E('Neumaticos',11,-2),
 ...arbolado(90,(x,z)=>(Math.abs(x)<23&&Math.abs(z)<18)||Math.abs(x)<4||Math.abs(z)<4,7)];
const punto=(s,[l,x,z],b,o={})=>[G('bandera',[x,0,z],{b,t:s+x}),G('zona',[x,0,z],{r:3,c:b?0xff5236:0x3aa0ff}),G('letra',[x,4.6,z],{l,c:b?'#ff5236':'#3aa0ff',w:o.w||1.9})];
const rio=x=>Math.abs(x)<4.6;
const mapaCtf=()=>[G('terreno',[0,0,0],{base:'#6e8c42',tonos:['#5f7d3855','#86a04a55','#a0925255'],trazos:[[[[-26,0],[26,0]],3.4,'#b89a68'],[[[0,-45],[1.5,-15],[0,0],[-1.5,15],[0,45]],9.6,'#d8c48c'],[[[0,-45],[1.5,-15],[0,0],[-1.5,15],[0,45]],7.4,'#2f86b8'],[[[0,-45],[1.5,-15],[0,0],[-1.5,15],[0,45]],3,'#2a6f9c']]}),
 G('puente',[0,0,0]),...[[-20,0x2f6fb0],[20,0xa8362a]].flatMap(([x,c])=>{const d=x<0?1:-1;return[G('carpa',[x-d*3,0,-4.5],{c}),G('carpa',[x-d*3.5,0,4.5],{c}),muro('RotoAlto',x+d*3,-5,Math.PI/2),muro('Recto',x+d*3,-3,Math.PI/2),muro('Recto',x+d*3,3,Math.PI/2),muro('RotoBajo',x+d*3,5,Math.PI/2),E('Barricada_Sacos',x+d*5,-2.2,1.57),E('Barricada_Sacos',x+d*5,2.2,1.57),E('Caja_Madera',x-d*1.5,-2.5),E('Barril',x-d*1,6.4)]}),
 E('Escombro_Pila_B',-6.5,-7),E('Escombro_Pila_B',6.8,8),E('Escombro_Pila_A',-7,11,1),E('Escombro_Pila_A',7.5,-11,2),
 ...arbolado(170,(x,z)=>rio(x)||Math.abs(z)<8||(Math.abs(x)<25&&Math.abs(z)<13&&Math.abs(x)>13)||(z>5&&Math.abs(x)<14),23)];
const blanco=(n,f)=>Array.from({length:n},(_,i)=>f(i));
// --- tomas 3D: (s = segundos dentro de la toma, u = 0..1) -> escena
const SHOTS={
 // ===== cinematica =====
 c_convoy:[LEAD+10*B,(s,u)=>sc([LV,torre(),sniper(s),...conv(s,-6),...humos,...heli(s,lerp(-30,-16,u),17,-30,1.2,{tint:0xffffff})],L([9,13,24],[6,4.2,17],ease(u)),L([-1,1,-8],[-2,2.6,-3],ease(u)),'dawn',{...amanecer,fov:40,shadow:45})],
 c_torre:[8*B,(s,u)=>sc([LV,torre(),sniper(s,{pose:'aim'}),...conv(s,0),...humos],L([-2.6,8.6,-4.6],[-4.4,7.9,-4.2],ease(u)),L([-6,6.6,3],[-5.4,6.4,6],u),'dawn',{...amanecer,fov:48})],
 c_mira:[8*B,(s,u)=>sc([LV,...rpg(s),E('Barricada_Sacos',RPG[0],RPG[2]-1.3,0),E('Caja_Madera',RPG[0]+1.6,RPG[2]-.2,.4),E('Barril',RPG[0]-1.7,RPG[2]+.3)],L([-3.2,6.6,4],[-2.6,6.2,5.6],ease(u)),L([3.9,1.5,21],[3.1,1.1,21],ease(cl(s/2))),'dawn',{...amanecer,fov:lerp(17,9.5,ease(cl(s/1.6))),fog:null,shadow:30})],
 c_disparo:[6*B,(s,u)=>{const imp=.75,a=[TW[0]+.5,7.1,TW[2]+1.4],b=[RPG[0],1.1,RPG[2]];
   return s<.45?sc([LV,torre(),sniper(s,{pose:'fire',t:cyc(s,2),flash:1.4}),G('bala',[0,0,0],{a,b,u:(s-.12)/(imp-.12),g2:.05}),...conv(s,3)],L([-3.4,7.6,1.8],[-3.8,7.5,1.4],u),[-6.3,6.9,-1],'dawn',{...amanecer,fov:42})
   :sc([LV,...rpg(s,s>imp?{cae:(s-imp)/1}:{}),G('bala',[0,0,0],{a,b,u:(s-.12)/(imp-.12),g2:.05,len:4}),...boom([RPG[0],.9,RPG[2]],s,imp,5).map(o=>({...o,s:o.s*.28})),G('cohete',[0,0,0],{a:[RPG[0],1.3,RPG[2]-.6],b:[-7,22,6],u:(s-imp-.08)/1.1}),E('Barricada_Sacos',RPG[0],RPG[2]-1.3,0),E('Caja_Madera',RPG[0]+1.6,RPG[2]-.2,.4)],shk(L([6.4,3.4,24.6],[5.8,3,24],u),s,[imp]),[2.8,.9,20.2],'dawn',{...amanecer,fov:40,shadow:24})}],
 c_heli:[8*B,(s,u)=>{const k=ease(cl(s/2.4)),h=[lerp(15,3.5,k),lerp(4,10.5,k),lerp(26,8,k)];return sc([LV,torre(),sniper(s,{pose:'aim',ry:.9}),...heli(s,...h,lerp(-1.6,-2.35,k),{rx:.18*(1-k)+.08}),...conv(s,8),...humos],L([-1.5,7.5,-12],[-2,8.4,-9.5],u),L([4,5,14],[0,9,5],k),'dusk',{...amanecer,fov:40,fog:['#ff8a4a',35,120]})}],
 c_ataque:[8*B,(s,u)=>{const h=[7+Math.sin(s*1.4),11+Math.sin(s*2.1)*.4,11],o=[h[0]-1.5,h[1]-.3,h[2]-1.5];const hits=[.85,1.5,2.15],tg=[[-5.6,6.2,-.8],[-7.6,3.4,-.9],[-5.4,8.6,-1.2]];
   return sc([LV,torre(),sniper(s,{pose:'crouch',ry:.9}),...heli(s,...h,-2.35,{rx:.1}),...hits.flatMap((t0,i)=>[G('cohete',[0,0,0],{a:o,b:tg[i],u:(s-t0+.7)/.7}),...boom(tg[i],s,t0,i+4).map(q=>({...q,s:q.s*.75}))]),...[0,1,2,3,4,5].map(i=>G('bala',[0,0,0],{a:o,b:[-6+Math.sin(i*4),6+Math.cos(i*3),-1],u:(s-i*.45-.1)/.25,c:0xff7a40})),...conv(s,10,1)],shk(L([1,4.4,-14],[-.5,5,-13],u),s,hits,.3),[-2,7.4,3],'dusk',{...amanecer,fov:50,fog:['#ff8a4a',35,120]})}],
 c_fuego:[8*B,(s,u)=>{const t0=1.55,sq=[['Fusilero',-1.8,9,.35],['Medico',.3,8,.2],['Comando',2.4,9.4,-.1],['Francotirador',-3.6,7.4,.55]];
   return sc([LV,...sq.map(([r,x,z,ry],i)=>S(r,x,z,ry,i===2?{pose:'crouch',nogun:true,t:.2}:{pose:'fire',t:cyc(s,2,i*.3),rx:-.12,flash:flashT(s,i)})),G('lanzador',[2.22,1.2,9.5],{ry:-.1,rx:-.55,vacio:s>t0}),...sq.filter((q,i)=>i!==2).flatMap(([r,x,z],i)=>[0,1,2,3].map(j=>G('bala',[0,0,0],{a:[x,1.3,z+.8],b:[7,11,19],u:(s-j*.55-i*.18)/.35}))),G('cohete',[0,0,0],{a:[2.1,1.6,10.3],b:[7,11,18],u:(s-t0)/1.5}),...(s>t0?[F('smoke',[2.4,0,7.6],{s:.22})]:[]),...heli(s,7,11,18,-2.35),K.TANK(-4.5,1,.25),G('camion',[3,0,-3],{t:0}),E('Barricada_Sacos',-1,11,0),E('Barricada_Concreto',3.4,11.2,0)],shk(L([-3,2.5,3],[-2.2,2.4,3.8],u),s,[t0]),L([1,3,13],[3,5.2,15],ease(u)),'dusk',{...amanecer,fov:58,fog:['#ff8a4a',35,120]})}],
 c_caida:[8*B,(s,u)=>{const hit=.35,land=2.05,k=cl((s-hit)/(land-hit)),h=[7-k*4.5,11-k*k*10.2,18+k*3];const down=s>land;
   return sc([LV,torre(),sniper(s,{pose:'aim',ry:.6}),...(s<hit?[G('cohete',[0,0,0],{a:[4,4,13],b:[7,11.4,18],u:.55+s/hit*.45})]:[]),...(down?[K.HELI(2.5,.5,21,1.4,{rz:.55,rx:.25,tint:0x4a3a34}),F('smoke',[2.5,.5,21],{s:.8})]:heli(s,...h,-2.35+k*9,{rz:k*.7,rx:k*.35})),...boom([7,11.4,18],s,hit,3),...(k>0&&!down?[F('smoke',[h[0]+.6,h[1]+.4,h[2]+.4],{s:.35}),F('boom',[h[0]-.4,h[1]+1,h[2]],{s:.4,seed:9})]:[]),...boom([2.5,1,21],s,land,11).map(q=>({...q,s:q.s*1.5})),...boom([4,.5,19],s,land+.35,6),...blanco(3,i=>S(ROL[i],-2+i*2.2,9-i%2,.1,{pose:down?'ready':'aim',t:cyc(s,.4,i*.2)}))],shk(L([-9,4,3],[-8,3,7],u),s,[hit,land,land+.35],.4),L([4,9,18],[2,2.2,20],ease(k)),'dusk',{...amanecer,fov:52,fog:['#ff8a4a',35,120]})}],
 c_asalto:[6*B,(s,u)=>sc([LV,torre(),sniper(s,{pose:'fire',t:cyc(s,1.5),flash:flashT(s,1)}),...blanco(8,i=>S(ROL[i%4],-4+i*1.15,-3+(i%3)*1.2+s*3.2,0,{pose:i%3?'run':'sprint',t:cyc(s,1.4,i*.13)})),K.TANK(5,-8+s*2.6,0),...blanco(7,i=>S('Comando',-3.6+i*1.2,21+(i%3)*1.4-s*1.2,Math.PI,{pose:'fire',t:cyc(s,2,i*.2),flash:flashT(s,i),tint:0xff9a80})),...blanco(5,i=>G('bala',[0,0,0],{a:[TW[0]+.5,7.1,TW[2]+1.4],b:[-3+i*1.7,1,20],u:(s-i*.4)/.3})),...boom([-3,0,14],s,.3,4),...boom([4,0,17],s,.9,7),...boom([0,0,23],s,1.5,9),F('smoke',[2.5,0,26])],shk(L([2.5,3,-14],[1.5,2.2,-6],u),s,[.3,.9,1.5],.2),[-.5,1.8,10],'dusk',{...amanecer,fov:46,fog:['#ff8a4a',30,100]})],
 // ===== modos =====
 escuadra:[8*B,(s,u)=>{const dz=-14;return sc([LV,...mv([...[['Fusilero',0,0],['Medico',-1.5,-1.3],['Comando',1.5,-1.1],['Francotirador',-3,-2.6]].map(([r,x,z],k)=>S(r,x,z+s*1.1-2,0,{pose:'run',t:cyc(s,1.25,k*.23)})),F('smoke',[-9,0,-22]),F('smoke',[10,0,-30]),...boom([4,0,-10],s,.7),...boom([-5,0,-13],s,1.9,9),K.HELI(lerp(9,-9,u),8,-16,-1.4),E('Barricada_Erizo',3.2,-5,.4),E('Escombro_Pila_A',-3.4,-6)],0,dz)],shk(sh3(L([1.5,.7,8],[-1,1.1,7],u),0,dz),s,[.7,1.9]),shk(sh3([0,1.2,0],0,dz),s,[.7,1.9]),'dusk',{shadow:30})}],
 combate:[6*B,(s,u)=>{const dz=-11;return sc([LV,...mv([...[['Fusilero',-1.4,0,1.35],['Comando',-.2,-1.6,1.3],['Medico',-3,.9,1.3]].map(([r,x,z,ry],k)=>S(r,x,z,ry,{pose:r==='Medico'?'crouch':'fire',t:cyc(s,2,k*.3),flash:flashT(s,k)})),E('Barricada_Sacos',.8,.4,1.57),E('Barricada_Sacos',.9,-2,1.57),S('Comando',6,-1,-1.5,{pose:'fire',t:cyc(s,2),flash:flashT(s,2)}),S('Comando',7.4,-3.2,-1.4,{pose:'fire',t:cyc(s,2,.4),flash:flashT(s,1)}),...boom([5.5,0,-3],s,.5),F('smoke',[9,0,-8])],0,dz)],shk(sh3(L([-4,2.2,6.5],[-1,1.5,6],ease(u)),0,dz),s,[.5]),sh3([.6,1.1,-.5],0,dz),'dusk',{shadow:30})}],
 tab:[12*B,(s,u)=>{const dz=24,k=ease(cl((s-1.2)/2.2)),sq=[['Fusilero',0,0],['Medico',-1.6,.6],['Comando',1.7,.4],['Francotirador',-.4,2]],en=[[-3,-14],[1,-16],[4,-13]];return sc([LV,...mv([...sq.map(([r,x,z],i)=>S(r,x,z-Math.max(0,s-2.6)*1.6,Math.PI,{s:1+k*.35,pose:s>2.6?'run':'aim',t:cyc(s,s>2.6?1.25:.4,i*.2)})),...sq.map(([r,x,z])=>F('ring',[x,.06,z-Math.max(0,s-2.6)*1.6],{r:k*1.05+.01})),...en.map(([x,z],i)=>S('Comando',x,z,0,{s:1+k*.35,pose:s>3.4?'fire':'aim',t:cyc(s,s>3.4?2:.4,i*.3),flash:flashT(s,i)})),...en.map(([x,z])=>F('ring',[x,.06,z],{r:k*1.05+.01,c:0xff3b30})),...[...Array(14)].map((_,i)=>i/14<cl((s-2.4)/1.2)?F('box',[0,.08,-1.4-i*.85],{size:[.4,.05,.4],c:0x35e06a}):null).filter(Boolean),E('Barricada_Sacos',-2,-9,0),E('Barricada_Sacos',2.4,-10,0),E('Auto_Quemado',2.8,-5,.6)],0,dz)],sh3(L([.9,2.1,4.2],[0,23,9],k),0,dz),sh3(L([0,1.45,-4],[0,0,-6.5],k),0,dz),'dusk',{fov:40,shadow:30,exposure:1.25})}],
 tut1:[8*B,(s,u)=>{const k=cl(s/2.1);const o=[G('terreno',[0,0,0],{base:'#76924a',tonos:['#66843e55','#8ea25655'],trazos:[[[[0,14],[0,1],[6,-7]],3,'#c0a472']]}),
   ...[-6,-3,0].map((x,i)=>G('diana',[x-2,0,-9],{caida:cl((s-.6-i*.6)*4)})),...[0,1,2].map(i=>G('bala',[0,0,0],{a:[-1.6,1.35,3.6-i*.1],b:[-8+i*3,1.7,-9],u:(s-.35-i*.6)/.25})),
   S('Fusilero',-1.6,3,3.6,{pose:'fire',t:cyc(s,2),flash:flashT(s,0)}),S('Medico',-3.6,4,3.4,{pose:'crouch',t:cyc(s,.4)}),
   S('Comando',lerp(1,4.6,k),lerp(8,-4,k),2.88,{pose:k<1?'run':'ready',t:cyc(s,k<1?1.4:.4)}),
   K.TANK(6,-7,-.5),G('zona',[6,0,-7],{r:4,c:0xffa020}),F('ring',[6,.12,-7],{r:4.6+Math.sin(s*6)*.25,c:0xffa020}),F('diamond',[6,4.6+Math.sin(s*5)*.25,-7],{s:3.5,c:0xffc040}),
   ...[...Array(9)].map((_,i)=>F('box',[1+i*.55,.07,8-i*1.6],{size:[.35,.05,.35],c:(Math.floor(s*8)+9-i)%3?0xe8a020:0xfff0a0})),
   muro('Recto',-12,-10),muro('Recto',-10,-10),muro('Recto',-8,-10),muro('Recto',-6,-10),muro('Recto',-4,-10),muro('Recto',-2,-10),E('Barricada_Sacos',-4,1,0),E('Barricada_Sacos',-1,1,0),E('Caja_Madera',2.5,3,.4),E('Neumaticos',-7,-3),E('Barril',3.4,-10),
   ...arbolado(70,(x,z)=>Math.abs(x)<14&&z>-13&&z<16,5)];return sc(o,L([-5,9,16],[-1,7.5,13],ease(u)),[0,.6,-3],'noon',{fov:40,shadow:24,fog:['#bfe0f5',40,100]})}],
 zombis1:[8*B,(s,u)=>{const dz=-9;return sc([LV,...mv([...[...Array(22)].map((_,i)=>{const x=((i*37)%11-5)*.95,z=-3-((i*53)%17)*1.25+s*1.05;return G('infectado',[x,0,z],{i,t:s,ry:((i%5)-2)*.12})}),E('Auto_Quemado',-4.6,-6,.4),E('Farol',5,-4,-1.57),E('Farol',-5,-12,1.57),E('Barril',4.4,-1.5),E('Neumaticos',-4.8,1),F('smoke',[8,0,-24]),F('smoke',[-9,0,-30])],0,dz)],sh3(L([0,1.1,7.5],[0,1.9,5.5],u),0,dz),sh3([0,1.1,-3],0,dz),'teal',{fov:36,exposure:1.05,fog:[0x14484c,18,60],rim:3,fill:1.5,ground:0x1d2b30,shadow:30})}],
 zombis2:[8*B,(s,u)=>{const dz=-9;return sc([LV,...mv([S('Fusilero',-.9,2.2,Math.PI-.25,{pose:'fire',t:cyc(s,2),flash:flashT(s,0)}),S('Medico',1.1,2.6,Math.PI+.25,{pose:'fire',t:cyc(s,2,.4),flash:flashT(s,1)}),...[...Array(15)].map((_,i)=>G('infectado',[((i*29)%9-4)*1.05,0,-4-((i*31)%9)*.9+s*1.5],{i,t:s*1.3})),...boom([2.5,0,-4],s,1.7,7),E('Barricada_Concreto',-3.4,0,0),E('Barricada_Concreto',3.6,0,0),E('Farol',-5,-6,1.57),E('Auto_Quemado',4.6,-9,.5)],0,dz)],shk(sh3(L([3.4,2.6,7.5],[1.6,2.1,6.4],u),0,dz),s,[1.7]),sh3([0,1.2,-2],0,dz),'teal',{exposure:1.05,fog:[0x14484c,18,55],rim:3,fill:1.5,ground:0x1d2b30,shadow:30})}],
 rts1:[6*B,(s,u)=>sc([{m:'N:RTS2',p:[0,0,0]}],L([46,44,52],[14,30,40],ease(u)),L([8,0,8],[-6,0,0],u),'noon',{fov:36,shadow:60,fog:null})],
 rts2:[8*B,(s,u)=>{const dz=29,a=s*2.6,T0=2;const o=[];for(let i=0;i<12;i++){const x=-13+(i%4)*1.8+Math.min(a,T0*2.6),z=5-Math.floor(i/4)*2+(i%2)*.4-Math.min(a,T0*2.6)*.45;o.push(S(ROL[i%4],x,z,2.0,{s:1.35,pose:s<T0?'run':'fire',t:cyc(s,s<T0?1.3:2,i*.17),flash:flashT(s,i)}),F('ring',[x,.06,z],{r:.9}))}for(let i=0;i<7;i++){const x=7+(i%3)*2,z=-7+(i%4)*1.7;o.push(S('Comando',x,z,-1.1,{s:1.35,pose:'fire',t:cyc(s,2,i*.2),flash:flashT(s,i)}),F('ring',[x,.06,z],{r:.9,c:0xff3b30}))}return sc([{m:'N:RTS2',p:[0,0,0]},...mv([...o,K.TANK(-15+a,11-a*.45,2.0),E('Barricada_Sacos',4,-3,-.7),E('Barricada_Sacos',6,-1,-.7),...boom([9,0,-6],s,1.9),...boom([7,0,-3],s,2.5,11)],0,dz)],shk([lerp(12,8,u),17,19+dz],s,[1.9,2.5],.15),[-1,0,-1+dz],'noon',{fov:32,shadow:30,fog:null})}],
 dom1:[8*B,(s,u)=>{const cap=s>1.9;const o=[...mapaDom(),...PTS.flatMap((p,i)=>punto(s,p,i===2?(cap?0:1):(i<2?0:1))),
   ...blanco(6,i=>S(ROL[i%4],lerp(-20,-4.5,cl(s/1.9))+(i%3)*1.2,-1.4+Math.floor(i/3)*2.6,1.57,{s:1.35,pose:s<1.9?'run':'fire',t:cyc(s,1.3,i*.2),flash:flashT(s,i)})),
   ...blanco(5,i=>S('Comando',4+(i%2)*1.6+Math.max(0,s-1.9)*2.4,-4+i*1.9,s<1.9?-1.57:1.57,{s:1.35,pose:s<1.9?'fire':'sprint',t:cyc(s,s<1.9?2:1.5,i*.3),flash:flashT(s,i),tint:0xff9a80})),
   ...blanco(6,i=>G('bala',[0,0,0],{a:i%2?[-4,1.7,-1+i*.4]:[4,1.7,-3+i],b:i%2?[5,1.5,-3+i]:[-5,1.5,-1+i*.4],u:(s-.3-i*.28)/.2,c:i%2?0x9fd8ff:0xff9060})),
   K.TANK(-19+s*3.4,.4,1.57),...boom([6,0,-3],s,.9,4),...boom([3,0,3],s,1.6,8),...(cap?[F('ring',[0,.3,0],{r:3+(s-1.9)*9,c:0x6cc4ff})]:[])];
   return sc(o,shk(L([-22,24,27],[-9,17,22],ease(u)),s,[.9,1.6],.2),L([-2,0,-1],[0,1,0],u),'noon',{fov:38,shadow:36,exposure:1.2,fog:['#bfe0f5',60,140]})}],
 dom2:[6*B,(s,u)=>{const cap=s>1.15,v=cl((s-.1)/1.05);const o=[...mapaDom(),...punto(s,PTS[2],cap?0:1,{w:1.1}),G('barra',[0,3.7,0],{v:cap?1:Math.max(.03,v),c:cap?0x3aa0ff:0x9fd8ff,w:2.6}),
   S('Fusilero',-1.6,.8,1.2,{pose:cap?'ready':'fire',t:cyc(s,2),flash:flashT(s,0)}),S('Medico',-.6,2.2,.4,{pose:'crouch',t:cyc(s,.5)}),S('Francotirador',-2.4,-1,1.5,{pose:'aim',t:cyc(s,.4)}),S('Comando',1.5,-.6,1.3,{pose:cap?'ready':'fire',t:cyc(s,2,.3),flash:flashT(s,1)}),
   ...(cap?[S('Comando',7,-1.5,1.57,{pose:'sprint',t:cyc(s,1.5),tint:0xff9a80})]:[S('Comando',6,-1.5,-1.4,{pose:'fire',t:cyc(s,2),flash:flashT(s,2),tint:0xff9a80})]),
   ...boom([8,0,-6],s,.4,4),...(cap?blanco(40,i=>F('box',[Math.sin(i*7)*3,Math.max(.05,4.5-(s-1.15)*(2+i%3)+(i%5)*.3),Math.cos(i*3)*2.4],{size:[.1,.1,.02],c:i%2?0x3aa0ff:0xffd040})):[])];
   return sc(o,L([6,3.4,9.5],[3.4,3.6,10.5],u),[0,1.7,0],'noon',{fov:40,shadow:20,exposure:1.2,fog:['#bfe0f5',40,120]})}],
 ctf1:[10*B,(s,u)=>{const x=lerp(15,-4,cl(s/4)),o=[...mapaCtf(),G('bandera',[-20,0,0],{b:0,t:s}),
   S('Fusilero',x,0,-1.57,{pose:'sprint',t:cyc(s,1.6),s:1.25}),F('ring',[x,.45,0],{r:1,c:0x3aa0ff}),G('bandera',[x+.5,.9,0],{b:1,t:s*2,s:.72}),
   ...[[3.6,1],[5,-1.1],[6.6,.3]].map(([a,z],i)=>S('Comando',x+a,z,-1.57,{pose:'run',t:cyc(s,1.5,i*.3),s:1.25,tint:0xff9a80})),
   S('Medico',-6.6,3.2,1.9,{pose:'fire',t:cyc(s,2),flash:flashT(s,0),s:1.25}),S('Francotirador',-6.4,-3.2,1.3,{pose:'fire',t:cyc(s,1.2),flash:flashT(s,1),s:1.25}),S('Comando',-8,1.8,1.7,{pose:'fire',t:cyc(s,2,.4),flash:flashT(s,2),s:1.25}),
   ...blanco(9,i=>G('bala',[0,0,0],{a:[-6.4,1.6,i%2?3:-3],b:[x+5,1.4,(i%3-1)*1.2],u:(s-.2-i*.4)/.2,c:0x9fd8ff})),...boom([x+9,0,-3],s,1,4),...boom([5.5,.2,3.5],s,2.2,9),...boom([2,0,-6],s,3,6)];
   return sc(o,shk([x*.75+1,8.5,17],s,[1,2.2,3],.18),[x*.8,1,-1],'noon',{fov:38,shadow:30,exposure:1.2,fog:['#bfe0f5',45,110]})}],
 ctf2:[6*B,(s,u)=>{const k=ease(cl(s/1.3)),x=lerp(-12,-19.2,k),o=[...mapaCtf(),G('bandera',[-20,0,0],{b:0,t:s}),
   S('Fusilero',x,.5,-1.45,{pose:s<1.3?'sprint':'ready',t:cyc(s,1.6)}),G('bandera',[x+(s<1.3?.45:-.2),.55,.6],{b:1,t:s*2,s:.72}),S('Medico',-18.4,2.4,1,{pose:'idle',t:cyc(s,.5)}),S('Francotirador',-17.6,-2,1.5,{pose:'fire',t:cyc(s,.9),flash:flashT(s,0)}),S('Comando',-16.8,1.6,1.7,{pose:'fire',t:cyc(s,2),flash:flashT(s,1)}),
   ...boom([-7,0,-4],s,.4,4),...(s>1.3?blanco(60,i=>F('box',[-20+Math.sin(i*7)*3.6,Math.max(.05,5.5-(s-1.3)*(2+i%3)+(i%5)*.35),Math.cos(i*3)*2.8],{size:[.12,.12,.02],c:i%2?0x3aa0ff:0xffd040})):[])];
   return sc(o,L([-16.4,3.6,10],[-18.6,3,9],u),[-19.1,1.7,0],'noon',{fov:40,shadow:22,exposure:1.2,fog:['#bfe0f5',45,120]})}],
 moba1:[8*B,(s,u)=>{const o=[G('mundo',[0,0,0]),G('nucleo',[14,0,-14],{b:0,t:s}),G('nucleo',[136,0,-136],{b:1,t:s})];for(const[b,t]of[[0,[[14,60],[14,95],[46,46],[56,56],[60,14],[95,14]]],[1,[[54,136],[92,136],[94,94],[104,104],[136,54],[136,92]]]])for(const[x,y]of t)o.push(G('torre',[x,0,-y],{b,t:s}),G('barra',[x,8.4,-y],{v:1,c:b?0xff5236:0x3aa0ff,w:4}));
   for(const[p,q]of[[[14,20],[14,126]],[[20,20],[130,130]],[[20,14],[126,14]]])for(let w=0;w<3;w++)for(let j=0;j<4;j++){for(const b of[0,1]){const k=cl((w*.24+.06)+s*.03-j*.018),a=b?q:p,z=b?p:q,x=a[0]+(z[0]-a[0])*k*.6,y=a[1]+(z[1]-a[1])*k*.6;o.push(G('tropa',[x,0,-y],{b,k:j%2,s:2.2,ry:Math.atan2(z[0]-a[0],-(z[1]-a[1]))}))}}
   for(let i=0;i<8;i++){const b=i<4?0:1,k=i%4,c=b?84+s:62+s*1.4,x=c+k*3.2-4,y=c-k*3.2+4;o.push(G('heroe',[x,0,-y],{h:i,b,t:s+i*.1,s:2.6,ry:b?-.78:2.36}),G('barra',[x,8,-y],{v:.9-(k%3)*.15,c:b?0xff5236:0x35e06a,w:3}))}
   return sc(o,L([2,105,30],[40,52,-30],ease(u)),L([75,0,-75],[74,0,-74],u),'noon',{fov:40,shadow:90,exposure:1.25,rim:1,fog:null})}],
 moba2:[10*B,(s,u)=>{const o=[G('mundo',[0,0,0]),G('torre',[94,0,-94],{b:1,t:s}),G('torre',[56,0,-56],{b:0,t:s})],d=1/Math.SQRT2,at=(a,b)=>[75+(a+b)*d,0,-(75+(a-b)*d)],up=(p,y)=>[p[0],y,p[2]];const m=cl(s/1),H=[];
   for(let i=0;i<8;i++){const b=i<4?0:1,k=i%4,a=(b?1:-1)*lerp(11,2.8+(k%2)*2,m),side=(k-1.5)*2.8,p=at(a,side);H.push(p);o.push(G('heroe',p,{h:i,b,t:s*(m<1?1:.55)+i*.2,ry:(b?-.78:2.36)}),G('barra',up(p,3.7),{v:Math.max(.08,1-cl((s-1)/3)*(.25+((i*3)%5)*.16)),c:b?0xff5236:0x35e06a,w:1.7}))}
   for(let i=0;i<14;i++){const b=i%2,a=(b?1:-1)*lerp(15,4.6,m),side=(Math.floor(i/2)-3)*1.4;o.push(G('tropa',at(a,side),{b,k:i>7?1:0,ry:(b?-.78:2.36)}))}
   // habilidades: proyectiles entre heroes, areas, rayos de torre y curacion
   const C=[0xff801f,0x8ca8b8,0x9e59d9,0x59bf59,0x33d99e,0xf2e633,0x6fd8e8,0xcc5275];if(s>.8)for(let i=0;i<8;i++){const q=((s-.8)*1.5+i*.37)%1,from=H[i],to=H[(i+4)%8];o.push(G('bala',[0,0,0],{a:up(from,1.6),b:up(to,1.4),u:q*1.1,c:C[i],g2:.16,len:1.6}))}
   for(const[t0,a,side,c]of[[1.1,0,1.5,0xff801f],[1.9,2.5,-2.5,0x9e59d9],[2.7,-2.5,0,0x33d99e],[3.2,1,3,0xf2e633]]){const x=s-t0;if(x>0&&x<.8)o.push(F('ring',at(a,side).map((v,i)=>i===1?.3:v),{r:.5+x*6,c}),F('ring',at(a,side).map((v,i)=>i===1?.6:v),{r:.3+x*4,c}))}
   if(s>1.4)o.push(G('rayo',[0,0,0],{a:[94,6.2,-94],b:up(H[1],1.3),c:0xff5236,r:.1}),G('rayo',[0,0,0],{a:[56,6.2,-56],b:up(H[5],1.3),c:0x3aa0ff,r:.1}));
   const ts=[1,1.9,2.7,3.4];[[0,1.2],[1,-2.5],[-1,3],[.5,-.5]].forEach(([a,side],i)=>o.push(...boom(at(a,side),s,ts[i],i+2).map(q=>({...q,s:q.s*.7}))));
   return sc(o,shk(L([60,17,-52],[90,13,-57],ease(u)),s,ts,.14),[75,.8,-75],'noon',{fov:40,shadow:26,exposure:1.25,rim:1.2,fog:null})}],
 final:[8*B,(s,u)=>{const dz=-12,ts=[.2,1,1.8];return sc([LV,...mv([...[['Fusilero',0,1,'fire'],['Medico',-1.6,0,'aim'],['Comando',1.6,0,'fire'],['Francotirador',-3.1,-1.2,'aim']].map(([r,x,z,p],k)=>S(r,x,z,[0.5,.7,-.6,.8][k],{pose:p,t:cyc(s,p==='fire'?2:.4,k*.3),flash:flashT(s,k)})),K.HELI(lerp(9,3,u),5,-9,-.7),...boom([5,0,-6],s,.2),...boom([-4,0,-10],s,1,5),...boom([2,0,-14],s,1.8,8),F('smoke',[9,0,-12])],0,dz)],shk(sh3(L([0,.6,9],[0,1,6.8],ease(u)),0,dz),s,ts),sh3([0,1.5,0],0,dz),'dusk',{shadow:30})}],
};
// segundos angulos para los trailers por modo: misma escena, camara girada (grados) y acercada
for(const[n,base,ang,k]of[['tut1_b','tut1',-38,.62],['tut1_c','tut1',42,.8],['zombis1_b','zombis1',24,.85],['zombis2_b','zombis2',-30,.85],['rts1_b','rts1',-35,.62],['rts2_b','rts2',38,.66],
 ['dom1_b','dom1',65,.72],['dom2_b','dom2',-45,.95],['ctf1_b','ctf1',-30,.7],['ctf2_b','ctf2',-52,.95],['moba1_b','moba1',55,.6],['moba2_b','moba2',-55,.85]]){const[d,f]=SHOTS[base];
 SHOTS[n]=[d,(s,u)=>{const sp=f(s,u),a=ang*Math.PI/180,x=sp.cam[0]-sp.look[0],y=sp.cam[1]-sp.look[1],z=sp.cam[2]-sp.look[2];return{...sp,cam:[sp.look[0]+(x*Math.cos(a)+z*Math.sin(a))*k,sp.look[1]+y*k,sp.look[2]+(z*Math.cos(a)-x*Math.sin(a))*k]}}]}
module.exports={SHOTS,FPS,W,H,B,LEAD};
if(require.main===module)(async()=>{const[me,n,solo]=[+process.argv[2]||0,+process.argv[3]||1,process.argv[4]];const s=await require('./srv')(+(8765+me));
const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto(`http://localhost:${8765+me}/r.html`);await r.waitForFunction('window.ready');
let i=0,hechos=0;for(const[name,[dur,f]]of Object.entries(SHOTS)){const N=Math.round(dur*FPS);fs.mkdirSync('fr/'+name,{recursive:true});for(let k=0;k<N;k++,i++){if(solo?!(solo.split(',').includes(name)&&k===Math.floor(N*.65)):i%n!==me)continue;const out=`fr/${name}/${String(k).padStart(4,'0')}.jpg`;if(!solo&&fs.existsSync(out))continue;
 if(++hechos%90===0){await r.reload();await r.waitForFunction('window.ready')}
 const u=await r.evaluate(async x=>{const p=await render(x);const c=document.querySelector('#j')||Object.assign(document.createElement('canvas'),{id:'j'});const im=new Image();im.src=p;await im.decode();c.width=im.width;c.height=im.height;c.getContext('2d').drawImage(im,0,0);return c.toDataURL('image/jpeg',.92)},f(k/FPS,k/Math.max(1,N-1)));
 fs.writeFileSync(solo?`fr/test_${name}.jpg`:out,Buffer.from(u.split(',')[1],'base64'))}}
await b.close();s.close()})();
