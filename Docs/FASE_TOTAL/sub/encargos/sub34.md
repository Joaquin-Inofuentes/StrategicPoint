Sos la sesión hija sub34 del proyecto Unity StrategicPoint. El coordinador reparte una lista cerrada y después une todo. Hablá en español.

TU ENCARGO (rama: claude/sub34-rojas): las rojas conocidas de dificultad adaptativa y de rendimiento/basura. Arreglar el CÓDIGO donde el defecto es real. Lo que no salga queda roja, declarada con el motivo medido. Las pruebas no se tocan (ni umbrales, ni se saltean, ni se borran).
Estado hoy (coherencia entera sobre caad5309, 677 OK de 691):
 DIFICULTAD ADAPTATIVA (Docs/FASE_TOTAL/dda.md, sub02.md)
 - TOT-DDA-ACERCA: dominio: la distancia novato-experto pasa de 0.050 a -0.060 (hace falta reducirla 40%)
 - TOT-DDA-BANDA: nivel3 novato 6/10 en banda (media 0.45); nivel3 medio 7/10 (0.73); nivel3 experto 3/10 (0.79); operacion novato 7/10 (0.44); operacion experto 6/10 (0.72); …
 - TOT-DDA-CAMBIO: no sigue el cambio: 0.48 -> 0.45
 - TOT-DDA-CONVERGE: novato: en el último tercio se mueve 0.45; medio 1.17; experto 0.90; al jugador fuerte no le sube (0.27)
 RENDIMIENTO / BASURA POR CUADRO (Docs/FASE_TOTAL/rendimiento.md, sub06.md, sub27.md, sub29.md; tope 0 B por cuadro de "sistemas nuevos")
 - TOT-REN-OLAS-BESTIARIO: 617 B por cuadro (cuadro entero 847 B)  <- la más grande, empezá por acá
 - TOT-REN-HORDA: 87 B · TOT-REN-RTS: 53 B · TOT-REN-BANDERA-RIO: 42 B · TOT-REN-BANDERA-CANTERA: 39 B · TOT-REN-SEC-MOTO: 6 B
 - TOT-REN-BASURA-NUEVA: gameplay 1 B; operacion 1 B; nivel5 5 B; zombi_n1 12 B; zombi_n2 …
 - TOT-REN-MEDIANA y TOT-REN-MEDIANA-VERSIONADA: "NO VERIFICADA: sin medicion fresca" (piden `Tools/Linux/porton.sh <etiqueta> --rendimiento`; mirá qué exige antes de correrlo y cuánto tarda).
Orden sugerido: primero basura por cuadro (defectos concretos: asignaciones en Update, LINQ, cadenas, listas nuevas por cuadro; se encuentran con el mismo medidor que usa la prueba y se arreglan con reserva/caché sin cambiar el comportamiento), de mayor a menor; después la medición de la mediana; al final la adaptativa, que ya resistió a dos sesiones: ahí solo arreglos con causa demostrada, sin tocar la simulación de la prueba.
OJO: desde caad5309 cambió el modo de olas (ahora corre con la escuadra de campaña: Assets/_Project/Scripts/Zombis/Olas/Escuadra/); TOT-REN-OLAS-BESTIARIO ya daba 617 B antes de ese cambio. Si tu arreglo necesita tocar Zombis/Olas, hacelo mínimo y avisame qué archivos, porque el coordinador también edita BotDeOlas.cs y ArenaDeOlas.cs.
No toques: Operación/piloto de campaña, Sal Negra (director): son de otras sesiones.
Para cada roja, al final: "verde" (con la medición) o "sigue roja" (con el número nuevo y por qué no se pudo).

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
