# sub28 · segundo juez del conteo del bestiario (rama `claude/sub28-segundo-juez`)

## Qué se mide
- Catálogo: `claude/coord-total` `b3d87699b1d82b3e2cc564ce19014e14ad3e23f2`. `enemigos.txt` sha256
  `76457fc0e99beda6eb37050c11184fd096fa07cf0d2952dd4282b764c2757119`.
- Criterios D1–D4 y umbrales: los de `ChecksCoherencia.BestiarioTotal`, sin cambios. Solo cambia la arena.
- No toca el conteo oficial ni `conteo.txt`.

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
