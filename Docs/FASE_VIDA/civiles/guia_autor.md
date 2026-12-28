# Guía para autores de familia (civiles)

Escribís SOLO dos archivos (más sus `.meta` no: los crea Unity):
- `Assets/_Project/Resources/Vida/Civiles/fichas/<familia>.txt` (8 filas)
- `Assets/_Project/Scripts/Vida/Civiles/Vista/Familias/Familia_<X>.cs`

Nada más. No toques la base, otras familias, ni git (ni add, ni commit, ni checkout). Si la base tiene un defecto, reportalo.

## Ejemplo de referencia (leelo entero)
`Familia_Salud.cs` y `fichas/salud.txt`: 8/8 verificados en Play. Leé también `Vista/Pose.cs`, `Vista/CuerpoCivil.cs` (Pieza, Caja, Cilindro, Barra, Portar: qué hace cada `porte` y dónde queda el origen del objeto) y `Vista/Prendas.cs` (prendas disponibles).

## Ficha
`id|codigo|nombre|alto|complexion|edad|prendas|objeto|porte|rutina|reaccion|pierna,torso,brazo,cuello,cabeza,hombros,cadera,encorvado|piel,ropa,pantalon,detalle,pelo|rasgo`
- id `<familia>-01..08`; códigos: el rango que te asignen. Comentarios con `#` al inicio de línea.
- complexion: delgada media atletica robusta corpulenta panzona. edad: nino adolescente joven adulto mayor anciano.
- reaccion: corre tirado congela manos socorre esconde grita filma (usá variadas, ideal las 8 una vez).
- porte: nada mano manos hombro cabeza espalda bajobrazo bandolera empuja arrastra baston vertical pecho.
- `rutina` = nombre de la animación propia, único en TODO el catálogo (mirá las otras fichas), nunca quieto/caminar/correr/atacar/dano/morir ni tirado/manos/congelado/socorrer/esconder/gritar/filmar/agachado.
- Proporciones: fracción del alto. pierna 0.38–0.52, torso 0.27–0.38, brazo 0.30–0.47, cuello 0.02–0.07, cabeza 0.12–0.24, hombros 0.17–0.33, cadera 0.14–0.30, encorvado 0–1. pierna+torso+cuello+cabeza entre 0.93 y 1.02 (si no, la coronilla no coincide con `alto`).

## Qué cuenta como tipo distinto (lo mide la máquina)
1. Firma (complexión+edad+prendas+objeto+rutina+reacción) distinta en 2 casillas o más dentro de la familia.
2. Proporciones: entre CADA par de la familia, al menos 2 de los 8 números difieren 15 % o más (relativo al mayor). Elegí valores de 2 o 3 niveles bien separados y armá una tabla antes de escribir.
3. Silueta 64×64 (frente, perfil, planta; quieto y media zancada) contra TODOS los civiles: confunde si 2 de 3 vistas tienen IoU > 0.80. Lo que la cambia: prendas de volumen, objeto y porte, estatura relativa, complexión.
4. La trayectoria de pies, cabeza y manos de la rutina (16 muestras en 4 s) correlaciona < 0.85 con la de cualquier otro. Usá ritmos y direcciones propias (no todos "mano derecha sube y baja").
Sin rejillas: cada tipo con nombre real, rasgo propio y escena propia. Nada generado por bucle.

## Rutina (método `Rutina`)
- Función pura de `t` (nada de azar, reloj ni estado), CÍCLICA con periodo que divida a 4 s (0.5, 0.8, 1, 1.333, 2, 4) y sin saltos: en t=0 y t=4 la misma pose.
- Ningún hueso gira más de 20° por cuadro a 30 fps (evitá movimientos enormes en menos de 0.4 s y manos IK muy pegadas al hombro).
- Al menos 3 huesos se mueven 5° o más (sumá girar/cabeza si la acción es chica).
- Pies en el piso (la IK los planta); podés desplazarlos con pieI/pieD, sin bajarlos de 0.
- Las manos deben tocar de verdad el objeto: preferí mover el objeto (`p.Objeto(pos, giro)`) y poner las manos en sus agarres (`agarraI/agarraD`, con `c.AgarreI/AgarreD` fijados en `Vestir`), u `objetoEnManoD`.
- `p.puesto = true` muestra el puesto de trabajo (yunque, mesa, pozo…) armado en `Hueso.Puesto` (origen en el piso bajo el civil, +Z al frente). Solo se ve en la rutina.
- Posiciones de manos y objeto en fracción del alto (H); las piezas de malla en metros.

## Presupuesto
1200–3500 triángulos por civil (la base ya da ~1700; no pongas cientos de esferas). Sin materiales nuevos: color por pieza (el último argumento `luz: true` para algo que brilla).

## Cómo probar (desde la raíz del repo)
```
Tools/Linux/compilar_sombra.sh            # rápido; si falla por un archivo de OTRA familia, esperá 1 minuto y repetí
XVFB=1 Tools/Linux/unity_cola.sh previa_<familia> -quit -executeMethod SP.EditorTools.HerramientasCiviles.Previa -familia <familia>
cat Logs/civiles/previa_<familia>.txt     # distinto/VARIANTE y fallas ANIM
# mirá Logs/civiles/previa_<familia>.png: columnas = frente, perfil, caminando, rutina t=0, .5, 1, 1.5, 2, 2.5, 3
```
La cola de Unity es compartida (un editor por vez): no la saltees ni llames a Unity directo. Si un comando tarda más de 10 min, corrélo en segundo plano y esperá. No corras el modo Play (lo hace el integrador).

Terminás cuando: los 8 dicen `distinto`, cero líneas ANIM, y miraste el PNG y cada tipo se reconoce por su oficio (objeto en la mano, puesto, ropa; nada flotando ni atravesando el cuerpo de forma grosera). Informe final: tabla corta id–nombre–rutina–reacción, y lo flojo o no resuelto dicho de frente.

## Aprendido en la primera tanda (leelo)
- Niños: piernas de 0,43 m o más, o saltan más de 20° al caminar y correr.
- Nada de saltos con los dos pies en el aire (la prueba lo marca como flotar).
- El objeto en `quieto` no puede pasar el piso: el punto más bajo tiene que quedar entre -3 y +2 cm.
- Los nombres de rutina ya usados: `grep -hv "^#" Assets/_Project/Resources/Vida/Civiles/fichas/*.txt | cut -d'|' -f10`.
- La prenda `capa` se ve como tablas planas en personajes encorvados: evitala.
- Antes de leer `previa_*.txt` comprobá que salió `[cola] ... exit=0` (si no, es el viejo).
- Puestos y objetos grandes que no tapen la cara ni el oficio vistos desde 35° (la cámara de la columna de rutina).
- Con `porte` hombro, no pongas `AgarreD` en el origen del objeto (el brazo salta): corrélo ~14 cm a lo largo del mango.
