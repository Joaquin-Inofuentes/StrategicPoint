// Arte principal para tienda: tamanos oficiales de Steam, solo arte + nombre, y optimizador con registro
const {chromium}=require('playwright'),fs=require('fs'),lib=require('./lib'),{K,T}=lib;
const FORMATS={header:[920,430],small:[462,174],main:[1232,706],vertical:[748,896],library:[600,900],icon:[512,512]};
const BASE={dist:5.4,camy:.75,looky:1.15,lookx:0,yaw:.55,fov:30,pose:'run',pt:.15,theme:'dusk',exposure:1.15,fill:1.8,rim:1.6,glow:.55,outline:2,aura:14,bgdim:.85,blur:2,vig:.45,logo:1,sat:1.15,hx:.64};
const SPACE={dist:[3.6,8,.4],fill:[.8,3.2,.35],camy:[.35,1.7,.14],looky:[.5,1.7,.1],lookx:[-.8,.8,.12],yaw:[.3,1,.12],fov:[24,38,2],pt:[0,.95,.11],exposure:[.95,1.45,.07],rim:[1,3,.3],glow:[.25,.9,.1],outline:[0,4,.5],aura:[0,30,5],bgdim:[.55,1.05,.07],blur:[0,6,1],vig:[.15,.75,.09],logo:[.75,1.3,.08],sat:[1,1.45,.07],hx:[.5,.76,.04]};
const CHOICE={pose:['run','sprint','walk','ready','strafe'],theme:['dusk','alert','night','teal','dawn']};
const tall=f=>f==='vertical'||f==='library', wide=f=>!tall(f)&&f!=='icon';
function scene(f,p){const[w,h]=FORMATS[f]||[1920,620];const S=(r,x,z,ry,o={})=>({m:'S:'+r,p:[x,0,z],ry,fg:1,sq:1,...o});
 // el heroe va a 'hx' del ancho: se desplaza la camara, no el personaje
 const asp=w/h,half=Math.tan(p.fov*Math.PI/360)*p.dist*asp,dx=(wide(f)?(p.hx-.5)*2*half:0)-p.lookx*(wide(f)?0:1);
 const objs=[S('Fusilero',0,0,p.yaw,{pose:p.pose,t:p.pt,hero:1,flash:.7,chin:p.chin})];
 const sq=p.sq||(wide(f)?[[p.medx??-.75,p.medz??-3],[1.6,-1.7],[2.9,-3.8]]:[[-1.15,-3],[1.55,-2],[2.9,-4.2]]);
 if(f!=='icon'&&f!=='small')objs.push(S('Medico',...sq[0],.7,{pose:'crouch',med:1}),S('Comando',...sq[1],.95,{pose:'fire',flash:.8}),S('Francotirador',...sq[2],.9,{pose:'aim'}),
  ...[...sq,[0,0]].map(([x,z])=>K.F('ring',[x,.04,z],{r:.72,fg:1})),...[...Array(9)].map((_,i)=>K.F('box',[.9+i*.55,.05,-1.2-i*.85],{size:[.34,.05,.34],c:0x35e06a})),
  S('Comando',5.2,-9,-.9,{pose:'aim',fg:0}),S('Comando',6.6,-10,-.7,{pose:'run',fg:0}),K.F('ring',[5.2,.05,-9],{r:.9,c:0xff3b30}),K.F('ring',[6.6,.05,-10],{r:.9,c:0xff3b30}),
  K.F('boom',[3.8,.3,-13],{seed:3}),K.F('smoke',[-6,0,-14]),K.TANK(-7.5,-11,.7),K.HELI(-2.5,5.4,-15,.8),K.E('Barricada_Sacos',-3.6,-6.5,.2),K.E('Barricada_Erizo',3.4,-6));
 else objs.push(K.F('boom',[2.2,.2,-9],{seed:3}),K.F('smoke',[-3,0,-10]));
 const ly=tall(f)?p.looky-.4:p.looky;let cam=[-dx,p.camy,p.dist],look=[-dx,ly,0];
 if(f==='icon'){cam=[.34+p.lookx*.3,1.62,p.dist*.42];look=[.34+p.lookx*.3,p.looky+.22,0]}
 return {...T(p.theme),objs,cam,look,fov:p.fov,exposure:p.exposure,fill:p.fill,rim:p.rim,glow:p.glow,sat:p.sat,w,h,shadow:14,...(p.theme==='night'?{stars:1}:{})}}
// logotipo sin frases: relleno en degrade, borde oscuro y extrusion
function wordmark(s,align='center'){const line=(t,px,a,b,ls)=>{const ex=Math.max(2,Math.round(px*.075));const sh=Array.from({length:ex},(_,i)=>`drop-shadow(0 1px 0 ${i<ex-1?'#3a1402':'#0009'})`).join(' ');
  return `<div style="filter:${sh};line-height:.9"><span style="font-family:'Black Ops One';font-size:${px}px;letter-spacing:${ls};white-space:nowrap;background:linear-gradient(${a} 20%,${b} 85%);-webkit-background-clip:text;color:transparent;-webkit-text-stroke:${px*.014}px #00000040">${t}</span></div>`};
 return `<div style="display:flex;flex-direction:column;align-items:${align}">${line('STRATEGIC',s,'#ffffff','#d9cfb4','.01em')}${line('POINT',s*1.58,'#ffe27a','#ff8a00','.05em')}</div>`}
function html(f,p,[bg,fg],o={}){const[w,h]=FORMATS[f]||[1920,620];
 const ol=p.outline,fx=(ol?[[ol,0],[-ol,0],[0,ol],[0,-ol]].map(([x,y])=>`drop-shadow(${x}px ${y}px 0 #12060a)`).join(' '):'')+(p.aura?` drop-shadow(0 0 ${p.aura*w/1000}px #ffb24a)`:'');
 const art=`<img src="${bg}" style="position:absolute;inset:-8px;width:${w+16}px;height:${h+16}px;filter:blur(${p.blur*w/1000}px) brightness(${p.bgdim}) saturate(${p.sat})"><img src="${fg}" style="position:absolute;inset:0;width:${w}px;height:${h}px;filter:${fx}"><div style="position:absolute;inset:0;background:radial-gradient(ellipse 85% 80% at 55% 45%,#0000 45%,rgba(8,2,6,${p.vig}))"></div>`;
 if(o.notext)return art;
 const solo=x=>o.solo?x.replace(/<div [^>]*linear-gradient\([^>]*><\/div>/g,''):art+x;
 if(f==='icon')return art+`<div style="position:absolute;inset:0;border:20px solid #ffb000;border-radius:96px;box-shadow:inset 0 0 0 6px #1a0a02"></div>`;
 let t;
 if(tall(f))t=`<div style="position:absolute;left:0;right:0;bottom:0;height:45%;background:linear-gradient(#0000,#12050aee 70%)"></div><div style="position:absolute;left:0;right:0;bottom:${h*.04}px;display:flex;justify-content:center">${wordmark(w*.13*p.logo)}</div>`;
 else{const s=(f==='small'?w*.105:w*.072)*p.logo;t=`<div style="position:absolute;left:0;top:0;bottom:0;width:${f==='small'?78:60}%;background:linear-gradient(90deg,#14060cd9,#14060c00)"></div><div style="position:absolute;left:${w*.04}px;top:0;bottom:0;display:flex;align-items:center">${wordmark(s,'flex-start')}</div>`}
 return solo(t)}
module.exports={FORMATS,BASE,SPACE,CHOICE,scene,html,wordmark};
