// Monta el trailer: rotulos, capturas reales, musica y efectos. Si existe grabaciones/<toma>.mp4 reemplaza esa toma.
const {chromium}=require('playwright'),fs=require('fs'),path=require('path'),{execFileSync}=require('child_process'),{SHOTS,CAPS,FPS}=require('./trailer');
const REPO=fs.existsSync(path.resolve(__dirname,'../../Assets'))?path.resolve(__dirname,'../..'):'/home/user/StrategicPoint';
const OUT=process.argv[2]||'trailer.mp4';
// [toma, rotulo, detalle]
const EDL=[['intro',null],['logo'],['escuadra','CAMPAÑA','Operación Cuartel'],['combate'],['goliat'],['canon'],['campanario'],['llegada'],['helipuerto'],
 ['tab','UNA TECLA','de soldado a comandante'],['tut1','TUTORIAL','aprendé jugando'],['zombis1','ZOMBIS','Sal Negra'],['zombis2'],['rts1','RTS','base, ejército, conquista'],['rts2'],
 ['dom1','DOMINIO','capturá los puestos'],['dom2'],['ctf1','CAPTURA LA BANDERA','robala y volvé con vida'],['ctf2'],['moba1','MOBA','tres carriles, ocho héroes'],['moba2'],['final'],['fin']];
