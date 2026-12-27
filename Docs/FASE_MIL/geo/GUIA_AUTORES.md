# Guía de autor de familias (leer entera antes de escribir)

Meta: cada familia tuya = **10 elementos que cuenten como distintos** (mínimo 9), bonitos y reconocibles.

## Archivos (solo estos dos por familia; nada más del repo se toca)
- `Assets/_Project/Scripts/Mil/Geo/Vista/Familias/Familia_<Nombre>.cs`
- `Assets/_Project/Resources/Mil/Geo/fichas/<familia>.txt`
Los `.meta` los crea `python3 Docs/FASE_MIL/geo/meta.py` (correlo al final). Sin git, sin Unity, sin `compilar_sombra.sh`.

## Ejemplos a imitar
`Familia_TanqueVertical.cs`, `Familia_SacosTerreros.cs`, `Familia_RocaSuelta.cs` y sus `.txt`.

## Datos
```
@familia|<nombre>|<grupo>|<Clase>|<bioma>|<solida 0/1>|<cobertura 0/1>
<familia>-01|<semilla entera distinta>|E:clave=valor;clave=valor|D:ancho=2.0;alto=3.0;fondo=2.0|C:m1=acero|etiqueta,etiqueta
```
Clase: Prop, Estructura, Vegetacion, Roca, Modular. `ancho/alto/fondo` deben aproximar el tamaño real en metros.
`E` = estructural (tipo, cantidades, módulos). **Cada elemento de la familia necesita una combinación E única**, y la forma tiene que
cambiar de verdad: solo cambiar color, escala o una cantidad casi invisible lo marca "variante" y no suma.
Regla medida: dos se confunden si sus máscaras de frente, perfil y planta (64×64, normalizadas al lado mayor) superan IoU 0,85 en las
TRES vistas y la profundidad difiere < 3 %. Variá proporciones de silueta: tipo de remate, planta, cantidad de cuerpos, voladizos, huecos.

## API (`ConstructorGeo c`; metros; y hacia arriba; giro = Euler en grados)
Lectura: `f.S("k","x")`, `f.I("k",3)`, `f.F("k",1f)`, `f.B("k")`, `f.Ancho/Alto/Fondo`, `c.Mat("m1","acero")`.
Azar determinista: `var r = c.Azar(clave);` `r.Azar(min,max)`, `r.Next(n)` (nunca UnityEngine.Random ni llamadas nativas:
tampoco Quaternion.Euler/AngleAxis/LookRotation/Slerp ni Mathf.PerlinNoise; usá `G.Euler(v)`, `G.Eje(eje,grados)*v`, `G.Hacia(a,b)`, `G.Ruido(p,semilla)`).

Formas (primer argumento = clave de material):
- `Caja(mat, centro, tam, bisel=0.03, giro)`  · `CajaRedonda(mat, centro, tam, radio, giro)` (cara: 300 triángulos) · `Bolsa(mat, centro, tam, giro)` (80)
- `Cilindro(mat, centro, radio, alto, giro, lados=16, bisel)` · `Tronco(mat, centro, radioBase, radioTope, alto, giro, lados)`
- `Revolucion(mat, pos, Vector2[] (radio,y) de abajo arriba, giro, lados=16, arco=360)` — jarrones, columnas, cúpulas, neumáticos
- `Esfera(mat, centro, radios, giro, lados)` · `Cupula(mat, base, radio, alto, giro, lados)`
- `Toro(mat, centro, radio, radioTubo, giro, lados, ladosTubo, arco)` (plano XZ)
- `Tubo(mat, Vector3[] camino, radio, lados=10, radioFinal)` — caños, ramas, barandas, cables
- `Barrido(mat, Vector2[] perfilCerrado (lateral,arriba), Vector3[] camino, cerrado, pos, giro)` — vigas, rieles, cordones, molduras
- `Loft(mat, Vector3[][] anillos, pos, giro)` — cascos, copas, formas orgánicas
- `Extrusion(mat, centro, Vector2[] contornoXY, fondo, giro, bisel)` — fachadas, carteles, hastiales, siluetas (contorno simple, sin huecos:
  para ventanas armá el paño con franjas/pilares y vidrios hundidos, o un contorno con muescas)
- `Arco(mat, base, luz, flecha, espesor, fondo, giro, segmentos)` · `Roca(mat, centro, radios, clave, ruido, giro, aplanarBase=0.5, subdiv=2)` (la base queda en centro.y - radios.y*(1-aplanarBase))
- `Lamina(mat, Vector3[,] grilla, pos, giro)` (doble cara: telas, chapas onduladas) · `Hoja(mat, base, largo, ancho, caida, giro, segmentos)` (nace en base hacia +Z)
- `Escalera(mat, base, ancho, alto, fondo, escalones, giro)` (sube hacia +Z, centrada en base)
- `Pieza(forma, mat, pos, giro, escala)` con `MallasMil.*` o tus propios triángulos (`Forma.P`, `Tri`, `Cuad`; normal = Cross(b-a,c-a); llamá `Orientar()` si es cerrada)

Ámbitos: `using (c.Grupo(pos, giro, escala)) {...}` · `using (c.Detalle()) {...}` (secundario: se omite de lejos) · `using (c.Fino())`
(remaches, solo LOD0) · `using (c.Torcer(gradosPorMetro))`, `Afinar(factorArriba, alto)`, `Doblar(metros, alto)`, `Deformar(v => ...)`.
Colisión (máx. 3; si no declarás ninguna y es sólida, una caja envolvente): `ColisionCaja(centro,tam,giro)`, `ColisionCapsula(centro,radio,alto)`, `ColisionEsfera(centro,radio)`.
Usá colisión propia cuando la caja envolvente taparía un hueco transitable (arcos, puertas, mesas, árboles → cápsula del tronco).
Los LOD1/LOD2 y el apoyo en y=0 son automáticos.

Materiales (solo estos 32): hormigon hormigon_oscuro ladrillo yeso piedra piedra_oscura tierra arena barro asfalto madera madera_oscura
acero acero_oscuro metal_claro oxido pintura_verde pintura_azul pintura_roja pintura_amarilla pintura_blanca lona goma vidrio hoja
hoja_seca corteza musgo agua luz_ambar luz_cian luz_roja. **Máximo 4 por elemento.** Guerra nocturna: tonos apagados, luces con moderación.

## Calidad (si falla, no suma)
Triángulos LOD0: Prop 150–1500 · Vegetacion 150–2500 · Roca 150–2000 · Modular 300–4000 · Estructura 500–6000. Apuntá a 600–2500
(detalle real, no relleno). Ninguna pieza suelta en el aire (cada pieza debe tocar, directo o por otras, lo que apoya en el piso).
≥3 piezas, algo curvo o biselado, lado mayor ≤ 40 m, menor ≥ 2 cm. Costo: preferí pocas piezas bien pensadas (< 120).

## Verificar (obligatorio)
```
bash Docs/FASE_MIL/geo/banco/banco.sh <familia> [<familia>...] -img <tu_scratch>/f.png
```
Debe decir `ok` en las filas. **Mirá la imagen** con Read: si algo se ve feo, roto, plano o no se reconoce como lo que es, rehacelo.
Si ves caras faltantes (agujeros) es un error de orientación de triángulos.

## Entrega
Informe final de máximo 6 líneas: familias hechas, distintos/candidatos por familia según el banco, problemas.
Si una familia no compila o no llega, decilo tal cual; no borres ni edites archivos ajenos.
