# Fase 8: 30 cambios para bajar el peso de la versión web

Punto de partida: final de la fase 7 (build `e1367ee4c`). MB = 1.000.000 de bytes de lo que baja el jugador.
«Arranque» = lo que baja hasta el menú. «Total» = la carpeta entera. «Menú» = segundos a 20 Mbps (`Tools/Fase7/medir_arranque.js`).
Cada cambio se arma y se mide solo, encima de los anteriores que quedaron. Si algo se ve distinto o rompe una prueba, se saca.

| # | Cambio | Total | Arranque | Menú (s) | Quedó | Por qué |
|---|---|---|---|---|---|---|
| 0 | Punto de partida (código de la fase 8) | 139,4 | 43,8 | 23,4 | sí | |
| 1 | Sacar Visual Scripting | 139,4 | 43,8 | 22,8 | no | Unity ya lo recortaba entero |
| 2 | Sonidos de partida en un archivo aparte | 139,4 | 36,3 | 21,1 | sí | bajan con el menú a la vista |
| 3 | Efectos (sombreadores, mallas, sonidos) con los niveles | 140,1 | 31,2 | 18,8 | sí | el total sube 0,7: algo quedó repetido |
| 4 | Granos de película de URP vacíos | 140,1 | 31,2 | 18,1 | no | URP vuelve a llenar los huecos; se corrige en el 11 |
| 5 | Paquetes sin descripción de tipos | 140,0 | 31,2 | 18,5 | sí | 0,1 menos |
| 6 | Sacar Unity Pipeline y el compilador de C# | 140,0 | 31,2 | 18,3 | no | ya estaba recortado |
| 7 | Sacar el asistente de IA del Editor | 140,0 | 31,2 | 18,7 | no | ya estaba recortado |
| 8 | Sacar la inferencia de redes | 140,0 | 31,2 | 18,0 | no | ya estaba recortado |
| 9 | Sacar las pruebas de Collections | 140,0 | 31,2 | 18,6 | no | ya estaba recortado |
| 10 | Paquetes con LZMA | 140,0 | 31,2 | 17,8 | no | en web Unity lo ignora y usa LZ4 |
| 18 | Paquetes cerrados con gzip después del build y abiertos en la página | 125,1 | 31,2 | | sí | la Operación baja de 10,1 a 5,9; probado en la aldea y en zombis |

## De qué está hecho el arranque hoy

| Parte | MB comprimidos |
|---|---|
| Programa (`wasm`) | 18,2 |
| Sonidos dentro del arranque (300 y pico; el menú usa menos de 20) | 12,7 |
| Imágenes, sombreadores y datos (`data.unity3d`) | 8,2 |
| Nombres de clases y funciones (`global-metadata`) | 4,6 |

## Candidatos (orden de prueba)

Programa: 1 sacar Visual Scripting · 2 sacar los paquetes de IA del editor (asistente, rastreo) · 3 sacar la inferencia (Sentis) ·
4 sacar Unity Pipeline y el compilador de C# que trae adentro · 5 sacar las pruebas de Collections · 6 recorte de código alto ·
7 compilar para tamaño en disco · 8 sin ubicación de errores en il2cpp · 9 módulos del motor que no se usan ·
10 instrucciones nuevas de WebAssembly · 11 compresión máxima de los mismos archivos · 12 Brotli, si itch lo sirve bien.

Datos del arranque: 13 sonidos de partida a un archivo aparte · 14 sonidos de efectos a un archivo aparte · 15 música del menú ·
16 logo de Unity · 17 granos de película de URP (10 imágenes que nadie usa) · 18 tablas de SMAA · 19 fondos del menú comprimidos ·
20 mapas de la pantalla de carga con su nivel · 21 iconos de armas comprimidos · 22 atlas de arte fuera del arranque ·
23 sombreadores de efectos fuera del arranque · 24 letras: solo los caracteres que se usan · 25 cielo de fábrica del motor.

Archivos de niveles: 26 descripción de tipos afuera de los paquetes · 27 cielo de fábrica repetido en 25 niveles ·
28 mallas de paisaje comprimidas · 29 cielo nocturno comprimido · 30 minimapas · 31 voces en mono y calidad justa · 32 música de niveles.