const font=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}@font-face{font-family:Rajdhani;font-weight:700;src:url(/node_modules/@fontsource/rajdhani/files/rajdhani-latin-700-normal.woff2)}*{margin:0;box-sizing:border-box}body{width:1920px;height:1080px;position:relative;overflow:hidden}`;
const word=px=>require('./kit').wordmark(px);
(async()=>{const s=await require('./srv')(8790);const b=await chromium.launch();const pg=await b.newPage();await pg.setViewportSize({width:1920,height:1080});fs.mkdirSync('seg',{recursive:true});
const shot=async(body,file,alpha)=>{fs.writeFileSync('page.html',`<!doctype html><meta charset=utf-8><style>${font}</style><body>${body}`);await pg.goto('http://localhost:8790/page.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);await pg.screenshot({path:file,omitBackground:!!alpha})};
const hero=(f,br)=>`<img src="/final/hero.png" style="position:absolute;left:50%;top:0;height:1080px;transform:translateX(-58%);filter:blur(6px) brightness(${br})">`;
await shot(`<div style="position:absolute;inset:0;background:#0b0508">${hero(0,.55)}</div><div style="position:absolute;inset:0;display:flex;align-items:center;justify-content:center">${word(190)}</div>`,'seg/logo.png');
await shot(`<div style="position:absolute;inset:0;background:#0b0508">${hero(0,.32)}</div><div style="position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:54px">${word(170)}
<div style="font:700 46px Rajdhani;color:#f4efe2;letter-spacing:.04em">Campaña, Tutorial, Zombis, RTS, Dominio, Bandera y MOBA</div></div>
<div style="position:absolute;bottom:36px;left:0;right:0;text-align:center;font:700 22px Rajdhani;color:#b9b2a4;line-height:1.5">Música: «Volatile Reaction», Kevin MacLeod (incompetech.com), licencia Creative Commons BY 3.0<br>Incluye escenas animadas con modelos del juego y capturas de partida</div>`,'seg/fin.png');
await shot(`<div style="position:absolute;inset:0;display:flex;align-items:flex-end;justify-content:center;padding-bottom:150px;font:700 76px Rajdhani;color:#fff;text-shadow:0 4px 24px #000,0 0 8px #000">El valle dejó de contestar.</div>`,'seg/t_intro.png',1);
for(const[n,t,d]of EDL)if(t)await shot(`<div style="position:absolute;left:0;bottom:150px;padding:18px 90px 22px 90px;background:linear-gradient(90deg,#12060af2 60%,#12060a00);border-left:16px solid #ffb000;min-width:900px">
<div style="font:96px 'Black Ops One';color:#ffb000;line-height:1">${t}</div><div style="font:700 52px Rajdhani;color:#f4efe2">${d}</div></div>`,`seg/t_${n}.png`,1);
await b.close();s.close();
const ff=a=>execFileSync('ffmpeg',['-y','-loglevel','error',...a]),enc=['-r',String(FPS),'-c:v','libx264','-preset','medium','-crf','22','-pix_fmt','yuv420p'];
let t=0;const list=[],at={},used=[];
for(const[n,title]of EDL){let dur,input,vf;const rec=`grabaciones/${n}.mp4`,cover='scale=1920:1080:force_original_aspect_ratio=increase,crop=1920:1080';
 const zoom=(d,z)=>`scale=w='trunc(1920*(1+${z}*t/${d})/2)*2':h=-2:eval=frame,crop=1920:1080`;
 if(n==='logo'){dur=2.2;input=['-loop','1','-t',dur,'-i','seg/logo.png'];vf=zoom(dur,.05)}
 else if(n==='fin'){dur=6;input=['-loop','1','-t',dur,'-i','seg/fin.png'];vf=`fade=in:st=0:d=0.4,fade=out:st=${dur-.8}:d=0.8`}
 else if(fs.existsSync(rec)){dur=CAPS[n]?CAPS[n][1]:SHOTS[n][0];input=['-t',dur,'-i',rec];vf=cover;used.push(n)}
 else if(CAPS[n]){const[f,d,keep=1]=CAPS[n];dur=d;input=['-loop','1','-t',dur,'-i',path.join(REPO,f)];vf=`crop=iw*${keep}:ih*${keep}:(iw-ow)/2:0,${cover},${zoom(dur,.07)},eq=saturation=1.15:contrast=1.04:gamma=1.18`}
 else{dur=SHOTS[n][0];input=['-framerate',FPS,'-i',`fr/${n}/%04d.jpg`];vf='null'}
 dur=Math.round(dur*FPS)/FPS;
 if(title||n==='logo')vf+=',fade=in:st=0:d=0.18:color=white';if(n==='intro')vf+=',fade=in:st=0:d=0.8';
 const txt=title||n==='intro'?`seg/t_${n}.png`:null,a=input.map(String);
 if(txt){const st=n==='intro'?1:.25,len=Math.min(dur,n==='intro'?3.8:3);ff([...a,'-loop','1','-t',String(dur),'-i',txt,'-filter_complex',`[0:v]${vf}[v];[1:v]format=rgba,fade=in:st=${st}:d=0.25:alpha=1,fade=out:st=${len-.3}:d=0.3:alpha=1[o];[v][o]overlay=x='${n==='intro'?0:"-60*max(0\\,1-(t-.25)/.3)"}':y=0:format=auto,format=yuv420p`,'-t',String(dur),...enc,`seg/${n}.mp4`])}
 else ff([...a,'-vf',vf,'-t',String(dur),...enc,`seg/${n}.mp4`]);
 at[n]=t;t+=dur;list.push(`file '${n}.mp4'`)}
fs.writeFileSync('seg/list.txt',list.join('\n'));ff(['-f','concat','-safe','0','-i','seg/list.txt','-c','copy','seg/video.mp4']);
// sonido: musica + efectos del juego en sus momentos
const A=path.join(REPO,'Assets/_Project/Resources/Audio'),sfx={boom:'Sfx/Explosion/Explosion_Blast_qubodup.wav',boom2:'Sfx/Explosion/Explosion_Voladura_qubodup.wav',tiro:'Sfx/Shot_Rifle/Fusil_Freesound_felixblume.wav',canon:'Sfx/CannonBody/Canon_Howitzer_qubodup.wav',heli:'Heli/RotorReal_Freesound_qubodup.wav',ok:'Sfx/UiClick/select_003.wav'};
const ev=[['heli','intro',0,.7,4],['boom2','logo',0,.9],['boom','escuadra',.7,.6],['boom2','escuadra',1.9,.5],['boom','combate',.5,.7],['canon','goliat',0,.6],['boom2','canon',.3,.6],['heli','llegada',0,.6,3.7],
 ['ok','tab',1.2,1],['boom2','zombis2',2.4,.8],['boom','rts2',2.2,.6],['boom2','rts2',2.9,.5],['boom','dom2',.3,.5],['boom','ctf1',1.8,.6],['ok','ctf2',1.8,1],['boom','moba2',1.5,.7],['boom2','moba2',2.2,.6],['boom','moba2',3,.6],['boom2','final',.2,.8],['boom','final',1,.7],['boom2','final',1.8,.7],['canon','fin',0,.8]];
for(const[n,d,rate]of[['combate',2.4,.17],['dom1',3.6,.28],['zombis2',4,.22],['rts2',3.6,.3],['moba2',4.4,.5],['final',3,.2],['ctf1',3.8,.45]])for(let x=n==='rts2'?2.4:.15;x<d-.2;x+=rate)ev.push(['tiro',n,x,.28]);
const ins=['-i',path.join(A,'Music/Action.mp3')];const fc=[`[1:a]atrim=0:${t},volume=0.62,afade=in:d=0.6,afade=out:st=${t-2.5}:d=2.5[m]`];let k=2;
for(const[key,n,off,vol,len]of ev){ins.push('-i',path.join(A,sfx[key]));const ms=Math.round((at[n]+off)*1000);fc.push(`[${k}:a]${len?`atrim=0:${len},afade=out:st=${len-.6}:d=0.6,`:''}aformat=channel_layouts=stereo,volume=${vol},adelay=${ms}|${ms}[s${k}]`);k++}
fc.push(`[m]${[...Array(k-2)].map((_,i)=>`[s${i+2}]`).join('')}amix=inputs=${k-1}:normalize=0:duration=first,alimiter=limit=0.8:level=false[a]`);
ff(['-i','seg/video.mp4',...ins,'-filter_complex',fc.join(';'),'-map','0:v','-map','[a]','-c:v','copy','-c:a','aac','-b:a','192k','-ar','48000','-t',String(t),'-movflags','+faststart',OUT]);
console.log('duracion',t.toFixed(1),'s; grabaciones usadas:',used.join(',')||'ninguna')})();
