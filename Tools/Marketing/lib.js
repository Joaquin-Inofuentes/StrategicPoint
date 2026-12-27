const K=require('./scenes');
const C={am:'#ffb000',cy:'#46c8ff',rd:'#e23b2e',ol:'#4a5a30',sd:'#e8cf9c',nt:'#0b1026',iv:'#f4efe2',gr:'#35e06a'};
const TH={dusk:{light:'sunset',ground:0x8a5a42,sky:['#2a1a4a','#ff8a4a'],fog:['#ff8a4a',18,75]},
 dawn:{light:'day',ground:0xb89a6a,sky:['#3a6ab0','#ffd9a0'],fog:['#ffd9a0',20,80]},
 noon:{light:'day',ground:0x8d8a58,sky:['#2f76c8','#bfe0f5'],fog:['#bfe0f5',24,90]},
 night:{light:'night',ground:0x2a3040,sky:['#040614','#26365e'],fog:['#26365e',16,70],stars:1},
 alert:{light:'red',ground:0x3a1a16,sky:['#140204','#b0261a'],fog:['#b0261a',14,60]},
 teal:{light:'teal',ground:0x14323a,sky:['#02121a','#1c7a80'],fog:['#1c7a80',16,65],stars:.6},
 jungle:{light:'day',ground:0x3f6a2e,sky:['#2a5a6a','#cfe6a8'],fog:['#cfe6a8',20,75]},
 snow:{light:'studio',ground:0xdfe6ee,sky:['#6f8db0','#eef3f8'],fog:['#eef3f8',16,70]}};
const T=(n,o={})=>({...TH[n],...o});
const F={anton:'Anton',bebas:'Bebas Neue',black:'Black Ops One',osw:'Oswald',stap:'Staatliches',sten:'Saira Stencil One',russo:'Russo One',teko:'Teko',raj:'Rajdhani',orb:'Orbitron',inter:'Inter',arch:'Archivo Black',big:'Big Shoulders Stencil Display',chak:'Chakra Petch',alle:'Allerta Stencil'};
const PK={anton:'anton',bebas:'bebas-neue',black:'black-ops-one',osw:'oswald',stap:'staatliches',sten:'saira-stencil-one',russo:'russo-one',teko:'teko',raj:'rajdhani',orb:'orbitron',inter:'inter',arch:'archivo-black',big:'big-shoulders-stencil-display',chak:'chakra-petch',alle:'allerta-stencil'};
// ---- emblemas SVG (viewBox -100..100)
const svg=(s,b,st='')=>`<svg viewBox="-100 -100 200 200" width="${s}" height="${s}" style="${st}">${b}</svg>`;
const EM={
 reticle:(c,a)=>`<g fill="none" stroke="${c}" stroke-width="10"><circle r="62"/><path d="M0 -96V-40M0 96V40M-96 0H-40M96 0H40"/></g><path d="M0 -26L26 0L0 26L-26 0Z" fill="${a}"/>`,
 diamond:(c,a)=>`<path d="M0 -92L92 0L0 92L-92 0Z" fill="none" stroke="${c}" stroke-width="12"/><path d="M0 -58L58 0L0 58L-58 0Z" fill="${a}"/><path d="M-30 14L0 -18L30 14L14 14L0 -1L-14 14Z" fill="${c}"/>`,
 chevrons:(c,a)=>[0,1,2].map(i=>`<path d="M-80 ${-20+i*40}L0 ${-80+i*40}L80 ${-20+i*40}V${2+i*40}L0 ${-58+i*40}L-80 ${2+i*40}Z" fill="${i?c:a}"/>`).join(''),
 shield:(c,a)=>`<path d="M0 -94L82 -62V8C82 52 45 78 0 96C-45 78 -82 52 -82 8V-62Z" fill="${c}"/><path d="M0 -78L68 -50V8C68 42 38 66 0 80C-38 66 -68 42 -68 8V-50Z" fill="none" stroke="${a}" stroke-width="6"/><path d="M0 -44L13 -12L47 -12L20 9L30 42L0 22L-30 42L-20 9L-47 -12L-13 -12Z" fill="${a}"/>`,
 hex:(c,a)=>`<path d="M0 -95L82 -47V47L0 95L-82 47V-47Z" fill="none" stroke="${c}" stroke-width="11"/><g fill="${a}"><path d="M0 -55L17 -30H-17Z"/><path d="M0 55L17 30H-17Z"/><path d="M-55 0L-30 -17V17Z"/><path d="M55 0L30 -17V17Z"/><rect x="-14" y="-14" width="28" height="28" transform="rotate(45)"/></g>`,
 radar:(c,a)=>`<g fill="none" stroke="${c}" stroke-width="4"><circle r="92"/><circle r="62"/><circle r="32"/><path d="M-92 0H92M0 -92V92"/></g><path d="M0 0L65 -65A92 92 0 0 1 92 0Z" fill="${a}" opacity=".55"/><circle cx="38" cy="-26" r="9" fill="${a}"/><circle cx="-46" cy="34" r="7" fill="${c}"/><circle cx="-20" cy="-50" r="7" fill="${c}"/>`,
 pin:(c,a)=>`<path d="M0 95C-20 55 -70 20 -70 -25A70 70 0 1 1 70 -25C70 20 20 55 0 95Z" fill="${c}"/><g stroke="${a}" stroke-width="9" fill="none"><circle cy="-25" r="34"/><path d="M0 -75V-45M0 -5V25M-50 -25H-20M20 -25H50"/></g>`,
 wings:(c,a)=>[1,-1].map(k=>`<g transform="scale(${k} 1)">${[0,1,2,3].map(i=>`<path d="M22 ${-30+i*18}L${98-i*14} ${-52+i*18}L${90-i*14} ${-38+i*18}L22 ${-18+i*18}Z" fill="${c}"/>`).join('')}</g>`).join('')+`<path d="M0 -50L24 0L0 52L-24 0Z" fill="${a}"/>`,
 compass:(c,a)=>`<circle r="90" fill="none" stroke="${c}" stroke-width="6"/><path d="M0 -98L18 -18L98 0L18 18L0 98L-18 18L-98 0L-18 -18Z" fill="${c}"/><path d="M0 -98L18 -18L0 0Z M98 0L18 18L0 0Z M0 98L-18 18L0 0Z M-98 0L-18 -18L0 0Z" fill="${a}"/>`,
 monogram:(c,a)=>`<path d="M-92 -92H92V92H-92Z" fill="${c}"/><text x="0" y="36" font-family="Black Ops One" font-size="104" text-anchor="middle" fill="${a}">SP</text>`,
 tag:(c,a)=>`<rect x="-55" y="-90" width="110" height="180" rx="34" fill="${c}"/><circle cy="-64" r="10" fill="${a}"/><g fill="${a}" font-family="Saira Stencil One" text-anchor="middle"><text y="0" font-size="52">SP</text><text y="34" font-size="17">SQUAD 01</text><text y="56" font-size="17">FPS + RTS</text></g>`,
 split:(c,a)=>`<path d="M-90 -90H10L-20 90H-90Z" fill="${c}"/><path d="M28 -90H90V90H-2Z" fill="${a}"/><g stroke="${a}" stroke-width="8" fill="none"><circle cx="-48" r="24"/><path d="M-48 -40V-10M-48 10V40M-88 0H-58M-38 0H-8"/></g><g fill="${c}">${[[35,-30],[62,-5],[30,25],[62,42]].map(p=>`<rect x="${p[0]}" y="${p[1]}" width="16" height="16"/>`).join('')}</g>`,
 key:(c,a)=>`<rect x="-92" y="-68" width="184" height="136" rx="22" fill="${a}"/><rect x="-80" y="-58" width="160" height="106" rx="14" fill="${c}"/><text y="14" font-family="Russo One" font-size="52" text-anchor="middle" fill="${a}">TAB</text>`,
 stripes:(c,a)=>`<circle r="94" fill="${c}"/>${[-40,0,40].map(y=>`<path d="M-60 ${y+22}L0 ${y-10}L60 ${y+22}" stroke="${a}" stroke-width="16" fill="none"/>`).join('')}`,
 star:(c,a)=>`<circle r="92" fill="none" stroke="${c}" stroke-width="10" stroke-dasharray="120 24"/><path d="M0 -70L17 -23L67 -22L28 9L42 57L0 29L-42 57L-28 9L-67 -22L-17 -23Z" fill="${a}"/>`};
