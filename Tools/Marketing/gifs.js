// GIFs reales: 24 cuadros interpolados de cada secuencia
const {chromium}=require('playwright'),fs=require('fs'),{execSync}=require('child_process'),{K,T}=require('./lib');
const lerp=(a,b,t)=>a+(b-a)*t;
const G={
 combate:i=>K.sc([K.S('Fusilero',-1,0,1.3,{pose:'fire',t:i/8,flash:i%4<2?.9:.01}),K.S('Comando',.4,-.9,1.3,{pose:'fire',t:i/8+.5,flash:i%4<2?.01:.9}),K.S('Medico',-2.3,.7,1.3,{pose:'crouch',t:i/24}),K.F('boom',[4,0,-3],{s:.15+(i/23)*.85,seed:5})],[0,1.6,8],[.4,1.1,0],T('dusk')),
 correr:i=>K.sc([['Fusilero',0,.6],['Medico',-1.3,-.4],['Comando',1.3,-.6],['Explorador',-2.5,-1.4]].map(([r,x,z],k)=>K.S(r,x,z,.75,{pose:'run',t:(i/12+k*.21)%1})),[0,1.5,8],[0,1,0],T('dawn')),
 blindado:i=>K.tank({...T('noon'),boom:false,ry:i/24*Math.PI*2,cam:[0,5,14],look:[0,1.2,0]}),
 extraccion:i=>K.sc([K.HELI(0,lerp(6,.2,Math.min(1,i/19)),0,.8),K.S('Fusilero',-3,3,.9,{pose:'crouch',t:i/24}),K.S('Medico',3,3,-.9,{pose:'idle',t:i/24}),K.F('ring',[0,.05,0],{r:3,c:0xffd040})],[8,4,15],[0,2.5,0],T('dawn')),
 mando:i=>{const t=Math.min(1,i/19),x=lerp(-6,1.2,t),z=lerp(4,-2,t);return K.sc([...[[0,0],[-1.3,1],[1,1.4]].flatMap(([a,b])=>[K.S('Fusilero',x+a,z+b,2.3,{s:1.3,pose:i<19?'run':'fire',t:(i/8+a*.3)%1}),K.F('ring',[x+a,.05,z+b],{r:.9})]),K.S('Comando',4,-4,-.8,{s:1.3}),K.F('ring',[4,.05,-4],{r:.9,c:0xff3b30}),K.E('Barricada_Sacos',0,-2,-.7),...(i>18?[K.F('boom',[4,0,-4],{s:(i-18)*.11})]:[])],[10,16,15],[0,0,0],T('jungle'))}};
(async()=>{const s=await require('./srv')();const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});const r=await b.newPage();await r.goto('http://localhost:8765/r.html');await r.waitForFunction('window.ready');
fs.mkdirSync('gif',{recursive:true});for(const[n,f]of Object.entries(G)){for(let i=0;i<24;i++){const u=await r.evaluate(x=>render(x),{...f(i),w:616,h:346});fs.writeFileSync(`gif/${n}_${String(i).padStart(2,'0')}.png`,Buffer.from(u.split(',')[1],'base64'))}
 execSync(`ffmpeg -y -loglevel error -framerate 12 -i gif/${n}_%02d.png -vf "split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer" gif/${n}.gif`)}
await b.close();s.close()})();
