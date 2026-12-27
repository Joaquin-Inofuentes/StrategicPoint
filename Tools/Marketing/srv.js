const http=require('http'),fs=require('fs'),path=require('path');
const REPO=path.resolve(__dirname,'../..'),R=REPO+'/Assets/ARTS/SP_Arte/_FBX_Export';
module.exports=(port=8765)=>new Promise(res=>{const s=http.createServer((q,r)=>{let u=decodeURIComponent(q.url.split('?')[0]);
 let f=u.startsWith('/fbx/')?R+u.slice(4):u.startsWith('/repo/')?REPO+u.slice(5):path.join(__dirname,u);
 if(!fs.existsSync(f)){r.statusCode=404;return r.end()}
 r.setHeader('content-type',f.endsWith('.js')?'text/javascript':f.endsWith('.html')?'text/html':f.endsWith('.png')?'image/png':f.endsWith('.jpg')?'image/jpeg':f.endsWith('.css')?'text/css':'application/octet-stream');
 fs.createReadStream(f).pipe(r)}).listen(port,()=>res(s))});
