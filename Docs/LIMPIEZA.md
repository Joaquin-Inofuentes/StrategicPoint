# Limpieza del repositorio: una sola rama

Inventario del 31/12/2026 contra `claude/eloquent-lamport-jxgv5x` (`758036d0d`), con el historial completo.
**No se borró ninguna rama ni se tocó `main`.** Los comandos de abajo son para correrlos cuando lo decidas.

## Resumen

- Ramas en el remoto al hacer el inventario (sin contar `claude/limpieza`): 60.
- **50 están contenidas enteras en la rama de trabajo:** se borran sin perder nada (§1).
- Quedan 9 con commits propios (§2), además de la rama de trabajo.
- Conviene rescatar `coord-total` y `main` (código o informes que faltan), y archivar con etiqueta
  `video-final`, `vida-soldados` y `fervent-thompson-zjhxw3`.

## 1. Ramas borrables sin perder nada (50)

Cada una es antecesora de la rama de trabajo. El comando solo borra si las 50 siguen en el commit
de la tabla (`--atomic` + `--force-with-lease`): si alguna recibió commits nuevos, no borra ninguna.
Si hay sesiones todavía trabajando en ellas, cerrarlas antes.

```bash
git push --atomic origin \
  --force-with-lease=refs/heads/claude/errores-en-logs:93fd0adb8a4a410a682a9780f031ba3c0877cd83 \
  --force-with-lease=refs/heads/claude/mil-geo:25e52fd856446e2494ac7c4547e084becccbea29 \
  --force-with-lease=refs/heads/claude/mil-prefabs:85005739fe3c23cbcc2eaa8c3c6e3c7374e6df36 \
  --force-with-lease=refs/heads/claude/mil-vfx:4f399124573acfc9f3e62328cfeb60e0f5e4a6f8 \
  --force-with-lease=refs/heads/claude/online-coop:843d8d11d4fb34584851bc2f009d217f94d72b50 \
  --force-with-lease=refs/heads/claude/opus-trabajo:2f90b1e82a441480e315a0803017305b70619002 \
  --force-with-lease=refs/heads/claude/rojas-conocidas:ff1b34ccf78578c7147307f3c0eb7866fbc3eaa5 \
  --force-with-lease=refs/heads/claude/sub01-goap-modos:63b1332e5fef6d66d9ab9761f1c90d69574a6963 \
  --force-with-lease=refs/heads/claude/sub02-dda-modos:f109a835d370ee3849dbb3c722d11d78ab947a97 \
  --force-with-lease=refs/heads/claude/sub03-red-zombis:2d7d2161f38f4ec24aefb52525ce44a221725985 \
  --force-with-lease=refs/heads/claude/sub04-menus-ui:36100c892384d49cfaadeba938e73fca3887db60 \
  --force-with-lease=refs/heads/claude/sub05-audio:3594e8cbe78ee705541ed0212a22b84fece4a11f \
  --force-with-lease=refs/heads/claude/sub06-rendimiento:f3825db6cb089526b5584a34caaf020c5330629d \
  --force-with-lease=refs/heads/claude/sub07-tutoriales:1cdfc600a75a741f27c2620fca1f1c0caed12f63 \
  --force-with-lease=refs/heads/claude/sub08-suite-verde:fd705fefb17271681b8f2e3789f4ecdd11499b63 \
  --force-with-lease=refs/heads/claude/sub09-auditorias:886691cb787e089fe4362357e8d859079adf6772 \
  --force-with-lease=refs/heads/claude/sub10-pulido-niveles:1b1ca2f5155d81a0c2236e35bafcd69bf46cc594 \
  --force-with-lease=refs/heads/claude/sub11-moba:fc105fdf51587b93ae77d992d5df285c7e875d60 \
  --force-with-lease=refs/heads/claude/sub12-clima:e0a81752b90c478453331b4a7c167b29d70de0cc \
  --force-with-lease=refs/heads/claude/sub13-bandera:6c67a2d4886e32d89873bcdf461ac1140350987f \
  --force-with-lease=refs/heads/claude/sub14-bestiario:be3a8816dbdec1ff91716e59a5df390b183039e2 \
  --force-with-lease=refs/heads/claude/sub15-rts:d30548f7e1234ec3e74e2c2c6b7c7718812708a6 \
  --force-with-lease=refs/heads/claude/sub16-vehiculos:61e58120f6e8299b97f572d90218b24166927b0b \
  --force-with-lease=refs/heads/claude/sub17-historia:e129c00c986ef28515a2db3ba65b3c95d8396ff7 \
  --force-with-lease=refs/heads/claude/sub18-vfx:7c2259d7640fa28aef5dc4041623a680869a652a \
  --force-with-lease=refs/heads/claude/sub19-zombis:2b2d9144a9d3ae163b70c743adfbad844103d33c \
  --force-with-lease=refs/heads/claude/sub20-operacion-dominio:7a511cfe44c137f0ac20f7de77b642083a3fff91 \
  --force-with-lease=refs/heads/claude/sub22-galerias:d5e52328883c7927219e997acd41bf1e052fcfe4 \
  --force-with-lease=refs/heads/claude/sub23-mil-en-juego:6e6b4755b7c11fbd67fdace880bbd957e6f56043 \
  --force-with-lease=refs/heads/claude/sub24-vida-en-juego:8e4a0c555441b9841c196bcd202d6a78096212a4 \
  --force-with-lease=refs/heads/claude/sub25-civiles-en-juego:be741144caf42a8592d45ac18e58975ecdc528de \
  --force-with-lease=refs/heads/claude/sub26-validacion-bestiario:c9c512fdb3267b7fde53c7130da6e406e2d89862 \
  --force-with-lease=refs/heads/claude/sub27-reserva-de-soldados:0d59c47468b9e7476050819b4c2350ef57bcfa02 \
  --force-with-lease=refs/heads/claude/sub28-segundo-juez:d43b1b9db675a93209b4c11513f9ee40527b1dce \
  --force-with-lease=refs/heads/claude/sub29-basura-cero:538b59779d1ff266cf877e7f628eda8002518c79 \
  --force-with-lease=refs/heads/claude/sub30-caido-todos:274f30374717e2d4e88b8a24254c402c704754b0 \
  --force-with-lease=refs/heads/claude/sub34-rojas:6ff433d46c4db4319ff8fdd0151e43c8ea288d7d \
  --force-with-lease=refs/heads/claude/sub35-techos:d8d66e6066a91bbab5cde1c87f791cee98d65790 \
  --force-with-lease=refs/heads/claude/sub36-agarre:87f729dc3bc48dc6e51d7105ae4b39f96cf0279c \
  --force-with-lease=refs/heads/claude/sub37-sonido:6d91bf16d3c527ed9c74a9d9ba2ad6c333936753 \
  --force-with-lease=refs/heads/claude/sub38-tactil:8decc095dd5d3b1dfb71f1c5d9620648ba2ca30d \
  --force-with-lease=refs/heads/claude/sub39-menus:e4ac44a977ecdc564283e3ac6bfdc2055472b949 \
  --force-with-lease=refs/heads/claude/sub40-menu:eba508834f8960bb3417529940c73adfb388229c \
  --force-with-lease=refs/heads/claude/sub41-carga:5cceb93afd016fb3f84be4ba4a046e19c975da38 \
  --force-with-lease=refs/heads/claude/sub42-pausa:5f1609ee468195dc007bf7598dad14b028963580 \
  --force-with-lease=refs/heads/claude/sub43-metricas:4a2528bee96ed961bde7acc84c663d4f9cd8b7b5 \
  --force-with-lease=refs/heads/claude/unificacion-opus:2f90b1e82a441480e315a0803017305b70619002 \
  --force-with-lease=refs/heads/claude/vida-animales:10973150fb5c981821279122adc78adc52e19434 \
  --force-with-lease=refs/heads/claude/vida-civiles:20dbd53d2f5feffd619d2b7c1353ed9f090f58e6 \
  --force-with-lease=refs/heads/claude/vida-zombis:477da01ad5d2c5f54e33b8b5dd8a9443635e7c02 \
  :refs/heads/claude/errores-en-logs \
  :refs/heads/claude/mil-geo \
  :refs/heads/claude/mil-prefabs \
  :refs/heads/claude/mil-vfx \
  :refs/heads/claude/online-coop \
  :refs/heads/claude/opus-trabajo \
  :refs/heads/claude/rojas-conocidas \
  :refs/heads/claude/sub01-goap-modos \
  :refs/heads/claude/sub02-dda-modos \
  :refs/heads/claude/sub03-red-zombis \
  :refs/heads/claude/sub04-menus-ui \
  :refs/heads/claude/sub05-audio \
  :refs/heads/claude/sub06-rendimiento \
  :refs/heads/claude/sub07-tutoriales \
  :refs/heads/claude/sub08-suite-verde \
  :refs/heads/claude/sub09-auditorias \
  :refs/heads/claude/sub10-pulido-niveles \
  :refs/heads/claude/sub11-moba \
  :refs/heads/claude/sub12-clima \
  :refs/heads/claude/sub13-bandera \
  :refs/heads/claude/sub14-bestiario \
  :refs/heads/claude/sub15-rts \
  :refs/heads/claude/sub16-vehiculos \
  :refs/heads/claude/sub17-historia \
  :refs/heads/claude/sub18-vfx \
  :refs/heads/claude/sub19-zombis \
  :refs/heads/claude/sub20-operacion-dominio \
  :refs/heads/claude/sub22-galerias \
  :refs/heads/claude/sub23-mil-en-juego \
  :refs/heads/claude/sub24-vida-en-juego \
  :refs/heads/claude/sub25-civiles-en-juego \
  :refs/heads/claude/sub26-validacion-bestiario \
  :refs/heads/claude/sub27-reserva-de-soldados \
  :refs/heads/claude/sub28-segundo-juez \
  :refs/heads/claude/sub29-basura-cero \
  :refs/heads/claude/sub30-caido-todos \
  :refs/heads/claude/sub34-rojas \
  :refs/heads/claude/sub35-techos \
  :refs/heads/claude/sub36-agarre \
  :refs/heads/claude/sub37-sonido \
  :refs/heads/claude/sub38-tactil \
  :refs/heads/claude/sub39-menus \
  :refs/heads/claude/sub40-menu \
  :refs/heads/claude/sub41-carga \
  :refs/heads/claude/sub42-pausa \
  :refs/heads/claude/sub43-metricas \
  :refs/heads/claude/unificacion-opus \
  :refs/heads/claude/vida-animales \
  :refs/heads/claude/vida-civiles \
  :refs/heads/claude/vida-zombis
```

