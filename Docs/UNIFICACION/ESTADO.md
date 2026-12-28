# Estado de la unificación

Qué quedó hecho, dónde está y cómo se probó. La auditoría de partida es [`AUDITORIA.md`](AUDITORIA.md).

## Cómo sumar cosas

| Quiero sumar | Se toca | Lo cuida |
|---|---|---|
| Una clase de soldado | una fila en `S/Tropa/CatalogoDeTropa.cs` (con una malla original) | `UNI-CLASE-*`, `UNI-FABRICA-01` |
| Una unidad que se compra | una fila en `CatalogoDeUnidades` o `RtsCatalogo` | `UNI-OFERTA-*`, `COH-RTS-*` |
| Una misión | una entrada en `S/Campana/Libreta.Acto<n>.cs` | `UNI-CAMPANA-01` a `06` |
| Un clima o un paisaje | `AmbienteDeMision` (luz y bruma) y `PoblacionDePaisaje` (gente, fauna, aire) | `UNI-CAMPANA-07`, `08` |
| Una ventaja solo para tu bando en la campaña | preguntar `Bandos.ComoPropio(equipo)`, nunca `Team == Player` | `UNI-BANDO-01` |

(`S/` es `Assets/_Project/Scripts/`.)

## Un soldado para todos los modos

- **Nacer y retirarse**: `FabricaDeSoldados.Crear` y `Retirar`. Lo usan Dominio, Bandera, RTS, los niveles y la campaña.
- **Cuerpo**: el esqueleto y las cinco mallas del comienzo. Quienes se animan por código (oficial, zapador, fogonero, mortero,
  supervivientes, personajes) lo visten con `PielDeSoldado`; donde hay muchos y chicos (MOBA, tripulantes) va horneado (`HornoDeSoldados`).
- **Caer**: 10 s en el piso, con la cuenta a la vista. Si alguien lo levanta, vuelve; si no, muere de verdad y no se puede revivir (`CaidasDeTropa`).
- **Bandos iguales**: en RTS y Bandera los dos corren, sostienen el punto, tiran granadas y usan el monte con las mismas reglas (`Bandos`).

## Reclutar

Cuatro secciones (tropa, escuadras, vehículos, apoyo). Lo que se ofrece y lo recomendado cambian según lo seleccionado.

## LA LIBRETA

Cinco actos, quince campañas, 45 misiones. Ficción inspirada en conflictos reales, contada por quienes atienden heridos: sin personas ni unidades
reales, sin gentilicios como enemigo, sin chicos en el combate (`UNI-CAMPANA-02`). Usa cuatro mapas que ya existían; cambian la luz, el clima,
la gente, la fauna y los objetivos. Para abrir una directo: `-mision a1c1m1`.

Los monstruos no entran en estas misiones a propósito: son guerras inspiradas en hechos reales. Tienen sus propios modos (Sal Negra, olas, La Plaga).
