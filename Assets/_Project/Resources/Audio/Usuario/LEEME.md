# Audios del usuario: dónde van y cuándo suenan

Copiá cada archivo en esta carpeta (`Assets/_Project/Resources/Audio/Usuario/`) con **exactamente** este nombre
(en minúscula y sin tilde; sirve `.mp3`, `.ogg` o `.wav`, uno solo por nombre). No hay que tocar código.

| Archivo | Cuándo suena | Si falta |
|---|---|---|
| `introduccion` | Escena de historia **antes** de una misión y cinemáticas de apertura (operación y secuencias) | Lo de antes (ambiente de sala o motor, sin música) |
| `menu` | Menú principal | `Music/Calm.mp3` |
| `selector` | Pantallas para elegir modo, mapa o nivel | Sigue el tema del menú |
| `calma` | En la misión, sin combate cerca | `Music/SA_Calma.mp3` |
| `accion` | En la misión con un enemigo atacando a menos de 15 m, y durante las secuencias (moto, lancha, helicóptero) | Solo en la emboscada y la extracción: `Music/SA_Accion.mp3` |

- Los cambios entre temas son con fundido (1,5 s; la calma vuelve en unos 3 s después del combate).
- Todos salen por el control **Música** de las opciones y se repiten en lazo: conviene que el final empalme con el principio.
- Volumen: exportalos parejos, cerca de −20 LUFS.
- MOBA, RTS y zombis siguen con sus propios fondos.