| Rama | Commit | Último commit |
|---|---|---|
| `claude/errores-en-logs` | `93fd0adb8` | 2026-12-28 |
| `claude/mil-geo` | `25e52fd85` | 2026-12-27 |
| `claude/mil-prefabs` | `85005739f` | 2026-12-27 |
| `claude/mil-vfx` | `4f3991245` | 2026-12-27 |
| `claude/online-coop` | `843d8d11d` | 2026-12-28 |
| `claude/opus-trabajo` | `2f90b1e82` | 2026-12-30 |
| `claude/rojas-conocidas` | `ff1b34ccf` | 2026-12-28 |
| `claude/sub01-goap-modos` | `63b1332e5` | 2026-12-28 |
| `claude/sub02-dda-modos` | `f109a835d` | 2026-12-29 |
| `claude/sub03-red-zombis` | `2d7d2161f` | 2026-12-27 |
| `claude/sub04-menus-ui` | `36100c892` | 2026-12-27 |
| `claude/sub05-audio` | `3594e8cbe` | 2026-12-27 |
| `claude/sub06-rendimiento` | `f3825db6c` | 2026-12-29 |
| `claude/sub07-tutoriales` | `1cdfc600a` | 2026-12-27 |
| `claude/sub08-suite-verde` | `fd705fefb` | 2026-12-28 |
| `claude/sub09-auditorias` | `886691cb7` | 2026-12-30 |
| `claude/sub10-pulido-niveles` | `1b1ca2f51` | 2026-12-28 |
| `claude/sub11-moba` | `fc105fdf5` | 2026-12-27 |
| `claude/sub12-clima` | `e0a81752b` | 2026-12-28 |
| `claude/sub13-bandera` | `6c67a2d48` | 2026-12-28 |
| `claude/sub14-bestiario` | `be3a8816d` | 2026-12-28 |
| `claude/sub15-rts` | `d30548f7e` | 2026-12-28 |
| `claude/sub16-vehiculos` | `61e58120f` | 2026-12-28 |
| `claude/sub17-historia` | `e129c00c9` | 2026-12-28 |
| `claude/sub18-vfx` | `7c2259d76` | 2026-12-28 |
| `claude/sub19-zombis` | `2b2d9144a` | 2026-12-27 |
| `claude/sub20-operacion-dominio` | `7a511cfe4` | 2026-12-28 |
| `claude/sub22-galerias` | `d5e523288` | 2026-12-28 |
| `claude/sub23-mil-en-juego` | `6e6b4755b` | 2026-12-28 |
| `claude/sub24-vida-en-juego` | `8e4a0c555` | 2026-12-28 |
| `claude/sub25-civiles-en-juego` | `be741144c` | 2026-12-29 |
| `claude/sub26-validacion-bestiario` | `c9c512fdb` | 2026-12-28 |
| `claude/sub27-reserva-de-soldados` | `0d59c4746` | 2026-12-29 |
| `claude/sub28-segundo-juez` | `d43b1b9db` | 2026-12-28 |
| `claude/sub29-basura-cero` | `538b59779` | 2026-12-28 |
| `claude/sub30-caido-todos` | `274f30374` | 2026-12-29 |
| `claude/sub34-rojas` | `6ff433d46` | 2026-12-30 |
| `claude/sub35-techos` | `d8d66e606` | 2026-12-31 |
| `claude/sub36-agarre` | `87f729dc3` | 2026-12-31 |
| `claude/sub37-sonido` | `6d91bf16d` | 2026-12-31 |
| `claude/sub38-tactil` | `8decc095d` | 2026-12-31 |
| `claude/sub39-menus` | `e4ac44a97` | 2026-12-31 |
| `claude/sub40-menu` | `eba508834` | 2026-12-31 |
| `claude/sub41-carga` | `5cceb93af` | 2026-12-31 |
| `claude/sub42-pausa` | `5f1609ee4` | 2026-12-31 |
| `claude/sub43-metricas` | `4a2528bee` | 2026-12-31 |
| `claude/unificacion-opus` | `2f90b1e82` | 2026-12-30 |
| `claude/vida-animales` | `10973150f` | 2026-12-27 |
| `claude/vida-civiles` | `20dbd53d2` | 2026-12-28 |
| `claude/vida-zombis` | `477da01ad` | 2026-12-27 |

