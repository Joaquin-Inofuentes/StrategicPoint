# sub03 · Red simulada zombi

**Red real (Photon): SIN VERIFICAR.** No se tocó `Red/Fusion/` ni se agregaron paquetes. Lo de abajo es red simulada, más una prueba por sockets en loopback en la misma máquina.

## Qué había (relevamiento sobre 79f11d44)
- Sesión con anfitrión, salas, comandos a 30 Hz, fotos a 20 Hz y avisos/sonidos/tiros como eventos.
- Solo capítulo 1: la foto llevaba fusibles y zócalos; no conocía puzles ni puertas de 2-7, ni a Costra, Farolero o Mojón. Las olas no tenían red.
- La linterna de una persona remota no viajaba.

## Qué hay ahora
- Capítulos 2-7: etapa, punto de control, todos los puzles, puertas propias, objetos cargados y especiales (`Zombis/Red/*.Red.cs`).
- 3 arenas: olas, chapas, marea, barricadas, torreta, jefe y bestiario (`ArenaDeOlas.Red.cs`); `JuegoDeOlas` juega como anfitrión o cliente.
- Sala: botón CAMBIAR CAPITULO (capítulos 1-7 y 3 arenas).
- El daño, las apariciones y el azar siguen solo en la autoridad. `ComandoDeJugador` suma `SinLuz`.

## Pruebas (`Red/Editor/ChecksCoherencia.RedTotal.cs`, todas OK)
`-coh TOT-RED-SIMULADA`: N2…N7, OLAS y SALA. Condiciones: 80 ms ±30 con 3 % de pérdida y 200 ms ±60 con 10 %.
- Cada foto que recibe el cliente es igual byte a byte a la del anfitrión; una de cada 10 se reproduce en un mundo cliente y se comparan bytes y textos de uso de cada jugador (solo en la corrida de 80 ms).
- Determinismo: dos corridas de 80 ms dan la misma huella. A 200 ms se corre una vez.
- Capítulos completados; arenas: 5 olas con jefe. Anfitrión sube 4,8 a 9,9 KB/s; atraso máximo 2 fotos (80 ms) y 5 (200 ms).

Tras el merge de la principal (4a18fe5c, commit 193ea7a2): `TOT-RED-SIMULADA` 8/8, `COH-RED` 9/9, `COH-ZOL` 9/9, `COH-ZOM` 28/28, `COH-BES` 12/13 (`COH-BES-12`, de la línea base). `HeadlessTestRunner.RunAll`: 4 fallas de higiene, las de la línea base. La coherencia completa no se corrió entera.

El bestiario sí viaja en la foto (posición, vida, ficha, oculto/bajo tierra). ## Límites
- Dos personas = el anfitrión (manejado por el bot del nivel) y un cliente (bot). El bot del cliente mira el estado del anfitrión: la latencia afecta sus órdenes, no lo que ve.
- Ese bot no se teletransporta al trabarse y frena al llegar según la demora (`BotZombi.SinAtajos`, `Demora`). Sin frenar, el capítulo 2 no terminaba a 200 ms (oscilaba en la llave de la garita).
- Sin probar: dos máquinas distintas, internet, cinemáticas y capturas en pantalla del cliente.

## Enganches fuera de `Red/` y `Zombis/Red/` (para resolver al fusionar)
| Archivo | Cambio | Por qué |
|---|---|---|
| `Zombis/Puzles/KitDePuzles.cs`, `Campana/PuzlesDeViaYMina.cs`, `Final/PuzlesFinales.cs`, `Campana/Nivel{DePuzles,Cordon,Archivo,ViaMuerta,Galeria}.cs`, `Final/NivelCuenca.cs`, `Campana/EspecialesDeCampana.cs`, `Campana/EspecialesDeLaMina.cs`, `Final/InfectadoMojon.cs`, `Bestiario/InfectadoDeBestiario.cs`, `Olas/Defensas.cs` | palabra `partial` | serializar desde `Zombis/Red/` |
| `Zombis/NivelZombi.cs` | 2 líneas en `Paso` | linterna de la persona remota |
| `Campana/NivelDeLaLinea.cs` | 1 condición | no pisar esa linterna |
| `Final/NivelCompuertas.cs` | `partial` + 1 condición | el cliente no debe crear el Zancudo de media compuerta |
| `Zombis/Especiales.cs` | 1 línea (`DatoDeRed` del Campanero) | error real: al releerlo daba un byte más |
| `Zombis/JuegoZombi.cs` | 1 línea | mandar `SinLuz` |
| `Zombis/BotZombi.cs` | 2 campos y 4 líneas | bot remoto sin atajos |
| `Olas/ArenaDeOlas.cs` | `partial` y 3 líneas | los bots no pisan a la persona remota |
| `Olas/JuegoDeOlas.cs` | unas 35 líneas | sesión en red en la arena |

