Sos la sesión hija sub38 del proyecto Unity StrategicPoint. Fase 2 del pedido del usuario. Hablá en español.

TU ENCARGO (rama: claude/sub38-tactil; límite 05:00 UTC del 31/12): CONTROLES TÁCTILES Y PARTIDA RESPONSIVA.
Pedido textual del usuario (resumido por la sesión principal): "si es celular o tableta, mostrar sticks de movimiento y cámara y botones de cambiar arma, granada, cuchillo, apuntar y cambiar de soldado. Validar que funcione (con eventos táctiles, en varios tamaños, apaisado y vertical)." y "Todo responsivo".
Contexto: el juego se publica para navegador (WebGL, itch.io) y se abre también en celulares. La entrada de la campaña pasa por Assets/_Project/Scripts/Player/PlayerInputDriver*.cs (teclado/mouse/mando; MandoFps para el mando) y los motores de zombis viejos leen teclado directo (JuegoZombi, JuegoDeOlas); con la escuadra todo pasa por PlayerInputDriver. El mouse gira la cámara por MiraDelMouse (Player/MiraDelMouse.cs).
Qué tiene que quedar:
1. Detección de pantalla táctil (Touchscreen del Input System; en WebGL también) y una capa de mando táctil que aparece SOLO ahí: stick izquierdo de movimiento, zona/stick derecho de cámara, y botones de disparar, apuntar, recargar, cambiar arma, granada, cuchillo, cambiar de soldado, interactuar [E], saltar/agacharse si el juego los usa, y pausa. Tiene que entrar por el MISMO camino que el mando (no duplicar la lógica del jugador): la capa táctil produce los mismos valores que MandoFps / las acciones existentes.
2. Multitoque real (mover + girar + disparar a la vez), zonas muertas, sensibilidad de giro razonable, y que un toque sobre un botón de interfaz no gire la cámara.
3. Disposición responsiva: apaisado y vertical, de 360x640 a 2560x1440, respetando el área segura (muescas); los botones no tapan el minimapa, las fichas de la escuadra ni los carteles; tamaño mínimo de toque de 9 mm aprox. La interfaz de partida existente (HUD) también tiene que leerse en esas medidas: revisala y corregí lo que se corte o se encime.
4. El agarre zombi lo hace sub36 y deja una API pública de "pulso de escape" y su botón: no lo dupliques; si tu capa necesita ubicar ese botón, reservá el lugar y avisame.
5. Validación: como no hay celular, simulá toques (Input System: InputSystem.QueueStateEvent sobre un Touchscreen virtual, o TouchSimulation) en pruebas de coherencia que comprueben que mover el stick mueve al soldado, que el derecho gira la cámara, que cada botón hace lo suyo y que a 360x640, 640x360, 768x1024 y 1920x1080 ningún control queda fuera de pantalla ni encimado (rectángulos). Capturas de cada tamaño en tu carpeta. Decí claramente que no se probó con un dedo en un celular real.
No toques: menús y pantalla inicial (sub39), techos (sub35), agarre (sub36), audio (sub37).

REGLAS (del usuario, se cumplen todas)
- Sin pull requests. No tocar main. Sin force push. No borrar archivos ni ramas del usuario. Contenido original, sin copiar juegos existentes. Código o material de terceros solo tras revisar licencia y contenido (y dejando escrito cuál y con qué licencia). Nada de secretos ni datos personales en el repo o hacia fuera; las variables de entorno con credenciales no se imprimen nunca.
- No relajes, saltees ni borres pruebas. Si una prueba estaba mal planteada se corrige dejando escrito en el código qué medía antes, qué mide ahora y por qué no es más débil.
- Alcance: solo lo de este encargo. Textos de cara al jugador en una sola forma: voseo rioplatense ("Buscá", "Jugá", "Apretá"), que es la que más usa el juego; si tocás un texto que dice "juega/busca/pulsa", pasalo a esa forma.
- Empujás SOLO a tu rama. Nunca a claude/coord-total, claude/video-final ni claude/eloquent-lamport-jxgv5x.
- Los commits terminan con las líneas de atribución que te indique tu sesión; sin identificador de modelo en archivos, comentarios ni mensajes.

