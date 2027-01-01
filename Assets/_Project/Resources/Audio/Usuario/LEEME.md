# Música del juego: dónde va y cuándo suena

Archivos en esta carpeta (`Assets/_Project/Resources/Audio/Usuario/`), en minúscula y sin tilde (`.ogg`, `.mp3` o `.wav`).
No hay que tocar código.

Cada tema son tres archivos numerados: `calma1-intro` (suena una vez), `calma1-loop` (en lazo) y `calma1-final`
(al salir). Con `calma2-…`, `calma3-…` la ranura alterna los temas cada vez que se vuelve a ella. La numeración no puede
saltear números. Un archivo suelto con el nombre de la ranura (`calma.mp3`) reemplaza a todos: suena solo, en lazo.

| Ranura | Cuándo suena | Si falta |
|---|---|---|
| `introduccion` | Escena de historia **antes** de una misión y cinemáticas de apertura (operación y secuencias) | Sin música |
| `menu` | Menú principal | Sin música |
| `selector` | Pantallas para elegir modo, mapa o nivel | Sigue el tema del menú |
| `calma` | En la misión, sin combate | Un zumbido sintetizado |
| `accion` | En la misión con tiros que pegan (3 en 5 s, a menos de 15 m), en la emboscada, la extracción y las secuencias | Sigue la calma |

- Que un enemigo te vea o te persiga **no** cambia la música (bug #144).
- La acción dura al menos 15 s y vuelve a la calma tras 10 s sin tiros que peguen.
- Fundidos de 1,5 s. Al entrar el combate no se espera el final de la calma; al salir, suena entero el final de la acción.
- Todo sale por el control **Música** de las opciones.
- El `loop` tiene que empalmar consigo mismo y con la `intro`. Volumen parejo, cerca de −23 LUFS.
