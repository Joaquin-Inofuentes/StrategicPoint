# Fase "Mil": 1000 efectos, 1000 geometrías de entorno, 1000 prefabs

## Pedido textual del usuario
> Quiero que crees 3 sesiones para otras 3 ramas nuevas del mismo repo. Q únicamente se focalizaran en crear mil efectos visuales
> Mil geometrias de enviroment acordé
> Y mil prefabs variados de armas, vehículos, interactúables etc
>
> Cada sesión queiro q de descarga habilidades y skills y plugins de muchos repos y todas las sesiones q usen docenas de agentes en simultáneo y bien organizados y todo optimizado
>
> Y lo de geometrias subamos un poquito el nivel geométrico y siempre todo con el principio y interfaces q venimos trabajando bien marcado el principio del MVC
>
> Quiero que primero el plan lo hagas tu luego pásaselo a fable para que lo mejore y recién con ese plan crea las sesiones que hagan falta y destina los objetivos goal y loop si hace falta si o si deben llegar a mil de cada situación
>
> Y no me importa el consumo me importa solo la calidad y cantidad
> Y siempre en horas par ejemplo 14:00 15:00 y así... Reporten el progreso y en base al pasado cuánto falta para q terminen y vayan mandando videos o atlas jpg para visualizar cada 100 o 200 logrados

## 0. Punto de partida verificado (rama `origin/claude/coord-total`, 916adb40)
| Hecho | Consecuencia |
|---|---|
| Todo `SP.*` compila en Assembly-CSharp (los únicos asmdef son de `Assets/E_VFX`) | MVC se aísla por carpeta + espacio de nombres y se prueba por escaneo de texto, no por ensamblado |
| `Tools/Ci/verificar_estatico.py`: todo archivo de Assets con su `.meta`; prohibido `Camera.main` y `Resources.Load` directo | Los agentes escriben el `.meta`; cargar con `SP.Core.RecursosCache.Cargar<T>(ruta)` |
| Pruebas: método estático con `[Coherencia("ID ...")]` en `partial class SP.EditorTools.ChecksCoherencia`; corre con `-executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh <prefijo>` | Las pruebas `MIL-*` van en `Mil/<Cat>/Editor/ChecksCoherencia.Mil<Cat>*.cs`, sin tocar archivos ajenos |
| Catálogo por texto ya probado: `SP.Bestiario.CatalogoDeEnemigos` (`Resources/Bestiario/enemigos.txt`, filas con `|`, `conteo.txt` escrito por `TOT-BES-CONTEO -escribirConteo`) y máscaras de silueta en CPU `SiluetasEnMascara` (64×64, IoU) | Mismo patrón para los tres catálogos; la prueba de distinción corre con `-nographics` |
| VFX: `SP.Vfx.Vfx` (fachada), `VfxNucleo` (`Emitir(Capa,…)`, `Figurar(Forma,…)`, `Trazar`, `Alumbrar`, `Escribir`, `Simular`, `ParticulasVivas`; topes 3500 partículas, 48 figuras, 24 rayos, 4 luces; `AlfaMaximoDeBrillo` 0,7), `VfxRecetas`, `VfxMallas`, `VfxTexturas`; además `SP.Efectos.RecetaDeParticulas`/`FabricaDeParticulas`/`PresupuestoDeEfectos` | Los 1000 efectos son recetas de datos interpretadas sobre ese núcleo; solo 12 `Capa` y 5 `Forma`: hay que ampliar primitivas en carpeta propia |
| Mallas: `SP.Enemigos.MallaProcedural` (`Caja(tam,bisel)`, `Revolucion`, `Cilindro`, `TroncoDeCono`, `Cupula`, `Capsula`, `Anillo`, `Cuna`; caras planas, con caché), `KitDeEnemigo.Pieza/Nodo/Material`, `SP.Ambiente.KitDeAmbiente.Solido/Caja/Combinar`, `MallasDeAmbiente.Embudo` | Base del kit; el "escalón" geométrico se agrega encima, no se reescribe |
| Juego: `IWeapon { bool TryFire(Vector3 origin, Vector3 direction); float CooldownRemaining }`; `WeaponHolder` solo conoce 8 `WeaponKind` (`WeaponCatalog.Spec`); `ProjectilePool.Activo.Spawn(pos, dir, shooterId, team, damage, color, explosionRadius, gravity, …)`; `Vehicle` + `VehicleMotor.Configurar(velMax, acel)` + `TurretWeapon`; `IInteractable { GetPrompt/CanInteract/Interact(PlayerInputDriver) }` (2 implementaciones hoy); `IPoolable { OnSpawn; OnDespawn }` + `ObjectPool<T>`; `IEstadoGuardable { ClaveEstado; CapturarEstado/RestaurarEstado(Dictionary<string,string>) }`; `SP.Ambiente.IConBando { Bando Bando }` | Las armas nuevas implementan `IWeapon` por sí mismas (no se amplía el enum); vehículos e interactuables usan los componentes existentes |
| Cola de Unity: corrida tibia 30–220 s; importación en frío de un contenedor nuevo 20–75 min; `Library` 7,4 GB; `.git` 4,5 GB; 24 000 archivos | Unity es el cuello de botella: se corre por tanda, no por elemento |

