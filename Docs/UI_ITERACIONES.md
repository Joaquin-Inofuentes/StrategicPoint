# Iteraciones de UI/UX

Metodo: capturas reproducibles (SP.EditorTools.CapturasDeUiCompletas). Verificacion por tandas sobre capturas.

| # | Que se vio | Que se cambio |
|---|---|---|
| 1 | Todo el texto chico usaba Stardos Stencil: cortes de plantilla y remates que se empastan a 10-14 px | Barlow Condensed SemiBold (OFL) para textos; Black Ops One queda para titulos |
| 2 | Los botones solo crecian al pasar el mouse: sin estado apretado ni foco de teclado/mando | Marco dorado en hover y seleccion, hundido al apretar (en el punto unico ButtonSfx) |
| 3 | En 2560x1080 el consejo del menu quedaba tapado por los botones y en la pausa VOLVER de Controles se cortaba abajo | Lienzos en modo Expand: nunca miden menos que la resolucion de referencia |
| 4 | Cinco botones iguales de colores distintos: no se veia cual era la accion principal; Tutorial completo minusculo y ayuda de 13 px | Una sola accion primaria (verde, mas grande), resto neutros, Salir apagado, Tutorial completo de tamano normal, textos de apoyo mas grandes |
| 5 | Salir/Cancelar del mismo peso, texto generico, y ningun boton elegido al abrir un menu (teclado/mando sin punto de partida) | Pregunta con consecuencia, botones con verbo (Seguir jugando / Volver al menu), destructivo en rojo, foco en la opcion segura y en la accion principal de cada submenu |
| 6 | Tarjetas de 240x130 en medio de una pantalla vacia, con descripciones de 9-11 px | Tarjetas 430x180 que llenan el ancho, nombre 32 y descripcion 18, botones de pie mas grandes |
| 7 | Bloqueado = solo texto gris al 45 % (ilegible) y no se sabia que habia una segunda pagina | Candado, condicion de desbloqueo con contraste suficiente y 'Pagina 1 de 2'; el popup ya no puede mostrar 'Gana el (vacio)' |
| 8 | Las cifras de vida/daño (lo unico que distingue las tres) en 11 px y apretadas | Tarjetas mas grandes, cifras a 17, seleccionada con marco dorado (no solo blanco) |
| 9 | Tres botones azules identicos a Empezar en jerarquia, sin indicar que al tocarlos cambian | Opciones neutras con '>' y explicacion; Empezar verde y mas grande |
| 10 | La carga no decia que nivel entra; barra fina y leyenda chica | Titulo del nivel, barra de 24 con esquinas, porcentaje 24, objetivo a 18 |
| 11 | Titulo y detalle del objetivo a ~10 px reales, esquina cortada sin placa clara | Placa redondeada mas opaca, escala 0,9 (antes 0,72), titulo 17 y detalle 19, barra de 8 |
| 12 | En la Operacion el objetivo iba a 10-11 px en una placa de 2 renglones apretados | Placa redondeada mas alta, titulo 17, detalle 18 (minimo 13), escala 0,9 |
| 13 | La vida de cada aliado (dato de combate) era un 12 px; 'CAIDO' en gris casi invisible | Vida a 18 px, CAIDO con contraste |
| 14 | Marco blanco muy pesado, mas llamativo que el propio mapa | Marco oscuro (mismo color de placa del HUD) |
| 15 | Al abrir ya se veia: etiquetas de 18 escaladas a ~14 px y la nota del mando ilegible (12) | Etiquetas 20, valores 19, nota del mando 16, botones hasta 20 |
| 16 | Pausa y ajustes flotaban sobre el HUD y el mundo sin separacion | Velo oscuro que atenua y bloquea clics mientras hay pausa o ajustes |
| 17 | Descripciones a 16 y teclas reasignables a 14 (hasta 9) en el panel | Descripciones 19; reasignacion 17 con minimo 12 |
| 18 | Fichas de 40x32, 'C*' criptico, duenio solo por color, puntajes a 14 | Fichas de 48x40 con 'C x2', cuadrado propio / rombo enemigo, VOS / ENEMIGO escritos, reloj 20 |
| 19 | El dato que decide las compras iba a 13 px en una tira fina; los avisos sin contorno sobre el mundo | Creditos a 19 en placa propia, avisos a 21 con contorno |
| 20 | Tienda de 420x280 con 'NOMBRE  COSTO' pegado a 12 px; lo comprable casi no se distinguia | Panel 600x368, filas de 40 con nombre a 17, precio dorado a la derecha, fondo distinto para lo no comprable |
| 21 | Lo no comprable solo se veia gris, sin motivo | Cada fila dice DISPONIBLE, FALTAN N CREDITOS, CAPTURA UNA BANDERA o el tope alcanzado |
| 22 | No se veia a donde iban las compras salvo por un renglon; sin forma de cerrar con el raton dentro del panel | Destino elegido en verde, frase clara y boton X |
| 23 | No se sabia que hace cada compra ni cuanta tropa cabia | Linea de descripcion del articulo elegido y contador de tropa y vehiculos |
| 24 | Botones de 124x26 a 12 px, la tienda se confundia con una orden mas | Botones mas grandes a 16, titulo ORDENES y TIENDA como accion principal |
| 25 | Tres renglones iguales a 28 sin jerarquia ni indicar cual puntaje es cual | Titulo grande, motivo secundario y VOS / ENEMIGO en el marcador |
| 26 | 'Pagina 1 de 2' pisaba las tarjetas; ACEPTAR chico | Encabezado separado; boton ENTENDIDO de 180x44 |
| 27 | Las capturas antes y despues mostraban el menu: el controlador de ajustes se muda a su propio canvas y el boton lo seguia buscando como hijo | El menu usa PauseController.Activo; el panel de ajustes vuelve a abrirse |
| 28 | Pantalla entera verde o roja pura: cansaba y las cifras perdian contraste | Mismo tono oscurecido (tope 0,28) |
| 29 | Briefing con 3 renglones de ~13-17 px reales y pisando el panel del tutorial; panel de pasos con 12-15 px | Briefing 30/23 (corrido a la izquierda en el tutorial); panel del tutorial escalado 1,2 |
| 30 | Al agrandar la tienda, sus bordes pisaban la tercera tarjeta de escuadra y el panel del arma | Tienda al 92 %, queda entre ambos |

La verificacion por capturas se hizo por tandas (no una recaptura por iteracion). Las iteraciones 26, 27 y 30 corrigen defectos hallados al recapturar. Los numeros no siguen el orden exacto de los commits.
