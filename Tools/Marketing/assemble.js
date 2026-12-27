// Monta el trailer: rotulos, capturas reales, musica y efectos. Si existe grabaciones/<toma>.mp4 reemplaza esa toma.
// Los cortes caen sobre el pulso de la musica (B y LEAD en trailer.js) y cada toma lleva arriba a la derecha si es captura o recreacion.
const {chromium}=require('playwright'),fs=require('fs'),path=require('path'),{execFileSync}=require('child_process'),{SHOTS,FPS,B,LEAD}=require('./trailer');
const REPO=fs.existsSync(path.resolve(__dirname,'../../Assets'))?path.resolve(__dirname,'../..'):'/home/user/StrategicPoint';
const OUT=process.argv[2]||'trailer.mp4';
// [toma, rotulo, detalle, numero de modo]
const CINE=['c_convoy','c_torre','c_mira','c_disparo','c_heli','c_ataque','c_fuego','c_caida','c_asalto'];
// subtitulos de la historia
const HIST={c_convoy:'Amanecer. El convoy entra al valle.',c_torre:'En la torre, un solo par de ojos los cuida.',c_mira:'«RPG detrás de las bolsas. Lo tengo.»',c_heli:'«¡Helicóptero! ¡Va por la torre!»',c_fuego:'«¡Todos arriba! ¡Bájenlo!»',c_asalto:'El valle no se entrega. Se toma.'};
const EDL=[...CINE.map(n=>[n]),['logo'],['siete'],['escuadra','CAMPAÑA','Operación Cuartel',1],['combate'],
 ['tab','UNA TECLA','de soldado a comandante'],['tut1','TUTORIAL','aprendé jugando',2],['zombis1','ZOMBIS','Sal Negra',3],['zombis2'],['rts1','RTS','base, ejército, conquista',4],['rts2'],
 ['dom1','DOMINIO','capturá los puestos',5],['dom2'],['ctf1','CAPTURA LA BANDERA','robala y volvé con vida',6],['ctf2'],['moba1','MOBA','tres carriles, ocho héroes',7],['moba2'],['final'],['fin']];
const MODOS=EDL.filter(e=>e[3]).map(e=>e[1]);
// MODO=zombis node assemble.js salida.mp4 arma el trailer de un solo modo
const POR={campana:['CAMPAÑA','Operación Cuartel',[...CINE,'escuadra','combate','tab']],tutorial:['TUTORIAL','Aprendé jugando',['tut1','tut1_b','tut1_c']],
 zombis:['ZOMBIS','Sal Negra',['zombis1','zombis2','zombis1_b','zombis2_b']],rts:['RTS','Base, ejército, conquista',['rts1','rts2','rts1_b','rts2_b']],
 dominio:['DOMINIO','Capturá los puestos',['dom1','dom2','dom1_b','dom2_b']],bandera:['CAPTURA LA BANDERA','Robala y volvé con vida',['ctf1','ctf2','ctf1_b','ctf2_b']],
 moba:['MOBA','Tres carriles, ocho héroes',['moba1','moba2','moba1_b','moba2_b']]};
const M=POR[process.env.MODO];
if(M){const camp=process.env.MODO==='campana';EDL.length=0;EDL.push(...(camp?[]:[['modo']]),...M[2].map(n=>[n]),['fin']);
 if(camp){EDL.splice(CINE.length,0,['modo']);for(const e of EDL)if(e[0]==='tab')e.push('UNA TECLA','de soldado a comandante')}MODOS.splice(0,MODOS.length,M[0])}
