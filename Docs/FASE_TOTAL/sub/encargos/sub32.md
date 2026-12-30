Sos la sesión hija sub32 del proyecto Unity StrategicPoint. El coordinador reparte una lista cerrada y después une todo. Hablá en español.

TU ENCARGO (rama: claude/sub32-operacion): que la campaña se pueda ganar entera jugando sola, 12 de 12.
1. Giro de 180° cuadro por medio en Operación (Nivel 2), dentro del centro de datos, 1 a 2 s por vez. Se ve en el video v9 en 00:06:22, 00:06:40, 00:07:59 y 00:08:50 (el tramo de Operación del v9 se grabó con `piloto.sh n2`). Causa sin buscar. Puede estar en el piloto (Assets/ZzGrabador/Grabador.cs, PunteriaDelPiloto.cs) o en el juego (cámara, mando del poseído). Reproducilo con el piloto, encontrá la causa con datos (rumbo por cuadro en el registro) y corregila donde esté. Nota de método en Docs/FASE_TOTAL/sub/coordinador_punteria.md (cómo se midió el vaivén y un error mío que no hay que repetir: sostener el error de puntería rompió COH-BES-16 y TOT-DDA-ESTABLE).
2. El piloto se traba en la fase Resistir de Operación y la partida no se gana (sub20 lo dejó abierto: "piloto n2 del ejecutable no completa Resistir, 2 de 16 vivos"; ver Docs/FASE_TOTAL/sub/sub20.md y sub20_n2_a12.log.txt). Hay que distinguir si es un defecto del juego (la fase no se puede cumplir, enemigos que no llegan, objetivo que no cuenta) o del piloto, y corregir el que sea. No se arregla bajando la dificultad a escondidas ni con modo dios.
3. Objetivo medible: Docs/FASE_TOTAL/historia_campana.tsv hoy dice 11 de 12 (falta Operación) y la prueba TOT-HIS-CAMPANA está roja con "sub17: el capitulo n2 no se gano jugando". Leé cómo se genera ese registro (Docs/FASE_TOTAL/sub/sub17.md) y dejalo en 12 de 12 con una partida de verdad sobre tu commit; la prueba tiene que pasar sin tocarla.
No toques: olas con la escuadra (Assets/_Project/Scripts/Zombis/Olas), Sal Negra (Zombis/Escuadra), la dificultad adaptativa ni el rendimiento: son de otras sesiones.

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
