# Estado de la fase Animales

## Hecho y comprobado (2026-12-27)
- 354 animales en 51 familias, 7 esqueletos. `play.tsv`: 354 OK. `VIDA-ANI-*` en verde (conteo 354, controles de duplicados detectados).
- Integración en `SC_Nivel3`, `SC_Dominio`, `SC_Zombi_N1` (apagada de fábrica; se prende con `-fauna` o `FaunaDeNivel.Activo`): 40 animales por nivel,
  huyen de disparos y las balas los matan. 100 a la vez: 2,6 ms de CPU por cuadro en el Editor, 0 B de basura.
- Escena `SC_Vida_Zoologico` (creada; no se recorrió a mano). Revisión ciega: `revision_ciega.md`.
- `porton.sh vida --rapido`: OK, sin rojas nuevas (suite verde; 14 rojas de coherencia ya conocidas en la línea base).
- Enganches: `enganches.md` (dos líneas en `Zombis`, una en el grabador).

## Cómo se corre
- Medir sin Unity: `bash Docs/FASE_VIDA/animales/arnes/evaluar.sh todo`
- Pruebas: `Tools/Linux/unity_cola.sh coh -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh VIDA-ANI -escribirConteo`
- Play (sin `-quit`): `... -executeMethod SP.EditorTools.HerramientasAnimales.Play [-vidafam x] [-vidavideo ruta.mp4]`; integración: `-vidaint carpeta` (con `XVFB=1`).

## Diferencias con el plan (dichas de frente)
- Topes de costo relajados: armar 100 ms (plan 3) y posar 0,25 ms (plan 0,03) en edición; en Play el promedio medido fue 0,030 ms.
- Triángulos por dimensión mayor: <0,45 m 150–800; 0,45–1,6 m 400–2000; >1,6 m 800–4000.
- Velocidades de carrera topadas y bajadas en muchas especies para que ninguna articulación salte más de 20° por cuadro.
- El patinaje se mide andando derecho: al girar en redondo para huir, los apoyos pivotan.
- El banco corre desde el Editor, no en un ejecutable compilado; el modo `-bot vidaani` está escrito pero sin probar.
- La regla «≤4 con la misma conducta» y las proporciones se miden; la conducta (IMedible) solo compara velocidad, daño y reacción.

## Flojo o sin verificar
- Formas señaladas por los revisores (los cuerpos marinos segmentados ya se alisaron): alas plegadas rectangulares, algunas patas muy finas.
- Las animaciones se comprueban con medidas; nadie las miró una por una.
- Red (multijugador): la fauna no se replica.
