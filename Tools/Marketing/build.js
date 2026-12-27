const {chromium}=require('playwright'),fs=require('fs'),lib=require('./lib');
const SETS=[['logo','d_logo'],['icon','d_icon'],['vert','d_vert'],['horz','d_horz'],['desc','d_desc']];
const only=process.argv.slice(2);
(async()=>{const s=await require('./srv')();fs.mkdirSync('out',{recursive:true});
const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto('http://localhost:8765/r.html');await r.waitForFunction('window.ready');
const css=Object.entries(lib.F).map(([k,f])=>{const p=lib.PK[k];const faces=(k==='raj'||k==='osw'||k==='chak')?[400,700]:k==='inter'?[400,700]:[400];return faces.map(w=>`@font-face{font-family:'${f}';font-weight:${w};src:url(/node_modules/@fontsource/${p}/files/${p}-latin-${w}-normal.woff2)}`).join('')}).join('');
const pg=await b.newPage();pg.on('pageerror',e=>console.log(e.message));
const meta={};
for(const[cat,mod]of SETS){if(only.length&&!only.includes(cat))continue;if(!fs.existsSync(mod+'.js'))continue;const list=require('./'+mod);
 for(let i=0;i<list.length;i++){const d=list[i];let html=d.html;
  for(let j=0;j<d.renders.length;j++){const u=await r.evaluate(x=>render(x),d.renders[j]);const n=`out/_r_${cat}${i}_${j}.png`;fs.writeFileSync(n,Buffer.from(u.split(',')[1],'base64'));html=html.split(`{{r${j}}}`).join('/'+n)}
  if(/\{\{r\d/.test(html))console.log('sin render',cat,i,d.title);
  fs.writeFileSync('page.html',`<!doctype html><meta charset=utf-8><style>${css}*{box-sizing:border-box;margin:0}body{width:${d.w}px;${d.auto?'':`height:${d.h}px;`}position:relative;overflow:hidden}</style><body>${html}`);
  await pg.setViewportSize({width:d.w,height:d.h});await pg.goto('http://localhost:8765/page.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);
  const bad=await pg.evaluate(()=>[...document.images].filter(i=>!i.naturalWidth).map(i=>i.src));if(bad.length)console.log('img rota',cat,i,bad);
  const h=d.auto?await pg.evaluate(()=>document.body.scrollHeight):d.h;
  await pg.screenshot({path:`out/${cat}${String(i).padStart(2,'0')}.jpg`,type:'jpeg',quality:88,fullPage:!!d.auto});
  meta[cat+i]={cat,i,title:d.title,note:d.note,w:d.w,h};}
 console.log(cat,list.length)}
const old=fs.existsSync('meta.json')?JSON.parse(fs.readFileSync('meta.json')):{};fs.writeFileSync('meta.json',JSON.stringify({...old,...meta}));
await b.close();s.close()})();
