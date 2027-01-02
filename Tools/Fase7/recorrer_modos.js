// node recorrer_modos.js URL CARPETA "nombre:x,y[;x,y...]" ...   Entra a cada modo desde el menu (coordenadas en 1280x720; "x,y,s" espera s segundos antes) y saca fotos.
const {chromium}=require('playwright');const fs=require('fs');(async()=>{
const [url,dir,...modos]=process.argv.slice(2);fs.mkdirSync(dir,{recursive:true});const W=800,k=W/1280,S=+(process.env.ESPERA||26)*1000;
const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--autoplay-policy=no-user-gesture-required']});
for(const m of modos){const [n,pasos]=m.split(':');const c=await b.newContext({viewport:{width:W,height:450}});const p=await c.newPage();let exc=0;const t0=Date.now();
await p.route(/unity3d\.com|cloud\.unity|script\.google/,r=>r.abort());
p.on('console',x=>{const t=x.text();if(/xception|shader.*(error|not supported|missing)/i.test(t)){exc++;fs.appendFileSync(dir+'/errores.txt',n+' '+t.slice(0,300)+'\n')}});
await p.goto(url);const col=async()=>{const q=await p.screenshot({clip:{x:290,y:190,width:20,height:20},type:'png'});return p.evaluate(async d=>{const i=new Image();i.src='data:image/png;base64,'+d;await i.decode();const a=document.createElement('canvas');a.width=a.height=20;const g=a.getContext('2d');g.drawImage(i,0,0);const r=g.getImageData(10,10,1,1).data;return r[0]>190&&r[1]>110&&r[2]<90},q.toString('base64'))};
while(Date.now()-t0<90000){try{if(await col())break}catch(e){}await p.waitForTimeout(500)}
await p.waitForTimeout(2500);const cl=async(x,y)=>{await p.mouse.click(x*k,y*k,{delay:120});await p.waitForTimeout(3500)};
await cl(640,343);await cl(842,360);let i=0;for(const s of pasos.split(';')){const [x,y,ms]=s.split(',').map(Number);if(ms)await p.waitForTimeout(ms*1000);await cl(x,y);await p.screenshot({path:`${dir}/${n}_${++i}.jpg`,type:'jpeg',quality:80})}
await p.waitForTimeout(S);await p.screenshot({path:`${dir}/${n}_fin.jpg`,type:'jpeg',quality:80});
console.log(n,'errores',exc,((Date.now()-t0)/1000).toFixed(0)+'s');await c.close()}await b.close()})();
