# Mapa de dependencias

> Derivado de los `using SP.*` de cada archivo. Un subsistema con muchos **entrantes** es caro de
> cambiar: tocarlo mueve a todos los que lo usan.

```mermaid
flowchart LR
    Actors --> Ai
    Actors --> Combat
    Actors --> Core
    Adaptativa --> Actors
    Adaptativa --> Ai
    Adaptativa --> Combat
    Adaptativa --> Core
    Adaptativa --> Player
    Adaptativa --> Presentation
    Adaptativa --> UI
    Ai --> Actors
    Ai --> Combat
    Ai --> Core
    Ai --> Mision
    Ai --> Player
    Ai --> Presentation
    Ai --> UI
    Ai --> Vehicles
    Ambiente --> Actors
    Ambiente --> Combat
    Ambiente --> Core
    Ambiente --> Presentation
    Bestiario --> Actors
    Bestiario --> Core
    Bestiario --> Presentation
    Camera --> Actors
    Camera --> Presentation
    Campana --> Actors
    Campana --> Combat
    Campana --> Core
    Campana --> Mision
    Campana --> Player
    Campana --> UI
    Combat --> Actors
    Combat --> Core
    Combat --> Presentation
    Combat --> Vehicles
    Core --> Actors
    Core --> Ai
    Core --> Camera
    Core --> Combat
    Core --> Mision
    Core --> Player
    Core --> Presentation
    Core --> Tutorial
    Core --> Vehicles
    Demo --> Actors
    Demo --> Ai
    Demo --> Camera
    Demo --> Combat
    Demo --> Core
    Demo --> Player
    Demo --> Vehicles
    Dominio --> Actors
    Dominio --> Ai
    Dominio --> Combat
    Dominio --> Core
    Dominio --> Mision
    Dominio --> Player
    Dominio --> Presentation
    Dominio --> UI
    Dominio --> Vehicles
    Editor --> Actors
    Editor --> Ai
    Editor --> Camera
    Editor --> Combat
    Editor --> Core
    Editor --> Interaction
    Editor --> Mision
    Editor --> Player
    Editor --> Presentation
    Editor --> Tutorial
    Editor --> UI
    Editor --> Vehicles
    Efectos --> Actors
    Efectos --> Combat
    Efectos --> Core
    Efectos --> Mision
    Efectos --> Player
    Efectos --> Presentation
    Efectos --> Vehicles
    Enemigos --> Actors
    Enemigos --> Camera
    Enemigos --> Combat
    Enemigos --> Core
    Enemigos --> Mision
    Enemigos --> Player
    Enemigos --> Presentation
    Enemigos --> UI
    Enemigos --> Vehicles
    Estandarte --> Actors
    Estandarte --> Ai
    Estandarte --> Camera
    Estandarte --> Combat
    Estandarte --> Core
    Estandarte --> Mision
    Estandarte --> Player
    Estandarte --> Presentation
    Estandarte --> UI
    Estandarte --> Vehicles
    Galerias --> Actors
    Galerias --> Combat
    Galerias --> Core
    Galerias --> Presentation
    Galerias --> UI
    Galerias --> Vehicles
    Historia --> Core
    Historia --> Player
    Historia --> Presentation
    Historia --> UI
    Horda --> Actors
    Horda --> Combat
    Horda --> Core
    Horda --> Mision
    Horda --> Player
    Horda --> Presentation
    Horda --> UI
    Interaction --> Actors
    Interaction --> Combat
    Interaction --> Core
    Interaction --> Player
    Interaction --> Presentation
    Mil --> Actors
    Mil --> Combat
    Mil --> Core
    Mil --> Interaction
    Mil --> Player
    Mil --> Vehicles
    Mision --> Actors
    Mision --> Ai
    Mision --> Combat
    Mision --> Core
    Mision --> Player
    Mision --> Presentation
    Mision --> Tutorial
    Mision --> UI
    Mision --> Vehicles
    Moba --> Actors
    Moba --> Combat
    Moba --> Core
    Moba --> Presentation
    Moba --> UI
    Niveles --> Actors
    Niveles --> Ai
    Niveles --> Combat
    Niveles --> Core
    Niveles --> Mision
    Niveles --> Player
    Niveles --> Presentation
    Niveles --> Tutorial
    Niveles --> UI
    Niveles --> Vehicles
    Operacion --> Actors
    Operacion --> Ai
    Operacion --> Camera
    Operacion --> Combat
    Operacion --> Core
    Operacion --> Interaction
    Operacion --> Mision
    Operacion --> Player
    Operacion --> Presentation
    Operacion --> Tutorial
    Operacion --> UI
    Operacion --> Vehicles
    Otros --> Actors
    Otros --> Camera
    Otros --> Combat
    Otros --> Core
    Otros --> Interaction
    Otros --> Mision
    Otros --> Player
    Otros --> Presentation
    Otros --> Tutorial
    Otros --> UI
    Otros --> Vehicles
    Player --> Actors
    Player --> Ai
    Player --> Camera
    Player --> Combat
    Player --> Core
    Player --> Interaction
    Player --> Presentation
    Player --> UI
    Player --> Vehicles
    Presentation --> Actors
    Presentation --> Ai
    Presentation --> Camera
    Presentation --> Combat
    Presentation --> Core
    Presentation --> Mision
    Presentation --> Player
    Presentation --> UI
    Presentation --> Vehicles
    Red --> Actors
    Red --> Ai
    Red --> Combat
    Red --> Core
    Red --> Mision
    Red --> Player
    Red --> Presentation
    Red --> UI
    Red --> Vehicles
    Rts --> Actors
    Rts --> Ai
    Rts --> Combat
    Rts --> Core
    Rts --> Player
    Rts --> Presentation
    Rts --> UI
    Rts --> Vehicles
    Secuencias --> Combat
    Secuencias --> Core
    Secuencias --> Presentation
    Secuencias --> UI
    Simulacion --> Actors
    Simulacion --> Combat
    Simulacion --> Core
    Sonido --> Combat
    Sonido --> Presentation
    Tropa --> Actors
    Tropa --> Ai
    Tropa --> Combat
    Tropa --> Core
    Tropa --> Interaction
    Tropa --> Mision
    Tropa --> Player
    Tropa --> Presentation
    Tropa --> Vehicles
    Tutorial --> Actors
    Tutorial --> Ai
    Tutorial --> Camera
    Tutorial --> Combat
    Tutorial --> Core
    Tutorial --> Player
    Tutorial --> Presentation
    Tutorial --> UI
    Tutorial --> Vehicles
    UI --> Actors
    UI --> Ai
    UI --> Camera
    UI --> Combat
    UI --> Core
    UI --> Mision
    UI --> Player
    UI --> Presentation
    UI --> Tutorial
    UI --> Vehicles
    Vehicles --> Actors
    Vehicles --> Ai
    Vehicles --> Combat
    Vehicles --> Core
    Vehicles --> Presentation
    Vfx --> Actors
    Vfx --> Combat
    Vfx --> Core
    Vfx --> Presentation
    Vfx --> Vehicles
    Vida --> Actors
    Vida --> Combat
    Vida --> Core
    Vida --> Presentation
    Zombis --> Actors
    Zombis --> Ai
    Zombis --> Camera
    Zombis --> Combat
    Zombis --> Core
    Zombis --> Mision
    Zombis --> Player
    Zombis --> Presentation
    Zombis --> UI
    Zombis --> Vehicles
```

