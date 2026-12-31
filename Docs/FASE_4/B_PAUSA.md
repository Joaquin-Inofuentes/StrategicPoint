# Fase 4 · B: la pausa

**Resumen:** misma pausa en todas las pantallas, con cuatro opciones fijas.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| Continuar, Reiniciar, Configuraciones, Volver al menú, en ese orden y arriba de todo | Sí, un solo componente (`PauseController`) | `F4-B-ORDEN`; recorrido en Play con Esc por todas las escenas del build (orden, textos, orden de dibujo) | |
| Cinemáticas e historia | La historia y la cinemática de Sal Negra se pausan (Esc ya no saltea: está el botón SALTAR) | Filas «historia» y «cinematica» del recorrido (`-concine`) | Las de Operación y la intro de campaña no se corrieron en Play: solo compilan las guardas |
| Botón para volver a pantalla completa | Sí, esquina superior derecha de la pausa | Capturas | Probarlo en un navegador real |
| Configuraciones con controles y horizonte estable | Sí (HORIZONTE ESTABLE, CONTROLES, VER CONTROLES) | `F4-B-AJUSTES` | |
| En línea no congela | No toca el reloj ni el sonido; REINICIAR apagado donde no se puede | `F4-B-LINEA` | Sin prueba con dos equipos |

Fuera de la pausa, a propósito: menú y galerías (Esc vuelve un paso), pantalla de carga, pantalla de resultado (tiene sus botones) y la cámara de muerte (5 s).
En la Operación, GUARDAR y CARGAR quedan en una fila chica debajo de las cuatro.

Se actualizaron `TOT-PAUSA-ABRE` y `TOT-PAUSA-ANFITRION`: CONTROLES pasó a Configuraciones, la salida dice siempre «VOLVER AL MENÚ» (el rótulo propio queda en la confirmación).

Archivos de otras áreas (cambios chicos): `Historia/EscenaDeHistoria.cs`, `Historia/RecorridoDeHistoria.cs`, `Mision/CinematicaDeIntro.cs`, `Operacion/CinematicaDeOperacion.cs`, `Operacion/CinematicaDeRapel.cs` (A); `Secuencias/Secuencia.cs`, `Zombis/JuegoZombi.cs` (C); `Secuencias/RecorridoSecuencia.cs` (D/E); `UI/Inicio/Atras.cs` (I); `Enemigos/InterferenciaDeSenal.cs`.
