# Fase 4 · H Audio

**Resumen:** todo diálogo tiene voz, por bus de eventos; falta oírlo.

## Voces (MVC sobre `EventBus`)
- Quien muestra un diálogo publica `DialogoEvent` (id, personaje, texto, prioridad). `ControladorDeVoz` (C# puro) decide; `VistaDeVoz` reproduce. Todo en `Scripts/Sonido/Voz/`.
- Una sola voz a la vez: aviso < tutorial < diálogo. El menú de pausa la frena y la retoma; saltar escena y cambiar de escena la cortan.
- 2513 clips. Los textos armados se dicen enteros: plantilla + nombres + números.
- **Criterio.** Es diálogo lo que un personaje o el narrador le dice al jugador: historia, radio, órdenes, avisos, objetivos, rachas, tutorial, pistas, diario y fichas. No lo son rótulos, botones, contadores, marcadores, récords, indicaciones de tecla (`[E] …`, `Mantener [E] …`), la brújula del objetivo ni mensajes de depuración.
- Los nombres internos (`Soldado_2_Kes`) se muestran y se dicen como «Kes» (`UI/NombresVisibles.cs`).
- Texto nuevo o cambiado: `ManifiestoDeVoces.Exportar` en Unity y después `Tools/Sonido/generar_voces.py --solo-faltantes`.

## Cómo se comprueba
| Prueba | Qué exige |
|---|---|
| `F4-H-DIALOGOS` | Todo lo que encuentra el escáner tiene voz y el clip dice el texto de hoy |
| `F4-H-VISTOS` | Todo lo que alguna corrida en Play pidió sin voz ahora se puede decir |
| `F4-H-MVC` | Nadie fuera de `Sonido/Voz` llama a la voz sin pasar por el bus |
| `F4-H-CONTROLADOR`, `F4-H-SINCARGAR` | Prioridad, cola, corte y clips que tardan en cargar (web) |
| `F4-H-LFS` | Ningún audio es un puntero de Git LFS sin bajar |
| `F4-H-ENGANCHES`, `-ZOMBIS`, `-PESO` | Temas del usuario, grabaciones CC0, peso |

En el Editor un «[Voz] sin voz» es un error, así que cualquier recorrido en Play falla. El escáner es estático: un texto que llegue por un camino nuevo puede escapársele y lo atrapa recién el recorrido.

## Peso y memoria
- 2536 clips nuevos, 84 min, 20,6 MB importados en el Editor (28,7 MB en origen).
- En web Unity comprime AAC a 128 kbps (~140 kbps las voces); el coordinador las bajó a 48 en el build (`Tools/Web/ffmpeg_web`).
- Quedan cargados como mucho los 40 clips más recientes (853 KB medidos en el Editor) y se sueltan al cambiar de escena.
- En el navegador: el coordinador midió que las voces suenan en la lancha, con la duración exacta.

## Resto del área
- Música del usuario: `Resources/Audio/Usuario/{introduccion,accion,calma,menu,selector}` con fundidos y reemplazo. Hoja: `Usuario/LEEME.md`. Con `accion.*` vuelve la música de combate por cercanía.
- Zombis: grabaciones CC0 (`Audio/Zombis/CREDITOS.txt`). Invitación: `Audio/UI/invitacion`.
- Voces con Piper (`Audio/Voces/CREDITOS.txt`). **No son rioplatenses de origen**; se fuerza el «sh». La única voz argentina se descartó por la licencia de su modelo base.

## Falta
- Escucharlo: solo se midió.
- Los cinco audios del usuario.
- MOBA, RTS y zombis no usan `calma` ni `accion`.