## 1. Sesiones y ramas
| Sesión | Rama | Carpetas propias | Espacio de nombres | Entregable |
|---|---|---|---|---|
| VFX | `claude/mil-vfx` | `Assets/_Project/Scripts/Mil/Vfx`, `Assets/_Project/Resources/Mil/Vfx`, `Docs/FASE_MIL/vfx` | `SP.Mil.Fx` | 1000 efectos |
| Geometría | `claude/mil-geo` | `…/Scripts/Mil/Geo`, `…/Resources/Mil/Geo`, `Docs/FASE_MIL/geo` | `SP.Mil.Geo` | 1000 geometrías de entorno |
| Prefabs | `claude/mil-prefabs` | `…/Scripts/Mil/Prefabs`, `…/Resources/Mil/Prefabs`, `Docs/FASE_MIL/prefabs` | `SP.Mil.Piezas` | 1000 prefabs (armas, vehículos, interactuables, etc.) |

Base de las tres: `claude/coord-total`. Sin pull requests; cada sesión empuja solo a su rama. Ninguna sesión depende de la rama de otra (Prefabs no espera el kit de Geo: usa `MallaProcedural` y sus propias extensiones; se unifica al fusionar). Fuera de la carpeta propia solo se toca `Mil/Comun` (texto fijo, §2.1) y, al final, un enganche mínimo del integrador. El espacio de nombres no es `SP.Mil.Vfx` a propósito: chocaría con la clase `SP.Vfx.Vfx`.

## 2. Arquitectura MVC (obligatoria)
Carpetas por sesión: `Modelo/`, `Vista/` (y `Vista/Familias/`), `Controlador/`, `Editor/`.
- **Modelo** (`*.Modelo`): fichas inmutables + catálogo + lector de texto. Sin `using UnityEngine`, sin escena, sin azar global. Colores como clave de paleta; vectores como números.
- **Vista** (`*.Vista`): arma malla, material, partículas y sonido a partir de una ficha; determinista por `Semilla`. No referencia `*.Controlador`, `SP.Combat`, `SP.Vehicles`, `SP.Player`, `SP.Ai` ni consulta física.
- **Controlador** (`*.Controlador`): crea, recicla y conecta con el juego. Único lugar que implementa `IPoolable`, `IInteractable`, `IWeapon`, `IConBando`, `IEstadoGuardable` y que llama a `SP.Vfx`, `ObjectPool`, `ProjectilePool`, `Vehicle`. Habla con la vista por interfaz.
- Prueba `MIL-<CAT>-MVC` (escaneo de `using` y nombres por carpeta; también `python3` sin Unity): falla ante cualquier violación de las tres reglas.

