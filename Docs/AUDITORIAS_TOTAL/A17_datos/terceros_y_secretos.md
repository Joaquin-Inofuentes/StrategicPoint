<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A17.md. -->

## Auditoría de terceros y secretos — rango `be3c3a3f..53d781bb`

**BLOQUEANTES: ninguno.** No encontré secretos reales ni contenido de terceros en el rango.

### Qué revisé
- **118 archivos** (87 agregados, 31 modificados): 65 `.cs`, 45 `.meta`, 4 `.tsv`, 2 `.txt`, 2 `.md`. Total 11.526 líneas agregadas, 42 borradas.
- Las 11.526 líneas agregadas del diff, las 444 de `Docs/**` por separado, los `.meta` y los mensajes de los 28 commits.

### 1. Binarios y paquetes
- **Binarios: cero.** `git diff --numstat` no marca ningún archivo binario; no hay imágenes, audio, modelos, fuentes, `.dll`, `.unitypackage` ni `.asset`.
- **Paquetes: sin cambios.** No se tocó `Packages/`, `ProjectSettings/`, `Assets/Plugins`, `ThirdParty`, `.asmdef` ni `.github`.
- **Único archivo de datos nuevo fuera de Docs:** `Assets/_Project/Resources/Tropa/pose_de_referencia.txt` (226 bytes, 4 líneas de números). Lo genera el propio proyecto: `Assets/_Project/Scripts/Tropa/Tipos/Editor/PoseDeReferenciaHorno.cs` lo escribe desde el prefab del soldado (estado DePie de `AC_Soldado`).
- **`.meta`:** solo campos estándar de Unity (guid, MonoImporter, TextScriptImporter); ninguna referencia externa.

### 2. Secretos
Todos los patrones dieron cero coincidencias reales:
- Tokens y claves: `ghp_`, `gho_`, `github_pat`, `sk-`, `AKIA`, `AIza`, `xox?-`, `Bearer `, `BEGIN … PRIVATE`.
- Palabras: `password`, `passwd`, `contraseña`, `secret`, `token`, `api_key`/`apikey`, `credential`/`credencial`, `Unity_Gmail`, `Unity_Pass`, `UNITY_LICENSE`, `.ulf`.
- Correos, URLs (ninguna en el contenido agregado), `://usuario:clave@`.
- Rutas personales (`/home/`, `/Users/`, `C:\Users`, `/root/`, `/tmp/`) e IPs privadas.
- GUID 8-4-4-4-12 y `Photon`/`Fusion`/`AppId`.

Falsos positivos descartados:
- "fusion" aparece solo dentro de `"transfusion"`, una obra del médico (`Conducta_Sanidad.cs`).
- Dos hex de 32 caracteres en los `.tsv` de `Docs/FASE_TOTAL` (`# huella 478c…`, `# huella 5aee…`) son MD5 de contenido, calculados por `Assets/_Project/Scripts/Tropa/Editor/HuellaDeClases.cs`. No son claves.
- La única lectura de entorno es `SP_SEMILLAS`, un entero de cantidad de semillas de batalla.
- No hay `UnityWebRequest`, `HttpClient`, `System.Net`, `Process.Start`, `DllImport` ni `Assembly.Load` en lo agregado.

### 3. Texto y nombres de terceros
Los 50 tipos están en `Assets/_Project/Scripts/Tropa/CatalogoDeTropa.Tipos.cs`:

- **Apoyo:** Ametralladora Pesada, Morterista, Antitanque, Granadero Rotativo, Observador.
- **Asalto:** Fusilero de Salto, Granadero de Mano, Brechero, Tirador Designado, Ametrallador Ligero, Lanzacohetes Múltiple.
- **Recon:** Rastreador, Tirador de Nido, Telemetrista, Comando Nocturno, Paracaidista, Machetero.
- **Ingenieros:** Minador, Desminador, Demoledor, Fortificador, Mecánico, Lanzallamas.
- **Sanidad:** Paramédico, Camillero, Municionero, Radiooperador, Abastecedor.
- **Mando:** Teniente, Sargento, Abanderado, Policía Militar, Mensajero, Operador de Dron.
- **Especiales:** Escudero de Pavés, Guía de Perro, Descontaminador, Cazador de Tanques, Guardia de Élite, Interrogador.
- **Tripulaciones:** Tanquista, Piloto Derribado, Artillero de Afuste, Lanzador de Carga.
- **Irregulares:** Vecino Armado, Guerrillero, Mercenario, Saboteador, Centinela, Recluta.

**Ninguno dudoso.** Son oficios militares genéricos en español; no hay nombres propios, unidades reales identificables ni marcas de armas. Leí las 50 descripciones `QueHace`: son texto mecánico original, sin citas ni lemas. El campo "lema" no existe.

Busqué unas 50 franquicias, unidades reales, marcas de armas/vehículos y bancos de assets (Call of Duty, Company of Heroes, Warhammer, Spetsnaz, AK-47, Javelin, Abrams, Mixamo, Synty, Kenney, etc.): cero coincidencias. Las 8 de "sas" son la palabra "bolsas".

Código pegado: no hay cabeceras de licencia, "Copyright", ni URLs de StackOverflow/GitHub. No hay comentarios en inglés; los `using` son solo `System.*`, `UnityEngine*`, `UnityEditor*` y `SP.*`.

### 4. Tools/Linux
No hay ningún archivo bajo `Tools/` en el rango; `vaiven_rastro.py` no fue agregado ni modificado aquí. Nada que descargue, instale o lea credenciales.

### Dudosos / menores
- Los mensajes de commit llevan trailers `Claude-Session: https://claude.ai/code/session_…` (dos ids distintos). No son credenciales, pero son URLs de sesión internas en el historial.
- `Docs/PLAN_FASE_TOTAL.md` menciona "la sesión principal transmitió el 28/12…": nota de proceso interno, sin datos personales.
- Autor de todos los commits: `Claude <noreply@anthropic.com>`; ningún correo personal.

### No comprobado
- Las 42 líneas borradas y todo lo anterior a `be3c3a3f`.
- Los docs propios del auditor en `fd76ea4c`, fuera del rango.
- Similitud de la mecánica o el código con obras externas más allá de la búsqueda por patrones; no leí los 65 `.cs` línea por línea.
- Origen de los modelos y animaciones "originales" que reutilizan los tipos (anteriores al rango).
- Ninguna verificación en red.
