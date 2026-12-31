# Fase 4, área C: disparo (rama `claude/f4-disparo`)

**Resumen:** zoom, cursor y desgaste andan en todos los modos con disparo.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| C1 zoom con clic derecho | Modo clásico (campaña, dominio, bandera, zombis y olas con escuadra, torreta, cañón) ya lo tenía; se agregó en moto, lancha, helicóptero y zombis/olas cooperativos (`Camera/ZoomDeMira`), con la mira frenada según el zoom. En el tanque ahora la mira también se frena. | `F4-DIS-01` y `06`; recorrido en Play con un ratón del sistema de entrada (12 filas OK). | Probarlo a mano. En táctil: en secuencias toma el botón APUNTAR si está; no se probó en un teléfono. |
| C2 cursor del clásico | `UI/CursorDeCombate` (mismo anillo de `AimUI` y mismas marcas de `MarcaDeImpacto`): impacto, destrucción, munición o recalentamiento. Reemplaza la cruz de las secuencias y el punto de los zombis en cooperativo. | `F4-DIS-02..04` y `06`. | La metralleta del tanque sigue con su mira propia. Invitado de cooperativo: la marca se estima por el punto de llegada (sin prueba en red). |
| C3 desgaste | `Vehicles/DesgasteVisual`: hollín sobre la misma malla del casco (<75 %, shader `Resources/Shaders/SP_Hollin`), humo (<55 %), chispas (<35 %) y fuego (<20 %) con tres sistemas de partículas compartidos y tope fijo (240/200/120). Se arma en la carga (`Precargar`). Orugas y ruedas no se manchan (por nombre). | `F4-DIS-05` (misma malla, tramos, sin colisionadores ni basura), `07` (armado en la carga) y capturas. | Los cuadros en WebGL no se midieron. El shader nuevo no se probó en una build web. |

**Cambio de controles:** en zombis/olas cooperativos el clic derecho empujaba; ahora hace zoom y el empujón queda en [V], rueda apretada y LB del mando (LT pasa a zoom, como en el clásico).

**Revisión de capturas (pedida por el coordinador)**
- Barra vertical al apuntar: era el cubo pivote del arma, que `Soldier.SetBodyVisible` encendía. Venía de antes y se veía en el juego. Corregido (`F4-DIS-08`).
- Soldado tapando el blanco en dominio y olas: la cámara está en el ojo del jugador (0,48 m arriba y 0,39 m adelante de su centro); el que se ve es un compañero parado adelante (en olas, Malena a 5,9 m). No se cambió.

**Recorrido en Play** (no entra en el portón): `XVFB=1 Tools/Linux/unity_cola.sh f4disparo -executeMethod SP.EditorTools.F4RecorridoDisparo.Correr -f4disparo` → `Logs/f4_disparo.tsv`.

**Archivos de otras áreas (cambios chicos):** `Player/PlayerInputDriver.Vehiculo.cs`, `Presentation/VehicleFxReactor.cs`, `Zombis/SupervivienteZombi.cs`, `Zombis/Escuadra/HudZombi.Historia.cs`, `Actors/Soldier.cs`.