### 2.1 Contrato común (texto fijo; idéntico en las tres ramas; nadie lo edita)
`Assets/_Project/Scripts/Mil/Comun/Modelo/ModeloMil.cs`
```csharp
using System.Collections.Generic;
namespace SP.Mil
{
    public interface IFichaMil
    {
        string Id { get; }                        // "<familia>-<nn>", único
        string Familia { get; }
        int Semilla { get; }
        string Firma { get; }                     // solo parámetros estructurales; sin color, escala ni nombre
        IReadOnlyList<string> Etiquetas { get; }
    }
    public interface ICatalogo<TFicha> where TFicha : class, IFichaMil
    {
        IReadOnlyList<TFicha> Todos { get; }
        IReadOnlyList<string> Familias { get; }
        TFicha Buscar(string id);                 // null si no existe
        IReadOnlyList<TFicha> Familia(string nombre);
        int Distintos { get; }                    // medido; lo escribe MIL-<CAT>-CONTEO
        bool EsVariante(string id);
    }
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class FamiliaMilAttribute : System.Attribute
    {
        public readonly string Nombre, Grupo;
        public FamiliaMilAttribute(string nombre, string grupo) { Nombre = nombre; Grupo = grupo; }
    }
}
```
`Assets/_Project/Scripts/Mil/Comun/ContratosMil.cs`
```csharp
using UnityEngine;
namespace SP.Mil
{
    public interface IVistaMil<TFicha> where TFicha : class, IFichaMil
    {
        GameObject Armar(TFicha ficha, Transform padre, int lod = 0);   // Geo y Piezas
    }
    public interface IFabricaMil<TFicha> where TFicha : class, IFichaMil
    {
        ICatalogo<TFicha> Catalogo { get; }
        GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null);
        void Devolver(GameObject instancia);
    }
}
```
El plan original ponía `Crear` en el catálogo; se separa: el catálogo es Modelo y la fábrica es Controlador. VFX no devuelve `GameObject`: su vista es `IReproductorFx` (§5).
- **`.meta` escritos a mano** (todo `Mil/**` y `Resources/Mil/**`): `guid` = `printf 'SP.Mil:%s' "<ruta desde la raíz del repo>" | md5sum`. Así las carpetas y archivos compartidos coinciden entre ramas y fusionan sin conflicto.
- **Datos**: un archivo por familia `Resources/Mil/<Cat>/fichas/<familia>.txt`, una fila por elemento: `id|semilla|E:clave=valor;…|D:clave=valor;…|C:clave=valor;…|etiquetas`. `E` estructural (conteos, módulos, perfiles: forma o comportamiento), `D` dimensión continua, `C` cosmético (color, nombre). `Firma` = familia + valores `E`. Un archivo por familia evita conflictos entre agentes.
- **Familias**: una clase por familia en `Vista/Familias/Familia_<Nombre>.cs` con `[FamiliaMil("nombre","grupo")]`, descubierta por reflexión (sin registro central que editar).
- **Conteo**: `Resources/Mil/<Cat>/conteo.txt` (`distintos=`, `total=`, `variante <id>: <id con el que se confunde>`), escrito solo por `MIL-<CAT>-CONTEO -escribirConteo`; la prueba falla si quedó viejo.

## 3. Qué cuenta como uno (no inflar el número)
Meta por sesión: **≥1000 distintos, ≥120 familias, ninguna con más de 15**. Se producen ~1100 candidatos porque la prueba descarta. Reglas comunes, en este orden:
1. `Firma` única en el catálogo y, dentro de la familia, diferencia en ≥1 parámetro `E`. Cambiar solo `D` o `C` no cuenta.
2. Descriptor medido en CPU (sin GPU), comparado contra **todos** los demás; el que se confunde con uno anterior es *variante* y no suma.
3. Calidad (§4) en verde; si no, no suma.

| Categoría | Descriptor | Se confunden si |
|---|---|---|
| Geometría | Máscara + mapa de profundidad 64×64 de frente, perfil y planta, normalizados a la dimensión mayor (la escala no cuenta); rasterizador de `SiluetasEnMascara` generalizado a un `Transform` | En las 3 vistas IoU > 0,85 y diferencia media de profundidad < 3 % |
| VFX | Tras `Simular` con semilla fija, en t = 10 %, 40 % y 80 % de la duración: histograma 32×32 (frente y planta) de partículas ponderado por tamaño×alfa, sin color y dividido por la escala, + conteo de figuras/rayos/luces y partículas vivas | Firma de pasos igual, o correlación > 0,85 en los 3 instantes y conteos dentro de ±20 % |
| Prefab | Geometría como arriba + vector de comportamiento medido (arma: cadencia, proyectiles por disparo, alcance, radio, gravedad, modo; vehículo: asientos, velocidad, giro, armas, tracción; interactuable: tipo de acción, estados, efecto) | Geometría confundida **y** comportamiento con menos de 2 casillas distintas (o solo números ±25 %) |

