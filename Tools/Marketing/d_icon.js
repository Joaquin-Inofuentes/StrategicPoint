const {K,C,T,em,tx,box,img}=require('./lib');
const S=512,mid='inset:0;display:flex;align-items:center;justify-content:center';
const I=(title,note,bg,inner,renders=[])=>({w:S,h:S,title,note,renders,html:box('inset:0;background:'+bg)+inner});
const C_=h=>box(mid,h), R=(x,w=S)=>({...x,w,h:w});
const bust=(role,th,o={})=>R(K.bust(role,{...T(th),light:th==='alert'?'red':'studio',ry:1.0,pose:role==='Medico'?'crouch':o.p||'aim',chin:0,dx:.3,follow:-.06,cam:[0,1.6,3.0],look:[0,1.5,0]}));
const frame=(c,w=18)=>box(`inset:0;border:${w}px solid ${c};border-radius:92px`);
module.exports=[
I('Siglas','Lo mínimo posible: SP.','#1a1f14',C_(tx('SP',290,'bebas',C.iv))),
I('Cajón stencil','SP en plantilla sobre verde.','#4a5a30',C_(tx('SP',260,'sten',C.sd))+box('inset:36px;border:12px dashed #e8cf9c;border-radius:50px')),
I('Galones','Rango militar, máxima simpleza.','#171a12',C_(em('chevrons',380,C.iv,C.am))),
I('Escudo','Insignia de unidad.','#0f140c',C_(em('shield',450,C.ol,C.am))),
I('Radar','Vista táctica.','#03140c',C_(em('radar',460,'#3cbf7a',C.gr))),
I('Mira limpia','Retícula ámbar: se entiende a 16 px.',C.nt,C_(em('reticle',430,C.am,C.rd))),
I('Rombo aliado','Marcador del HUD sobre azul.','radial-gradient(#22406a,#080c1c)',C_(em('diamond',420,C.iv,C.cy))),
I('Marcador de mapa','El punto estratégico.','#e8cf9c',C_(em('pin',440,'#9c2a1e','#f4efe2'))),
I('Mitad FPS / RTS','La doble vista en un cuadrado.','#0e1018',C_(em('split',512,C.cy,C.am))),
I('Tecla TAB','El cambio de vista.','#ffb000',C_(em('key',440,'#14100a','#f4efe2'))),
I('Blindado','El tanque real en 3/4.','#000',img(0),[R(K.tank({...T('dusk'),boom:false,cam:[9,4.6,12.5],look:[0,1.3,.6]}))]),
I('Granadero en mira','Soldado enmarcado por la retícula.','#000',img(0)+C_(em('reticle',490,'#ffffffaa','#0000')),[bust('Comando','night')]),
I('Médico','El rostro más reconocible: casco blanco con cruz.','#000',img(0)+frame(C.iv),[bust('Medico','teal')]),
I('Boina verde','Francotirador sobre atardecer.','#000',img(0)+frame(C.am),[bust('Francotirador','dusk')]),
I('Fusilero nocturno','Contraluz azul y naranja.','#000',img(0),[bust('Fusilero','night',{p:'fire'})]),
I('Alerta roja','Rostro en primer plano, alto contraste.','#000',img(0)+frame(C.rd),[bust('Fusilero','alert',{p:'ready'})]),
I('Explosión','Soldado recortado contra el fuego.','#000',img(0),[R(K.sc([K.S('Comando',0,0,.35),K.F('boom',[.5,.2,-3.6]),K.F('flash',[.3,1.05,1.05])],[.3,1.4,3.3],[0,1.35,0],{...T('dusk'),light:'studio'}))]),
I('Soldado + SP','En plena carrera, con las siglas abajo.','#000',img(0)+box('left:0;right:0;bottom:0;height:150px;background:#0b0e08ee;border-top:10px solid #ffb000')+box('left:0;right:0;bottom:12px;text-align:center',tx('SP',130,'black',C.iv)),[R(K.sc([K.S('Explorador',0,0,.8,{pose:'run',t:.15})],[.2,1.3,4.3],[0,.75,0],T('dusk')))]),
I('Dos miradas','Soldado apuntando (FPS) dentro del rombo de mando (RTS).','radial-gradient(#2a4a7a,#070b18)',img(0,'inset:0;width:100%;height:100%;clip-path:polygon(50% 3%,97% 50%,50% 97%,3% 50%)')+C_(em('diamond',500,C.cy,'#0000')).replace('<path d="M-30','<path opacity="0" d="M-30'),[R(K.sc([K.S('Comando',0,0,.95,{pose:'aim'})],[0,1.5,3.6],[.28,1.3,0],{...T('dawn'),light:'studio'}))]),
I('ÍCONO FINAL','Fusilero disparando + mira ámbar + rombo objetivo. Pose y fogonazo se leen a 32 px. Recomendado.','#000',img(0)+box('inset:0;background:radial-gradient(circle,#0000 50%,#000b 100%)')+box('inset:0',`<svg width="512" height="512" viewBox="0 0 512 512"><g fill="none" stroke="#ffb000" stroke-width="16"><circle cx="256" cy="256" r="214"/><path d="M256 12V70M256 442V500M12 256H70M442 256H500"/></g></svg>`)+frame(C.am,14)+box('right:44px;bottom:44px',em('diamond',112,C.iv,C.cy)),[R(K.sc([K.S('Fusilero',0,0,1.0,{pose:'fire',flash:1})],[0,1.62,3.1],[.42,1.38,0],{...T('teal'),light:'studio'}))]),
];