const em=(n,s,c=C.iv,a=C.am,st='')=>svg(s,EM[n](c,a),st);
const tx=(t,s,f,c,o='')=>`<div style="font-family:'${F[f]}';font-size:${s}px;color:${c};line-height:.92;white-space:nowrap;${o}">${t}</div>`;
const box=(st,h='')=>`<div style="position:absolute;${st}">${h}</div>`;
const img=(i,st='inset:0;width:100%;height:100%;object-fit:cover')=>`<img src="{{r${i}}}" style="position:absolute;${st}">`;
const file=(p,st)=>`<img src="/repo/${encodeURI(p)}" style="object-fit:cover;${st}">`;
const grad=(d,a,b,st='inset:0')=>box(`${st};background:linear-gradient(${d},${a},${b})`);
// firma principal de marca
const lockup=(s,o={})=>`<div style="display:flex;flex-direction:${o.row?'row':'column'};align-items:center;gap:${s*.12}px;filter:drop-shadow(0 ${s*.06}px ${s*.12}px #000a)">${o.noem?'':em('reticle',s*(o.row?1.7:1.25),o.c||C.iv,o.a||C.am)}<div style="text-align:${o.row?'left':'center'}">${tx('STRATEGIC',s,'black',o.c||C.iv,'letter-spacing:.04em')}${tx('POINT',s*(o.row?1:1.62),'black',o.a||C.am,'letter-spacing:.1em')}${o.tag?`<div style="height:${s*.05}px;background:${o.a||C.am};margin:${s*.14}px 0"></div>`+tx(o.tag,s*.27,'raj',o.c||C.iv,'letter-spacing:.22em;font-weight:700'):''}</div></div>`;
module.exports={K,C,T,F,PK,em,tx,box,img,file,grad,lockup};