## 2. Ramas con commits propios (9)

| Rama | Commits propios | Qué contienen | Qué hacer |
|---|---|---|---|
| `claude/coord-total` | 1 | Informe final de la fase 3, `linea_base.tsv` (765 comprobaciones), `tipos_jugados.tsv` y capturas. Solo documentos. | **Rescatar** (se une sin conflictos). |
| `main` | 3 | Ver §3. | **Rescatar** el hook de itch.io. |
| `claude/sub31-soldados-50` | 3 | `GrabadorTipos.cs` mejorado (plano cercano de cada uno de los 50 tipos, sin interfaz; repone al que cae), informe final, mediciones de rendimiento y `Video/tipos.mp4`. La rama de trabajo tiene la versión anterior del grabador. | Rescatar si querés ese clip o el informe (se une sin conflictos). |
| `claude/video-final` | 42 | Video final v1 a v9 con sus índices y logs (`Video/final/`), clips que no están en la rama de trabajo (`u_*`, `libreta_*`, `vida_*`, etc.), versiones distintas de otros, y `Builds/web/sp_web.zip` (build web de la fase 3, 189 MB). | **Archivar**: es el único lugar con los videos montados. No conviene unirla. |
| `claude/vida-soldados` | 36 | Sistema `Vida/Soldados` completo (60 tipos, 59 verificados): conductas, esqueletos, proporciones, poses, modelos de arma y banco de pruebas. A la rama de trabajo entraron adaptados 50 (`Docs/FASE_TOTAL/sub/sub31.md`); el resto se dejó a propósito. | **Archivar** por si se quieren los cuerpos propios o los 10 tipos que faltan. No unir: choca con lo integrado. |
| `claude/fervent-thompson-zjhxw3` | 9 | `Docs/Marketing_Final/` (100 propuestas, kit de tienda y Steam, tráiler general y uno por modo) y su generador en `Tools/Marketing/`. Su último commit (CI local) ya está en la rama de trabajo por otro camino. La rama de trabajo tiene un kit distinto en `Marketing/`. | **Archivar** si alguna pieza te sirve; si no, borrar. |
| `claude/sub21-video` | 10 | Primer grabador y pilotos (`Piloto*.cs`, `grabar_todo.sh`, `COMO_GRABAR.md`). La rama de trabajo tiene su propio conjunto de grabadores en `Assets/ZzGrabador/`. | Nada que rescatar. |
| `claude/sub32-operacion` | 2 (1 es un merge) | Nota de una corrida de campaña: 11 de 12, Dominio perdido en 6 de 6 intentos, sin saber si es azar o regresión. Después se registró 12 de 12 en la rama de trabajo. | Nada que rescatar. |
| `claude/sub33-salnegra5` | 2 (1 es un merge) | 12 líneas de mediciones en `sub33.md`. | Nada que rescatar. |