## Segunda vuelta
- **Entrar a mitad** (`TOT-RED-SIMULADA-ENTRADA`, OK): capítulos 2-7 y 3 arenas, 200 ms ±60 y 10 % de pérdida; el que llega reproduce el estado completo y termina. Ya no ve la intro (`SesionEnRed.EntroEnPartida`, 1 línea en `JuegoZombi.Start`).
- Dos textos salían distintos por el redondeo a cm de las posiciones: `NivelZombi.EnElRefugio` (decide con la posición en cm) y la distancia del cartel de `PuzleCargarDeADos.Estado` (1 línea en cada uno).
- **Peligros del bestiario** (`TOT-RED-SIMULADA-PELIGROS`, OK): el cliente ve proyectiles, marcas, fuego, charcos, minas y telas (solo dibujo; el daño sigue en la autoridad). Los proyectiles avanzan a saltos de 20 Hz, sin interpolar. Las voces del bestiario no viajan.
  Enganche en `Bestiario/Peligros.cs` (de sub14): campos `Color` e `Id` en `Peligro`, un contador y el método `Replicar`.
- **Predicción del movimiento propio** (`TOT-RED-SIMULADA-PREDICCION`, OK). La foto trae, para cada cliente, la última orden suya aplicada; el cliente parte de la posición de la foto y repite las órdenes posteriores (`JuegoEnRed.Predecir`, `SupervivienteZombi.Predecir`).
  Medido a 200 ms ±60 con 10 % de pérdida, 183 m caminados, 1700 muestras: error tras reconciliar medio 0 cm, p95 1 cm, máximo 49 cm; sin predicción, medio 144 cm, p95 283 cm, máximo 350 cm.
  Límites: solo se predice caminar (disparo, uso y recarga esperan al anfitrión). Se midió con anfitrión y cliente a 30 cuadros exactos, sin infectados y con un superviviente aparte como cliente; con cuadros desparejos el error puede ser mayor. No hay suavizado propio de la corrección (la cámara de los capítulos ya interpola; la de las arenas, no).
- **Dos procesos** (`Tools/Linux/probar_red_local.sh`, OK): `Red/TransporteLocal.cs` (`SalasLocales`, TCP en 127.0.0.1, solo sockets de .NET) y un player Linux sin gráficos; anfitrión y cliente con `-redlocal`. El bot del cliente decide mirando su propia réplica.
  Capítulos 2-7 completados y 2 olas en las 3 arenas; las fotos recibidas coinciden con las del anfitrión (0 distintas) y la réplica del cliente vuelve a dar los mismos bytes (0 distintas).
  Límites: loopback casi sin latencia ni pérdida (eso lo cubre la red simulada); no entra en la suite (hay que correr el guion; el primer build compila shaders, unos 35 min, los siguientes 1 min). El build reescribe `Assets/Settings/*.asset` y `ProjectSettings/UnityConnectSettings.asset`: devolverlos con `git checkout`.
  `TOT-RED-LOCAL-TRANSPORTE` prueba el transporte dentro del Editor.
- Tras esta vuelta: coherencia completa 274 OK y 2 fallas (`COH-AMB-06`, `COH-BES-12`, línea base); suite con las 4 de higiene de la línea base.

## Tercera vuelta (hallazgos de la auditoría)
- **Avisos del bestiario en el cliente** (`TOT-RED-BESTIAS-AVISO`): viajan amague, embestida/salto, habilidad, agarre, enterrado, oculto, velado, escudo y aturdido; el cliente dibuja el aviso y hace sonar la voz. Con un jugador remoto la autoridad estira el aviso 0,25 s (`InfectadoDeBestiario.AvisoExtraEnRed`).
  Medido (desde que el cliente ve el aviso hasta que la autoridad pega), 14 casos: a 80 ms, mínimo 0,90 s; a 200 ms, mínimo 0,77 s. La respuesta del jugador todavía tiene que viajar: el margen útil es eso menos la ida (unos 80 o 200 ms). El Anzuelo ahora también se ve apuntar. El zarpazo del salado común sigue sin verse venir en el cliente.
