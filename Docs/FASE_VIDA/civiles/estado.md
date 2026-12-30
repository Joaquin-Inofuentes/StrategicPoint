# Civiles: estado de la fase (27/12/2026)

## Verificado
| Qué | Resultado | Dónde |
|---|---|---|
| Tipos escritos | 120 en 15 familias de 8 | `familias.md` |
| Distintos en edición (F, S, P, A) | 120, 0 variantes | `Resources/Vida/Civiles/conteo.txt` |
| Aprobados en Play | **120 de 120** (meta 100), corrida completa con la base final | `play.tsv` |
| Pruebas de edición `VIDA-CIV-*` | 11 en verde (INST, ANIM, COLISION, CONTEO, CONTROL, COSTO, FIRMA, MALLA, MVC, POOL; MALLA cubre rosa, normales, tope y pivote) | — |
| Costo | armar 0,60 ms, posar 0,005 ms | prueba COSTO |
| 100 a la vez | 1,77 ms por cuadro, 0 bytes de basura (tope 4 ms) | `rendimiento.tsv` |
| Revisión ciega | tanda 1: 37/48 (77 %) con los nombres iniciales; con oficio en el nombre, 16/16 en las dos familias que fallaban. Tanda 2: 40/40. Tanda 3: 32/32 | — |
| Originalidad | 5 nombres cambiados | `fuentes.md` |
| Atlas y video | 001-048, 049-088, 089-120 | esta carpeta |

## Cierre (27/12, 23:31)
- Rama con `claude/coord-total` ya traída; dos conflictos resueltos con la versión del coordinador.
- `porton.sh civiles2`: **PORTON OK (igual o mejor que la línea base)**, repositorio sin cambios. Quedan 12 rojas conocidas de otras sesiones.
- `GenteDeNivel.Activa = false` de fábrica (pedido del coordinador hasta medir balance y balas reales). La integración en niveles de arriba se midió con el poblado encendido.
- Integración: `SC_Operacion`, `SC_Gameplay` y `SC_Nivel3` con los mismos errores que sin civiles (1, del indexador del editor); reaccionan 6, 18 y 19 civiles al alcance (algunos siguen en su rutina en Gameplay y Nivel3). Ver `integracion.tsv`.

## Qué mide y qué no la prueba en Play
Cada tipo, en un banco: aparece, quieto, camina 5 m, corre, recibe un estímulo de disparo, reacciona, hace su rutina junto a un maniquí, recibe daño y muere. Se mide: errores de consola, metros, velocidades (±20 %), estados, pies contra el piso, deslizamiento, salto de pose, reacción, movimiento de rutina, daño y muerte.
- El daño y la muerte se aplican con `Health.TakeDamage`; **no** se probó una bala real del juego contra un civil.
- El disparo es `Estimulo.Disparo` directo; la suscripción a `ShotFiredEvent` no se ejerció en una partida jugada.
- La rutina se mide por cuánto se mueven manos y cabeza, no por si el gesto "se entiende" (eso lo cubre la revisión ciega sobre imágenes fijas).

## Desvíos del plan
- La mezcla al entrar o salir de carrera o daño dura 0,45 s, no 0,15 s, para no pasar de 20° por cuadro; además hay un tope de velocidad angular por hueso.
- Correr tiene fase de vuelo y es un trote (2,65 m/s en adultos).
- El banco no es una escena guardada `SC_Vida_Civiles_Banco`: se arma por código. `SC_Vida_Plaza` existe pero no se jugó.
- No se usó `Assets/ZzGrabador` (`-bot vidaciv`): el banco graba por su cuenta.
- Las proporciones y alturas de niños chicos se ajustaron para cumplir la regla de 20°.

## Lo flojo (dicho por los autores, sin corregir)
- Objetos de un solo hueso: ruedas, pedales, red, tijeras, pelotas y sogas no se articulan.
- Algunas prendas rígidas atraviesan las piernas al sentarse (faldas largas, delantal en complexión panzona).
- Rutinas poco legibles en: cajero, encuestador, escribano, alumno, cura (manga negra sobre sotana).
