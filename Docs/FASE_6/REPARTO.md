# Fase 6 (celular): reparto

Pedido: [`../PEDIDO_FASE_6.md`](../PEDIDO_FASE_6.md). Reglas de código: [`../FASE_5/REGLAS_REFACTOR.md`](../FASE_5/REGLAS_REFACTOR.md), en especial las de la fase de celular. Base: `claude/fase6`.

| Parte | Rama | Dueña de |
|---|---|---|
| T. Control táctil, tutorial y RTS | `claude/f6-tactil` | `Player/` (entrada táctil), `Tutorial/`, `Rts/` (entrada), `Dominio/` (entrada), textos y voces por dispositivo |
| U. Interfaz que escala y se lee | `claude/f6-ui` | escalado de los lienzos, zonas seguras y tamaños de letra de `UI/`, `Presentation/` y los HUD de cada modo |

- El botón táctil lo dibuja T; U define escala, márgenes y tamaño mínimo (48 px de dedo en 720x1600) en un solo componente que T usa. U lo entrega primero.
- Medidas: 1600x720 (TCL 30 SE, horizontal), 720x1600, 1280x720, 1920x1080, 2400x1080, 1024x768, 844x390.
- En computadora no cambia nada de lo que se ve ni de los controles.
- `git lfs pull` al empezar y después de cada unión. Nada de Photon, App ID, `csc.rsp` ni claves. Sin PR, sin publicar.
- Antes de entregar: `verificar.py` y `porton.sh <etiqueta> --rapido`. El build web, los videos y el portón completo los hace el coordinador.