const FIJAS={modo:6*B,logo:6*B,siete:6*B,fin:12*B}; // placas: duracion en pulsos
const font=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}@font-face{font-family:Rajdhani;font-weight:700;src:url(/node_modules/@fontsource/rajdhani/files/rajdhani-latin-700-normal.woff2)}*{margin:0;box-sizing:border-box}body{width:1920px;height:1080px;position:relative;overflow:hidden}`;
const word=px=>require('./kit').wordmark(px);
(async()=>{const s=await require('./srv')(8790);const b=await chromium.launch();const pg=await b.newPage();await pg.setViewportSize({width:1920,height:1080});fs.mkdirSync('seg',{recursive:true});
const shot=async(body,file,alpha)=>{fs.writeFileSync('page.html',`<!doctype html><meta charset=utf-8><style>${font}</style><body>${body}`);await pg.goto('http://localhost:8790/page.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);await pg.screenshot({path:file,omitBackground:!!alpha})};
const hero=br=>`<img src="/final/hero.png" style="position:absolute;left:50%;top:0;height:1080px;transform:translateX(-58%);filter:blur(6px) brightness(${br})">`;
const fondo=br=>`<div style="position:absolute;inset:0;background:#0b0508">${hero(br)}</div>`;
await shot(`${fondo(.55)}<div style="position:absolute;inset:0;display:flex;align-items:center;justify-content:center">${word(190)}</div>`,'seg/logo.png');
if(M)await shot(`${fondo(.32)}<div style="position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:40px">${word(110)}
<div style="font:${M[0].length>12?120:220}px 'Black Ops One';line-height:1;color:#ffb000;filter:drop-shadow(0 8px 0 #3a1402)">${M[0]}</div><div style="font:700 70px Rajdhani;color:#f4efe2">${M[1]}</div></div>`,'seg/modo.png');
// placa de gancho antes de la seccion de modos
await shot(`${fondo(.3)}<div style="position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px">
<div style="font:300px 'Black Ops One';line-height:.95;background:linear-gradient(#ffe27a 20%,#ff8a00 85%);-webkit-background-clip:text;color:transparent;filter:drop-shadow(0 8px 0 #3a1402) drop-shadow(0 0 60px #ff8a0066)">7 MODOS</div>
<div style="font:112px 'Black Ops One';color:#f4efe2;letter-spacing:.06em;filter:drop-shadow(0 5px 0 #3a1402)">UNA ESCUADRA</div></div>`,'seg/siete.png');
await shot(`${fondo(.3)}<div style="position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:34px;padding-bottom:70px">${word(170)}
<div style="font:700 64px Rajdhani;color:#f4efe2;letter-spacing:.03em">Comandá la escuadra. <span style="color:#ffb000">Peleá en ella.</span></div>
<div style="display:flex;gap:14px;flex-wrap:wrap;justify-content:center;max-width:1700px">${MODOS.map(m=>`<span style="font:700 34px Rajdhani;color:#12060a;background:#ffb000;padding:4px 20px 2px;letter-spacing:.06em">${m}</span>`).join('')}</div></div>
<div style="position:absolute;bottom:34px;left:0;right:0;text-align:center;font:700 23px Rajdhani;color:#cfc8ba;line-height:1.45">Música: «Volatile Reaction», Kevin MacLeod (incompetech.com), licencia Creative Commons BY 3.0<br>Las tomas rotuladas «recreación animada» están hechas con los modelos del juego y no son partida grabada</div>`,'seg/fin.png');
for(const[n,x]of Object.entries(HIST))await shot(`<div style="position:absolute;left:0;right:0;bottom:118px;text-align:center;font:700 66px Rajdhani;color:#fff;text-shadow:0 4px 22px #000,0 0 8px #000">${x}</div>`,`seg/t_${n}.png`,1);
// mira telescopica
await shot(`<svg width="1920" height="1080" viewBox="0 0 1920 1080"><path fill="#04040a" fill-rule="evenodd" d="M0 0H1920V1080H0Z M960 70a470 470 0 1 0 .1 0Z"/><g stroke="#05050a" stroke-width="4" fill="none"><circle cx="960" cy="540" r="470" stroke-width="18"/><path d="M490 540H900M1020 540H1430M960 70V480M960 600V1010"/><path stroke="#ff3b30" d="M930 540H990M960 510V570"/></g><g fill="#05050a">${[...Array(8)].map((_,i)=>`<circle cx="${960+(i<4?-1:1)*(110+(i%4)*70)}" cy="540" r="7"/>`).join('')}</g></svg>`,'seg/mira.png',1);
for(const[n,t,d,k]of EDL)if(t)await shot(`<div style="position:absolute;left:0;bottom:150px;padding:18px 90px 22px 90px;background:linear-gradient(90deg,#12060af2 60%,#12060a00);border-left:16px solid #ffb000;min-width:900px">
${k?`<div style="font:700 34px Rajdhani;color:#12060a;background:#ffb000;display:inline-block;padding:2px 16px 0;letter-spacing:.14em;margin-bottom:10px">MODO ${k} DE 7</div>`:''}
<div style="font:96px 'Black Ops One';color:#ffb000;line-height:1">${t}</div><div style="font:700 52px Rajdhani;color:#f4efe2">${d}</div></div>`,`seg/t_${n}.png`,1);
// etiqueta de procedencia: no se presenta una recreacion como partida
for(const[k,t]of[['rec','RECREACIÓN ANIMADA'],['gra','PARTIDA GRABADA']])await shot(`<div style="position:absolute;right:44px;top:38px;font:700 32px Rajdhani;letter-spacing:.16em;color:#f4efe2;background:#12060ab8;padding:6px 18px 3px;border-right:6px solid ${k==='rec'?'#f4efe2':'#35e06a'}">${t}</div>`,`seg/e_${k}.png`,1);
await b.close();s.close();
const ff=a=>execFileSync('ffmpeg',['-y','-loglevel','error',...a]),enc=['-r',String(FPS),'-c:v','libx264','-preset','medium','-crf','23','-pix_fmt','yuv420p'];
const dura=n=>FIJAS[n]??SHOTS[n][0];
let T=0;const list=[],at={},used=[];
for(const[n,title]of EDL){let input,vf,etq=null;const rec=`grabaciones/${n}.mp4`,cover='scale=1920:1080:force_original_aspect_ratio=increase,crop=1920:1080';
 // el corte se redondea al cuadro sobre el tiempo acumulado, asi no se desfasa de la musica
 const t0=T,t1=T+dura(n),nf=Math.round(t1*FPS)-Math.round(t0*FPS),dur=nf/FPS;T=t1;
 const zoom=z=>`scale=w='trunc(1920*(1+${z}*t/${dur})/2)*2':h=-2:eval=frame,crop=1920:1080`;
 if(n==='logo'||n==='siete'||n==='modo'){input=['-loop','1','-t',dur+1,'-i',`seg/${n}.png`];vf=zoom(.06)}
 else if(n==='fin'){input=['-loop','1','-t',dur+1,'-i','seg/fin.png'];vf=`fade=in:st=0:d=0.3,fade=out:st=${dur-.9}:d=0.9`}
 else if(fs.existsSync(rec)){input=['-t',dur+1,'-i',rec];vf=cover;used.push(n);etq='gra'}
 else{input=['-framerate',FPS,'-i',`fr/${n}/%04d.jpg`];vf='tpad=stop_mode=clone:stop=4';etq='rec'}
 if(title||n==='logo'||n==='siete'||n==='modo')vf+=',fade=in:st=0:d=0.16:color=white';if(n==='c_convoy')vf+=',fade=in:st=0:d=0.8';if(CINE.includes(n))vf+=',drawbox=x=0:y=0:w=iw:h=96:color=black:t=fill,drawbox=x=0:y=ih-96:w=iw:h=96:color=black:t=fill';
 const txt=title||HIST[n]?`seg/t_${n}.png`:null,a=input.map(String),ov=[];let fc=`[0:v]${vf}[v0]`,last='v0',k=1;
 if(n==='c_mira'){a.push('-loop','1','-t',String(dur+1),'-i','seg/mira.png');fc+=`;[${last}][${k}:v]overlay=0:0:format=auto[v${k}]`;last='v'+k;k++}
 if(etq){a.push('-loop','1','-t',String(dur+1),'-i',`seg/e_${etq}.png`);fc+=`;[${last}][${k}:v]overlay=0:0:format=auto[v${k}]`;last='v'+k;k++}
 if(txt){const st=n==='c_convoy'?1:.15,len=HIST[n]?dur:Math.min(dur,2.7);a.push('-loop','1','-t',String(dur+1),'-i',txt);
  fc+=`;[${k}:v]format=rgba,fade=in:st=${st}:d=0.22:alpha=1,fade=out:st=${len-.3}:d=0.3:alpha=1[o];[${last}][o]overlay=x='${HIST[n]?0:"-60*max(0\\,1-(t-.2)/.3)"}':y=0:format=auto[v${k}]`;last='v'+k;k++}
 ff([...a,'-filter_complex',`${fc};[${last}]format=yuv420p[out]`,'-map','[out]','-frames:v',String(nf),...enc,`seg/${n}.mp4`]);
 at[n]=Math.round(t0*FPS)/FPS;list.push(`file '${n}.mp4'`)}
const t=Math.round(T*FPS)/FPS;
fs.writeFileSync('seg/list.txt',list.join('\n'));ff(['-f','concat','-safe','0','-i','seg/list.txt','-c','copy','seg/video.mp4']);
// sonido: musica + efectos del juego en sus momentos
const A=path.join(REPO,'Assets/_Project/Resources/Audio'),sfx={boom:'Sfx/Explosion/Explosion_Blast_qubodup.wav',boom2:'Sfx/Explosion/Explosion_Voladura_qubodup.wav',tiro:'Sfx/Shot_Rifle/Fusil_Freesound_felixblume.wav',canon:'Sfx/CannonBody/Canon_Howitzer_qubodup.wav',heli:'Heli/RotorReal_Freesound_qubodup.wav',ok:'Sfx/UiClick/select_003.wav'};
const ev=[['heli','c_convoy',0,.45,3.8],['canon','c_disparo',.12,.9],['boom','c_disparo',.75,.8],['heli','c_heli',0,.8,3.1],['heli','c_ataque',0,.6,3.1],['canon','c_ataque',.15,.7],['boom','c_ataque',.85,.8],['boom2','c_ataque',1.5,.8],['boom','c_ataque',2.15,.8],
 ['canon','c_fuego',1.55,.9],['boom2','c_caida',.35,.9],['boom','c_caida',2.05,1],['boom2','c_caida',2.4,.9],['boom','c_asalto',.3,.7],['boom2','c_asalto',.9,.7],['boom','c_asalto',1.5,.7],['boom2','logo',0,.9],
 ['boom','escuadra',.7,.6],['boom2','escuadra',1.9,.5],['boom','combate',.5,.7],['ok','tab',1.2,1],['canon','siete',0,.9],['boom2','zombis2',1.7,.8],['boom','rts2',1.9,.6],['boom2','rts2',2.5,.5],
 ['boom','dom1',.9,.5],['boom2','dom1',1.6,.5],['ok','dom2',1.15,1],['boom','dom2',.4,.4],['boom','ctf1',1,.5],['boom2','ctf1',2.2,.5],['ok','ctf2',1.3,1],
 ['boom','moba2',1,.6],['boom2','moba2',1.9,.6],['boom','moba2',2.7,.6],['boom2','moba2',3.4,.6],['boom2','final',.2,.8],['boom','final',1,.7],['boom2','final',1.8,.7],['canon','fin',0,.8]];
for(const e of[...ev])if(SHOTS[e[1]+'_b'])ev.push([e[0],e[1]+'_b',...e.slice(2)]);
// rafagas: [toma, desde, cada cuanto]
for(const[n,x0,rate]of[['c_ataque',.1,.14],['c_fuego',.05,.14],['c_asalto',.1,.16],['combate',.15,.17],['tab',3.4,.3],['tut1',.35,.6],['dom1',1.9,.28],['dom2',.1,.3],['zombis2',.15,.22],['rts2',2,.3],['ctf1',.2,.4],['moba2',1,.5],['final',.15,.2]])for(const m of[n,n+'_b',n+'_c'])if(SHOTS[m])for(let x=x0;x<SHOTS[m][0]-.2;x+=rate)ev.push(['tiro',m,x,n.startsWith('c_')?.22:.28]);
const ins=['-i',path.join(A,'Music/Action.mp3')];const fc=[`[1:a]atrim=${M&&process.env.MODO!=='campana'?29.75:0}:${M&&process.env.MODO!=='campana'?29.75+t:t},asetpts=PTS-STARTPTS,volume=0.62,afade=in:d=0.4,afade=out:st=${t-2.2}:d=2.2[m]`];let k=2;
for(const[key,n,off,vol,len]of ev.filter(e=>e[1] in at)){ins.push('-i',path.join(A,sfx[key]));const ms=Math.round((at[n]+off)*1000);fc.push(`[${k}:a]${len?`atrim=0:${len},afade=out:st=${len-.6}:d=0.6,`:''}aformat=channel_layouts=stereo,volume=${vol},adelay=${ms}|${ms}[s${k}]`);k++}
fc.push(`[m]${[...Array(k-2)].map((_,i)=>`[s${i+2}]`).join('')}amix=inputs=${k-1}:normalize=0:duration=first,alimiter=limit=0.8:level=false[a]`);
ff(['-i','seg/video.mp4',...ins,'-filter_complex',fc.join(';'),'-map','0:v','-map','[a]','-c:v','copy','-c:a','aac','-b:a','192k','-ar','48000','-t',String(t),'-movflags','+faststart',OUT]);
console.log('duracion',t.toFixed(2),'s; cortes:',EDL.map(e=>e[0]+'@'+at[e[0]].toFixed(2)).join(' '),'; grabaciones usadas:',used.join(',')||'ninguna')})();
