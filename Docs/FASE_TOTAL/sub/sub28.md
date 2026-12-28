# sub28 · segundo juez del conteo del bestiario (rama `claude/sub28-segundo-juez`)

## Qué se mide
- Catálogo: `claude/coord-total` `b3d87699b1d82b3e2cc564ce19014e14ad3e23f2`. `enemigos.txt` sha256
  `76457fc0e99beda6eb37050c11184fd096fa07cf0d2952dd4282b764c2757119`.
- Criterios D1–D4 y umbrales: los de `ChecksCoherencia.BestiarioTotal`, sin cambios. Solo cambia la arena.
- La medición no tocó el conteo oficial ni `conteo.txt` (el cambio posterior está al final).

## Arena fijada antes de medir
- `ChecksCoherencia.BestiarioJuez2.cs`: distancias 7 / 13 / 16,5 m, lado -1, semilla 4918, columna (2,5; 5), barricada (-1; 7,5).
- Sorteo reproducible (Python 3, `random.Random` con el hash del catálogo como semilla), sin elegir a mano:

```python
import random
semilla = "b3d87699b1d82b3e2cc564ce19014e14ad3e23f2"   # commit del catalogo que se mide
usadas = {3,9,16,6,11,17,5,12,15,4,10,18,4.5,8,13.5,6.5,8.5,17.5}
r = random.Random(semilla)
paso = lambda a,b: [x/2 for x in range(int(a*2), int(b*2)+1)]
d = [r.choice([x for x in paso(a,b) if x not in usadas]) for a,b in ((3,8),(8.5,13),(13.5,18))]
print("dist", d, "lado", r.choice([-1,1]), "semilla", r.randint(1,9999),
      "pilar", r.choice(paso(1.5,3.5)), r.choice(paso(2,5)), "barrera", r.choice(paso(-2,0)), r.choice(paso(5,7.5)))
```
- Commit que la fija: `8086ac6e90dd0b88b748626647a6ca96d8ae3ac0`, pusheado antes de medir. Después solo se agregó el `.meta` del script.
- Humo previo: `salinero`, `nube`, `rodado` en la arena de **selección** (no en la del juez).

## Resultado: **106 de 112** (una sola corrida)
Dato: `sub28_datos/juez2.txt`. Al medir, el conteo oficial era 110 (juez de sub26).
Fallan D1=0, D2=6, D3=0, D4=0:

| Ficha | Criterio | Qué no se nota |
|---|---|---|
| `velador` | D2 | defensa (tiempo de combate) |
| `tejedora` | D2 | defensa (tiempo de combate) |
| `globo` | D2 | movimiento (llegada del primer golpe) |
| `medusa` | D2 | movimiento (llegada) |
| `tabano` | D2 | movimiento (llegada) |
| `luciernaga` | D2 | movimiento (llegada) |

Lectura:
- "Más de 100" se sostiene en esta arena con margen de 5.
- Las 6 son distintas de las 2 del juez oficial (`tumor`, `cazador`): el número y la lista dependen de la arena. Es una arena y una semilla, no un intervalo.
- 4 de las 6 son voladores (`Flota`) y fallan por lo mismo. Posible causa, sin comprobar: en esta disposición flotar no cambia cuándo llega el primer golpe.

## Lemas que contradecían la mecánica (así estaban al medir)
| Ficha | Lema | Mecánica actual |
|---|---|---|
| `nube` | Llueve solo donde estas vos | `Embiste+Rafaga`: ya no llueve |
| `viuda` | La marca roja es lo unico que se ve | `Corre`, `Caparazon`: perdió sigilo y acecho |
| `bombardero` | Suelta sacos desde arriba | `Anida` (dormido en el piso) y al morir `Sana`: ya no vuela |
| `enfermera` | Dormita en la guardia hasta que alguien se acerca | `Corre`: perdió `Anida` |
| `volador` (Dinamitero) | Perdio la cuenta de las mechas | `Cava+Lluvia+Escuda+Onda`: sin minas, brasas ni explosión |
| `babosa` | Deja el piso pegajoso | `Drena+Acelera`: sin telaraña; queda solo el charco al morir |
| `medusa` | Sus hilos pescan desde arriba | `Drena`: perdió `Cable`, no engancha a nadie |

Dudosos (decide quien edite textos):
- `colgajo` ("Aparece colgando…"): perdió `Cable`; `Parpadea` todavía justifica "aparece".
- `sabueso` ("todavia aulla"): la muerte pasó de `Alarido` a `Onda`.
- `carbon` ("donde frena"): pasó de `Rueda` a `Salta`.
- `mimo` ("Camina cuando vos caminas"): `Acecha` corre cuando no lo mirás (no lo cambió la búsqueda).

`sauce` (citado en la muestra de A14) no contradice: `Iman` sigue acercando.

## Después de medir (pedido del coordinador, sobre `4f4c0081`)

### Conteo oficial: 106 (el 110 de sub26 queda como referencia)
| Prueba | Antes | Ahora |
|---|---|---|
| `TOT-BES-CONTEO` / `-RASGO` / `-RESPUESTA` (D2, D3) | arena de sub26 | arena de sub28 |
| `TOT-BES-JUEZ` | leía `sub26_datos/juez.txt` y exigía arena, totales, mismo contenido que `conteo.txt` y más de 100 | lo mismo sobre `sub28_datos/juez2.txt`, y además falla si cambió alguna columna de `enemigos.txt` que no sea el lema |

No es más débil: criterios, umbrales y mínimo (101) iguales; el número baja de 110 a 106 y se agrega la huella de la mecánica (A14-04).
La arena de sub28 pasa a ser conocida: si se vuelven a ajustar fichas hace falta otro juez.

Efecto en el juego: `conteo.txt` decide qué tipos son variantes, y la campaña con bestiario (apagada por defecto) no usa variantes.
Ahora quedan fuera `velador`, `tejedora`, `globo`, `medusa`, `tabano`, `luciernaga`; `tumor` y `cazador` vuelven a entrar.

### Lemas (solo la columna del texto)
| Ficha | Lema nuevo |
|---|---|
| `nube` | Se te tira encima arrastrando hilos de sal |
| `viuda` | Carga la marca roja en un caparazon lleno de seda |
| `bombardero` | Duerme sobre sus sacos hasta que alguien lo despierta |
| `enfermera` | Corre a atender aunque nadie la haya llamado |
| `volador` | Excava bajo tus pies y te tira el techo encima |
| `babosa` | Al reventar deja el piso hecho un charco |
| `medusa` | Sus hilos te sorben desde arriba |
| `carbon` | Deja el piso al rojo donde cae |
| `mimo` | Avanza cuando le das la espalda |

Sin cambio: `colgajo` (`Parpadea` justifica "aparece") y `sabueso` (frase de ambiente; no promete un efecto al morir).
Queda el nombre "Dinamitero" de `volador`, que sugiere explosivos que ya no tiene: el nombre no se tocó.

Comprobación de que no cambió la conducta: con los lemas nuevos, `TOT-BES-CONTEO -escribirConteo` en la arena de sub28 dio 106 y las mismas 6 fallas que `juez2.txt`
(líneas idénticas). `juez2.txt` no se reescribió; su `catalogo_sha256` es el del archivo con los lemas viejos.

Verificación de `c2e887cf`: portón rápido OK (571 comprobaciones, 7 rojas ya conocidas; `MIL-PRE-COSTO` pasó esta vez) y las 9 `TOT-BES` en verde, lentas incluidas.
