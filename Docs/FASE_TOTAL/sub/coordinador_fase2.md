# Fase 2 — integración (coordinador, 31/12)

Pedido del usuario (`Docs/PEDIDO_FASE_2.md` en la rama de la sesión principal): techos, móvil, pantalla inicial, pregunta del
tutorial y miniaturas, pantallas de carga, agarre zombi con F, todo responsivo y sonido. Se repartió en cinco sesiones; cada una
dejó su informe con lo que no probó. Este archivo cuenta cómo quedó junto.

## Qué entró

| Parte | Rama y commit | Informe | Pruebas nuevas |
|---|---|---|---|
| Techos e interiores | `claude/sub35-techos` d8d66e60 | `sub35.md` | `COH-INT-01` a `05` |
| Agarre zombi con [F] repetida | `claude/sub36-agarre` 87f729dc | `sub36.md` | ocho `FORCEJEO-*` |
| Sonido (212 sonidos × 10 variantes, entorno, galería) | `claude/sub37-sonido` 6d91bf16 | `sub37.md` | ocho `SON-*` |
| Controles táctiles | `claude/sub38-tactil` 8decc095 | `sub38.md` | `TOT-TACTIL-01` a `04` |
| Pantalla inicial, pregunta del tutorial, miniaturas, fichas de carga, voseo, créditos | `claude/sub39-menus` e4ac44a9 | `sub39.md` | cinco `TOT-INICIO-*` |

El botón CRÉDITOS lo hizo la sesión principal y sub39 lo trajo a la pantalla inicial.

## Qué hubo que hacer al unir

- **Un conflicto**: `HudZombi.cs` y `HudDeOlas.cs` (el voseo de sub39 y la línea de la vista de forcejeo de sub36 tocaban el mismo
  renglón). Quedó el texto en voseo con la línea del forcejeo.
- **Una sola idea de "hay pantalla táctil"**: el botón de forcejeo aparece también cuando manda la capa táctil del jugador
  (`VistaDeForcejeo.HayTactil`). Va abajo a la derecha, encima del botón de FUEGO: agarrado, el arma está trabada.
- **Una sola idea de "bajo techo"**: el sonido usa un rayo, y los techos de los niveles de zombis son chapas sin colisionador
  (en Sal Negra daba 0 interiores). Ahora pregunta al índice de interiores (`Interiores.HayTechoSobre`, techos registrados más
  piezas chatas). Prueba nueva `COH-INT-SONIDO`.
- **Los sonidos llegaron como punteros**: este clon tenía LFS en modo "no bajar" y las ocho pruebas `SON-*` fallaban por eso.
  Bajados los 2.120 archivos, pasan.

## Medido sobre la unión (antes de la verificación completa)

Compila. Suite: exit 0. Coherencia: 730 pruebas en total; corridas por área, todas en verde: `SON-` 8, `TOT-AUD` 5, `COH-AUD` 4,
`TOT-GAL` 12, `FORCEJEO` 8, `TOT-TACTIL` 4, `TOT-INICIO` 5, `TOT-UI` 7, `COH-INT` 6, `OLA-ESC` 8, `SAL-` 11.

## Verificación completa (31/12, 04:48 a 06:10 UTC, sobre el código 275e5cfb)

| Etapa | Resultado |
|---|---|
| Compilación | 0 errores |
| Suite | exit 0 |
| Tutoriales jugados | 64 pasos OK de 64 |
| Tipos de soldado jugados | 200 OK de 200 |
| Campaña jugada entera | 12 de 12 (Dominio al primer intento) |
| Coherencia entera | 717 OK de 730 en la corrida; 718 con `TOT-MOBA-ORIGINAL` reconfirmada |

Las 13 rojas de la corrida: las 12 conocidas (`TOT-DDA-ACERCA/BANDA/CAMBIO/CONVERGE`; `TOT-REN-BANDERA-CANTERA` 46 B,
`-BANDERA-RIO` 15 B, `-BASURA-NUEVA`, `-HORDA` 2 B, `-OLAS-BESTIARIO` 160 B, `-RTS` 37 B, `-MEDIANA`, `-MEDIANA-VERSIONADA`) y
`TOT-MOBA-ORIGINAL`, que saltó porque el voseo le puso tilde a una frase ("Volvé a ponerte de pie.") y la lista revisada todavía
la tenía sin tilde. Se corrigió la lista (no la prueba) y corrida sola pasa. `VIDA-ZOM-COSTO` y `MIL-PRE-COSTO`, que miden
milisegundos y a veces fallan, esta vez pasaron: siguen siendo inestables.

El zip de la fase 2 es `Builds/web/sp_web.zip` en `claude/video-final` 1e09c264 (186,2 MB, sha256
`7eb0e647db58330f55095b873dccf2a5d795b321d3f9d757ab49bf4531b69cd0`): se construyó con este mismo código.

Visto en el navegador y sin corregir (pasa a la fase 3, que rehace la pantalla inicial): CRÉDITOS no cierra con ESC; al cerrarlo
la grilla de modos pasa de 5 a 4 columnas; el botón de WhatsApp no se probó; sin agente de celular la página deja el lienzo fijo
en 1280×720.

## Lo que no está bien o no se sabe

- **Nadie escuchó los sonidos** ni jugó con un dedo en un celular, ni apretó [F] con la mano: todo lo de sonido, táctil y agarre
  está medido o simulado.
- Cada informe de las cinco sesiones tiene su lista de pendientes; los de más peso: bajo el puente del Nivel 3 el soldado sigue
  tapado; los edificios de una sola malla no se destapan; no se recrearon la música ni los motores; la capa táctil no cubre la
  vista táctica, el menú radial ni las torretas de vehículo; las ventanas viejas de cada modo siguen pensadas para 960×540; queda
  voseo sin pasar en textos guardados dentro de escenas.
- El mando físico cambió con la capa táctil (LT apunta, A salta, el stick maneja vehículos): no se probó con un mando.
- Con el agarre nuevo los compañeros y los bots se sueltan solos a los 4,6 s: el equilibrio de las arenas largas no se midió.
