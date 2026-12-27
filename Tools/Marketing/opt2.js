// Optimizador: una mutacion por iteracion, se mide, se conserva solo si sube el puntaje. Todo queda en iteraciones.csv
const {chromium}=require('playwright'),fs=require('fs'),lib=require('./lib'),M=require('./kit');
const {COMUN,POR}=require('./params');
const PLAN={main:80,header:50,vertical:30,library:20,small:20}; // suma 200
const SPACE={hx:[.52,.86,.025],logo:[.8,1.2,.05],dist:[4.4,7,.25],camy:[.6,1.4,.1],looky:[.85,1.4,.06],pt:[0,.95,.08],medx:[-1.6,2.6,.3],medz:[-5,-1.6,.35],bgdim:[.7,1.05,.05],rim:[1.6,3,.2],fill:[1.6,3,.25],outline:[1,3.5,.4],aura:[4,22,3],exposure:[1.1,1.35,.05]};
let seed=7302026;const rnd=()=>(seed=(seed*16807)%2147483647)/2147483647;
function mutate(f,p){const q={...p},wide=['main','header'].includes(f),keys=Object.keys(SPACE).filter(k=>wide||!k.startsWith('med')),ch=[];
 for(let i=0,n=rnd()<.6?1:2;i<n;i++){const k=keys[Math.floor(rnd()*keys.length)],[a,b,s]=SPACE[k];q[k]=+Math.min(b,Math.max(a,q[k]+(rnd()<.5?-s:s)*(1+Math.floor(rnd()*2)))).toFixed(3);ch.push(k+'='+q[k])}return[q,ch.join(' ')]}
(async()=>{const s=await require('./srv')();const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
const r=await b.newPage();r.on('pageerror',e=>console.log('R',e.message));await r.goto('http://localhost:8765/r.html');await r.waitForFunction('window.ready');
const pg=await b.newPage(),ev=await b.newPage();await ev.goto('http://localhost:8765/r.html');fs.mkdirSync('kit',{recursive:true});
const css=`@font-face{font-family:'Black Ops One';src:url(/node_modules/@fontsource/black-ops-one/files/black-ops-one-latin-400-normal.woff2)}*{margin:0;box-sizing:border-box}`;
let rcache={};
async function renders(f,p){const sc=M.scene(f,p),key=JSON.stringify(sc);if(rcache.key===key)return rcache.v;const v=[];for(const [layer,who] of[['bg'],['fg'],['mask'],['mask','sq'],['mask','med']]){v.push(await r.evaluate(x=>render(x),{...sc,layer,who}))}rcache={key,v};return v}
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
async function choques(title,squad,med,hero){return ev.evaluate(async u=>{const load=x=>new Promise(res=>{const i=new Image();i.onload=()=>res(i);i.src=x});const[t,s,m,h]=await Promise.all(u.map(load));
 const W=t.width,H=t.height,px=i=>{const c=document.createElement('canvas');c.width=W;c.height=H;const x=c.getContext('2d');x.drawImage(i,0,0,W,H);return x.getImageData(0,0,W,H).data};
 const T=px(t),S=px(s),M=px(m),He=px(h),R=Math.round(W*.012);
 let A=new Uint8Array(W*H),B=new Uint8Array(W*H);for(let y=0;y<H;y++){let l=-1e9;for(let x=0;x<W;x++){if(T[(y*W+x)*4+3]>40)l=x;if(x-l<=R)A[y*W+x]=1}l=1e9;for(let x=W-1;x>=0;x--){if(T[(y*W+x)*4+3]>40)l=x;if(l-x<=R)A[y*W+x]=1}}
 for(let y=0;y<H;y++)for(let x=0;x<W;x++)if(A[y*W+x])for(let d=-R;d<=R;d++){const yy=y+d;if(yy>=0&&yy<H)B[yy*W+x]=1}
 let pisa=0,med=0,libre=0;for(let i=0;i<W*H;i++){if(S[i*4]>128&&B[i])pisa++;if(M[i*4]>128){med++;if(He[i*4]<=128&&!B[i])libre++}}
 return{pisa,medico:libre/(W*H),visible:med?libre/med:0}},[title,squad,med,hero])}
const log=['iteracion,pieza,cambio,puntaje,mejor,conservada,pixeles_sobre_titulo,medico_visible'],best={};let n=0;
for(const[f,N]of Object.entries(PLAN)){
 let p={...M.BASE,...(require('./best.json')[f]||{}),...COMUN,...POR[f],medx:-.75,medz:-3};
 const wide=['main','header'].includes(f);
 const score=async q=>{const v=await renders(f,q),full=await shot(f,q,v),plain=await shot(f,q,v,{notext:1}),title=await shot(f,q,v,{solo:1,alpha:1});
  const m=await measure(f,url(full),url(plain),v[2]),c=await choques(url(title),v[3],v[4],v[2]);
  const pen=(c.pisa?15+Math.min(45,c.pisa/60):0)+(wide?30*Math.max(0,1-c.visible/.85)+15*Math.max(0,1-c.medico/.012):0);
  return{s:m.total-pen,c,full}};
 let cur=await score(p);const c0=cur.c,s0=cur.s;let kept=0;
 for(let i=1;i<=N;i++){const[q,ch]=mutate(f,p);const t=await score(q);n++;const ok=t.s>cur.s+.15;if(ok){p=q;cur=t;kept++}
  log.push([n,f,ch,t.s.toFixed(2),cur.s.toFixed(2),ok?'si':'no',t.c.pisa,wide?t.c.visible.toFixed(2):''].join(','))}
 best[f]={};for(const k of Object.keys(SPACE))if(p[k]!==undefined)best[f][k]=p[k];
 console.log(f,N,'puntaje',s0.toFixed(1),'->',cur.s.toFixed(1),'sobre titulo',c0.pisa,'->',cur.c.pisa,'medico visible',c0.visible.toFixed(2),'->',cur.c.visible.toFixed(2),'conservadas',kept);
 fs.writeFileSync('iteraciones2.csv',log.join('\n'));fs.writeFileSync('best2.json',JSON.stringify(best,null,1))}
await b.close();s.close()})();
