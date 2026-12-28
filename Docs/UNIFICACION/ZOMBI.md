# Modo zombi contra la campaña

Pedido: que Sal Negra, olas y La Plaga tengan y funcionen como la campaña, con los mismos soldados y el mismo MVC.
Leído en el código; no es una medición. Nada de esta lista está hecho todavía, salvo la fila marcada.

**Causa de fondo.** El modo zombi es otro motor: `JuegoZombi` lee el teclado, mueve la cámara y dibuja el arma, y `SupervivienteZombi` hace de
soldado sin usar `Soldier`, `WeaponHolder`, `AiBrain` ni `PlayerInputDriver`. Lo nombran 61 archivos de juego y 19 de prueba.

| Tema | Campaña | Zombi hoy | Falta |
|---|---|---|---|
| Cuerpo | modelos originales | los mismos modelos, por adaptador | **hecho en esta rama** (`PielDeSoldado`) |
| Soldado | `Soldier` + ficha + fábrica | `SupervivienteZombi`, clase aparte | todo |
| Cámara | tercera persona, hombro, vista táctica | solo primera persona | tercera persona y táctica |
| Movimiento | correr, saltar, agacharse, cobertura | caminar a velocidad fija | los cuatro |
| Armas | arsenal por clase, cambio, cuchillo, granadas | una carabina de disparo instantáneo y un empujón | arsenal, cambio, cuchillo y granadas |
| Órdenes | seguir, ir, atacar, cubrir, rueda | ninguna: los bots deciden solos | todas |
| Cambiar de soldado | sí | no | sí |
| Caídos | sin límite en campaña; 10 s y muerte definitiva en Dominio, Bandera y RTS | 45 s, después 22; muere a la tercera | la misma regla |
| Levantar | 3,5 s sosteniendo (2 s el médico) | 4 s sosteniendo | la misma regla |
| Reclutar | tienda por secciones | en olas, compras con chapas (sin soldados); en Sal Negra, nada | reclutar en olas y refugios |
| HUD | escuadra, minimapa, objetivo | HUD propio, sin minimapa | el HUD común |
| Pausa y final | comunes | propios | los comunes |
| Guardado | por misión | por refugio, propio | se conserva: es del modo |
| Co-op | `CoopDeCampana` | `JuegoEnRed`, otra réplica | una sola réplica |

## Camino propuesto

Que el modo zombi corra **sobre** el motor de la campaña, no copiarle funciones de a una.

1. **Z1. Víctima común.** Los infectados persiguen y dañan a una interfaz, no a `SupervivienteZombi`. `Soldier` la cumple. Sin cambios para quien juega.
2. **Z2. Olas con `Soldier`.** Director heredado de `DirectorDeNivelBase`, fábrica, cámara, armas, órdenes, caídos y HUD de la campaña. Es el modo más chico: valida el camino.
3. **Z3. Reclutar en olas** con la tienda por secciones, pagando con chapas.
4. **Z4. Sal Negra**, los siete capítulos: puzles, refugios y especiales sobre `Soldier`.
5. **Z5. Red y limpieza**: `CoopDeCampana` para todo y se retiran `SupervivienteZombi` y su réplica.

**Riesgo.** Z4 y Z5 reemplazan lo que hoy está probado en red (Sal Negra 1 y 2 sobre Photon). Hasta Z3, el modo viejo sigue disponible.