El informe da siempre: candidatos, distintos, variantes (con su par), fallan calidad, familias. Umbrales fijos desde el piloto: no se aflojan para llegar al número; si no alcanza, se agregan familias.

## 4. Calidad automática (por elemento, pruebas `MIL-<CAT>-*`)
`-INST` se crea y se devuelve sin excepciones ni objetos huérfanos · `-ROSA` ningún material sin shader · `-NORMALES` posiciones, normales y tamaños finitos y normales no nulas (hubo un NaN en bloom por normales nulas) · `-TOPE` triángulos/partículas/renderers/materiales dentro de presupuesto · `-PIVOTE` base en y=0 ±1 cm · `-COLISION` colisionador donde corresponde, simple (≤3 primitivas o convexo ≤64 vértices) · `-POOL` 200 ciclos sin crecer · `-ATLAS` aparece en su atlas · `-COSTO` armar ≤2 ms de mediana (VFX: ≤0,5 ms por cuadro con 10 simultáneos) · `-MVC` · `-CONTEO`.
Presupuestos: prop 150–1500 triángulos, estructura 500–6000, vehículo 1500–8000, arma 300–2500; ≤4 materiales por elemento y ≤32 materiales compartidos por sesión (por clave de paleta: `KitDeAmbiente.Solido`, `KitDeEnemigo.Material`, `SP.Efectos.PaletaDeCampo`); VFX ≤400 partículas vivas por efecto, ≤1 luz, brillo aditivo con alfa ≤ `VfxNucleo.AlfaMaximoDeBrillo`, respeta `Vfx.Apagado` y `PresupuestoDeEfectos.Factor`.

## 5. Encargo de la sesión VFX (`claude/mil-vfx`)
**Objetivo:** `MIL-VFX-CONTEO` ≥1000 distintos, ≥120 familias, calidad en verde, usable por `SP.Mil.Fx.FxMil.Lanzar`.
**Contrato:**
```csharp
namespace SP.Mil.Fx.Modelo {
  public enum TipoDePaso { Chorro, Corona, Bola, Lluvia, Espiral, Figura, Rayo, Luz, Cinta, MallaQueCrece, Sello, Sonido }
  public sealed class PasoFx { public TipoDePaso Tipo; public string Capa, Forma, Paleta; public int Cuenta; public float Retardo, Duracion, Velocidad, Abanico, Tamano, Vida, Gravedad, Radio; }
  public sealed class FichaFx : IFichaMil { /* + */ public string Uso; public float Duracion; public bool Sigue; public IReadOnlyList<PasoFx> Pasos; }
  public sealed class CatalogoFx : ICatalogo<FichaFx> { public static CatalogoFx Actual { get; } }
}
namespace SP.Mil.Fx.Vista {
  public readonly struct PedidoFx { public readonly Vector3 Punto, Normal; public readonly float Escala; public readonly Color? Tinte; public readonly Transform Sigue; }
  public interface IReproductorFx { void Paso(SP.Vfx.VfxNucleo n, FichaFx f, PasoFx p, in PedidoFx pedido, float fase); }
}
namespace SP.Mil.Fx.Controlador {
  public static class FxMil {            // agenda los retardos, respeta presupuesto, todo pooled
    public static int Lanzar(string id, Vector3 punto, Vector3 normal, float escala = 1f, Color? tinte = null);
    public static int Seguir(string id, Transform a, float segundos);
    public static void Quitar(int manejador);
  }
}
```
**Reutilizar:** `VfxNucleo` para partículas/figuras/rayos/luces/textos; `VfxMallas`, `VfxTexturas`, `RecetaDeParticulas`, `SelloDeSuelo`, `CintaDeSuelo`, `KitDeAmbiente.SonarEn`. Primitivas nuevas (capas y texturas 64 px por código, cintas, mallas que crecen, sellos) en `Mil/Vfx/Vista`, sin modificar el enum `Capa` ni `VfxRecetas`; comparten tope con `PresupuestoDeEfectos`.
**Familias (138 → 1140 candidatos):**
| Grupo | Familias | Elementos |
|---|---|---|
| Impactos por superficie y calibre | 12 | 100 |
| Explosiones y detonaciones | 12 | 100 |
| Bocas de fuego, casquillos y trazadoras | 10 | 80 |
| Proyectiles y estelas | 10 | 85 |
| Fuego, humo y brasas | 12 | 100 |
| Agua, barro, nieve y clima | 12 | 100 |
| Electricidad, energía y arcano | 12 | 100 |
| Habilidades de área (MOBA) | 14 | 120 |
| Estados sobre unidades | 10 | 85 |
| Avisos, telegráficos y marcadores RTS | 8 | 60 |
| Vehículos y maquinaria | 8 | 60 |
| Muertes, apariciones, infección y tóxico | 10 | 80 |
| Entorno vivo e interactuables | 8 | 70 |
**Integración real:** galería `SC_GaleriaMilFx` (navegable por grupo/familia); 30 efectos cableados a eventos existentes (impactos y explosiones por `SuperficieVfx`/`ExplosionVfx`, estados, habilidades MOBA) detrás de un ajuste, sin cambiar firmas de `SP.Vfx.Vfx`.
**Evidencia:** cada 100 distintos, atlas 10×10 (cuadro en t = 40 %) + video ≤30 s 720p de esos 100 (`Tools/Linux/montar_video.sh`, `XVFB=1`).

