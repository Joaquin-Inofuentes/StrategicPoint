// Arte final: parametros del optimizador + correcciones a ojo para que todo sea una misma campana
const {chromium}=require('playwright'),fs=require('fs'),M=require('./kit');
const best=require('./best.json'),DIR=process.argv[2]||'final';
const COMUN={theme:'dusk',fill:2.1,exposure:1.18,rim:2.4,glow:.5,outline:2,aura:12,bgdim:.92,sat:1.18,yaw:.55,fov:28,vig:.45};
const POR={main:{pose:'strafe',pt:.37,dist:5.2,camy:.8,looky:1.12,hx:.67,logo:1.12,blur:2},header:{pose:'strafe',pt:.37,dist:5.2,camy:.8,looky:1.12,hx:.69,logo:1.1,blur:2},
 small:{pose:'ready',pt:.2,dist:5.6,camy:1.1,looky:1.2,hx:.84,logo:.95,blur:3},vertical:{pose:'ready',pt:.2,dist:5.4,camy:.9,looky:1.05,logo:1,blur:2},
 library:{pose:'ready',pt:.2,dist:6,camy:.9,looky:1.0,logo:1,blur:2},icon:{pose:'ready',pt:.2,chin:1,yaw:.45,fov:30,dist:5.4,looky:1.2,lookx:-1.1,camy:1.0,exposure:1.3,fill:2.4,outline:4,aura:6,blur:5,bgdim:.6},
 hero:{pose:'strafe',pt:.37,dist:6.6,camy:.9,looky:1.15,hx:.62,fov:30,blur:1}};
(async()=>{const s=await require('./srv')();const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto('http://localhost:8765/r.html');await r.waitForFunction('window.ready');
const pg=await b.newPage();fs.mkdirSync(DIR,{recursive:true});
const css=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}*{margin:0;box-sizing:border-box}`;
async function page(w,h,body,alpha){fs.writeFileSync('page.html',`<!doctype html><meta charset=utf-8><style>${css}body{width:${w}px;height:${h}px;position:relative;overflow:hidden}</style><body>${body}`);
 await pg.setViewportSize({width:w,height:h});await pg.goto('http://localhost:8765/page.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);return pg.screenshot({type:'png',omitBackground:!!alpha})}
for(const f of Object.keys(POR)){const p={...M.BASE,...(best[f]||{}),...COMUN,...POR[f]};const[w,h]=M.FORMATS[f]||[1920,620];
 const v=[];for(const layer of['bg','fg']){const u=await r.evaluate(x=>render(x),{...M.scene(f,p),layer});const n=`${DIR}/_${f}_${layer}.png`;fs.writeFileSync(n,Buffer.from(u.split(',')[1],'base64'));v.push('/'+n+'?'+Math.random())}
 fs.writeFileSync(`${DIR}/${f}.png`,await page(w,h,M.html(f,p,v,{notext:f==='hero'})));fs.unlinkSync(`${DIR}/_${f}_bg.png`);fs.unlinkSync(`${DIR}/_${f}_fg.png`);console.log(f)}
// logotipo sobre transparente
fs.writeFileSync(`${DIR}/logo.png`,await page(1280,720,`<div style="width:1280px;height:720px;display:flex;align-items:center;justify-content:center">${M.wordmark(172)}</div>`,true));
await b.close();s.close()})();
