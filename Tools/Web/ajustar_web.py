#!/usr/bin/env python3
"""Hace que la version web se adapte al marco (itch.io, pantalla completa, celular).
Uso: ajustar_web.py <carpeta_del_build_webgl>. Reescribe index.html; no toca Build/."""
import concurrent.futures, gzip, json, pathlib, re, sys

d = pathlib.Path(sys.argv[1])
html = (d / "index.html").read_text(encoding="utf-8")

def archivo(sufijo):
    n = [p.name for p in (d / "Build").iterdir() if p.name.endswith(sufijo)]
    assert len(n) == 1, f"falta o sobra {sufijo}: {n}"
    return "Build/" + n[0]

version = re.search(r'productVersion:\s*"([^"]*)"', html)
pagina = """<!DOCTYPE html>
<html lang="es">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no, viewport-fit=cover">
<title>Strategic Point</title>
<link rel="shortcut icon" href="TemplateData/favicon.ico">
<style>
html,body{margin:0;padding:0;width:100%;height:100%;overflow:hidden;background:#0b0e16;color:#e8ecf5;font-family:'Exo 2',Arial,sans-serif}
#caja{position:fixed;inset:0;display:flex;align-items:center;justify-content:center}
#marco{position:relative;width:min(100vw,177.78vh);height:min(100vh,56.25vw)}
@media (pointer:coarse){#marco{width:100vw;height:100vh;height:100dvh}}
#marco:is(:fullscreen *){width:100vw;height:100vh}
#unity-canvas{display:block;width:100%;height:100%;background:#0b0e16;outline:none}
#carga{position:fixed;inset:0;z-index:2;background:#0b0e16;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:8px;text-align:center;user-select:none;touch-action:none;cursor:pointer;transition:opacity .5s}
#ring{width:min(94vw,640px,92vh);height:auto;aspect-ratio:16/9}
#ayuda{font-size:clamp(12px,2.4vw,16px);opacity:.85}
#titulo{font-size:clamp(24px,6vw,56px);font-weight:800;letter-spacing:2px}
#titulo b{color:#ff8a1e}
#barra{width:min(360px,60vw);height:10px;border:1px solid #ff8a1e;border-radius:6px;overflow:hidden}
#avance{width:0;height:100%;background:#ff8a1e}
#completa{position:fixed;right:4px;top:50%;transform:translateY(-50%);width:32px;height:32px;padding:0;font-size:18px;opacity:.6;border:1px solid #ff8a1e;background:#0b0e16cc;color:#e8ecf5;border-radius:6px;cursor:pointer;display:none}
#completa:hover{opacity:1}
#aviso{position:fixed;left:0;right:0;bottom:48px;text-align:center;font-size:14px;display:none;background:#141a28;padding:6px}
</style>
</head>
<body>
<div id="caja"><div id="marco">
<canvas id="unity-canvas" tabindex="-1"></canvas>
<div id="carga"><div id="titulo">STRATEGIC <b>POINT</b></div><canvas id="ring" width="640" height="360"></canvas><div id="ayuda">Clic: puñetazo · Tecla: patada</div><div id="barra"><div id="avance"></div></div><div id="pct">Cargando...</div></div>
</div></div>
<button id="completa" title="Pantalla completa" aria-label="Pantalla completa">&#x26F6;</button>
<div id="aviso">Girá el equipo en horizontal para ver mejor.</div>
<script>
// El navegador rechaza volver a capturar el mouse justo despues de soltarlo con Esc.
// Sin esto Unity muestra un cartel de error; con esto se ignora y el siguiente clic lo captura.
(() => {
  const pedir = Element.prototype.requestPointerLock;
  if (!pedir) return;
  Element.prototype.requestPointerLock = function (...a) {
    try { const r = pedir.apply(this, a); return r && r.catch ? r.catch(() => {}) : r; }
    catch (e) { if (e.name !== "SecurityError") throw e; }
  };
})();
</script>
<script>
// Los paquetes de niveles viajan comprimidos (gzip) y se abren aca, al vuelo. El numero es el tamano ya abierto, para la barra de carga.
(() => {
  const TAM = @PAQUETES@, pedir = window.fetch;
  window.fetch = async (u, o) => {
    const r = await pedir(u, o), n = String(typeof u === "string" ? u : u.url).split("?")[0].split("/").pop();
    if (!r.ok || !r.body || !(n in TAM)) return r;
    const [mirar, resto] = r.body.tee(), lector = mirar.getReader(), { value } = await lector.read();
    lector.cancel();
    const cerrado = value && value[0] === 0x1f && value[1] === 0x8b;   // si el servidor ya lo abrio, pasa como vino
    const h = new Headers(r.headers); h.delete("content-encoding"); h.set("content-length", TAM[n]);
    return new Response(cerrado ? resto.pipeThrough(new DecompressionStream("gzip")) : resto, { status: 200, headers: h });
  };
})();
</script>
<script src="@LOADER@"></script>
<script>
const canvas = document.getElementById("unity-canvas");
// Minijuego de la carga: un boxeador y una bolsa. Clic = puñetazo, tecla = patada (tactil: izquierda puño, derecha patada).
const boxeo = (() => {
  const caja = document.getElementById("carga"), c = document.getElementById("ring"), g = c.getContext("2d");
  let golpe = null, desde = 0, angulo = 0, giro = 0, golpes = 0, textos = [], audio = null, vivo = true, antes = performance.now();
  function sonar(patada) {
    try {
      audio = audio || new (window.AudioContext || window.webkitAudioContext)();
      const t = audio.currentTime, o = audio.createOscillator(), v = audio.createGain();
      o.type = "triangle"; o.frequency.setValueAtTime(patada ? 120 : 190, t); o.frequency.exponentialRampToValueAtTime(40, t + .14);
      v.gain.setValueAtTime(.5, t); v.gain.exponentialRampToValueAtTime(.001, t + .18);
      o.connect(v).connect(audio.destination); o.start(t); o.stop(t + .2);
    } catch (e) {}
  }
  function pegar(tipo) {
    if (!vivo) return;
    golpe = tipo; desde = performance.now(); giro += tipo === "patada" ? 3.2 : 2.1; golpes++;
    textos.push({ t: tipo === "patada" ? "¡PAF!" : "¡PUM!", x: 390 + Math.random() * 60, y: tipo === "patada" ? 250 : 150, v: 1 });
    sonar(tipo === "patada");
  }
  const clic = e => { e.preventDefault(); const b = caja.getBoundingClientRect(); pegar(e.pointerType === "touch" && e.clientX > b.left + b.width / 2 ? "patada" : "puno"); };
  const tecla = e => { if (!e.repeat) pegar("patada"); };
  caja.addEventListener("pointerdown", clic); window.addEventListener("keydown", tecla);
  if (matchMedia("(pointer: coarse)").matches) document.getElementById("ayuda").textContent = "Tocá a la izquierda: puño · a la derecha: patada";
  function linea(p, ancho, color) { g.strokeStyle = color; g.lineWidth = ancho; g.lineCap = g.lineJoin = "round"; g.beginPath(); p.forEach(([x, y], i) => i ? g.lineTo(x, y) : g.moveTo(x, y)); g.stroke(); }
  function circulo(x, y, r, color) { g.fillStyle = color; g.beginPath(); g.arc(x, y, r, 0, 7); g.fill(); }
  function dibujar(ahora) {
    if (!vivo) return;
    const dt = Math.min(.05, (ahora - antes) / 1000); antes = ahora;
    giro += (-angulo * 22 - giro * 1.6) * dt; angulo += giro * dt * .55;
    const k = golpe ? Math.max(0, Math.sin(Math.min(1, (ahora - desde) / 220) * Math.PI)) : 0;
    const respira = Math.sin(ahora / 300) * 3;
    g.clearRect(0, 0, 640, 360);
    linea([[60, 332], [580, 332]], 4, "#2b3550");
    // bolsa
    g.save(); g.translate(420, 10); g.rotate(-angulo);
    linea([[0, 0], [0, 80]], 4, "#8b95ad");
    g.fillStyle = "#b5362c"; g.beginPath(); g.roundRect(-38, 80, 76, 175, 28); g.fill();
    g.fillStyle = "#ffc21e"; g.fillRect(-38, 130, 76, 14); g.restore();
    // boxeador
    const x = 250 + (golpe === "puno" ? k * 34 : golpe === "patada" ? k * 6 : 0), y = 170 + respira;
    const patada = golpe === "patada" ? k : 0, puno = golpe === "puno" ? k : 0;
    linea([[x, y + 70], [x - 30, y + 115], [x - 45, 328]], 17, "#1f4fbf");
    linea([[x, y + 70], [x + 28 + patada * 55, y + 115 - patada * 55], [x + 38 + patada * 130, 328 - patada * 165]], 17, "#2a66e8");
    linea([[x, y + 70], [x + 8 - patada * 18, y]], 34, "#2a66e8");
    linea([[x - 2, y + 8], [x - 24, y + 45], [x + 20, y + 14]], 13, "#d9a577"); circulo(x + 24, y + 12, 15, "#8f1f18");
    linea([[x + 10, y + 8], [x + 34 + puno * 40, y + 38 - puno * 30], [x + 48 + puno * 80, y + 4]], 13, "#f0bd8c"); circulo(x + 54 + puno * 82, y + 2, 18, "#e0372b");
    circulo(x + 14 - patada * 18 + puno * 8, y - 30, 25, "#f0bd8c");
    g.fillStyle = "#ffc21e"; g.fillRect(x - 11 - patada * 18 + puno * 8, y - 50, 50, 10);
    g.textAlign = "center"; g.font = "800 30px Arial";
    textos = textos.filter(t => (t.v -= dt * 1.8) > 0);
    for (const t of textos) { g.globalAlpha = t.v; g.fillStyle = "#ffc21e"; g.fillText(t.t, t.x, t.y - (1 - t.v) * 50); }
    g.globalAlpha = 1;
    if (golpes) { g.fillStyle = "#e8ecf5"; g.textAlign = "left"; g.font = "700 20px Arial"; g.fillText("Golpes: " + golpes, 16, 28); }
    requestAnimationFrame(dibujar);
  }
  requestAnimationFrame(dibujar);
  return { terminar() {
    vivo = false; caja.removeEventListener("pointerdown", clic); window.removeEventListener("keydown", tecla);
    caja.style.opacity = 0; caja.style.pointerEvents = "none"; setTimeout(() => caja.style.display = "none", 550);
  } };
})();
if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) { const a = document.getElementById("aviso"); a.style.display = "block"; setTimeout(() => a.style.display = "none", 7000); }
// Ctrl+W, F5 o cerrar la pestaña cortaban la partida. Ningun sitio puede anular Ctrl+W en una pestaña normal: se pide confirmacion, y en
// pantalla completa se capturan las teclas (Keyboard Lock: solo Chrome y Edge, y no dentro de un marco de otro sitio). Con Esc capturado, tocarlo pausa el juego
// y mantenerlo apretado sale (lo decide el navegador, que lo avisa en pantalla).
let preguntarAlSalir = false;
function protegerSalida() {
  preguntarAlSalir = true;
  window.addEventListener("beforeunload", e => { if (!preguntarAlSalir) return; e.preventDefault(); e.returnValue = "¿Salir de la partida?"; });
  const teclas = ["Escape", "KeyW", "KeyT", "KeyN", "KeyR", "KeyQ", "KeyS", "KeyD", "KeyA", "Tab", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12", "ControlLeft", "ControlRight", "AltLeft", "MetaLeft"];
  const capturar = () => {
    if (!navigator.keyboard || !navigator.keyboard.lock) return;
    if (document.fullscreenElement) navigator.keyboard.lock(teclas).catch(m => console.log("sin captura de teclas: " + m.name));
    else navigator.keyboard.unlock();
  };
  window.addEventListener("sp-pantalla", capturar);
  capturar();
}
// Si el equipo se queda sin memoria (o el juego no arranca), se explica en criollo y se ofrece reintentar.
function fallo(detalle) {
  if (document.getElementById("fallo")) return;
  preguntarAlSalir = false;
  const d = document.createElement("div"); d.id = "fallo";
  d.style.cssText = "position:fixed;inset:0;z-index:5;background:#0b0e16;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:14px;padding:24px;text-align:center";
  const memoria = /OOM|out of memory|memory/i.test(detalle);
  d.innerHTML = "<div style='font-size:clamp(20px,4vw,32px);font-weight:800'></div><div style='max-width:520px;line-height:1.5'></div><button style='font:700 18px Arial;padding:12px 28px;border:0;border-radius:8px;background:#ff8a1e;color:#0b0e16;cursor:pointer'>REINTENTAR</button>";
  d.children[0].textContent = memoria ? "Este equipo se quedó sin memoria" : "No se pudo cargar el juego";
  d.children[1].textContent = memoria ? "Cerrá otras pestañas y programas y volvé a intentar. Si estás en el celular, probalo en una computadora." : "Revisá la conexión y volvé a intentar.";
  d.children[2].onclick = () => location.reload();
  document.body.appendChild(d); console.error("fallo: " + detalle);
}
// Pantalla completa de TODA la pagina (la pide el juego o el boton). El navegador solo la da dentro de un gesto: si no hay, queda para el proximo.
let completaPendiente = false, laSoltoElJuego = false;
// Unity no se entera por su cuenta (cambiaria el lienzo otra vez por su lado): solo ve que cambio el tamaño. La pagina escucha "sp-pantalla".
window.addEventListener("fullscreenchange", e => {
  e.stopImmediatePropagation();
  // Si salio por Esc (donde no se puede capturar) y no por el menu del juego, el proximo clic la devuelve. Otro Esc lo cancela.
  if (!document.fullscreenElement) { completaPendiente = !laSoltoElJuego; laSoltoElJuego = false; }
  window.dispatchEvent(new Event("sp-pantalla"));
}, true);
window.SP_pantallaCompleta = si => {
  const raiz = document.documentElement;
  completaPendiente = false;
  if (!si) { if (document.fullscreenElement) { laSoltoElJuego = true; document.exitFullscreen(); } return; }
  if (document.fullscreenElement || !raiz.requestFullscreen) return;
  if (navigator.userActivation && !navigator.userActivation.isActive) { completaPendiente = true; return; }
  raiz.requestFullscreen({ navigationUI: "hide" }).then(() => {
    if (matchMedia("(pointer: coarse)").matches && screen.orientation && screen.orientation.lock) screen.orientation.lock("landscape").catch(() => {});
  }).catch(() => { completaPendiente = true; });
};
for (const gesto of ["pointerup", "keydown"]) window.addEventListener(gesto, e => {
  if (e.key === "Escape") completaPendiente = false;
  else if (completaPendiente) SP_pantallaCompleta(true);
}, true);
// Unity rehace sus texturas de pantalla cada vez que cambia el lienzo; dos cambios seguidos (barra del navegador + pantalla completa) a veces
// lo dejan dibujando sobre una textura borrada: imagen oscura o blanca. Se le informa el tamaño nuevo recien cuando lleva un rato quieto.
(() => {
  const medir = canvas.getBoundingClientRect.bind(canvas);
  let firme = medir(), visto = firme, cambio = 0;
  canvas.getBoundingClientRect = () => {
    const r = medir(), ahora = performance.now();
    if (r.width !== visto.width || r.height !== visto.height) { visto = r; cambio = ahora; }
    else if (ahora - cambio > 300) firme = r;
    return new DOMRect(r.left, r.top, firme.width, firme.height);
  };
})();
createUnityInstance(canvas, {
  errorHandler: m => { if (!/OOM|out of memory/i.test(String(m))) return false; fallo(String(m)); return true; },
  dataUrl: "@DATA@",
  frameworkUrl: "@FRAMEWORK@",
  codeUrl: "@WASM@",
  streamingAssetsUrl: "StreamingAssets",
  companyName: "JOACO",
  productName: "Strategic Point",
  productVersion: "@VERSION@"
}, p => {
  document.getElementById("avance").style.width = (100 * p) + "%";
  document.getElementById("pct").textContent = "Cargando " + Math.round(100 * p) + "%";
}).then(juego => {
  boxeo.terminar();
  const b = document.getElementById("completa");
  b.style.display = "block";
  b.onclick = () => { SP_pantallaCompleta(true); canvas.focus(); };
  protegerSalida();
  // Mientras se juega (mouse capturado) no se puede tocar el boton: se esconde para no tapar nada.
  const mostrar = () => { b.style.display = document.pointerLockElement || document.fullscreenElement ? "none" : "block"; };
  document.addEventListener("pointerlockchange", mostrar); window.addEventListener("sp-pantalla", mostrar); mostrar();
  canvas.focus();
}).catch(m => { boxeo.terminar(); fallo(String(m)); });
</script>
</body>
</html>
"""
def apretar(datos):
    """gzip lo mas chico posible: zopfli si esta instalado (mismo formato, unos minutos mas), si no el de siempre."""
    try:
        import zopfli.gzip
        return zopfli.gzip.compress(datos, numiterations=5)
    except ImportError:
        return gzip.compress(datos, 9, mtime=0)

def paquete(p):
    datos = p.read_bytes()
    if datos[:2] != b"\x1f\x8b":
        p.write_bytes(apretar(datos))
    else:
        datos = gzip.decompress(datos)
    return p.name, len(datos)

with concurrent.futures.ProcessPoolExecutor() as ej:
    tam = dict(ej.map(paquete, sorted((d / "StreamingAssets/paquetes").glob("*.paquete"))))

for k, v in {"@PAQUETES@": json.dumps(tam), "@LOADER@": archivo(".loader.js"), "@DATA@": archivo(".data.unityweb"), "@FRAMEWORK@": archivo(".framework.js.unityweb"),
             "@WASM@": archivo(".wasm.unityweb"), "@VERSION@": version.group(1) if version else "0.1.0"}.items():
    pagina = pagina.replace(k, v)
(d / "index.html").write_text(pagina, encoding="utf-8")
print("index.html ajustado")