- **Peligros en capítulos** (`TOT-RED-SIMULADA-PELIGROS-CAP`): viajan igual que en las arenas.
- **Novedades de zombis** (`TOT-RED-SIMULADA-NUEVOS`): el remoto se limpia con [V] (2,0 s contra 6,0 s) y el cliente muestra los mismos marcadores de caídos y especiales y la misma salmuera. **Tormenta del cap. 6** (`TOT-RED-SIMULADA-TORMENTA`): la enciende el anfitrión (la preferencia del cliente se ignora en red) y el cliente la ve sin que lo empuje por su cuenta. Las piezas que vuelan no están en el mismo lugar en las dos pantallas. El empuje no se predice.
- Enganches: `Bestiario/InfectadoDeBestiario.cs` (1 línea, margen), `Bestiario/Peligros.cs` (1 línea, margen), `Bestiario/BestiarioEnCampana.cs` (numera desde 1200: chocaba con figurantes y jefe), `Zombis/Especiales.cs` (Anzuelo), `Zombis/NivelZombi.cs` (limpia peligros al preparar), `Ambiente/Peligros/{Huracan,TormentaDeCuenca}.cs` (de sub12: `partial`, no empujar sin autoridad, avisar al nivel).

## Para el usuario: probar la red real con Photon (SIN VERIFICAR)
Nunca se compiló ni se probó contra Photon. Hacelo en una **copia** del proyecto (Fusion 2.1.4 no declara soporte para Unity 6000.6). Detalle del alta en `Docs/ACTIVAR_PHOTON.md` (sus "límites" están viejos: hoy hay capítulos 1-7, arenas y predicción de movimiento).
1. Cuenta en photonengine.com → Create a new app → SDK **Fusion**, versión **2** → copiar el **App ID**.
2. Bajar `photon-fusion-2.1.4-stable-2500.unitypackage` e importarlo (Assets → Import Package → Custom Package).
3. Tools → Fusion → Fusion Hub → pegar el App ID en "Fusion App Id". Queda en `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset` (es el único archivo con el App ID; está en `.gitignore`).
4. Project Settings → Player → Scripting Define Symbols → agregar **`SP_FUSION`** → Apply.
5. Esperar la compilación. Si falla, lo más probable es `Assets/_Project/Scripts/Red/Fusion/TransporteFusion.cs` (es el único archivo a tocar): copiar el error completo.
6. Primera prueba, en una sola PC con dos procesos (Linux): `RED_EXTRA=-redphoton Tools/Linux/probar_red_local.sh 2 101`. Espera dos líneas `OK` con `distintas entre procesos 0`. Si el build no encuentra Photon o no conecta, los registros quedan en `Logs/redlocal/<partida>/`.
7. Segunda prueba, dos PC: File → Build Profiles → Build; en las dos, SAL NEGRA ZOMBIS → COOPERATIVO (SALA); una crea la sala y pasa el código, la otra entra. El menú debe decir "Por internet con Photon".
8. No commitear `SP_FUSION`, `Assets/Photon/` ni el App ID.

Qué mirar: Photon manda todo por el canal fiable (con pérdida puede haber tirones) y no está medido el tamaño máximo de mensaje (las fotos miden en promedio entre 200 y 800 bytes, según los KB/s medidos).

## Grabación y A08
- Clips en `Video/` de esta rama (z5, z6, z7, zolas; `.mp4` por LFS, `.log`, `.tsv`): no se subieron a `claude/video-final` por no tener permiso de empuje ahí.
- **A08-12** (`TOT-RED-ROBUSTEZ`): la sala compara versión de protocolo y huella del bestiario; índices y números de orden validados; una foto o aviso ilegible se descarta. **A08-13** (`TOT-RED-SALA-CAPITULO`): el invitado ve el capítulo que elige el anfitrión. No se probó con dos procesos después de este cambio.
- Al grabar: en la primera ejecución de un build el juego fuerza pantalla completa nativa y el HUD del primer clip queda para otra resolución; regrabar el primero.
