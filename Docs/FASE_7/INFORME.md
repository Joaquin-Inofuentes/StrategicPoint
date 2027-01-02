# Fase 7: peso y arranque de la versión web

Medido con `Tools/Fase7/medir_arranque.js` (Chromium sin ventana, red simulada de 20 Mbps, 40 ms). "Antes" es itch #3022341.

| Versión | Hasta el menú | Datos | Código (wasm) | Segundos al menú | Memoria en el menú |
|---|---|---|---|---|---|
| Antes (fase 6, publicada) | 217,9 MB | 198,7 | 19,0 | 99,1 | 383 MB |
| Paso 1: sombreadores | 119,1 MB | 100,0 | 19,0 | 55,1 | 307 MB |
| Paso 3: niveles, voces y música aparte | 50,1 MB | 30,9 | 19,1 | 25,5 | 307 MB |
| Pasos 3 y 5: soldados y piezas aparte, recorte de código | 42,7 MB | 24,3 | 18,2 | 22,2 | 307 MB |
| Final | pendiente | | | | |

## Qué se hizo
1. `Editor/SombreadoresEnWeb`: la web lleva solo las variantes que puede pedir. De 154 MB a 1,6 MB. Afuera: calidad PC (`BuildWeb.SacarCalidadDePc`),
   GPU Resident Drawer, sombras de luces chicas, cookies, capas de luz, sondas de reflejo, inferencia. En `Mobile_RPAsset` esas funciones van apagadas.
2. Brotli: medido sobre los archivos, ahorra 3,1 MB de 42,7 (2,4 en wasm). Sin soporte comprobado en itch se descomprime por programa: no se usó.
   Queda `-brotli` en `BuildWeb` para probarlo.
3. `Editor/PaquetesEnWeb` y `Core/Paquetes/PaquetesWeb`: cada nivel es un archivo; voces, música, historia, ayudas y lo compartido, otros.
   Los de sonido y el compartido empiezan a bajar con el menú a la vista. La pantalla de carga espera los del nivel (70 % de la barra es bajar).
4. Recorte medio de código con `Assets/_Project/link.xml` (lo nuestro y la red quedan enteros).

## Para no romperlo
- Un recurso que viaja aparte se pide solo por `RecursosCache` (prueba WEB-PAQUETES-PUERTA).
- El build con paquetes pone a mano en `GraphicsSettings`: niebla lineal y exp2, luz horneada y **todas** las variantes por lotes. Sin estas últimas el
  terreno no se dibuja (pasó: suelo invisible en Campaña 1, Dominio y Bruma).
- `-entero` arma el build viejo, todo en un archivo, para comparar.
- Recorrido de fotos: `Tools/Fase7/recorrer_modos.js` con `modos.txt`, `modos2.txt` y `modos3.txt` (este con `DESBLOQUEAR=1`).
- Coherencia con los audios importados para WebGL da 3 rojas falsas: correrla en plataforma Linux.

## Agregados
- Tutorial corto de RTS (`Rts/Tutorial`): seleccionar, mover, atacar. Primero en la lista de mapas.
- Catástrofes: saqueadores y fusil con los modelos del juego (`Ambiente/Demo/AspectoDeAmbiente`).
- Humo y quemaduras sin cuadrados negros (`_DstBlendAlpha` en `ParticleMaterialFactory`): error anterior a esta fase.
- Video del tutorial: `GrabarTutorialRts` + `Tools/Linux/montar_tutorial_rts.sh`.