### Rescate

En la rama de trabajo, con el árbol limpio:

```bash
git merge origin/claude/coord-total
git merge origin/main
git merge origin/claude/sub31-soldados-50   # opcional
```

Cada unión se probó por separado y sin conflictos (no se compiló el resultado).

### Archivar sin dejar ramas

Una etiqueta conserva los commits y no cuenta como rama:

```bash
git fetch origin
for r in video-final vida-soldados fervent-thompson-zjhxw3; do
  git tag "archivo/$r" "origin/claude/$r"
done
git push origin archivo/video-final archivo/vida-soldados archivo/fervent-thompson-zjhxw3
```

Los videos y el zip están en LFS: antes de borrar, comprobar que las etiquetas quedaron en GitHub.

### Borrar el resto (después del rescate y del archivo)

```bash
git push origin --delete claude/coord-total claude/sub31-soldados-50 claude/video-final \
  claude/vida-soldados claude/fervent-thompson-zjhxw3 claude/sub21-video \
  claude/sub32-operacion claude/sub33-salnegra5
```

Para terminar con una sola rama: unir `claude/limpieza` a la rama de trabajo, avanzar `main` hasta ella
y borrar `claude/limpieza` y `claude/eloquent-lamport-jxgv5x`. `main` es la rama por defecto y no se borra.