## Cuanto pesa cambiar cada subsistema

| Subsistema | Depende de | Lo usan | Sus dependencias |
|---|---|---|---|
| Actors | 3 | 35 | Ai, Combat, Core |
| Ai | 8 | 19 | Actors, Combat, Core, Mision, Player, Presentation, UI, Vehicles |
| Camera | 2 | 12 | Actors, Presentation |
| Combat | 4 | 35 | Actors, Core, Presentation, Vehicles |
| Core | 9 | 36 | Actors, Ai, Camera, Combat, Mision, Player, Presentation, Tutorial, Vehicles |
| Demo | 7 | 0 | Actors, Ai, Camera, Combat, Core, Player, Vehicles |
| Editor | 12 | 0 | Actors, Ai, Camera, Combat, Core, Interaction, Mision, Player, Presentation, Tutorial, UI, Vehicles |
| Interaction | 5 | 6 | Actors, Combat, Core, Player, Presentation |
| Mision | 9 | 17 | Actors, Ai, Combat, Core, Player, Presentation, Tutorial, UI, Vehicles |
| Player | 9 | 25 | Actors, Ai, Camera, Combat, Core, Interaction, Presentation, UI, Vehicles |
| Presentation | 9 | 33 | Actors, Ai, Camera, Combat, Core, Mision, Player, UI, Vehicles |
| Tutorial | 9 | 7 | Actors, Ai, Camera, Combat, Core, Player, Presentation, UI, Vehicles |
| UI | 10 | 22 | Actors, Ai, Camera, Combat, Core, Mision, Player, Presentation, Tutorial, Vehicles |
| Vehicles | 5 | 24 | Actors, Ai, Combat, Core, Presentation |

## Como leerlo

- **`Core` con muchos entrantes** es lo esperado: es la base sin escena.
- **`Presentation` y `UI` no deberian tener salientes hacia `Player` o `Ai`**: son capas de salida.
  Si aparecen, es acoplamiento al reves y vale revisarlo.
- **`Editor` puede depender de todo**; nada puede depender de `Editor`.