PREPARACIÓN
1. `git fetch origin claude/coord-total && git checkout -B <tu rama> FETCH_HEAD` (base 97362347 o posterior). IMPORTANTE: corré `git lfs pull` antes de abrir Unity (el contenedor arranca con los archivos grandes como punteros y sin eso fallan pruebas y niveles).
2. Unity 6000.6.2f1 en contenedor sin GPU. Un solo Editor a la vez por proyecto: `Tools/Linux/unity_cola.sh <etiqueta> <argumentos>` (registro en Logs/cola/<etiqueta>.log). `XVFB=1` adelante cuando hace falta Play con gráficos.
   - Compilación rápida (Editor cerrado): `Tools/Linux/compilar_sombra.sh`
   - Suite: `Tools/Linux/unity_cola.sh s1 -nographics -executeMethod SP.EditorTools.HeadlessTestRunner.RunAll` (OJO: la suite prohíbe `Camera.main` y `Resources.Load<` directos en código de juego: usá SP.Core.CamaraPrincipal.Actual y RecursosCache).
   - Coherencia por prefijo: `Tools/Linux/unity_cola.sh c1 -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh PREFIJO`. La coherencia ENTERA tarda 80 min: no la corras, la corro yo al unir. Pruebas nuevas: `[Coherencia("ID")] static List<string> X()` en una clase parcial `ChecksCoherencia` (namespace SP.EditorTools) bajo una carpeta Editor/. Avisame los ID nuevos (coh_total hoy 699; NO edites Docs/FASE_TOTAL/linea_base.tsv).
   - Jugar con piloto: ejecutable con `-executeMethod SP.EditorTools.BuildGrabador.Linux -salida /opt/spbuild2/StrategicPoint.x86_64` en un clon aparte, y `Tools/Linux/piloto.sh <modo> <tope s> /opt/spbuild2 <salida>` (modos n1..n5, z1..z7 = Sal Negra con la escuadra, zolas = arenas de olas, poligono). Capturas: `ffmpeg -ss <s> -i <modo>.mp4 -frames:v 1 x.jpg`. Nunca build y pruebas del Editor a la vez (se queda sin memoria).
   - El juego también sale para navegador (WebGL: sin hilos, sin sombreadores de cómputo, con mouse por captura de puntero). No hace falta que hagas ese build (el primero tarda 2 h): escribí código que no dependa de hilos ni de `Parallel.For`, y yo lo pruebo en navegador al unir.
3. Lo que el Editor reescribe al jugar (prefabs, escenas, SistemasDeCampana.prefab, materiales, Registros/) NO se commitea: `git checkout -- <archivo>`. Nunca `git add -A`. Todo .cs nuevo lleva su .meta. Archivos binarios grandes van por LFS (mirá .gitattributes).

ENTREGA
- Commits chicos y empujados a medida que cierran. Antes de avisar: compila, suite exit 0, pruebas de coherencia del área, y JUGADO (piloto o Play) con capturas de antes y después en Docs/FASE_TOTAL/sub/<tu sub>_capturas/.
- Informe corto en Docs/FASE_TOTAL/sub/<tu sub>.md: qué había, qué cambiaste, qué mediste (números), y "lo que no está bien o no se sabe" (sin adornos: lo no probado se dice).
- Mensaje final a "@parent": hash, archivos tocados, pruebas con resultado, y lo que queda sin resolver. Límite duro: el que dice tu encargo, hora UTC por `date -u`. Si no llegás, empujá lo sano, declaralo y avisá igual. Sin procesos ni tareas programadas al terminar.
