# Pendientes de la historia de la campaña militar (`Assets/_Project/Scripts/Historia/`)

Hecho: 6 personajes con retrato por código, 7 capítulos (prólogo, N1-N5, Dominio) con escena antes y después, radio en misión,
diario en el menú. COH-HIST-01 a 05 en verde. Capturas con `SP.EditorTools.CapturasDeHistoria.Correr`.

## Sin probar
- Nunca se jugó con la historia activa (en batch y con `-bot` no existe): falta ver en un build o en Play el enganche de
  `SceneLoader.Interceptor`, la escena que sale 5 s después de la victoria, el salto con Esc/clic, el sonido y los tiempos de la radio.
- La suite (`HeadlessTestRunner.RunAll`) y la coherencia completa no se corrieron con este cambio.

## Sin hacer
- Traducción al inglés de diálogos, radio y diario.
- Voces grabadas (se cargan solas desde `Resources/Audio/Historia/<capitulo>_<a|d><n>` si se agregan).

## Visto de paso (no es de la historia)
- En el menú principal "CATÁSTROFES" se superpone con "TRES SENDAS MOBA" (foto armada llamando a los mismos métodos del menú).
