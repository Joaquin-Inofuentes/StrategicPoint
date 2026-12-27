const S=(r,x,z,ry=0,o={})=>({m:'S:'+r,p:[x,0,z],ry:Math.abs(ry)<.45&&!o.sil?ry+(ry<0||x<0?-.65:.65):ry,...o}), E=(m,x,z,ry=0,o={})=>({m:'E:'+m,p:[x,0,z],ry,...o}), F=(fx,p,o={})=>({fx,p,...o});
const TANK=(x,z,ry=0,o={})=>({m:'V:Tanque',p:[x,0,z],ry,...o}), HELI=(x,y,z,ry=0,o={})=>({m:'V:Heli',p:[x,y,z],ry,...o});
const sc=(objs,cam,look,o={})=>({objs,cam,look,fov:32,...o});
const SQUAD=[S('Fusilero',0,.8),S('Medico',-1.15,0,.15),S('Comando',1.15,0,-.15),S('Francotirador',-2.3,-.8,.25),S('Explorador',2.3,-.8,-.25)];
const debris=[E('Escombro_Pila_A',-3.4,-.5),E('Escombro_Pila_B',3.6,-1.2,1),E('Caja_Madera',2.8,1),E('Barricada_Erizo',4.2,1.5,.4)];
const nature=[E('ArbolA',-7,-6),E('ArbolB',7.5,-7),E('ArbolA',9,-3),E('Arbusto_Grande',-6,-2),E('Arbusto_Medio',6,-4),E('ArbolB',-10,-9)];
const sacks=(z)=>[E('Barricada_Sacos',-2.6,z),E('Barricada_Sacos',1.6,z),E('Emplazamiento_MG',3.4,z-.4,0)];
module.exports={
 squad:(o={})=>sc([...SQUAD,...(o.props===false?[]:debris),...(o.extra||[])],o.cam||[0,1.5,9],o.look||[0,1.15,0],o),
 squadWar:(o={})=>sc([...SQUAD,TANK(-5.2,-4,.45),HELI(5,3.6,-8,-.6),F('boom',[4.6,.2,-7]),F('smoke',[-8,0,-10]),F('flash',[.3,1.05,1.85]),...debris],o.cam||[0,1.2,9],o.look||[0,1.5,0],o),
 hero:(role,o={})=>sc([S(role,0,0,o.ry??.9,o.pose?{pose:o.pose}:{}),...(o.extra||[])],o.cam||[.6,1.35,4.6],o.look||[0,1.15,0],o),
 bust:(role,o={})=>sc([S(role,0,0,o.ry??.55,{pose:o.pose||'idle',chin:1}),...(o.extra||[])],o.cam||[.25,1.66,1.9],o.look||[0,1.5,0],{follow:.02,...o}),
 heroBoom:(role,o={})=>sc([S(role,0,0,.3),F('flash',[.3,1.05,1.05]),F('boom',[1.6,0,-6],{seed:o.seed||3}),F('smoke',[-3,0,-7]),E('Escombro_Pila_A',-1.6,-.3),E('Barricada_Erizo',2,-1)],o.cam||[.5,.9,5],o.look||[0,1.35,0],o),
 duo:(a,b,o={})=>sc([S(a,-.75,0,.75),S(b,.75,0,-.75),...(o.extra||[])],o.cam||[0,1.45,5],o.look||[0,1.15,0],o),
 faceoff:(o={})=>sc([S('Fusilero',-2.2,0,1.57),S('Medico',-3.3,-1.1,1.4),S('Francotirador',-3.6,1.1,1.7),S('Comando',2.2,0,-1.57),S('Comando',3.3,-1.1,-1.4),S('Comando',3.6,1.1,-1.7),F('tracer',[-.3,1.1,.1],{ry:1.57,len:1.6}),F('tracer',[.6,1.25,-.5],{ry:1.57,len:1.1,c:0xff5030}),F('flash',[-1.4,1.05,0]),F('flash',[1.4,1.05,0]),F('boom',[0,0,-6])],o.cam||[0,1.6,11],o.look||[0,1.2,0],o),
 tank:(o={})=>sc([TANK(0,0,o.ry??.6),...(o.boom===false?[]:[F('boom',[-5,0,-8]),F('smoke',[6,0,-9])]),...(o.fire?[F('flash',[Math.sin(o.ry??.6)*4.4,1.95,Math.cos(o.ry??.6)*4.4],{s:2.6})]:[]),E('Escombro_Pila_A',3,2),E('Barricada_Erizo',-3,2.6),E('Crater',1,4.6),...(o.extra||[])],o.cam||[6,1.6,11],o.look||[0,1.4,0],o),
 heli:(o={})=>sc([HELI(0,3,0,o.ry??.7),S('Fusilero',-2,2,.5),S('Medico',-.6,3,.2),F('smoke',[7,0,-9]),...nature,...(o.extra||[])],o.cam||[8,2,14],o.look||[0,2.4,0],o),
 sky:(o={})=>sc([HELI(0,0,0,.9),HELI(-9,2,-12,.9),HELI(8,-1,-18,.9)],o.cam||[8,-3,16],o.look||[0,1,0],o),
 defense:(o={})=>sc([...sacks(2),S('Fusilero',-2,.8),S('Comando',.2,.6,.1),S('Francotirador',2.2,.8,-.1),S('Medico',-.8,-.8),F('flash',[-1.7,1.05,1.85]),F('flash',[.5,1.05,1.65]),E('Muro_Caido',-5,-1),E('Auto_Quemado',5.5,-1,.6),F('boom',[2,0,-11]),...(o.extra||[])],o.cam||[-5,2.4,9],o.look||[0,1,0],o),
 street:(o={})=>{const b=[];for(let i=0;i<6;i++){const z=-i*4;b.push({m:'M:Muro_Ventana',p:[-5,0,z],ry:1.57,s:1.4},{m:'M:Muro_Recto',p:[5,0,z],ry:1.57,s:1.4},E('Farol',i%2?-3.6:3.6,z,i%2?1.57:-1.57))}
   return sc([...b,S('Fusilero',-.9,0,.1),S('Explorador',.9,-1,-.1),S('Medico',-1.8,-2.4,.2),E('Auto_Quemado',2.6,-6,.5),E('Neumaticos',-3,1),F('smoke',[0,0,-24]),...(o.extra||[])],o.cam||[0,1.7,7.5],o.look||[0,1.2,-2],o)},
 rts:(o={})=>{const u=[[-6,3,'Fusilero'],[-4,5,'Medico'],[-3,2,'Francotirador']],en=[[4,-4,'Comando'],[6,-2,'Comando'],[3,-6,'Comando'],[7,-5,'Comando']];const ob=[TANK(-8,6,2.3),E('Barricada_Sacos',1,-2,-.78),E('Barricada_Sacos',-1,3,-.78),E('Auto_Quemado',2,4),E('Muro_Caido',-5,-4),E('Caja_Madera',0,0),...nature,F('boom',[5,0,-4],{s:.6})];
   for(const[x,z,r]of u){ob.push(S(r,x,z,2.3,{s:1.25}),F('ring',[x,.05,z],{r:.95}),F('diamond',[x,3,z],{s:2}))}for(const[x,z,r]of en){ob.push(S(r,x,z,-.8,{s:1.25}),F('ring',[x,.05,z],{r:.95,c:0xff3b30}),F('diamond',[x,3,z],{c:0xff3b30,s:2}))}
   for(let i=1;i<9;i++)ob.push(F('box',[-4+i*.85,.06,3-i*.75],{size:[.32,.05,.32],c:0x35e06a}));return sc(ob,o.cam||[11,17,17],o.look||[0,0,0],{fov:30,shadow:20,...o})},
 town:(o={})=>sc([{m:'N:'+(o.n||'RTS2'),p:[-39,0,-41]},...(o.extra||[])],o.cam||[55,48,60],o.look||[0,0,0],{fov:35,shadow:55,...o}),
 roster:(o={})=>sc(['Explorador','Medico','Fusilero','Comando','Francotirador'].map((r,i)=>S(r,(i-2)*(o.gap||1.15),0,[-.9,-.7,.8,.9,.7][i],{pose:['run','crouch','fire','aim','sprint'][i],t:i*.23})),[0,1.2,o.d||11],[0,1,0],{fov:o.fov||30,...o}),
 arsenal:(o={})=>sc(['AK','Fusil','Sniper','LMG','Escopeta','Lanzacohetes','Lanzagranadas','Metralleta'].map((w,i)=>({m:'W:'+w,p:[0,0,0],ry:1.57,s:1,_i:i})),[0,0,6],[0,0,0],{...o}),
 S,E,F,TANK,HELI,sc};
