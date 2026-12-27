# sub08 · línea base

Medida sobre `37de296c` (incluye la principal congelada en `4a18fe5c`), Unity 6000.6.2f1, Linux, `-nographics`.

## Suite (`HeadlessTestRunner.RunAll`): FALLO, 4 fallas
```
[TEST FALLIDO] 4 check(s) no se cumplieron:
  - Ningun codigo de runtime usa Camera.main ni Resources.Load directo (todo pasa por los caches) :: Assets/_Project/Scripts/Historia/EscenaDeHistoria.cs: var voz = Resources.Load<AudioClip>($"Audio/Historia/{Capitulo.Id}_{(Momento == Momento.Antes ? "a" : "d")}{i + 1}"); / Assets/_Project/Scripts/Ambiente/Peligros/KitDeAmbiente.cs: var m = new Material(Resources.Load<Shader>("Ambiente/" + nombre)) { name = "amb_" + nombre }; / 
  - Los Transform.Find por nombre no crecen (157 de 144)
  - Las busquedas globales de escena no crecen (41 de 39)
  - Los reintentos 'if (x == null) x = Find...' por frame no crecen (1 de 0)
```
## Coherencia (`ChecksCoherencia.CorrerTodos`): 264 comprobaciones, 2 fallas
```
FALLA COH-AMB-06 el nivel de las vias se gana jugando: Jugando a los 420s en (0.00, 0.08, 23.19): Cortá las balizas del blindaje (0/2) · cuidado con los trenes
FALLA COH-BES-12 bestiario: en la supervivencia los bots superan 6 olas con el bestiario activo: solo 4 olas (Terminada, ola 5, vivos 1: Bestia_erizo_723@(1.93, 0.08, -3.15))
```
`COH-AMB-06` es de sub12 (clima) y `COH-BES-12` de sub14 (bestiario), según el coordinador: no las toco.

Antes de fusionar (`64ca8158`) la suite daba también 4 fallas de la misma familia.
