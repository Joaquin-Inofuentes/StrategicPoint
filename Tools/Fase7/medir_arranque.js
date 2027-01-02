// node medir.js URL [mbps]: bytes por archivo, segundos hasta el menu (brillo/cambio de la pantalla) y memoria
const {chromium}=require('playwright');(async()=>{
const url=process.argv[2],mb=+(process.argv[3]||20);
const b=await chromium.launch({args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--autoplay-policy=no-user-gesture-required']});
const c=await b.newContext({viewport:{width:800,height:450}});const p=await c.newPage();const s=await c.newCDPSession(p);
await s.send('Network.enable');await s.send('Network.emulateNetworkConditions',{offline:false,latency:40,downloadThroughput:mb*125000,uploadThroughput:mb*125000});
const R={};const ids={};s.on('Network.requestWillBeSent',e=>ids[e.requestId]=e.request.url);s.on('Network.loadingFinished',e=>{const u=(ids[e.requestId]||'').split('/').pop().split('?')[0];if((ids[e.requestId]||'').startsWith(new URL(url).origin))R[u]=[+(e.encodedDataLength/1e6).toFixed(2),+((Date.now()-t0)/1000).toFixed(1)]});
await p.route(/unity3d\.com|cloud\.unity|script\.google/,r=>r.abort());
await p.addInitScript(()=>{for(const k of ['instantiate','instantiateStreaming']){const o=WebAssembly[k];WebAssembly[k]=async function(...a){const r=await o.apply(this,a);const e=(r.instance||r).exports;for(const n in e)if(e[n] instanceof WebAssembly.Memory)window.__mem=e[n];return r}}});
const M={};let t0=Date.now();p.on('console',m=>{const t=m.text();const s=((Date.now()-t0)/1000).toFixed(1);if(/Initialize engine/.test(t))M.motor=s;if(/sin conexion/.test(t))M.fusion=s;if(process.env.V)console.log(s,t.slice(0,140))});
await p.goto(url,{waitUntil:'commit'});
// menu: el boton JUGAR naranja en el centro
const sharpPix=async()=>{const buf=await p.screenshot({clip:{x:290,y:190,width:20,height:20},type:'png'});return p.evaluate(async d=>{const i=new Image();i.src='data:image/png;base64,'+d;await i.decode();const k=document.createElement('canvas');k.width=k.height=20;const g=k.getContext('2d');g.drawImage(i,0,0);const q=g.getImageData(10,10,1,1).data;return [q[0],q[1],q[2]]},buf.toString('base64'))};
let menu=0;while(Date.now()-t0<400000){try{const q=await sharpPix();if(q[0]>190&&q[1]>110&&q[2]<90){menu=(Date.now()-t0)/1000;break}}catch(e){}await p.waitForTimeout(250)}
await p.waitForTimeout(5000);const mem=await p.evaluate(()=>window.__mem?Math.round(window.__mem.buffer.byteLength/1048576):0);
await p.screenshot({path:'/tmp/menu_medir.png'});
console.log(JSON.stringify({mbps:mb,menu_s:+menu.toFixed(1),motor:M.motor,memoria_menu_MB:mem,total_MB:+Object.values(R).reduce((a,x)=>a+x[0],0).toFixed(1),archivos:R},null,1));await b.close()})();