## 3. Los 3 commits de `main` que la rama de trabajo no tiene

1. `16cdefa8d` — CI local en lugar de GitHub Actions y regeneración de `Docs/INDICE_IA`. `Tools/Ci/ci_local.py`
   ya está en la rama de trabajo.
2. `6ac12db55` — merge que trae a `main` el trabajo de `coord-total`.
3. `3b7929836` — **publicar en itch.io al pushear `main`**: agrega `.githooks/pre-push` y `Tools/publicar_itch.py`.

Cómo se comporta el hook:

- Solo corre si se activa en esa máquina (copiándolo a `.git/hooks/pre-push` o con `git config core.hooksPath .githooks`).
- Al pushear `main` sube con butler lo que haya en `Builds/WebGL` a `mmojoaco/strategicpoint:html5`. No compila:
  puede publicar una compilación que no corresponde al commit que se pushea.
- Si falla, el push sigue igual.
- Con `core.hooksPath .githooks` dejan de correr los otros hooks de LFS de `.git/hooks` (post-checkout,
  post-commit, post-merge). Copiar solo `pre-push` lo evita.

**Cuidado:** en una máquina con el hook activo, avanzar `main` publica el juego.

## 4. Raíz del repositorio

### Quitado en `claude/limpieza`

Buscado con `git grep`: ningún código ni script usa estos archivos. Siguen en el historial.

| Archivo | Por qué sobra |
|---|---|
| `My project.rar` | Copia comprimida de 2,1 GB (LFS). Solo lo nombran documentos y exclusiones de descarga (`rendimiento.py`, encargos). |
| `err.txt`, `Tools_placeholder` | Vacíos. |
| `gen_jsx.py`, `gen_jsx_colors.py`, `gen_jsx_combined.py` | Generadores de scripts de Photoshop con rutas fijas de una PC. |
| `script.jsx`, `script_colors.jsx`, `script_combined.jsx` | Salida de los anteriores. |
| `process_trimsheet.py` | Utilidad de una sola vez, con ruta fija. |
| `test-results.xml` | Resultado de septiembre con 0 pruebas. |

Quitar el `.rar` evita bajarlo en clones nuevos, pero **no libera** espacio de LFS en GitHub (haría falta
reescribir la historia, que no se hizo). Si es tu única copia de algo, recuperarlo con
`git checkout 758036d0d -- "My project.rar" && git lfs pull -I "My project.rar"`.

### Dudoso: queda, a decidir

| Qué | Duda |
|---|---|
| `Revision_17_puntos.pdf` | Nadie lo referencia; es un informe (se podría mover a `Docs/`). |
| `UX_BACKLOG.md`, `UX_BACKLOG.csv`, `UX_BACKLOG_DETALLADO.csv` | Backlog marcado como implementado; sin referencias. |
| `plan_correccion_bugs_strategic_point.md` | Lo cita `Docs/RONDA_10_BUGS.md`. |
| `Registros/` (264 MB, 7.111 archivos) | Logs y capturas, pero el código lo nombra. |
| `Capturas_Operacion/`, `Informes/`, `Mapas_RTS/` | El código o sus generadores los nombran. |
| `.vsconfig` | Configuración de Visual Studio: conviene dejarlo. |

`Assets/ARTS` no se toca: el README dice que los fuentes de arte están a propósito.
