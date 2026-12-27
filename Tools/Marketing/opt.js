// Optimizador: una mutacion por iteracion, se mide, se conserva solo si sube el puntaje. Todo queda en iteraciones.csv
const {chromium}=require('playwright'),fs=require('fs'),lib=require('./lib'),M=require('./kit');
const PLAN={main:50,vertical:40,header:35,library:30,small:25,icon:20}; // suma 200
let seed=20261227;const rnd=()=>(seed=(seed*16807)%2147483647)/2147483647;
function mutate(p){const q={...p},keys=[...Object.keys(M.SPACE),'pose','theme'],ch=[];const n=rnd()<.6?1:2;
 for(let i=0;i<n;i++){const k=keys[Math.floor(rnd()*keys.length)];if(M.CHOICE[k]){const o=M.CHOICE[k].filter(v=>v!==q[k]);q[k]=o[Math.floor(rnd()*o.length)]}else{const[a,b,s]=M.SPACE[k];let v=q[k]+(rnd()<.5?-s:s)*(1+Math.floor(rnd()*2));q[k]=+Math.min(b,Math.max(a,v)).toFixed(3)}ch.push(`${k}=${q[k]}`)}return[q,ch.join(' ')]}
(async()=>{const s=await require('./srv')();const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto('http://localhost:8765/r.html');await r.waitForFunction('window.ready');
const pg=await b.newPage(),ev=await b.newPage();await ev.goto('http://localhost:8765/r.html');fs.mkdirSync('kit',{recursive:true});fs.mkdirSync('evo',{recursive:true});
const css=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}*{margin:0;box-sizing:border-box}`;
let rcache={};
async function renders(f,p){const sc=M.scene(f,p),key=JSON.stringify(sc);if(rcache.key===key)return rcache.v;const v=[];for(const layer of['bg','fg','mask']){v.push(await r.evaluate(x=>render(x),{...sc,layer}))}rcache={key,v};return v}
async function shot(f,p,v,o={}){const[w,h]=M.FORMATS[f];v.slice(0,2).forEach((u,i)=>fs.writeFileSync(`kit/_l${i}.png`,Buffer.from(u.split(',')[1],'base64')));
 fs.writeFileSync('page.html',`<!doctype html><meta charset=utf-8><style>${css}body{width:${w}px;height:${h}px;position:relative;overflow:hidden}</style><body>${M.html(f,p,['/kit/_l0.png?'+Math.random(),'/kit/_l1.png?'+Math.random()],o)}`);
 await pg.setViewportSize({width:w,height:h});await pg.goto('http://localhost:8765/page.html',{waitUntil:'networkidle'});await pg.evaluate(()=>document.fonts.ready);return pg.screenshot({type:'png',omitBackground:!!o.alpha})}
// metricas sobre la miniatura (como se ve en la tienda)
async function measure(f,full,plain,mask){return ev.evaluate(async([full,plain,mask,f])=>{
 const load=u=>new Promise(res=>{const i=new Image();i.onload=()=>res(i);i.src=u});const[a,p,m]=await Promise.all([full,plain,mask].map(load));
 const W=231,H=Math.round(W*a.height/a.width);const px=i=>{const c=document.createElement('canvas');c.width=W;c.height=H;const x=c.getContext('2d');x.drawImage(i,0,0,W,H);return x.getImageData(0,0,W,H).data};
 const A=px(a),P=px(p),Mk=px(m),L=(d,i)=>(.2126*d[i]+.7152*d[i+1]+.0722*d[i+2])/255;
 let hero=0,edge=0,hidden=0,hl=0,hn=0,ol=0,on=0,txt=0,tc=0,rg=[],yb=[],clip=0,top=H,bot=0,xs=0,det=0;
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){const i=(y*W+x)*4,isH=Mk[i]>128,diff=Math.abs(L(A,i)-L(P,i)),isT=diff>.22;
  if(isH){hero++;xs+=x;top=Math.min(top,y);bot=Math.max(bot,y);if(isT)hidden++;hl+=L(A,i);hn++;if(x<2||x>W-3||y<2)edge++}
  else{const near=[-7,7].some(d=>(x+d>=0&&x+d<W&&Mk[i+d*4]>128));if(near){ol+=L(A,i);on++}}
  if(isT){txt++;tc+=diff}
  rg.push(A[i]-A[i+1]);yb.push((A[i]+A[i+1])/2-A[i+2]);if(L(A,i)>.97)clip++;
  if(x<W-1&&y<H-1)det+=Math.abs(L(A,i)-L(A,i+4))+Math.abs(L(A,i)-L(A,i+W*4))}
 const st=v=>{const mu=v.reduce((s,q)=>s+q,0)/v.length;return[mu,Math.sqrt(v.reduce((s,q)=>s+(q-mu)**2,0)/v.length)]};const[a1,a2]=st(rg),[b1,b2]=st(yb);
 const n=W*H,cl=x=>Math.max(0,Math.min(1,x)),near=(v,t,w)=>cl(1-Math.abs(v-t)/w);
 const m_ = {
  color:cl((Math.hypot(a2,b2)+.3*Math.hypot(a1,b1))/110),
  separacion:cl(Math.abs(hl/(hn||1)-ol/(on||1))/.28),
  tamano:near((bot-top)/H,f==='icon'?.85:.88,.55),
  area:near(hero/n,f==='icon'?.4:(f==='vertical'||f==='library')?.22:.17,.2),
  titulo:f==='icon'?1:cl(tc/(txt||1)/.55)*near(txt/n,f==='small'?.27:(f==='vertical'||f==='library')?.13:.15,.14),
  limpieza:near(det/n,.075,.07),
  luz:near(hl/(hn||1),.46,.3),
  tapado:cl(hidden/(hero||1)/.25), cortado:cl(edge/(hero||1)/.03), quemado:cl(clip/n/.05)};
 m_.total=100*(.1*m_.color+.16*m_.separacion+.14*m_.tamano+.08*m_.area+.26*m_.titulo+.08*m_.limpieza+.18*m_.luz)-40*m_.tapado-20*m_.cortado-15*m_.quemado;
 return m_},[full,plain,mask,f])}
const url=b=>'data:image/png;base64,'+b.toString('base64');
const log=['iteracion,pieza,cambio,puntaje,mejor,conservada,color,separacion,tamano,titulo,limpieza,tapado,luz'],best={};let n=0;
for(const[f,N]of Object.entries(PLAN)){
 // arranca de la mejor solucion de la pieza anterior
 let p={...M.BASE,...(best.main?best.main:{})};if(f==='icon')p={...p,pose:'fire',yaw:.9,fov:30,dist:6.2,looky:1.2,lookx:0};
 const score=async q=>{const v=await renders(f,q),full=await shot(f,q,v),plain=await shot(f,q,v,{notext:1});return{m:await measure(f,url(full),url(plain),v[2]),full}};
 let cur=await score(p);const first=cur.m.total;fs.writeFileSync(`evo/${f}_000.png`,cur.full);let kept=0;
 for(let i=1;i<=N;i++){const[q,ch]=mutate(p);const t=await score(q);n++;const ok=t.m.total>cur.m.total+.15;if(ok){p=q;cur=t;kept++}
  const m=t.m;log.push([n,f,ch,m.total.toFixed(2),cur.m.total.toFixed(2),ok?'si':'no',m.color.toFixed(2),m.separacion.toFixed(2),m.tamano.toFixed(2),m.titulo.toFixed(2),m.limpieza.toFixed(2),m.tapado.toFixed(2),m.luz.toFixed(2)].join(','));
  if(i===Math.round(N/2))fs.writeFileSync(`evo/${f}_050.png`,cur.full)}
 best[f]=p;fs.writeFileSync(`evo/${f}_100.png`,cur.full);console.log(f,N,'iter',first.toFixed(1),'->',cur.m.total.toFixed(1),'conservadas',kept);
 fs.writeFileSync('iteraciones.csv',log.join('\n'));fs.writeFileSync('best.json',JSON.stringify(best,null,1))}
await b.close();s.close()})();
