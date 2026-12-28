# Errores en los logs del video final

**En diez palabras:** cuatro arreglos probados; el error de índice es de Unity.

## Arreglado (prueba roja antes, verde después)

| Aviso | Causa | Prueba |
|---|---|---|
| Suscripciones vivas al descargar (historia, dominio, bruma) | El ámbito se cerraba antes de que el puente soltara sus partes | `SpBridgeTests.AlDescargarLaEscena_...` |
| Victoria sin punto (nivel 1) | La aldea no daba posición de objetivo | `SpBridgeTests.EnLaAldea_...` |
| `ProjectilePool` sin prefab (RTS), aviso falso | `Awake` corría antes de `Configure` | `COH-AVI-01` |
| `BoxColliders created at Runtime` (Operación) | 12 hojas y jambas sin collider en el prefab | `COH-AVI-02` |
| Torre objetivo sin contorno | Dos ids para el mismo objeto | `COH-AVI-03` |

## Sin arreglo posible en el juego

`ArgumentOutOfRangeException` al cargar `SC_Operacion`, `SC_Gameplay` y `SC_Nivel3`: sale de
`UnityEditor.Search.SearchDatabase.GetDefaultSearchDatabase` (indexador del Editor al arrancar).
No pasa por código del proyecto y no aparece en el ejecutable.

## Pendiente

- Aviso `Nature/Soft Occlusion` de los árboles del terreno: es de arte, no se tocó.
- Siete pruebas EditMode de `E_VFX` fallan también sin estos cambios (arquitectura, reemplazos, renderer data, archivo bloqueado).

Antes de correr Unity: `git lfs pull`. Con punteros en vez de archivos aparecen cientos de errores falsos.

Puerta rápida (`porton.sh errores --rapido`): OK, sin rojas nuevas.
