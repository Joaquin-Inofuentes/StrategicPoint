# Auditoría de unificación

Base: `claude/coord-total` 8d4b3239 (28/12/2026). `S/` = `Assets/_Project/Scripts/`. Hecha leyendo el código; las cifras salen de contar líneas y búsquedas.

**En diez palabras:** seis cuerpos, cinco fábricas, cuatro economías; falta una sola base.

## 1. Modelos de soldado en uso

"Los del comienzo" son los cinco FBX `SM_Chr_Soldado_{Fusilero, Comando, Medico, Francotirador, Explorador}`. `S/Editor/SoldierVariantBuilder.cs:36-60`
los convierte en `Resources/Soldados/Mesh_*` sobre un solo esqueleto y un solo Animator (`AC_Soldado`). Es el estándar que queda.

| # | Cuerpo | Quién lo usa | Dónde | Qué se hace |
|---|---|---|---|---|
| 1 | **Rig original + `Mesh_*`** | Tutorial, N1–N5, Dominio, Bandera, RTS | `S/Actors/SoldierClasses.cs`, `SoldierLook.cs` | **Es el estándar** |
| 2 | Bípedo de cajas (`CuerpoBipedo`) | Oficial, Zapador, supervivientes de Sal Negra, personajes de historia, hostiles de Ambiente | `S/Enemigos/CuerpoBipedo.cs:7`, `EnemigoOficial.cs`, `EnemigoZapador.cs`, `S/Zombis/CuerpoDeSuperviviente.cs:27`, `S/Zombis/Final/PersonajeDeHistoria.cs:20`, `S/Ambiente/Demo/Hostil.cs:48` | Pasa al rig original; conserva equipo y poses |
| 3 | Cuerpos propios de cajas | Fogonero y operador del Mortero | `S/Enemigos/EnemigoFogonero.cs`, `EnemigoMortero.cs` (`ConstruirModelo`) | Igual que 2 |
| 4 | Conos y esferas | Tropa y héroes del MOBA | `S/Moba/VistaMoba.cs:186` (`ArmarCuerpo`), `ArmarHeroe` | Tropa al rig; el héroe conserva sus atributos |
| 5 | Muñeco de cajas | Conductores y artilleros de moto, lancha y helicóptero | `S/Secuencias/PiezasDeSecuencia.cs:83` (`Persona`) | Pasa al rig original |
| 6 | 60 tipos con proporciones propias | Rama `claude/vida-soldados`, **no integrada** | `S/Vida/Soldados/` | No entra con cuerpo propio; se aprovechan conducta y equipo |

Quedan aparte porque no son soldados: infectados, bestiario, La Plaga, civiles, perro, dron y mula.

## 2. Código repetido entre modos

| # | Qué se repite | Dónde | Riesgo |
|---|---|---|---|
| D1 | **Crear un soldado** (instanciar, configurar, apoyar, dar pool, reactivar navegación) | `S/Dominio/TiendaDeUnidades.cs:369`, `S/Rts/RtsDirector.cs:378`, `S/Niveles/DirectorDeNivelBase.cs:305`, y 11 `Instantiate(plantillaDeRefuerzo…)` en `S/Operacion/OperacionDirector.*.cs` | Un arreglo hecho en uno no llega a los otros |
| D2 | **La clase del rival se elige por el hash del nombre**: se prueban nombres hasta que el resto de dividir por 6 da la clase buscada | `S/Actors/SoldierClasses.cs:73-75`, copiado en `TiendaDeUnidades.cs:455` y `RtsDirector.cs:371` | Sumar una clase cambia el aspecto de todos los rivales |
| D3 | Rol, arsenal y "armar después del look" | `TiendaDeUnidades.cs:404-442`, `RtsDirector.cs:376-418` | El Asalto rival lleva dos armas en Dominio y tres en RTS |
| D4 | Catálogos de unidades sin relación entre sí | `S/Dominio/CatalogoDeUnidades.cs`, `S/Rts/RtsCatalogo.cs`, `SoldierClasses.cs` | Mismo nombre, distinta vida, costo y arma |
| D5 | **Cuánto dura un caído**: 30 s, 7 s, 6 s y 45 s | `DominioDirector.cs:24`, `S/Estandarte/PartidaDeBandera.cs:13`, `S/Rts/RtsOrdenes.cs:14`, `S/Zombis/SupervivienteZombi.cs:18` | Cuatro reglas para lo mismo |
| D6 | Billeteras: créditos, chatarra, chapas y oro | `S/Dominio/Economia.cs`, `RtsBando`, `S/Zombis/Olas/ArenaDeOlas.cs:154`, `S/Moba/SimMoba.cs` | Medio: las reglas de ingreso son distintas de verdad |
| D7 | Funciones `Texto/Boton/Panel` para armar pantallas: **unas 45 copias en unos 30 archivos** | p. ej. `PanelDeBandera.cs:63-78`, `RtsHud.cs:145-171`, `HudMoba.cs:89-102`, `DominioHud.cs:592-619` | Estilo distinto por modo; ya existe `S/UI/UiKit` |
| D8 | "Está caído" se pregunta a mano (`!Health.IsAlive && activeInHierarchy`) además de `Reanimacion.EstaCaido` | `S/Presentation/IndicadorDeCaidos.cs`, `S/Player/PedidoDeCuracion.cs:117,383`, `S/Ai/AiBrain.Revivir.cs:69` | No hay cómo decir "murió de verdad" |

