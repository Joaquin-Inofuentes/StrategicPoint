# Guía del autor de una familia de animales

Raíz: `/home/user/StrategicPoint`. Código: `Assets/_Project/Scripts/Vida/Animales` (leé `Modelo/ModeloAnimal.cs`, `Vista/CuerpoAnimal.cs`,
el esqueleto de tu familia en `Vista/Esqueletos/` —sus proporciones y **adornos** disponibles son los que ese archivo busca con `f.Buscar(...)`—,
`Vista/Esqueletos/Adornos.cs`, y el ejemplo `Vista/Familias/Familia_Perros.cs` + `Resources/Vida/Animales/fichas/perros.txt`).

## Tus archivos (solo estos; no edites nada más)
- `Assets/_Project/Resources/Vida/Animales/fichas/<familia>.txt`
- `Assets/_Project/Scripts/Vida/Animales/Vista/Familias/Familia_<Familia>.cs`: `[FamiliaVida("<familia>", FamiliasAnimales.<Grupo>)]
  public sealed class Familia<Familia> : FamiliaAnimal` en `namespace SP.Vida.Fauna`.
- No escribas `.meta` (los crea Unity). No uses git. No abras Unity: la cola de Unity la maneja el integrador.

## Fila de ficha (13 columnas con `|`)
`id|nombre|alto_m|proporciones|habitat+marcha+reaccion+social+actividad|clip|vel_paso,vel_corre|vida|dano|color1,color2,color3|adornos|rasgo|contra`
- id `<familia>-01..08`. Especie o raza **real**, con su nombre en español.
- Vocabularios (habitat, marcha, reaccion, social, actividad) y los 32 colores: listas en `ModeloAnimal.cs` y `Formas.cs`.
- `clip`: nombre propio en snake_case, **único en todo el catálogo** (usá algo específico: `tamborilear_pecho`, no `comer`).
- `alto_m`: altura real de referencia en metros (en cuadrúpedos, a la cruz; mínimo 0.05).
- velocidades en m/s creíbles para su tamaño (paso 0.1–1.5, corre 0.3–9). `dano` > 0 siempre (lo mide la prueba).

## Qué hace que cuente (se mide; lo que no pasa no suma)
1. Firma: dentro de la familia, las 5 casillas difieren en ≥1 entre cada par (el clip suma la otra). Nunca más de 4 animales del catálogo con las mismas 5.
2. Proporciones: entre cada par de tu familia, **≥2 componentes difieren ≥15 %** (relativo al mayor). Verificalo con un script de Python antes de entregar.
3. Silueta: máscara 64×64 frente/perfil/planta normalizada; dos se confunden si IoU > 0,80 en 2 de 3 vistas. El color y el tamaño **no cuentan**:
   necesitás diferencias de forma grandes (proporciones muy distintas, adornos, piezas propias en `Construir`: hocicos, crestas, jorobas, aletas, colas).
4. Animación propia: el `Gesto` de cada especie se compara (desvío respecto de `quieto`, 16 muestras en 3,2 s) contra todos los de su grupo y
   esqueleto: correlación < 0,85. Combiná partes, ejes, frecuencias (0,3–2 Hz) y fases distintas por especie. Tiene que verse y ser del animal real.
   Períodos que entren en 3,2 s. Amplitudes claras (≥15°).
5. Animación sana: sin saltos de más de 20° entre cuadros a 30 fps (amplitud_grados × 2π × Hz / 30 < 20, también para la suma de giros);
   los apoyos con `Apoyado=true` no pueden quedar a más de 3 cm del piso (si movés el cuerpo mucho, usá `AlzarPie` o revisá el alcance de la pata);
   ≥3 huesos se mueven ≥5° en cada clip (≥2 en peces y cadenas). `Posar` es puro: en `Gesto` solo dependés de `t` (nada de azar ni `Time`).
6. Triángulos (por la dimensión mayor, ver abajo). ≤3 colores por animal (índices 0,1,2 de la columna de colores).

## Antes de entregar (obligatorio: medite solo, sin Unity)
- Evaluador sin Unity: `bash Docs/FASE_VIDA/animales/arnes/evaluar.sh <familia>` (compila el núcleo real con un UnityEngine simulado y mide
  siluetas, proporciones, clips, animación y triángulos; compara también contra las familias ya escritas). Si todavía no existe, esperá
  unos minutos haciendo tu trabajo; si al final sigue sin existir, avisalo. **Corregí hasta que tu familia salga sin problemas.**
- No compiles con `compilar_sombra` salvo que el arnés no exista (y entonces con `flock /tmp/sombra.lock`). No abras Unity.
- Respondé en ≤5 líneas: cuántas especies, resultado del evaluador y dudas. No pegues código.

## Cambios del núcleo tras el piloto
- La velocidad de corrida se topa sola a ~6 largos de pata/s (4 en artrópodos).
- Triángulos, por la dimensión mayor (alto o largo): <0,45 m: 150–800; 0,45–1,6 m: 400–2000; >1,6 m: 800–4000.
- Cadena tiene `mandibula` (p.Boca) y respeta `AlzarPie`. No escribas fuera de tus archivos.
- Resultado del piloto: 50 de 50 pasaron en Play. Calidad visual buena: apuntá a siluetas reconocibles (el usuario las va a mirar).
