// Capturas satelitales de Google Maps con Chrome sin ventana (no toma el foco). Uso: node capturar_gm.js
const { spawn } = require("child_process"), fs = require("fs"), path = require("path"), os = require("os");
const OUT = path.join(__dirname, "referencias"); fs.mkdirSync(OUT, { recursive: true });
const PERFIL = fs.mkdtempSync(path.join(os.tmpdir(), "gm-"));
const CHROME = "C:/Program Files/Google/Chrome/Application/chrome.exe", PUERTO = 0;          // puerto libre: no se cruza con otros navegadores de prueba
// nivel: [lugar, lat, lon, ancho aproximado en metros]
const REF = {
  15: ["Cañón del Atuel, Mendoza", -34.906, -68.640], 31: ["Valle de Lauterbrunnen, Suiza", 46.5960, 7.9080],
  32: ["Valle de Yungas, Coroico, Bolivia", -16.1890, -67.7280], 34: ["Zermatt, Suiza", 46.0220, 7.7480],
  37: ["Archipiélago de Estocolmo (Vaxholm)", 59.4020, 18.3540], 38: ["Bocas del Toro, Panamá", 9.3420, -82.2420],
  40: ["Puerto y ciudad de Kotor, Montenegro", 42.4270, 18.7700], 49: ["Palmanova, Italia", 45.9060, 13.3100],
  52: ["Delta del Paraná, Tigre", -34.3920, -58.5800], 58: ["Capadocia (Göreme), Turquía", 38.6430, 34.8290],
  61: ["Catania y coladas del Etna", 37.6150, 15.0200], 901: ["Base naval Puerto Belgrano", -38.8930, -62.1000],
  902: ["Refinería y puerto Dock Sud", -34.6500, -58.3450],
  903: ["Aeroparque Jorge Newbery", -34.5592, -58.4156, 2300], 904: ["Hospital de Clínicas, Buenos Aires", -34.5995, -58.4003, 500],
  905: ["Estación y playa ferroviaria de Retiro", -34.5885, -58.3760, 1100], 906: ["Astillero Río Santiago", -34.8520, -57.8920, 1100],
  907: ["Cataratas del Iguazú", -25.6935, -54.4370, 1200], 908: ["Trama densa, barrio de Balvanera", -34.6095, -58.4050, 650],
  909: ["Positano, casas en el acantilado", 40.6285, 14.4860, 800], 910: ["Portaaviones en la base de Norfolk", 36.9575, -76.3330, 900],
  911: ["Lagos y península Llao Llao, Bariloche", -41.0550, -71.5350, 3000],
};
const dormir = ms => new Promise(r => setTimeout(r, ms));
(async () => {
  const ch = spawn(CHROME, ["--headless=new", `--remote-debugging-port=${PUERTO}`, `--user-data-dir=${PERFIL}`, "--window-size=1200,1200",
    "--hide-scrollbars", "--mute-audio", "--enable-unsafe-swiftshader", "--use-angle=swiftshader", "about:blank"], { stdio: "ignore" });
  let destino, puerto;
  for (let i = 0; i < 40 && !destino; i++) {
    await dormir(500);
    try { puerto = fs.readFileSync(path.join(PERFIL, "DevToolsActivePort"), "utf8").split("\n")[0];
      destino = (await (await fetch(`http://127.0.0.1:${puerto}/json`)).json()).find(t => t.type === "page"); } catch {}
  }
  const ws = new WebSocket(destino.webSocketDebuggerUrl); await new Promise(r => ws.onopen = r);
  let id = 0; const espera = new Map();
  ws.onmessage = e => { const m = JSON.parse(e.data); if (espera.has(m.id)) { espera.get(m.id)(m.result); espera.delete(m.id); } };
  const cdp = (method, params = {}) => new Promise(r => { espera.set(++id, r); ws.send(JSON.stringify({ id, method, params })); });
  const solo = process.argv.slice(2);
  for (const [n, [lugar, lat, lon, alto]] of Object.entries(REF)) {
    if (solo.length && !solo.includes(n)) continue;
    await cdp("Page.navigate", { url: `https://www.google.com/maps/@${lat},${lon},${alto || 2300}m/data=!3m1!1e3?hl=es` });
    await dormir(14000);
    // se ocultan paneles y controles; la atribución de Google queda visible
    await cdp("Runtime.evaluate", { expression: `for (const s of ['#omnibox-container','.app-viewcard-strip','#assistive-chips','#vasquette','#gb','.app-vertical-widget-holder','#QA0Szd','[jsaction*="minimap"]','#minimap','.scene-footer-container .fontBodySmall button']) document.querySelectorAll(s).forEach(e => e.style.visibility='hidden')` });
    await dormir(500);
    const cap = await cdp("Page.captureScreenshot", { format: "jpeg", quality: 82 });
    fs.writeFileSync(path.join(OUT, `${n}.jpg`), Buffer.from(cap.data, "base64"));
    console.log(n, lugar);
  }
  fs.writeFileSync(path.join(OUT, "lugares.json"), JSON.stringify(REF, null, 1));
  await cdp("Browser.close"); ws.close(); ch.kill();
})();