## 6. Encargo de la sesión Geometría (`claude/mil-geo`)
**Objetivo:** `MIL-GEO-CONTEO` ≥1000 distintos, ≥120 familias, calidad en verde, colocables por `DecoradorMil`.
**Contrato:**
```csharp
namespace SP.Mil.Geo.Modelo {
  public enum ClaseGeo { Prop, Estructura, Vegetacion, Roca, Modular }
  public sealed class FichaGeo : IFichaMil { /* + */ public ClaseGeo Clase; public string Bioma, Paleta; public float Ancho, Alto, Fondo; public bool Solida, Cobertura; public IReadOnlyDictionary<string,string> E, D; }
  public sealed class CatalogoGeo : ICatalogo<FichaGeo> { public static CatalogoGeo Actual { get; } }
}
namespace SP.Mil.Geo.Vista {
  public interface IFamiliaGeo { void Armar(FichaGeo f, ConstructorGeo c, int lod); }   // una por familia
  public sealed class ConstructorGeo { /* Pieza(malla, claveMaterial, pos, giro), Colision(...), Raiz */ }
  public static class MallasMil { /* Barrido(perfil, trayectoria), Loft, BiselRedondo, Arco, Escalera, Torcer/Doblar/Afinar, Ruido, SuavizarPorAngulo(40°), UvCaja */ }
  public sealed class VistaGeo : IVistaMil<FichaGeo> { }
}
namespace SP.Mil.Geo.Controlador {
  public sealed class FabricaGeo : IFabricaMil<FichaGeo> { public static FabricaGeo Actual { get; } }
  public static class DecoradorMil { public static int Vestir(Transform raiz, Bounds zona, string bioma, int semilla, float densidad); }  // respeta NavMesh y pasillos
}
```
**Nivel geométrico (medible, `MIL-GEO-NIVEL`):** cada elemento tiene ≥1 rasgo curvo o biselado (barrido, revolución, loft o bisel redondo), forma primaria + detalle secundario (≥3 piezas o ≥20 % de triángulos en detalle), normales suavizadas por ángulo con aristas duras, UV por caja, LOD0/1/2 (LOD1 ≤50 %, LOD2 ≤20 % de triángulos) con `LODGroup`, colisión simplificada. Se regenera el LOD bajando `lados`, no decimando. Mediana de triángulos LOD0 ≥2× la del kit actual, sin salir del presupuesto ni del estilo.
**Reutilizar:** `MallaProcedural` (caché por pedido), `KitDeEnemigo.Pieza/Nodo`, `KitDeAmbiente.Solido/Combinar`, `MallasDeAmbiente.Embudo`; referencia de estilo y paleta: `Assets/_Project/Prefabs/Escena` y `Materials/Operacion`. Sin `.asset` de malla versionados: la malla sale de la ficha.
**Familias (132 → 1100 candidatos):**
| Grupo | Familias | Elementos |
|---|---|---|
| Fortificación y trinchera | 12 | 100 |
| Edificios modulares urbanos (fachadas, techos, esquinas) | 14 | 120 |
| Mobiliario urbano y señalización | 12 | 100 |
| Industrial (tanques, tuberías, silos, grúas) | 14 | 120 |
| Vial, vías y puentes | 10 | 85 |
| Vegetación | 12 | 100 |
| Rocas, acantilados, cuevas y cráteres | 10 | 85 |
| Ruinas y destrucción | 12 | 100 |
| Rural y campamento | 10 | 80 |
| Puerto, río y costa | 8 | 60 |
| Interiores (búnker, laboratorio, depósito) | 10 | 80 |
| Estructuras de modo (MOBA, RTS, CTF, zombis) | 8 | 70 |
**Integración real:** galería `SC_GaleriaMilGeo`; `DecoradorMil.Vestir` aplicado con semilla a 2 niveles existentes en una escena copia (no se editan las escenas originales), con `NavMesh` y rutas del piloto intactas.
**Evidencia:** cada 100 distintos, atlas 10×10 (vista 3/4, misma luz) + un segundo atlas de siluetas.

