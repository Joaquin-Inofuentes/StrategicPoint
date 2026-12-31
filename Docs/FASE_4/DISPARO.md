# Fase 4, área C: disparo (rama `claude/f4-disparo`)

**Resumen:** zoom, cursor y desgaste andan en todos los modos con disparo.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| C1 zoom con clic derecho | Modo clásico (campaña, dominio, bandera, zombis y olas con escuadra, torreta, cañón) ya lo tenía; se agregó en moto, lancha, helicóptero y zombis/olas cooperativos (`Camera/ZoomDeMira`), con la mira frenada según el zoom. En el tanque ahora la mira también se frena. | `F4-DIS-01` y `06`; recorrido en Play con un ratón del sistema de entrada (12 filas OK). | Probarlo a mano. En táctil: en secuencias toma el botón APUNTAR si está; no se probó en un teléfono. |
| C2 cursor del clásico | `UI/CursorDeCombate` (mismo anillo de `AimUI` y mismas marcas de `MarcaDeImpacto`): impacto, destrucción, munición o recalentamiento. Reemplaza la cruz de las secuencias y el punto de los zombis en cooperativo. | `F4-DIS-02..04` y `06`. | La metralleta del tanque sigue con su mira propia. Invitado de cooperativo: la marca se estima por el punto de llegada (sin prueba en red). |
| C3 desgaste | `Vehicles/DesgasteVisual`: manchas (<75 %), humo (<55 %), chispas (<35 %), fuego (<20 %) en tanques, vehículos de secuencias (propio y enemigos con vida ≥ 4). La carcasa arde 8 s y queda humeando. | `F4-DIS-05` (tramos, sin colisionadores, animar sin basura), `F4-DIS-07` (piezas armadas en la carga, con `DesgasteVisual.Precargar`) y capturas. | El costo en cuadros en WebGL no se midió (son como mucho 23 piezas opacas por vehículo dañado). El convoy escoltado necesita que D/E devuelva `VehiculoEscoltado`. |

**Cambio de controles:** en zombis/olas cooperativos el clic derecho empujaba; ahora hace zoom y el empujón queda en [V], rueda apretada y LB del mando (LT pasa a zoom, como en el clásico).

**Recorrido en Play** (no entra en el portón): `XVFB=1 Tools/Linux/unity_cola.sh f4disparo -executeMethod SP.EditorTools.F4RecorridoDisparo.Correr -f4disparo` → `Logs/f4_disparo.tsv`.

**Archivos de otras áreas (cambios chicos):** `Player/PlayerInputDriver.Vehiculo.cs`, `Presentation/VehicleFxReactor.cs`, `Zombis/SupervivienteZombi.cs`, `Zombis/Escuadra/HudZombi.Historia.cs`.
