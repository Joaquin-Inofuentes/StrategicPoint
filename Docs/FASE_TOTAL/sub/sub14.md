# sub14 · bestiario (rama `claude/sub14-bestiario`)

## Conteo medido (PLAN_FASE_TOTAL §5.2, R13)
**107 de 112 tipos distintos; 5 variantes.** Lo calcula `COH-BES-15` y lo guarda en `Resources/Bestiario/conteo.txt`, que lee la pantalla.
Variantes: `penitente` y `sauce` (D3: la respuesta no baja un 25 % el daño), `rastreador` y `barril` (D2: la defensa no se nota),
`cargador` (D2: la muerte no se nota). Siguen siendo 112 combinaciones de 58 mecánicas base: no son 112 mecánicas únicas.

Cómo se interpretó el criterio (el auditor A03 tiene que revisarlo):
- D1: difiere en 2 o más de las 5 casillas de la de cualquier otro.
- D2: cada casilla que no es la común cambia el combate (arena con y sin ella, por ablación). Arena: 3 iguales + 2 salados, barricada y
  columna, tirador quieto o haciendo una ronda, y una pasada donde los 3 caen a los 6 s.
- D3: bot que aplica la respuesta declarada contra bot quieto de frente, 3 distancias. Contra el cable incluye «un compañero lo suelta».
- D4: máscaras de frente y perfil 64×64. Dos tipos se confunden si **las dos** vistas se superponen más de 0,80 y la altura difiere menos de
  1,3×. Con la lectura más dura (basta **una** vista) hay 5 pares confundibles (10 tipos) y el total bajaría a 97 si caen los dos del par.
- La arena de medición se ajustó mientras medía (los obstáculos no entraban en la malla, no había horda, duraba poco, tope de crías).
  Ningún umbral se aflojó. Primera medición: 55; con la arena corregida y sin tocar el juego: 84.

## Qué cambió en el juego
- Señas visibles por movimiento, ataque, defensa y habilidad (`Senas.cs`): antes 99 tipos se confundían de silueta, ahora 0.
- El rayo y el cable ya no atraviesan una pared si te cubrís durante el aviso (el counter «cortá la línea de vista» antes no servía).
- El grito queda apuntado en la segunda mitad del aviso: correrse al costado sirve.
- Mecánicas reemplazadas porque no hacían nada o chocaban: salinero, capataz, dragon, barril, corona, tabano, cargador, arriero, cazador,
  rastreador (ver `enemigos.txt`).
- Campaña de zombis: botón «EN LA CAMPAÑA: SI/NO» (apagado de fábrica). Tope 2 vivos, uno cada 30 s, sin fijos, colosos, centauros ni variantes.

## Archivos ajenos o compartidos (enganches mínimos, dueña sub19 `S/Zombis/`)
- `Zombis/Infectado.cs`: `virtual float AlturaDeBlanco` (1,15 como antes).
- `Zombis/Olas/BotDeOlas.cs` y `Zombis/BotZombi.cs`: apuntan a `AlturaDeBlanco`; `BotDeOlas` además saltea a los `Ignorable`.
  Causa de `COH-BES-12`: los bots tiraban a 1,15 m y los enemigos bajos les quedaban por debajo.
- `Zombis/NivelZombi.cs`: una línea en `Paso` que llama a `BestiarioEnCampana.Paso`.
- `Editor/ChecksCoherencia.Bestiario.cs` (propio): `Sala` acepta obstáculos antes de hornear; prueba nueva `COH-BES-14`.

## Pendiente / sin verificar
- **Dominio, RTS y MOBA: no hecho.** El bestiario solo ataca `SupervivienteZombi`; llevarlo a modos de `Soldier` pide una interfaz de blanco
  común. Para sub11 (MOBA), sub15 (RTS) y sub20 (Dominio): si quieren neutrales del bestiario, se coordina por el coordinador.
- Campaña: probado solo el capítulo 1 con bots (`COH-BES-16`); los capítulos 2 a 7 no.
- Sin jugar a mano: equilibrio, menú navegado, desfile en Play, sonidos sin escuchar. Cooperativo en red: el bestiario no se replica.