## 7. Encargo de la sesión Prefabs (`claude/mil-prefabs`)
**Objetivo:** `MIL-PRE-CONTEO` ≥1000 distintos, ≥120 familias, calidad en verde, cada uno usable en juego.
**Contrato:**
```csharp
namespace SP.Mil.Piezas.Modelo {
  public enum ClaseDePieza { Arma, Vehiculo, Interactuable, Destructible, Objetivo, Desplegable }
  public sealed class FichaDePieza : IFichaMil { /* + */ public ClaseDePieza Clase; public string Paleta; public IReadOnlyDictionary<string,string> E, D; }
  public sealed class DatosDeArma { public int Dano, Cargador, Perdigones; public float Cadencia, Recarga, Dispersion, Radio, Velocidad, Gravedad; public string Modo; }   // mismas magnitudes que WeaponCatalog.Spec
  public sealed class DatosDeVehiculo { public int Vida, Asientos; public float VelMax, Aceleracion, Giro; public string Traccion, Armas; }
  public sealed class DatosDeInteraccion { public string Accion, Texto, Efecto; public int Estados, Usos; public float Segundos; public string RolRequerido; }
  public sealed class CatalogoDePiezas : ICatalogo<FichaDePieza> { public static CatalogoDePiezas Actual { get; } }
}
namespace SP.Mil.Piezas.Vista {
  public interface IFamiliaDePieza { void Armar(FichaDePieza f, ConstructorDePieza c, int lod); }
  public interface IVistaDePieza { Transform Boca { get; } void Estado(int estado, float progreso); void Disparo(); void Dano(float vida01); }
}
namespace SP.Mil.Piezas.Controlador {
  public sealed class ArmaMil : MonoBehaviour, SP.Combat.IWeapon, SP.Core.IPoolable { }        // dispara con ProjectilePool.Activo.Spawn
  public sealed class VehiculoMil : MonoBehaviour { }                                         // configura Vehicle + VehicleMotor (+ TurretWeapon)
  public sealed class InteractuableMil : MonoBehaviour, SP.Interaction.IInteractable, SP.Core.IEstadoGuardable, SP.Ambiente.IConBando { }
  public sealed class FabricaDePiezas : IFabricaMil<FichaDePieza> { public static FabricaDePiezas Actual { get; } }
}
```
**Prefab real y liviano:** `Resources/Mil/Prefabs/p/<id>.prefab` = raíz con el controlador y una vista `[ExecuteAlways]` que arma malla y colisión desde la ficha al habilitarse (sin mallas embebidas; ≤20 KB por prefab). Los genera `Editor/HornoDePiezas` en una corrida por tanda.
**Reutilizar:** `IWeapon`, `ProjectilePool`/`Projectile`, `WeaponCatalog.Spec` como referencia de balance, `Vehicle`/`VehicleMotor`/`TurretWeapon`/`VehicleSeatRole`, `IInteractable` (el detector `PlayerInputDriver.Interaccion` ya la consulta), `RolRequerido`, `Health`, `SP.Vfx.Vfx` para boca, impacto y explosión, `MallaProcedural`. No se amplía `WeaponKind` ni se edita `WeaponHolder`.
**Familias (134 → 1100 candidatos):**
| Grupo | Familias | Elementos |
|---|---|---|
| Armas de fuego ligeras (pistolas, subfusiles, fusiles, escopetas, precisión) | 20 | 170 |
| Armas pesadas y lanzadores | 10 | 80 |
| Cuerpo a cuerpo, arrojadizas y minas | 12 | 100 |
| Torretas y emplazamientos | 8 | 65 |
| Vehículos de ruedas | 12 | 95 |
| Orugas y blindados | 8 | 60 |
| Aéreos y navales (helicópteros, drones, lanchas) | 10 | 75 |
| Suministro y botín | 12 | 100 |
| Mecanismos (puertas, palancas, terminales, ascensores, generadores) | 14 | 120 |
| Destructibles y peligros | 10 | 85 |
| Objetivos de misión y de modo | 8 | 65 |
| Desplegables y mobiliario de juego | 10 | 85 |
**Usable (pruebas por clase, sobre todos):** `MIL-PRE-ARMA` cada arma dispara, respeta cadencia y recarga y daña a un `Health`; `MIL-PRE-VEHICULO` se aborda (`Vehicle.Mount`), avanza y gira sobre plano y rampa; `MIL-PRE-INTERACCION` `CanInteract`→`Interact` cambia de estado y `CapturarEstado`/`RestaurarEstado` lo devuelve igual.
**Integración real:** galería `SC_GaleriaMilPiezas` con polígono de tiro, pista y sala de mecanismos; 20 piezas puestas en un nivel existente (copia de escena).
**Evidencia:** cada 100 distintos, atlas 10×10 + video ≤30 s de 10 de ellas en uso.

