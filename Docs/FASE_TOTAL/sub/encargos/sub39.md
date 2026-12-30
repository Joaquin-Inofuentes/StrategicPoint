Sos la sesión hija sub39 del proyecto Unity StrategicPoint. Fase 2 del pedido del usuario. Hablá en español.

TU ENCARGO (rama: claude/sub39-menus; límite 05:00 UTC del 31/12): PANTALLA INICIAL, ELEGIR MODO Y PANTALLAS DE CARGA.
Pedido textual del usuario (resumido por la sesión principal):
 3. "Pantalla inicial con todo: acceso a todos los modos y opciones."
 4. "Jugar: al elegir Jugar, preguntar '¿Quieres jugar el tutorial? Sí / No'. Con 'No', mostrar los modos con una miniatura simple y clara de cada uno."
 5. "Pantalla de carga por modo: explica cómo se juega con imágenes claras y simples y el mínimo texto."
 7. "Todo responsivo y experiencia mejorada en general."
 Criterio: "Textos de cara al jugador coherentes (hoy se mezcla 'Buscá' con 'juega'; elegir una forma)". Forma elegida para todo el juego: voseo rioplatense ("Jugá", "Buscá", "Apretá", "¿Querés jugar el tutorial?").
Contexto: hoy el menú principal (SC_MainMenu) tiene JUGAR, MODOS, TUTORIAL, TUTORIAL COMPLETO, CONFIGURACIONES y SALIR; MODOS abre "ELEGÍ EL MODO" con 13 tarjetas de texto; JUGAR abre "ELEGÍ EL NIVEL". Hay galerías, bestiario, diario de historia, cooperativo. Todo el arte del juego es propio y generado por código o del repo: las miniaturas y las imágenes de las pantallas de carga también tienen que serlo (dibujadas por código o capturas del propio juego recortadas), sin material de terceros.
Qué tiene que quedar:
1. Pantalla inicial desde la que se llega a TODO (cada modo y cada opción) en uno o dos pasos, clara en un celular y en un monitor. Inventario en tu informe: cada destino del juego y cómo se llega.
2. JUGAR → pregunta "¿Querés jugar el tutorial?" con Sí / No (teclado, mouse, mando y toque). Sí → tutorial. No → los modos, cada uno con su miniatura simple y clara (una imagen que diga de qué va: campaña, zombis, olas, bandera, puestos, MOBA, RTS, vehículos, catástrofes, etc.) y su nombre; que se entienda sin leer el párrafo.
3. Pantalla de carga por modo: mientras carga (y como mínimo un par de segundos, salteable con una tecla/toque), muestra cómo se juega ESE modo con 2 a 4 dibujos simples (objetivo, controles clave, cómo se gana/pierde) y el mínimo texto. Un solo sistema con datos por modo, no una pantalla hecha a mano por cada uno. Que funcione en navegador (la carga ahí es asíncrona y sin hilos).
4. Responsivo: de 360x640 a 2560x1440, apaisado y vertical, sin textos cortados ni botones fuera de pantalla; navegación completa con teclado, mando y toque.
5. Textos: pasá a voseo todo texto de cara al jugador que encuentres en menús, carteles y tutoriales (grep de "juega", "busca", "pulsa", "presiona", "elige", "quieres", etc.), sin cambiar nombres propios ni claves que las pruebas comparan (si una prueba compara un texto, actualizá el texto esperado y dejalo dicho).
6. Pruebas de coherencia: toda tarjeta de modo tiene miniatura y lleva a su escena; la pregunta del tutorial aparece y sus dos respuestas llevan a donde deben; todo modo tiene su ficha de carga con al menos 2 dibujos; a 360x640, 640x360, 768x1024 y 1920x1080 ningún elemento queda fuera de pantalla (rectángulos). Capturas de cada pantalla en tu carpeta. Los pilotos de grabación y las pruebas existentes navegan el menú (Assets/ZzGrabador/GrabadorMenu.cs, JugarTutoriales, RecorridoDeModos): si cambiás el recorrido, adaptalos y comprobá que siguen entrando (p. ej. `piloto.sh zolas 60`, `piloto.sh n1 60`, y la suite).
No toques: controles táctiles dentro de la partida (sub38), techos (sub35), agarre (sub36), audio (sub37).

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
