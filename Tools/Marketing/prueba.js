// cuadros de prueba: node prueba.js toma@u,u ...
const{chromium}=require('playwright'),fs=require('fs'),{SHOTS}=require('./trailer');
(async()=>{const s=await require('./srv')(8777);const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto('http://localhost:8777/r.html');await r.waitForFunction('window.ready');fs.mkdirSync('pr',{recursive:true});
for(const a of process.argv.slice(2)){const[n,us]=a.split('@'),[d,f]=SHOTS[n];for(const u of us.split(',').map(Number)){const spec={...f(u*d,u),w:960,h:540};const p=await r.evaluate(x=>render(x),spec);fs.writeFileSync(`pr/${n}_${u*100|0}.png`,Buffer.from(p.split(',')[1],'base64'))}}
await b.close();s.close()})();