## 8. Orden de trabajo (igual en las tres)
| Fase | Qué | Quién | Sale cuando |
|---|---|---|---|
| F0 | Rama, `instalar_unity.sh`, importación en frío, tareas programadas, `Mil/Comun` textual | sesión | compila y `historial.tsv` registra la primera corrida |
| F1 | Contratos de §5–7, lector, catálogo, fábrica, todas las pruebas `MIL-*`, galería, atlas, **3 familias piloto** | 1 arquitecto, solo | pruebas en verde con 20–30 elementos y primer atlas; umbrales congelados |
| F2 | Plantilla de familia + lista completa de familias con nombre, rasgo propio y parámetros `E` (evita solapes antes de escribir) | arquitecto + 2 revisores | `Docs/FASE_MIL/<cat>/familias.md` |
| F3 | 6 tandas de 22–24 familias (≈190 candidatos por tanda) | 22–24 autores + 3 verificadores + 1 integrador | conteo sube ~170 por tanda |
| F4 | Reposición: familias nuevas por las variantes y rechazos, hasta ≥1000 | igual, tandas chicas | `MIL-<CAT>-CONTEO` ≥1000 |
| F5 | Integración real (§5–7), atlas y video finales, `porton.sh` | integrador | todo en verde y empujado |

Reglas de tanda: cada autor escribe **solo** `Vista/Familias/Familia_<X>.cs`, `Resources/Mil/<Cat>/fichas/<x>.txt` y sus `.meta`; valida con `Tools/Linux/compilar_sombra.sh` antes de entregar; no lanza Unity. Los verificadores revisan lectura de fichas, firmas duplicadas y presupuesto sin Unity. El integrador es el único que corre la cola (`Tools/Linux/unity_cola.sh mil_<cat>_tN -batchmode -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh MIL-<CAT>`; capturas con `XVFB=1`), hace commit y push (uno por tanda y uno por hora). Una familia que rompe la compilación o falla dos veces va a `Docs/FASE_MIL/<cat>/cuarentena/` y no frena la tanda.

## 9. Skills y plugins externos
Partir de `Docs/INVESTIGACION_REPOS.md` (52 fichas). Antes de usar algo: leer licencia y contenido completo; no ejecutar scripts, hooks ni instaladores sin leerlos; nada ofuscado; descartar copyleft (GPL/AGPL) y licencias no declaradas; no instalar `Citronetic/unity-claude-skill` (su historial registra código inyectado). Se usa como guía y referencia de técnica; el contenido contado se genera en el repo. Registrar en `Docs/FASE_MIL/<cat>/fuentes.md` qué se leyó, qué se usó y su licencia. Límite: F0–F1, como máximo 1 hora; no bloquea la producción. Ningún secreto ni dato personal sale del contenedor.

