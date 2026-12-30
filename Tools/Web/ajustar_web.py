#!/usr/bin/env python3
"""Hace que la version web se adapte al marco (itch.io, pantalla completa, celular).
Uso: ajustar_web.py <carpeta_del_build_webgl>. Reescribe index.html; no toca Build/."""
import pathlib, re, sys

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
#unity-canvas{display:block;width:100%;height:100%;background:#0b0e16;outline:none}
#carga{position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:14px;text-align:center}
#titulo{font-size:clamp(24px,6vw,56px);font-weight:800;letter-spacing:2px}
#titulo b{color:#ff8a1e}
#barra{width:min(360px,60%);height:10px;border:1px solid #ff8a1e;border-radius:6px;overflow:hidden}
#avance{width:0;height:100%;background:#ff8a1e}
#completa{position:fixed;right:4px;top:50%;transform:translateY(-50%);width:32px;height:32px;padding:0;font-size:18px;opacity:.6;border:1px solid #ff8a1e;background:#0b0e16cc;color:#e8ecf5;border-radius:6px;cursor:pointer;display:none}
#completa:hover{opacity:1}
#aviso{position:fixed;left:0;right:0;bottom:48px;text-align:center;font-size:14px;display:none;background:#141a28;padding:6px}
</style>
</head>
<body>
<div id="caja"><div id="marco">
<canvas id="unity-canvas" tabindex="-1"></canvas>
<div id="carga"><div id="titulo">STRATEGIC <b>POINT</b></div><div id="barra"><div id="avance"></div></div><div id="pct">Cargando...</div></div>
</div></div>
<button id="completa" title="Pantalla completa" aria-label="Pantalla completa">&#x26F6;</button>
<div id="aviso">Se juega con teclado y mouse. Gira el equipo en horizontal para ver mejor.</div>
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
<script src="@LOADER@"></script>
<script>
const canvas = document.getElementById("unity-canvas");
if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) { const a = document.getElementById("aviso"); a.style.display = "block"; setTimeout(() => a.style.display = "none", 7000); }
createUnityInstance(canvas, {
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
  document.getElementById("carga").style.display = "none";
  const b = document.getElementById("completa");
  b.style.display = "block";
  b.onclick = () => { juego.SetFullscreen(1); canvas.focus(); };
  // Mientras se juega (mouse capturado) no se puede tocar el boton: se esconde para no tapar nada.
  document.addEventListener("pointerlockchange", () => { b.style.display = document.pointerLockElement ? "none" : "block"; });
  canvas.focus();
}).catch(m => { document.getElementById("pct").textContent = "No se pudo cargar: " + m; });
</script>
</body>
</html>
"""
for k, v in {"@LOADER@": archivo(".loader.js"), "@DATA@": archivo(".data.unityweb"), "@FRAMEWORK@": archivo(".framework.js.unityweb"),
             "@WASM@": archivo(".wasm.unityweb"), "@VERSION@": version.group(1) if version else "0.1.0"}.items():
    pagina = pagina.replace(k, v)
(d / "index.html").write_text(pagina, encoding="utf-8")
print("index.html ajustado")
