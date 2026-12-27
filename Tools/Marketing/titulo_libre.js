// Comprueba que ningun personaje pise el titulo: mascara de la escuadra contra los pixeles del logotipo, en cada formato con texto.
const {chromium}=require('playwright'),fs=require('fs'),M=require('./kit'),best=require('./best.json'),{COMUN,POR,AUD}=require('./params'),aj=fs.existsSync(__dirname+'/best2.json')?require('./best2.json'):{};
(async()=>{const s=await require('./srv')(8773);const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
const r=await b.newPage();await r.goto('http://localhost:8773/r.html');await r.waitForFunction('window.ready');const pg=await b.newPage();let mal=0;
const css=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}*{margin:0;box-sizing:border-box}`;
for(const f of['main','header','small','vertical','library']){const p={...M.BASE,...(best[f]||{}),...COMUN,...POR[f],...(aj[f]||{}),...(AUD[f]||{})},[w,h]=M.FORMATS[f];
 const mask=await r.evaluate(x=>render(x),{...M.scene(f,p),layer:'mask',who:'sq'});
 fs.writeFileSync('page_t.html',`<!doctype html><meta charset=utf-8><style>${css}body{width:${w}px;height:${h}px;position:relative;overflow:hidden}</style><body>${M.html(f,p,['',''],{solo:1})}`);
 await pg.setViewportSize({width:w,height:h});await pg.goto('http://localhost:8773/page_t.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);
 const t='data:image/png;base64,'+(await pg.screenshot({omitBackground:true})).toString('base64');
 const n=await pg.evaluate(async([a,b,w,h])=>{const px=async u=>{const i=new Image();i.src=u;await i.decode();const c=document.createElement('canvas');c.width=w;c.height=h;const x=c.getContext('2d');x.drawImage(i,0,0,w,h);return x.getImageData(0,0,w,h).data};
  const A=await px(a),B=await px(b);let n=0,m=0,t=0,gap=1e9;const cols=new Int32Array(w).fill(0),colsT=new Int32Array(w).fill(0);for(let i=0;i<w*h;i++){const pm=A[i*4]>128,pt=B[i*4+3]>40;if(pm){m++;cols[i%w]=1}if(pt){t++;colsT[i%w]=1}if(pm&&pt)n++}return{pisados:n,personajes:m,titulo:t}},[mask,t,w,h]);
 console.log(f,JSON.stringify(n));if(n.pisados||!n.personajes||!n.titulo)mal++}
fs.unlinkSync('page_t.html');await b.close();s.close();process.exit(mal?1:0)})();
