# Estado: OBJETIVO CUMPLIDO (27/12, 15:35 ART)
- MIL-PRE-CONTEO: 1235 candidatos, 1235 distintos, 0 variantes, 0 fallan, 134 familias. 11 pruebas MIL-PRE en verde (log de Logs/cola/mil_pre_t5.log).
- 1235 prefabs en Resources/Mil/Prefabs/p, atlas y videos en esta carpeta, galería y copia de SC_TestLevel en Scripts/Mil/Prefabs/Escenas.
- porton.sh: mismas fallas que la rama base coord-total (4 de suite, 9 de coherencia, 1 de ChecksTotal); no son de esta fase.

## Qué significa "distinto"
Silueta+profundidad 64x64 en 3 vistas o 2+ datos de comportamiento distintos (plan §3). No mide belleza ni balance.

## Flojo / sin verificar
- No se jugó en Play: puertas y barreras móviles, torretas y vehículos solo tienen las pruebas en modo edición.
- Números de juego (daño, vida, velocidad) sin balancear.
- Algunos estados activados casi no cambian; piezas oscuras o muy finas se ven poco; 3 piezas con algo de cara invertida (autos_civiles-05 9,5 %, fusiles_madera-05/09 ~2 %).
- Colores por pieza por encima del 3-6 de la guía (no cuesta materiales: hay uno solo).
