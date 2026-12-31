# Pedido del usuario, fase 3 (31/12 ~01:40 Buenos Aires)

Palabras del usuario: "Está mal. Debe ser así". Reemplaza la pantalla inicial de la fase 2.

## 1. Pantalla inicial
- Solo tres botones: **JUGAR**, **CONFIGURACIONES** y **CRÉDITOS** (corrección del usuario, 31/12 ~02:15). Configuraciones
  también sigue en la pausa. El tutorial es un modo más; no hay SALIR.
- JUGAR pregunta "¿Querés jugar el tutorial?" SÍ / NO / ATRÁS. Cualquiera de las tres respuestas se **recuerda** en el
  navegador (PlayerPrefs en WebGL persiste) y no se vuelve a preguntar.
- Con NO (o ya respondido): botones con los modos de juego, todos con reacción al pasar el cursor (y al tocar).
- Al elegir un modo: **animación de logro** y después sus niveles o mapas; al elegir uno **entra directo**, sin más pantallas.
- ESC / atrás vuelve un paso. CRÉDITOS también cierra con ESC.

## 2. Pantallas de carga
- Todas con animación interactiva en 2D: un boxeador golpeando una bolsa. **Clic = puñetazo, tecla = patada**
  (táctil: izquierda puño, derecha patada). Barra de carga. Con respuesta visual y sonora. El 2D es solo para la carga.
- Duración mínima corta (~2,5 s) para que se vea, sin pedir un clic extra para entrar.
- La carga de la PÁGINA (antes de Unity) la hace la sesión principal en `Tools/Web/ajustar_web.py`; no tocarlo.

## 3. Récord
- Guardar en el navegador el puntaje máximo y en cuánto tiempo se logró, por modo/mapa, y mostrarlo al elegir.

## 4. Pausa
- ESC en partida abre el menú de pausa y **pausa de verdad**. En navegador ESC suelta el puntero y la página no recibe la
  tecla: la pausa debe abrirse también al perderse la captura del mouse. Táctil: botón PAUSA.

## 5. Transiciones
- Toda transición (menús, escenas, pausa, victoria/derrota) con fundido o postproceso y sonido.

## 6. Todo entra
- Nada recortado ni encimado en 1280x720, 960x540, 1920x1080, celular apaisado y vertical. Probarlo en cada pantalla.

## 7. Métricas (Unity Analytics)
- Usar el proyecto de Unity indicado en la sección 8.
  Usar `com.unity.services.analytics` (paquete oficial de Unity).
- Eventos: sesión (dispositivo, sistema, navegador, resolución, táctil/mouse), modo y mapa elegidos, inicio y fin de
  partida (resultado, duración, puntaje, bajas, disparos, aciertos/puntería), muertes (dónde y por qué), pausas,
  tutorial sí/no y paso alcanzado, abandono (pantalla o punto en que sale), tiempo de carga y rendimiento (FPS medio).
  El objetivo declarado: entender qué gustó, qué costó y por qué abandonan.
- Sin datos personales. Aviso breve de estadísticas anónimas y opción para apagarlas en la pausa.
- Entregar `Docs/METRICAS.md` con cada evento y sus parámetros: los eventos personalizados hay que darlos de alta en el
  panel de Unity (lo hace el usuario) o Unity los descarta. Guardar además un registro local para poder probarlos.

## Criterios
Voseo. No debilitar pruebas. Declarar lo no probado. Informar en hora de Buenos Aires.

## 8. Arquitectura de las métricas (usuario, 31/12 ~02:20)
"Hacelo limpio con un proxy, MVC, bus de eventos, así en el futuro puedo cambiarlo fácil a Cloudflare u otra nube."
- El juego **publica** eventos en un bus (`MetricasBus`); no conoce a ningún proveedor.
- Un controlador escucha el bus, arma el evento (nombre y parámetros) y lo entrega a un **proxy** `IProveedorDeMetricas`.
- El proxy aplica consentimiento, cola si no hay red y errores que nunca rompen el juego.
- Proveedores intercambiables: Unity Analytics y registro local ahora; Cloudflare u otro después, sin tocar el juego.
- Ningún `using Unity.Services.*` fuera del proveedor de Unity. Pruebas con un proveedor falso.
- El proveedor y el ID del proyecto son configuración, no código: el usuario puede usar un proyecto nuevo de Unity
  para este juego.
- **Proyecto nuevo ya creado**: "StrategicPoint", cloudProjectId a9f10910-137a-4bd4-88a4-57f296c66a44 (org mmojoaco),
  entorno `production` 03ad03ae-6345-44b0-899a-b4bcd4126e05. Analytics abre su panel. ProjectSettings ya lo apunta.
  Los eventos personalizados los da de alta la sesión principal cuando exista `Docs/METRICAS.md`.