## 10. Objetivo, bucle y reportes
- **Objetivo:** `MIL-<CAT>-CONTEO` ≥1000 con calidad en verde e integración real hecha. No termina antes. Tras cada tanda se actualiza `Docs/FASE_MIL/<cat>/estado.md` (fase, tanda, familias hechas/pendientes/en cuarentena, último conteo, próximo paso); una tarea programada cada hora retoma desde ese archivo si la sesión quedó detenida.
- **Cada hora en punto (America/Argentina/Buenos_Aires):** una línea en `Docs/FASE_MIL/<cat>/progreso.md` y mensaje al usuario: `hora | candidatos | distintos verificados | variantes | fallan | familias | ritmo última hora | ritmo medio 3 h | faltan | fin estimado | problemas`. Fin estimado = faltan ÷ ritmo medio de las últimas 3 h con conteo medido; en F0–F2 se informa "sin ritmo todavía" y la fase, no una fecha inventada. Solo cuenta lo que midió la prueba, no lo escrito. Comprobar que la tarea programada cae en `:00`; si el programador la corre a otro minuto, encadenar recordatorios con hora exacta.
- **Cada 100 distintos:** atlas JPG numerado `Docs/FASE_MIL/<cat>/atlas_0100.jpg`… (2560 px, calidad 85) con id bajo cada celda, y el video donde se indica; se envían con SendUserFile y se suben a la rama.
- **Ritmo esperado (hipótesis, se corrige con lo medido):** F0–F2 2–4 h sin conteo; F3 una tanda cada 60–90 min ≈ 110–170 distintos/h; F4–F5 3–5 h. Total 14–22 h de reloj por sesión sin cortes de cuota.

## 11. Riesgos
| Riesgo | Medida |
|---|---|
| Unity es uno por contenedor: 24 autores esperan a un verificador | Validación sin Unity por autor; Unity una vez por tanda; nunca por elemento |
| Importación en frío 20–75 min y recompilar con miles de fichas | Datos en texto (no un asset por elemento); una clase por familia (~140 archivos), no por elemento |
| Tamaño del repo (`.git` 4,5 GB) y disco | Sin mallas ni texturas versionadas; tope por rama: código+datos 15 MB, prefabs 20 MB, atlas 20 MB, videos 45 MB; medir en el piloto y extrapolar; vigilar `df` cada hora |
| Una familia rota frena a todas | Cuarentena; el integrador no espera arreglos |
| Variantes disfrazadas (solo cambia color, escala o un número) | Parámetros `E`, descriptor contra todos, umbrales congelados en F1, informe con el par confundido |
| La prueba de distinción mide forma, no belleza | Atlas cada 100 revisado por un verificador que marca los feos para rehacer; el usuario los ve |
| Cuota: tres sesiones con docenas de agentes a la vez | `estado.md` + tarea programada; tandas más chicas antes que parar; nunca bajar la meta |
| Conflictos al fusionar las tres ramas | `Mil/Comun` textual, `guid` por regla, carpetas propias, cero ediciones a archivos ajenos salvo el enganche final |
| VFX que ciegan o cuestan | Topes de §4 y `-COSTO`; todo pasa por `PresupuestoDeEfectos` y `Vfx.Apagado` |

## 12. Lo que no es realista (dicho de frente)
- Mil piezas hechas a mano con calidad de artista: no. Son generadores por familia con fichas; la calidad individual es la del generador. Lo que sí se garantiza es que cada una pasa distinción y calidad medidas.
- Mil VFX distintos solo con las 12 capas actuales: la prueba rechazaría cientos. Por eso la sesión amplía primitivas y se planifican 1140 candidatos; puede hacer falta F4 larga.
- Mil armas, vehículos e interactuables con balance y diseño de niveles propios: se garantiza que funcionan (prueba por clase), no que estén balanceados ni colocados; integración real en niveles solo de una muestra.
- Informe exactamente a la hora en punto y estimaciones fiables desde el inicio: el programador puede desfasar minutos y las primeras 2–4 h no tienen ritmo.
- Bajar muchos skills y plugins de repos aporta poco a generación por código y agrega riesgo: se acota a 1 hora y a lo que se haya leído.