## 3. MVC y SOLID: dónde se rompe

| # | Principio | Dónde | Detalle | Gravedad |
|---|---|---|---|---|
| V1 | Responsabilidad única | `OperacionDirector` (22 parciales, 8.696 líneas), `PlayerInputDriver` (6.375), `AiBrain` (4.081) | Reglas, entrada, avisos y escena en una clase | Alta, pero partirlas ahora arriesga todo lo probado |
| V2 | MVC | `S/Dominio/DominioHud.cs` (`LeerTeclas`, `Comprar`) | La vista lee el teclado, valida y compra | Alta |
| V3 | MVC / inversión de dependencias | `S/Combat/WeaponHolder.cs:614,654,944-976`, `S/Combat/Projectile.cs:164,755,892` | El modelo de combate llama a sonido y efectos. En `Projectile.cs:164` el **daño** depende de una clase de presentación | Alta |
| V4 | Abierto/cerrado | `SoldierClasses.cs:60-90` y `SoldierLook.cs:36` | Cada clase nueva obliga a tocar dos cadenas de `if` por nombre | Alta |
| V5 | Abierto/cerrado | `TiendaDeUnidades.EntregarEspecial`, `DominioHud.QueHace` | `switch` por tipo que hay que ampliar en cuatro lugares | Media |
| V6 | Inversión de dependencias | `S/Ai` (7 de 19 archivos) y `S/Core` (19 de 65) usan `SP.Presentation` o `SP.UI` | El núcleo depende de la vista | Media |
| V7 | Segregación de interfaces | `S/Red/ComandoDeJugador.cs`, `S/Zombis/Red/MundoEnRed.cs` | `IMundoEnRed.Equipo` es de `SupervivienteZombi`: la campaña de soldados **no puede** entrar en red así | Alta para el co-op |
| V8 | Estado global | 563 campos estáticos mutables en 293 archivos | Dos partidas no pueden convivir; el co-op depende de reiniciarlos bien | Media |
| V9 | Datos, no código | `S/Historia/ProgresoDeHistoria.cs` (`switch` por id), `RegistroDeCampana.EsDeEscuadra` (`Id.Length == 2`) | Sumar un capítulo exige tocar código | Alta para los 5 actos |

Lo que ya está bien y se toma de modelo: `Marcador`, `Economia`, `PartidaDeBandera`, `RolesDeBandera`, `SimMoba` (reglas puras con `Tick`), los puertos
de `S/Dominio/PuertosDeDominio.cs`, `Reanimacion` (camino único para revivir) e `ISesion`/`ITransporte`.

## 4. Otros principios que conviene aplicar

1. **Una sola fuente de verdad**: una ficha por clase de soldado, y los modos solo la referencian.
2. **Composición por datos**: un tipo nuevo es una fila, no una clase ni un `if`.
3. **Simulación separada del dibujo**: `Tick(dt)`, azar con semilla, sin `Time.time` en las reglas.
4. **Autoridad única**: compras, caídas y muertes las decide quien tiene `ISesion.TengoAutoridad`; el resto las reproduce. Es la condición del co-op.
5. **Reserva antes que creación**: soldados precalentados al cargar.
6. **Regla de dos**: lo que se copia por segunda vez pasa a la base común.
7. **No partir por partir**: una clase grande se divide cuando se toca por otro motivo y con pruebas.

## 5. Plan y prioridades

| Orden | Paso | Resuelve | Prueba |
|---|---|---|---|
| P1 | `S/Tropa/`: ficha por clase; `Soldier.Clase` explícita; el nombre queda solo para escenas viejas | D2, D3, D4, V4 | `UNI-CLASE-*` |
| P2 | `FabricaDeSoldados` única para Dominio, Bandera, RTS y niveles | D1 | `UNI-FABRICA-*` |
| P3 | `CaidaDeTropa`: 10 s caído, auxiliable; después muerte definitiva | D5, D8 | `UNI-CAIDA-*` |
| P4 | Oferta de reclutamiento según lo seleccionado (más de 3), separada del HUD | V2, V5 y el pedido 3 | `UNI-OFERTA-*` |
| P5 | Cuerpo único: los bípedos de cajas pasan al rig original | §1, filas 2 a 5 | `UNI-CUERPO-*` y capturas |
| P6 | Campaña de 5 actos por datos | V9 y el pedido 4 | `UNI-CAMPANA-*` |
| P7 | Poblar con lo ya creado y medir | Pedido 5 | portón y `MedirEscenas` |

**No se hace ahora, a propósito:** partir `OperacionDirector`, `PlayerInputDriver` y `AiBrain` (V1), sacar la presentación de `Projectile`/`WeaponHolder` (V3) y
unir las billeteras (D6). Tocan todo lo que hoy está probado y otras sesiones trabajan encima. Las copias de interfaz (D7) se reemplazan solo en las pantallas que este plan toca.
