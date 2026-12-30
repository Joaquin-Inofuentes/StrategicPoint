# Auditoría R2 · A4 · Visual, limpieza y coherencia

Solo lectura: sin Unity, sin cambios de código, sin commit. HEAD `d38e7192`. "Visto" = está en un cuadro. "Código" = leído, no visto.

## Qué vale cada video
| Video | Build | Uso |
|---|---|---|
| `n5`, `n1`, `n2` | del 27/12 00:43 | Incluye los arreglos visuales de R1; no los commits posteriores (`3f6c1163`, `ad09d7e6`, `c291b133`, `ccd46af4`, `d38e7192`) |
| `bruma`, `dominio`, `n3`, `n4` | anterior a los arreglos visuales de R1 | Muestran "DOBLE KILL" y "GRANADA!", ya quitados. **No sirven para juzgar el estado actual** |

- `n2.mp4` no existe: se usó `n2.video.mp4` (8:20), que termina en el objetivo 5/6. No se vio el final.
- Se jugó en modo dios y con el piloto automático. Se miró un cuadro cada 5 a 30 s, más tramos densos.

## Cerrado, visto en el build nuevo
- Sin cuadrado en la mira (R1-A1), sin aura que tape la pantalla (A2), sin pixelado de combate (A7).
- Un solo cartel de bajas, en castellano (M1). Contorno violeta en enemigos de élite (M2). Minimapa con terreno.
- Luz en partida (M8), zona central, brillo medio 0-255 y parte casi negra: N1 90 y 0,4 %; N2 103 y 0 %; N5 63 y 0,8 %. Cumple la meta de media 60 y menos de 5 %.
- Gotas de lente casi siempre en el borde y lluvia más fina (M5). Siguen las estrellas y la luna llena con lluvia.

## Pendiente, por prioridad
### P0
1. **"VICTORIA" en mitad de N2** (visto 5:35 a 5:43; código). Al pasar del centro de datos al patio salen "VICTORIA · PUNTAJE 2250" y un velo dorado que sigue cuando ya empezó la pelea con el Goliat. Origen: `Lg10_VictoriaController.OnMissionCompleted` lanza el final al terminar el tramo Bosque. Arreglo: dejar solo `OnGameWon`; para el tramo alcanza el cartel LG-08, y con otro texto que "MISIÓN CUMPLIDA".
2. **Carteles encimados en N2** (visto).
   - "DEBES VOLVER A LA GUERRA · 102 m" se escribe sobre "MISIÓN CUMPLIDA": ilegibles los dos. Salta porque el objetivo nuevo nace a más de 70 m (`TickAlejamiento`), no porque el jugador se aleje. También se vio a 2 m del objetivo. Arreglo: medir contra la distancia al empezar la fase, y ocultarlo al volver bajo el umbral.
   - La barra del BLINDADO GOLIAT tapa la instrucción del objetivo durante la pelea ("esqu..."). `OperacionHud.BarraDeJefe`: 520 de ancho, a 14 del borde. Arreglo: bajarla o achicarla.

### P1
3. **Aviso de [Q] en N2** (visto): dos renglones que pisan el panel de granadas y arma; en el video queda minutos. Sale de `PlayerInputDriver.cs:1703` y `AvisoUnico` (hasta 1500 de ancho). Arreglo: tope de ancho entre paneles y quitar "[Q] mantener: radial de ordenes" tras las primeras veces. Faltan tildes: PORTÓN, ÓRDENES, VEHÍCULO.
4. **El relleno del contorno tiñe al jugador** (visto N2, 5:30 y 6:00): delante del Goliat se ve violeta, y delante de la computadora, amarillo. Causa probable: la pasada de relleno usa `ZTest Greater` y toma al jugador como algo que tapa el objetivo. Arreglo: excluir al jugador por stencil, o no rellenar vehículos ni objetos a menos de 8 m.
5. **Objetivo de N3-N5 casi ilegible** (visto N5): letra bastante más chica que en N1-N2 y placa casi invisible. `NivelHud` (letra 14/15, `PlacaSuave`) contra `OperacionHud`. Arreglo: mismo panel, letra, filete y metros en todos los niveles.
6. **Destello blanco en N5** (visto 1:20): cerca de 0,45 s; llena buena parte de la pantalla y el brillo medio pasa de 64 a 127. Hay una silueta negra adentro. **Causa no determinada**. Arreglo: identificar el emisor y limitar su brillo y tamaño en pantalla.
7. **Carteles "REANIMAR" apilados en Dominio y Bruma** (visto en build viejo; `IndicadorDeCaidos.cs` no cambió desde R1): se pisan y salen sobre la tienda y el panel del arma. Arreglo: en vista táctica, solo la cruz; texto al más cercano; ocultar con la tienda abierta.

### P2
8. **Blindado en rojo enemigo mientras Kes lo repara** (visto): el texto pide cuidarlo y el color dice enemigo. El bando cambia recién al terminar. Pasarlo a ámbar al rendirse.
9. **Losa amarilla del CENTRO en N1** (visto): ocupa el tercio inferior durante toda la resistencia, y los cráteres la rompen en pedazos. Cambiarla por un borde.
10. **Marca de baja muy grande** (visto N1): estrella roja de unos 110 px sobre 960, que tapa al blanco siguiente. Reducir a la mitad.
11. **Letra ajena en LG-08 y LG-10** (visto): letra común, y "MISIÓN CUMPLIDA" y "VICTORIA" salen juntas en N1. Usar la letra del juego y un solo cartel.
12. **Arbusto que tapa al jugador** en N1 (visto 2:22), a 15 m del helicóptero. Despejar el tramo final o desvanecer el follaje cercano.

## Sin comprobar
- Bruma, Dominio, N3 y N4 con los arreglos: perfil de día, polvo redondo, minimapa, agua.
- Los seis enemigos especiales de cerca: solo se vio su contorno. No se puede dar por cerrada su legibilidad.
- Vidrio roto y sangre: el log de N2 trae 14 errores de `_Color`; `ccd46af4` los corrige, falta verlo.

## Orden sugerido
1, 2 y 3 (N2 queda legible), luego 5, 4 y 7. Después, compilar HEAD y regrabar Bruma, Dominio, N3 y N4, con una toma de cada enemigo especial a 10, 25 y 50 m.
