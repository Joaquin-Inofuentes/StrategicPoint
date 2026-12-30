Sos la sesión hija sub33 del proyecto Unity StrategicPoint. El coordinador reparte una lista cerrada y después une todo. Hablá en español.

TU ENCARGO (rama: claude/sub33-salnegra5): Sal Negra, capítulo 5 (GALERIA 9), no termina.
- En el video v9 (grabado con `piloto.sh z5 …` sobre 53d781bb) el capítulo 5 no termina: a los 270 s la escuadra queda sin aliados libres y la partida sigue sin victoria ni derrota hasta el tope. Los capítulos 1, 2, 3, 4, 6 y 7 sí terminan en victoria (217, 195, 177, 212, 262 y 249 s).
- Reproducilo con el piloto, mirá el estado real (quién está vivo, caído, agarrado; qué fase; qué espera el director) y encontrá por qué no se llega a ningún final. El director es Assets/_Project/Scripts/Zombis/Escuadra/SalNegraDirector.cs (DirectorDeNivelBase); la regla común de caída es "caído 10 s y después muerte" (Docs/FASE_TOTAL/sub/sub30.md).
- Resultado pedido: que el capítulo se pueda GANAR o PERDER, nunca quedar colgado. Si la escuadra entera queda fuera de combate tiene que ser derrota; si el objetivo se cumple, victoria. Y que el piloto lo termine (victoria si el nivel es justo; si pierde, que pierda de verdad y quede dicho por qué). No se arregla con modo dios ni bajando la dificultad a escondidas.
- Agregá una prueba de coherencia que hoy falle y con tu arreglo pase (el estado "nadie puede actuar" lleva a derrota), en una clase parcial de ChecksCoherencia bajo una carpeta Editor/, con atributo [Coherencia("ID")]; avisame el ID porque sube el total de la línea base (hoy coh_total 691; NO edites Docs/FASE_TOTAL/linea_base.tsv, lo ajusto yo).
- Comprobá que los otros seis capítulos siguen terminando (al menos z1 y z6 con el piloto, y las pruebas UNI-CAIDA-PLAY-SALNEGRA y las de prefijo de Sal Negra).
No toques: olas con la escuadra (Assets/_Project/Scripts/Zombis/Olas, salvo que el defecto esté en código compartido: entonces avisame antes), Operación/campaña militar, dificultad adaptativa ni rendimiento: son de otras sesiones.

REGLAS (del usuario, se cumplen todas)
- Sin pull requests. No tocar main. Sin force push. No borrar archivos ni ramas del usuario. Contenido original. Código de terceros solo tras revisar licencia y contenido. Nada de secretos ni datos personales en el repo o hacia fuera; las variables de entorno con credenciales no se imprimen nunca.
- No relajes, saltees ni borres pruebas. Si una prueba estaba mal planteada se corrige dejando escrito en el código qué medía antes, qué mide ahora y por qué no es más débil.
- Alcance cerrado: solo lo de este encargo. Sin auditorías, mejoras extra ni video.
- Empujás SOLO a tu rama (abajo). Nunca a claude/coord-total, claude/video-final ni claude/eloquent-lamport-jxgv5x.
- Los commits terminan con las líneas de atribución que te indique tu sesión; sin identificador de modelo en archivos, comentarios ni mensajes.

PREPARACIÓN
1. `git fetch origin claude/coord-total && git checkout -B <tu rama> FETCH_HEAD` (la base es 75383be8 o posterior).
2. Unity 6000.6.2f1 en contenedor sin GPU. Un solo Editor a la vez por proyecto: `Tools/Linux/unity_cola.sh <etiqueta> <argumentos>` (registro en Logs/cola/<etiqueta>.log). Con `XVFB=1` adelante cuando hace falta Play con gráficos.
   - Compilación rápida (Editor cerrado): `Tools/Linux/compilar_sombra.sh`
   - Suite: `Tools/Linux/unity_cola.sh s1 -nographics -executeMethod SP.EditorTools.HeadlessTestRunner.RunAll`
   - Coherencia por prefijo: `Tools/Linux/unity_cola.sh c1 -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh PREFIJO` (líneas `[Coherencia] OK|FALLA <ID>` en el registro). La coherencia ENTERA tarda 80 min: NO la corras, la corro yo al unir.
   - Ejecutable con piloto automático: en un clon aparte (p. ej. /opt/sp_build, `git clone` local de tu repo y `git checkout` de tu commit), `Tools/Linux/unity_cola.sh b1 -nographics -executeMethod SP.EditorTools.BuildGrabador.Linux -salida /opt/spbuild2/StrategicPoint.x86_64`; después `Tools/Linux/piloto.sh <modo> <tope en segundos> /opt/spbuild2 <carpeta de salida>` deja <modo>.mp4, <modo>.log y <modo>.player.log. Modos: n1..n5 (n2 = Operación), z1..z7 (Sal Negra), zolas. El piloto vive en Assets/ZzGrabador/. Nunca hagas build y pruebas del Editor a la vez (se queda sin memoria).
3. Los archivos que el Editor reescribe al jugar (prefabs, escenas, SistemasDeCampana.prefab, materiales, Registros/) NO se commitean: `git checkout -- <archivo>`. Nunca `git add -A`. Todo .cs nuevo lleva su .meta (lo genera Unity).

ENTREGA (límite duro: 23:30 UTC del 30/12; lo que no llegue, se declara)
- Commits chicos en tu rama, empujados a medida que cierran. Antes de avisar: compila, suite exit 0, y las pruebas de coherencia del área tocada.
- Informe corto en Docs/FASE_TOTAL/sub/<tu sub>.md: qué estaba mal y por qué, qué cambiaste, qué mediste (números), y "lo que no está bien o no se sabe".
- Un mensaje final a la sesión que te creó (send_message a "@parent"): hash, archivos tocados, pruebas corridas con su resultado, y qué queda sin resolver o sin verificar. Si a las 23:30 UTC no terminaste, empujá lo que esté sano, declaralo y avisá igual. No dejes procesos ni tareas programadas corriendo.
