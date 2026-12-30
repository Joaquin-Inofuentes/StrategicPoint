# sub19 · Sal Negra y olas

Hecho: carteles en espejo verificados (fotos frente y dorso) y linterna revisada en los cap. 3-7; salmuera que deja libre el HUD, dice que pasa y cuanto falta; objetivo de dos lineas hacia abajo; carteles que de cerca se achican y bajan; "PAÑOL", "TALLER" y "GOLPEEN..." sin piezas tapandolos.
Mejoras: (1) mantener [V] limpia la salmuera: 6,0 s -> 2,0 s; (2) marcador de compañero caido o agarrado con metros y segundos; (3) aviso de Odre/Anzuelo/Zancudo/Campanero a menos de 22 m fuera de la pantalla, con rumbo y metros.
Probar: `-coh COH-ZOM` (33/33; nuevas 80-84). Capturas: `-executeMethod SP.EditorTools.CapturasZombi.JugarCapitulo -cap N -zombiauto <dir>`, `FotosDeCarteles.Sacar`, `FotosDeHud.Sacar` (con XVFB=1).
Medido: cap. 1-7 y 3 arenas (10 olas) terminan solos; coherencia 267 OK y 2 fallas previas (COH-AMB-06, COH-BES-12); suite con las 4 fallas de higiene previas, sin cambio de numeros.
Archivos fuera de lo habitual: `Zombis/NivelZombi.cs` (el plan lo lista como compartido; 1 linea: la ceguera se seca con Salmuera.Secar); escenas `SC_Zombi_N6/N7` (posicion de 3 carteles, editada a mano, igual que en BuilderZombiFinal). Nada de `Red/`.
Limites: probado en Play del Editor, no en el player compilado ni con teclado real; falta regrabar el video (sub21). El caso "ANT" del video no se reprodujo exacto: se probo el cartel de la antena de cerca.

## Grabación z1–z4 (ejecutable de Linux)
- Clips y logs en `Video/` de `claude/sub19-zombis`. 960×540, 12 fps, con sonido, sin excepciones en el log del player.
- Ningún capítulo termina dentro del tope de 150 s: la historia inicial ocupa unos 40–50 s.
- El player vuelve a 1280×720 después de fijar 960×540 y el video salía recortado: se grabó con `Xvfb :55 -screen 0 960x540x24`.
- Pendiente (A08-13, sub19 con sub03): el invitado no ve en la sala el capítulo que eligió el anfitrión.
