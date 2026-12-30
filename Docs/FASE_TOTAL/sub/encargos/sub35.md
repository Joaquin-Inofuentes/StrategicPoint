Sos la sesión hija sub35 del proyecto Unity StrategicPoint. Fase 2 del pedido del usuario. Hablá en español.

TU ENCARGO (rama: claude/sub35-techos; límite 03:30 UTC del 31/12): TECHOS E INTERIORES.
Pedido textual del usuario (resumido por la sesión principal): "si el jugador está dentro de una casa o lugar, ocultar el techo (y lo que tape la cámara) y que se vea bien. Revisar TODOS los interiores de todos los mapas." Su captura muestra la cámara mirando desde arriba el techo de la "Casa de los Arce" (zombis, capítulo 1 "Turno de noche" = Sal Negra, `piloto.sh z1`): el soldado está adentro y no se lo ve.
Qué tiene que quedar:
1. UN solo sistema (modelo/vista/controlador, el mismo en todos los modos) que, cuando el soldado que maneja el jugador está bajo techo o algo sólido tapa la línea cámara→soldado, oculte o atenúe ESO (techo, piso de arriba, paredes del lado de la cámara) y lo restituya al salir. Sin parpadeos al cruzar una puerta, sin dejar cosas ocultas al cambiar de soldado, morir o cambiar de escena, y sin apagar colisiones (las balas y la navegación no cambian). Antes de escribirlo buscá lo que ya exista (Operación tiene mansión con pisos y cámara; puede haber algo como ocultar pisos o recortes): extendé o reemplazá, no dupliques.
2. Inventario de TODOS los interiores: recorré todas las escenas del juego (campaña n1..n5 y tutorial, Operación, Sal Negra z1..z7, arenas de olas, Horda, Dominio, bandera, RTS, vehículos, catástrofes) y listá cada lugar techado con su estado: "se veía mal → ahora bien (captura)", "ya se veía bien", o "no se pudo comprobar (por qué)". Tabla en tu informe.
3. Prueba de coherencia que falle si un techo registrado no se oculta con el soldado adentro, y otra que compruebe que al salir todo vuelve a verse y que nada queda sin collider.
4. Rendimiento: nada de búsquedas globales ni asignaciones por cuadro (hay pruebas TOT-REN de basura por cuadro con tope 0 B).
No toques: el agarre de zombis y la interfaz de escape (sub36), audio (sub37), menús/pantalla inicial y controles táctiles (otra tanda).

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
