# Fase "Vida": 300 animales, 100 civiles, 50 soldados y 50 zombis, animados

## Pedido textual del usuario
> Y ahora quiero 300 animales y usa animaciones y 100 civiles y 50 tipos de  soldados distintos con sus animaciones y códigos
>
> Y almenos 50 tipos de zombies cada uno con su ataque distinto. Ácido, humo, explosivo etc etc

## 0. Punto de partida verificado (`origin/claude/coord-total`, f655c855; leído con `git show`/`git grep`, sin abrir Unity)
| Hecho | Consecuencia |
|---|---|
| Unity 6000.6.2f1; todo `SP.*` en Assembly-CSharp; `Tools/Ci/verificar_estatico.py` exige `.meta`, prohíbe `Camera.main` y `Resources.Load` directo | MVC por carpeta + espacio de nombres, probado por escaneo de texto; cargar con `SP.Core.RecursosCache.Cargar<T>` |
| Pruebas: `[Coherencia("ID …")]` en `partial class SP.EditorTools.ChecksCoherencia`; `-executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh <prefijo>` | Pruebas `VIDA-<CAT>-*` en `Vida/<Cat>/Editor/ChecksCoherencia.Vida<Cat>*.cs` |
| **`Mil/Comun` no está en coord-total**: solo en `claude/mil-vfx|geo|prefabs` (`ModeloMil.cs` c7ec11bc y `ContratosMil.cs` eadf8529, iguales en las tres: `IFichaMil`, `ICatalogo<T>`, `IVistaMil<T>`, `IFabricaMil<T>`, `FamiliaMilAttribute`). Los 1373 efectos y 1235 prefabs de Mil tampoco | `Vida/Comun` copia la **forma**, no depende de `SP.Mil`. Efectos con `SP.Vfx.Vfx`/`VfxNucleo` y `SP.Efectos` (CB22 humo, CB23 lanzallamas, CB21 metralla, CB27 insectos); armas y piezas con `MallaProcedural`. Se cambian por los de Mil al fusionar |
| Animación procedural ya hecha: `SP.Enemigos.AnimacionProcedural` (`Paso`, `AvanceDeZancada`, `GirarConInercia`, `Desplome`, `CaidaEnEspiral`), `Oscilador`, `Resorte`, `PataDeDosHuesos` (`Pose`, `Apoyar`, `Resolver`: IK de dos huesos), `CuerpoBipedo` (cadera, torso, cabeza, 2 patas, 2 brazos; `Caminar`, `BalancearBrazos`); cuadrúpedo de referencia `SP.Operacion.PerroEnemigo` (merodea, alerta, carga, salto, muerde) | Base de todos los esqueletos (§3). No se editan: se extienden por composición en carpeta propia |
| Mallas: `MallaProcedural` (`Caja`, `Revolucion`, `Cilindro`, `TroncoDeCono`, `Cupula`, `Capsula`, `Anillo`, `Cuna`; con caché), `KitDeEnemigo.Pieza/Nodo/Material` y su paleta | Cuerpos por código, sin assets externos |
| Bestiario: `CatalogoDeEnemigos` lee `Resources/Bestiario/enemigos.txt` (112 fichas con `|`, **100 distintos** en `conteo.txt`); `CuerpoDeBestiario.Armar/Caminar/Caer/Impacto` (14 `Silueta`, 16 `Adorno`); `InfectadoDeBestiario : Infectado`; módulos `Locomocion`(13) `Ataque`(12: Zarpa, Mazazo, Escupe, Estalla, Cable, Rayo, Lluvia, Rocia, Grito, Drena, Topetazo, Rafaga) `Defensa`(12) `Habilidad`(13) `Muerte`(12); pruebas `TOT-BES-FIRMA/RASGO/RESPUESTA/SILUETA/CONTEO` (D1–D4); `SiluetasEnMascara` (64×64, IoU); `DesfileDeBestiario` (escena `SC_Zombi_Desfile`) | Patrón de catálogo, conteo medido y desfile. Solo hay 12 ataques: los 50 de esta fase son **nuevos** |
| Infectados: `SP.Zombis.Infectado` (virtuales `VidaInicial`, `Rapidez`, `Mitigar`, `Aparecer`, `Empujar`, `Paso(dt, objetivos)`, `DatoDeRed`, `Replicar`; `Crear<T>(padre, indice, nombre)`; `Vivos`), 7 especiales (`Campanero`, `Anzuelo`, `Costra`, `Farolero`, `Mojon`, `Odre`, `Zancudo`) y `JefeDeOlas`; `HordaZombi` (tope 40); `SP.Bestiario.CampoDePeligros` (6 `TipoDePeligro`: Proyectil, Marca, Charco, Fuego, Mina, Telarana; tope 32; `Aviso` 0,8 s); `KitDeEnemigo.AvisoMinimo` 0,8 s. El blanco es `SupervivienteZombi`; a los soldados se llega con la "sombra" de `NeutralesDeBestiario` | Los zombis nuevos heredan de `Infectado` y entran por `BestiarioEnOlas`/`BestiarioEnCampana`. Humo, gas, hielo y electricidad no existen: campo propio (§8.4) |
| Soldados: `Soldier` + `SoldierClasses.Para` (3 clases aliadas; enemigos fusilero, comando, explorador, francotirador; Pesado, Escudero, Perro, Dron, Fogonero, Mortero, Mula, Zapador, Oficial, despachados por prefijo del nombre); `EnemigoDeCampo` + `KitDeEnemigo.Convertir<T>` (soldado anfitrión, cerebro anulado, modelo propio); 8 `WeaponKind`; `IWeapon`; `ProjectilePool` | Anfitrión `Soldier` (lo ven balas, minimapa y conteos). Armas nuevas implementan `IWeapon`, no amplían el enum |
| Animación humana: `AC_Soldado.controller` (DePie, Caminar, Correr, Agachado, CaminarAgachado, Disparar, Melee, Cuchillo, Muerte_0..5, Salto×3; 28 `.anim` en el repo), `SoldierAnimatorDriver`; capas por código en `LateUpdate` con `BrazoIk`: `AnimacionDeAccion`, `SoldierGrenadeAnim`, `SoldierMeleeAnim`, `CurandoAnimacion`. Los cubos de la suite sin gráficos no tienen rig humano | La animación propia de cada soldado es una capa `LateUpdate` sobre el rig; se prueba con `P_Soldier_Base`, no con cubos |
| IA: `AiBrain.Conducta` (`IConductaDeIA { bool Tick(float dt); }`: true = el tick lo usó la conducta); GOAP puro `Planificador` (`AccionGoap.Requiere/Produce`, `MetaGoap`, hechos en `ulong`), `DominioDeSoldado.Hechos`, `AgenteGoap` | Conducta por tipo **sin editar AiBrain** |
| Civiles: `CivilesDeAmbiente` (cubos decorativos por rutas, `maxActivos` 60, sin colisión ni IA), `RoleType.Civilian`, malla `Civil`. Ruido: `EventBus.Instance.Subscribe<ShotFiredEvent>` (como `AiBrain`). Daño de área: `SP.Ambiente.Afectables.EnRadio/EnCaja/Despejado/Mover`, `IConBando` | Civiles y animales reaccionan a `ShotFiredEvent`; presupuesto de activos como `CivilesDeAmbiente` |
| Play sin persona: `Assets/ZzGrabador/Grabador*.cs` (`-bot <modo> -video salida.mp4 -tope s`; `GrabadorBestiario`: `desfile`, `poligono`), `Tools/Linux/ronda_grabacion.sh`, `montar_video.sh`; cola `Tools/Linux/unity_cola.sh <etiqueta> …` (`XVFB=1`), `compilar_sombra.sh`, `porton.sh` | La prueba en Play (§5) se automatiza con un modo de bot propio |
| Fase Mil: metas en <1 h con generadores; estados finales dicen "no se jugó en Play", "algunos estados casi no cambian", 0 variantes sobre 1235 | Esta fase cuenta **solo lo verificado en Play** y prueba sus umbrales con duplicados plantados (§4, §5) |

## 1. Sesiones (rama y carpeta propias; base `claude/coord-total`; sin PR)
| Sesión | Rama | Carpetas propias | Espacio de nombres | Prefijo | Meta | Candidatos |
|---|---|---|---|---|---|---|
| Animales | `claude/vida-animales` | `Scripts/Vida/Animales`, `Resources/Vida/Animales`, `Docs/FASE_VIDA/animales` | `SP.Vida.Fauna` | `VIDA-ANI` | 300 | 354 |
| Civiles | `claude/vida-civiles` | `…/Vida/Civiles` | `SP.Vida.Gente` | `VIDA-CIV` | 100 | 120 |
| Soldados | `claude/vida-soldados` | `…/Vida/Soldados` | `SP.Vida.Tropa` | `VIDA-SOL` | 50 | 60 |
| Zombis | `claude/vida-zombis` | `…/Vida/Zombis` | `SP.Vida.Plaga` | `VIDA-ZOM` | 50 (mínimo), cada uno con ataque distinto | 66 |

Rutas bajo `Assets/_Project/`. Los espacios de nombres evitan chocar con `SP.Zombis` y `SP.Actors`. Ninguna sesión depende de la rama de otra. Fuera de la carpeta propia: `Vida/Comun` (texto fijo, §2), un archivo `Assets/ZzGrabador/GrabadorVida<Cat>.cs` y los enganches del integrador, de una línea cada uno, anotados en `Docs/FASE_VIDA/<cat>/enganches.md`. Las metas son de **tipos nuevos**: lo existente se reutiliza y no suma.

## 2. MVC y contrato común
Carpetas `Modelo/`, `Vista/` (`Vista/Familias/`, `Vista/Esqueletos/`), `Controlador/`, `Editor/`.
- **Modelo**: fichas inmutables, catálogo, lector de texto. Sin `UnityEngine`.
- **Vista**: cuerpo, esqueleto y animación desde la ficha, determinista. No referencia `*.Controlador`, `SP.Combat`, `SP.Ai`, `SP.Zombis`, ni consulta física.
- **Controlador**: conducta, ataque, reciclado y conexión con el juego (`Health`, `Soldier`, `Infectado`, `EventBus`, `Afectables`, `ProjectilePool`, `SP.Vfx`). Habla con la vista por `ICuerpoVida`.
- `VIDA-<CAT>-MVC`: escaneo de `using` y nombres por carpeta (también con `python3`).

Texto fijo, idéntico en las cuatro ramas, nadie lo edita:

`Assets/_Project/Scripts/Vida/Comun/Modelo/ModeloVida.cs`
```csharp
using System.Collections.Generic;
namespace SP.Vida
{
    public enum Esqueleto { Bipedo, Cuadrupedo, Ave, Pez, Cadena, Artropodo, Radial }
    public enum Estimulo { Disparo, Explosion, Amenaza, Dano, Llamado }
    public static class Clips
    {
        public const string Quieto = "quieto", Caminar = "caminar", Correr = "correr", Atacar = "atacar", Dano = "dano", Morir = "morir";
        public static readonly string[] Base = { Quieto, Caminar, Correr, Atacar, Dano, Morir };
    }
    public interface IFichaVida
    {
        string Id { get; }                         // "<familia>-<nn>", único
        string Codigo { get; }                     // código visible único: ANI-001, CIV-001, SOL-01, ZOM-01
        string Nombre { get; }
        string Familia { get; }
        Esqueleto Esqueleto { get; }
        int Semilla { get; }
        string Firma { get; }                      // casillas de conducta separadas por '+'; sin color, escala ni nombre
        IReadOnlyList<float> Proporciones { get; } // largos relativos al alto, en el orden que fija cada esqueleto
        string ClipPropio { get; }                 // animación característica; nunca uno de Clips.Base
        IReadOnlyList<string> Etiquetas { get; }
    }
    public interface ICatalogoVida<TFicha> where TFicha : class, IFichaVida
    {
        IReadOnlyList<TFicha> Todos { get; }
        IReadOnlyList<string> Familias { get; }
        TFicha Buscar(string id);                  // null si no existe
        IReadOnlyList<TFicha> Familia(string nombre);
        int Distintos { get; }                     // pasan distinción y calidad en edición
        int Verificados { get; }                   // además pasaron la prueba en Play: el único número que cuenta
        bool EsVariante(string id);
    }
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class FamiliaVidaAttribute : System.Attribute
    {
        public readonly string Nombre, Grupo;
        public FamiliaVidaAttribute(string nombre, string grupo) { Nombre = nombre; Grupo = grupo; }
    }
}
```
`Assets/_Project/Scripts/Vida/Comun/ContratosVida.cs`
```csharp
using System.Collections.Generic;
using UnityEngine;
namespace SP.Vida
{
    public interface ICuerpoVida                   // Vista: origen en los apoyos, frente +Z
    {
        Transform Raiz { get; }
        IReadOnlyList<Transform> Huesos { get; }
        IReadOnlyList<Transform> Apoyos { get; }   // pies, patas o vientre: lo que toca el piso
        float Alto { get; }
        float Radio { get; }
        IReadOnlyList<string> Clips { get; }       // los 6 de Clips.Base + el propio + los que sume
        float Duracion(string clip);               // 0 = cíclico
        void Posar(string clip, float t, float metros);   // puro: misma entrada, misma pose; t en s desde que empezó; metros recorridos
        void Mezclar(string clip, float t, float metros, float peso);   // 0..1 sobre la pose actual
    }
    public interface IVistaVida<TFicha> where TFicha : class, IFichaVida
    {
        ICuerpoVida Armar(TFicha ficha, Transform padre, int lod = 0);
    }
    public interface IFabricaVida<TFicha> where TFicha : class, IFichaVida
    {
        ICatalogoVida<TFicha> Catalogo { get; }
        GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null);
        void Devolver(GameObject instancia);
    }
    public interface IConductaVida                 // Controlador
    {
        string Estado { get; }                     // nombre del estado actual: lo lee la prueba en Play
        void Paso(float dt);
        void Estimular(Estimulo que, Vector3 origen, float intensidad);
    }
    public interface IMedible { void Medir(IDictionary<string, float> salida); }   // hechos que cada tipo declara y la prueba compara
}
```
Catálogo por texto como el bestiario: `Resources/Vida/<Cat>/fichas/<familia>.txt` (filas con `|`) y `conteo.txt` escrito solo por `VIDA-<CAT>-CONTEO -escribirConteo`.

## 3. Esqueletos y animación procedural
Cada sesión implementa en `Vista/Esqueletos/` los que usa, sobre `PataDeDosHuesos`, `Oscilador`, `Resorte` y `AnimacionProcedural`. Largos de hueso constantes; todo parámetro sale de `Proporciones`.
| Esqueleto | Huesos | `Proporciones` (÷ alto) | Marchas | Quién |
|---|---|---|---|---|
| Bípedo | cadera, columna×2, cuello, cabeza, 2 piernas y 2 brazos de dos huesos, manos, pies | pierna, torso, brazo, cuello, cabeza, ancho de hombros, ancho de cadera, encorvado | caminar, correr, cojear, arrastrar, agachado | civiles, zombis, simios, canguro; soldados usan el rig humano |
| Cuadrúpedo | pelvis, columna×3, cuello×2, cabeza, mandíbula, 4 patas de dos huesos (+ metápodo), cola×3–6 | pata delantera, pata trasera, largo de lomo, cuello, cabeza, cola, ancho, separación de patas (0 erguido … 1 reptante) | paso, trote, galope, salto, reptar | mamíferos, lagartos, cocodrilos, tortugas, anfibios |
| Ave | cuerpo, cuello×2–4, cabeza, pico, 2 patas, 2 alas de tres huesos, cola | envergadura, cuerda del ala, pata, cuello, pico, cola | caminar, saltitos, aleteo, planeo, picada, nado en superficie | aves, murciélagos |
| Pez | cadena de 5–8 vértebras, cabeza, mandíbula, aletas dorsal, pectorales y caudal | largo, alto del cuerpo, ancho, aleta caudal, pectorales, dorsal | ondulación caudal, batido vertical (cetáceos), aleteo de raya | peces, cetáceos, focas |
| Cadena | 8–16 eslabones, cabeza | largo, grosor, afinado de cola, cabeza | serpenteo lateral, acordeón, peristalsis, erguirse | serpientes, gusanos, miriápodos (con pares de patas) |
| Artrópodo | tórax, abdomen, cabeza, 3–5 pares de patas de tres huesos, antenas, pinzas o alas opcionales | largo de pata, abdomen, tórax, antena, pinza, ala | trípode alterno, onda, lateral (cangrejo), salto, vuelo zumbado | insectos, arácnidos, crustáceos |
| Radial | núcleo y 5–10 cadenas de 4–8 eslabones | largo de brazo, grosor, núcleo, cantidad | pulso de campana, reptar con brazos, propulsión | cefalópodos, medusas, estrellas |

Reglas de animación (las comprueba `VIDA-<CAT>-ANIM`, 16 muestras por clip, y otra vez la prueba en Play):
1. `Posar` es función pura de `(clip, t, metros)`; la fase de la marcha avanza con los metros recorridos (`AvanceDeZancada`), no con el reloj.
2. Los apoyos se plantan por IK (`Apoyar`/`Resolver`): ninguno baja de −3 cm ni flota más de 3 cm en fase de apoyo; deslizamiento ≤10 % de la zancada.
3. Cada clip mueve ≥3 huesos ≥5° (≥2 en Cadena y Pez); poses finitas; largo de hueso constante ±1 %; ninguna articulación fuera de su tope declarado.
4. `atacar` tiene anticipación ≥ el aviso del ataque, golpe y recuperación; `dano` usa `Resorte`; `morir` termina con el cuerpo apoyado y quieto.
5. Cambio de clip con `Mezclar` en 0,15 s; sin saltos de pose >20° entre cuadros a 30 fps.
6. Sin asignaciones de memoria por cuadro. Lejos de la cámara: a >40 m se posa 1 de cada 4 cuadros; fuera del radio de actividad no se posa.

## 4. Qué cuenta como uno (todas las condiciones; umbrales congelados en el piloto)
Comunes a las cuatro categorías:
- **F firma**: `Firma` única en el catálogo y distinta en ≥2 casillas de cualquier otra de su familia.
- **S silueta**: máscara 64×64 de frente, perfil y planta, normalizada a la dimensión mayor (la escala no cuenta), en pose `quieto` y a media zancada. Se confunden si IoU >0,80 en 2 de las 3 vistas. Contra **todos** los demás, no solo la familia.
- **P proporciones**: dentro del mismo esqueleto, ≥2 componentes de `Proporciones` difieren ≥15 % de las de cualquier otro tipo de su familia. Recolor, escala uniforme o un único número cambiado no cuentan.
- **A animación propia**: trayectorias normalizadas de las puntas (apoyos, cabeza, manos, cola) del `ClipPropio` en 16 muestras; correlación <0,85 con el clip propio de cualquier otro tipo del mismo esqueleto dentro de la categoría (en animales, dentro del grupo de §6.1).
- **C conducta**: lo declarado en `Firma` se mide (`IMedible`) y coincide ±20 %.
- **Control**: `VIDA-<CAT>-CONTROL` planta por cada familia piloto un recolor, una escala ×1,2 y un clon con un número cambiado; los tres deben salir como variante. Si alguno pasa, el umbral está flojo y no hay conteo.
- **Sin rejillas**: ninguna ficha sale de un bucle sobre parámetros. Cada fila tiene nombre real, rasgo propio escrito y contra o reacción. Máximo 8 tipos por familia.

Por categoría:
| Categoría | `Firma` (casillas) | Además |
|---|---|---|
| Animales | hábitat + marcha + reacción al disparo (huye, se congela, embiste, alza vuelo, se sumerge, se enrosca, ataca, ignora) + vida social (solo, pareja, manada, bandada, cardumen, enjambre) + actividad (pasta, caza, carroñea, acecha, anida, migra) | Especie o raza real con nombre; no más de 4 animales con la misma firma completa en todo el catálogo |
| Civiles | complexión + edad + prenda que cambia la silueta + objeto en mano o espalda + rutina + reacción al disparo (corre a refugio, se tira al piso, se congela, levanta las manos, socorre a otro, se esconde, grita y avisa, filma) | El par rutina+reacción no se repite; el `ClipPropio` es la rutina (barrer, martillar, pescar…) con su objeto |
| Soldados | arma o equipo + distancia de combate + conducta táctica + habilidad + debilidad | Clase propia `Soldado_<Id>` con decisión propia (el cuerpo de su método de decisión no coincide con el de otra, comparado sin espacios ni nombres) y un hecho de arena que solo ese tipo cumple; `Codigo` SOL-nn visible en HUD |
| Zombis | entrega + efecto + forma del área + disparador + contra | El par entrega+efecto es único. Huella medida en una grilla de 1 m (celdas alcanzadas, aviso, daño directo, daño por segundo, duración, estado aplicado, a quién afecta): se confunden si mismo efecto, IoU de huella >0,6 y tiempos ±25 %. El contra declarado baja ≥25 % el daño recibido por un bot (como `TOT-BES-RESPUESTA`). Huella distinta también de los 12 `Ataque` del bestiario |

## 5. Calidad y prueba en Play
**Edición (`-nographics`)**: `-INST` crear y devolver sin excepciones ni huérfanos · `-ROSA` · `-NORMALES` finitas y no nulas · `-TOPE` triángulos (animal chico 150–800, mediano 400–2000, grande 800–4000; humano 1200–3500), ≤3 materiales por tipo y ≤32 compartidos por sesión · `-PIVOTE` · `-COLISION` una cápsula o ≤3 primitivas · `-POOL` 200 ciclos sin crecer · `-ANIM` (§3) · `-COSTO` armar ≤3 ms, posar ≤0,03 ms · `-MVC` · `-CONTROL` · `-CONTEO`.

**Play (`VIDA-<CAT>-PLAY`, obligatoria para contar)**: escena banco `SC_Vida_<Cat>_Banco` y modo de bot `-bot vida<cat>` (patrón `GrabadorBestiario`), por la cola con `XVFB=1`. Cada tipo, 8–12 s en Play real: aparece → `quieto` → camina 5 m → corre → recibe un `Estimulo.Disparo` → ejecuta su ataque o rutina contra un maniquí con `Health` → recibe daño → muere. Una fila por tipo en `Docs/FASE_VIDA/<cat>/play.tsv`: excepciones y errores de consola (0), metros recorridos (>4), estados visitados, reglas 2–5 de §3 medidas en vivo, ataque ejecutado y daño o efecto medido contra lo declarado (±20 %), muerte completa, ms por cuadro. Falla una columna → no cuenta. `Verificados` sale solo de ese archivo.
- **Por tanda, no al final**: no se abre una tanda si la anterior tiene <90 % verificado en Play.
- **Revisión ciega**: un agente verificador recibe el atlas de cada familia sin rótulos y la lista de nombres; debe emparejar ≥80 %. Los que confunde se rehacen. Otro mira el video de la tanda y anota poses rotas con minuto e id.
- **Rendimiento en Play**: 100 instancias mezcladas a la vez: ≤4 ms de CPU por cuadro (animales, civiles), ≤8 ms (soldados, zombis en combate), 0 B de basura por cuadro.
- **Integración real** (§8): se prueba jugando el modo con el bot, con video.
- Atlas JPG (2560 px, id y código bajo cada celda, pose de `ClipPropio`) y video: cada 100 en animales, cada 20 en civiles, cada 10 en soldados y zombis.

## 6. Reparto en familias (candidatos; el margen cubre variantes y rechazos)
### 6.1 Animales: 51 familias, 354 candidatos (meta 300)
| Grupo | Esqueleto | Familias (candidatos) | Suma |
|---|---|---|---|
| Mamíferos terrestres | Cuadrúpedo | felinos grandes 8 · felinos chicos y gatos 7 · cánidos salvajes 8 · razas de perro 8 · osos 6 · équidos 7 · bóvidos 8 · cérvidos 8 · antílopes 8 · caprinos y ovinos 7 · gigantes (elefante, rinoceronte, hipopótamo, jirafa) 7 · camélidos 6 · cerdos y tapires 6 · roedores 8 · liebres y erizos 6 · mustélidos 8 · marsupiales 7 · desdentados (armadillo, hormiguero, pangolín, perezoso) 6 | 129 |
| Primates y murciélagos | Bípedo, Cuadrúpedo, Ave | simios 6 · monos 8 · murciélagos 6 | 20 |
| Reptiles y anfibios | Cuadrúpedo reptante, Cadena | lagartos 8 · cocodrilos 5 · tortugas 6 · serpientes 8 · anfibios 8 | 35 |
| Aves | Ave | rapaces diurnas 8 · nocturnas 5 · de corral 7 · acuáticas 8 · zancudas 6 · corredoras 5 · pájaros chicos 8 · loros y tropicales 7 · córvidos y carroñeras 6 · pingüinos y marinas 6 | 66 |
| Peces y mar | Pez, Radial | tiburones 7 · rayas y planos 5 · de arrecife 8 · de río 7 · abisales 6 · cetáceos 8 · focas y sirenios 6 · cefalópodos 6 · medusas y equinodermos 6 | 59 |
| Artrópodos y blandos | Artrópodo, Cadena | crustáceos 7 · arácnidos 7 · escarabajos 7 · insectos voladores 8 · saltadores y caminadores 8 · miriápodos, gusanos y moluscos 8 | 45 |

### 6.2 Civiles: 15 familias × 8 = 120 (meta 100)
vecinos · niños y adolescentes · ancianos · comerciantes y feria · obreros de construcción · campo y granja · salud y rescate · oficina y funcionarios · transporte y taller · oficios de calle (barrendero, cartero, músico, periodista) · mineros y salineros · refugiados y heridos · escuela y culto · deporte y ocio · pescadores y puerto.

### 6.3 Soldados: 10 familias × 6 = 60 (meta 50)
| Familia | Tipos |
|---|---|
| Asalto | fusilero, granadero, brechero con escopeta, tirador designado, ametrallador ligero, lanzacohetes |
| Apoyo de fuego | ametralladora pesada con trípode, morterista, antitanque, lanzagranadas, antiaéreo de hombro, observador de artillería |
| Reconocimiento | explorador, francotirador, observador con telémetro, comando nocturno, paracaidista, buzo táctico |
| Ingenieros | minador, desminador, demoliciones, constructor de coberturas, mecánico, lanzallamas |
| Sanidad y logística | médico, camillero, municionero, radiooperador, abastecedor, conductor |
| Mando | oficial, sargento, abanderado, policía militar, mensajero, operador de dron |
| Especiales | escudero, guía de perro, NBQ con máscara, cazador de tanques, guardia de élite, interrogador |
| Terreno | esquiador, escalador, machetero de selva, desierto con camello, anfibio, jinete |
| Tripulaciones | tanquista, piloto, artillero de puerta, motociclista, botero, paracaidista de carga |
| Irregulares | miliciano, guerrillero, mercenario, saboteador, centinela, recluta |

Los ya existentes (Pesado, Escudero, Perro, Dron, Fogonero, Mortero, Mula, Zapador, Oficial, médico, francotirador) sirven de modelo y no suman: el tipo homónimo de esta lista tiene clase, equipo y conducta nuevos.

### 6.4 Zombis: 12 familias, 60 candidatos + 6 de reserva (meta ≥50)
§7. Cada ataque es un tipo con silueta propia que anuncia el ataque (saco de ácido, chimenea, vejigas, etc.).

## 7. Ataques zombi (66; entrega → efecto medible · contra)
**Ácido** 1 Alambiquero: frasco que fermenta 2,5 s y revienta en 3,5 m, −50 % de blindaje · vaciarlo a tiros antes. 2 Vómito corrosivo: cono 5 m → daño/s y barricadas ×3 · flanquear. 3 Sangre ácida: salpica 3 m al ser herido · matarlo de lejos. 4 Mortero de bilis: arco 20 m con marca de aviso · moverse. 5 Babosa: rastro ácido continuo por donde pasa · no cruzar el rastro.
**Humo y gas** 6 Fumígeno: nube 6 m, 12 s, corta la línea de visión (bots no disparan a través) · salir o rodear. 7 Asfixiante: gas → no se puede correr y daño/s · salir agachado. 8 Cenizo: estela de humo móvil al correr · dispararle de frente. 9 Oxidante: nube → el arma se traba (cadencia −50 %) · cambiar de arma. 10 Miasma: nube → sin curación 10 s · curarse antes.
**Explosivo** 11 Kamikaze: corre y estalla 4 m, empuja; daña zombis · matarlo lejos. 12 Lanzabubones: vejiga con mecha 1,5 s que rebota · alejarse o dispararle en el aire. 13 Minador: quistes de proximidad · dispararles. 14 Racimo: al morir suelta 3 submuniciones · retroceder al matarlo. 15 Detonador: hace estallar cadáveres cercanos a distancia · no pelear sobre cadáveres.
**Fuego** 16 Lanzallamas: cono → fuego que queda en el piso · distancia. 17 Antorcha: arde; el contacto prende; charco al morir · no dejar que toque. 18 Lluvia de brasas: área con caída aleatoria · techo. 19 Muro de fuego: línea que corta el paso 8 s · rodear. 20 Magma: proyectil lento con reguero ardiente · esquivar de costado.
**Frío y electricidad** 21 Gélido: cono → lentitud acumulativa y congelado 2 s · romper la línea. 22 Escarcha: charco resbaladizo (inercia, no frena) · no correr. 23 Voltaico: arco que encadena hasta 3 blancos a <4 m · separarse. 24 Pulso: onda → HUD, minimapa y mira apagados 5 s · matarlo durante el aviso. 25 Estático: se carga al caminar; descarga proporcional · frenarlo.
**Veneno e infección** 26 Mordida venenosa: daño/s acumulable 20 s · botiquín. 27 Esporas: nube → si morís infectado te levantás zombi · máscara o salir. 28 Dardos: 3 púas rectas → sangrado que empeora al correr · quedarse quieto y vendar. 29 Parásitos: larvas pegadas con daño hasta sacudirlas · agacharse o rodar. 30 Radiactivo: aura que baja la vida **máxima** · distancia.
**Agarre y control** 31 Molinete: el cuello gira como un aspa de 3 a 11 m, golpea y frena · meterse junto al eje. 32 Constrictor: abrazo; solo un compañero libera · ir de a dos. 33 Resina: charco que pega los pies (se puede disparar) · saltarlo. 34 Brazos reptantes: se desprenden y agarran tobillos · pisarlos. 35 Hipnótico: canal que te hace caminar hacia él · tapar la línea de visión.
**Sentidos** 36 Aullador: cono → mira sacudida 1,5 s · atacarlo de costado. 37 Sónico: onda → sin audio ni avisos; los bots pierden la orden · matarlo primero. 38 Cegador: destello si lo estabas mirando · mirar a otro lado en el aviso. 39 Tinta: proyectil → visión reducida 4 s · esquivar. 40 Bebedor de luz: apaga luces y linternas en su radio · bengala.
**Invocación** 41 Enjambre: nube de insectos que persigue 8 s · fuego o humo. 42 Ponedora: huevos que eclosionan en 5 s · romperlos. 43 Titiritero: levanta 2 cadáveres mientras canaliza · interrumpirlo. 44 Lanzacadáveres: arroja un zombi chico vivo · dispararle en el aire. 45 Cercador: clava un estandarte y un cerco de sal se cierra en 3 s y clava los pies · romper el estandarte.
**Físico y terreno** 46 Saltador: salto de 10 m que derriba 1,5 s · moverse en el aviso. 47 Surcador: grieta de astillas que avanza hasta el blanco y queda 4 s como barrera · correrse de costado. 48 Lanzaescombros: roca en arco que deja un obstáculo · cubrirse. 49 Pisotón: grieta en línea que derriba · saltar de costado. 50 Látigo óseo: barrido 180° a 4 m que empuja · agacharse.
**Emboscada y distancia** 51 Barrenero: cava y emerge bajo el blanco · no quedarse quieto. 52 Géiser: marca bajo los pies y lanza al aire · salir de la marca. 53 Cepos: trampas ocultas que retienen · mirar el piso; dispararles. 54 Tirador de espinas: 40 m con láser de aviso 1,5 s · cobertura. 55 Acechador: invisible; ×3 por la espalda · espalda contra la pared.
**Sabotaje y raros** 56 Ladrón: roba munición al contacto y huye · matarlo la devuelve. 57 Desarmador: latigazo que tira el arma a 3 m · arma secundaria. 58 Magnético: desvía balas y atrae granadas en su radio · cuerpo a cuerpo. 59 Pozo de gravedad: atrae 3 s y expulsa · agarrarse a cobertura. 60 Cronófago: zona donde jugador y proyectiles van a ×0,5 · pelear desde afuera.
**Reserva** 61 Reflector: devuelve balas de frente mientras posa · por detrás. 62 Sifón: rayo que pasa vida a otro zombi · cortar el rayo. 63 Cristalizador: rayo que te vuelve estatua al 100 % · romper la línea. 64 Guadaña: torbellino que avanza con daño continuo · esperar a que se maree. 65 Raíces: se planta y dispara rápido mientras está quieto · flanquear. 66 Muro de sal: pared que avanza y empuja · pasar por el hueco.

## 8. Encargos de sesión
Común a los cuatro: leé §0–§5 y tu encargo; copiá este archivo a tu rama; trabajá solo en tus carpetas (§1); `Vida/Comun` textual (§2); Unity solo por `Tools/Linux/unity_cola.sh`; autores validan con `compilar_sombra.sh`; sin PR; push solo a tu rama. Orden y reportes en §9. No termines hasta `Verificados` ≥ meta con §5 e integración en verde.

### 8.1 Encargo de la sesión Animales (`claude/vida-animales`, `SP.Vida.Fauna`, `VIDA-ANI`)
- **Meta**: 300 animales verificados en Play; 354 candidatos en las 51 familias de §6.1; los 7 esqueletos de §3.
- **Reutilizar**: `PataDeDosHuesos`, `Oscilador`, `Resorte`, `AnimacionProcedural`, `MallaProcedural`, `KitDeEnemigo.Pieza/Material`; `PerroEnemigo` como referencia de cuadrúpedo (no editarlo); `SiluetasEnMascara` generalizado a un `Transform` en carpeta propia.
- **Controlador**: `AnimalVida : MonoBehaviour, IConductaVida, IMedible, IConBando` (Neutral) con `Health` y cápsula; estados según `Firma`; oye `ShotFiredEvent`. Terrestres por NavMesh (`Afectables.SobreLaMalla`); aves con altura de vuelo y posado; peces dentro de un volumen de agua. Grupos (manada, bandada, cardumen) con un solo paso por grupo.
- **Piloto**: una familia por esqueleto (perros, simios, rapaces, tiburones, serpientes, arácnidos, cefalópodos) verificada en Play y con video antes de escalar.
- **Integración**: `FaunaDeNivel` puebla por bioma ≥3 niveles existentes (uno de campaña, Dominio, uno de zombis) con tope de activos como `CivilesDeAmbiente`; huyen de disparos; las balas los matan; interruptor apagado de fábrica. Escena `SC_Vida_Zoologico` con los 300 por grupo.
- **Entregables**: atlas y video cada 100; `play.tsv`; `familias.md`; `estado.md`.

### 8.2 Encargo de la sesión Civiles (`claude/vida-civiles`, `SP.Vida.Gente`, `VIDA-CIV`)
- **Meta**: 100 civiles verificados en Play; 120 candidatos en las 15 familias de §6.2; esqueleto Bípedo propio sobre `CuerpoBipedo` (composición) con manos, columna y cuello.
- **Aspecto**: complexión, estatura y edad por `Proporciones`; prendas que cambian la silueta (falda, abrigo largo, delantal, casco, sombrero, mochila, capucha); objeto de oficio como hueso extra. El color no cuenta.
- **Controlador**: `CivilVida : IConductaVida, IMedible, IConBando` (Neutral) con `Health` y cápsula; rutina por puntos de trabajo y rutas (formato de `CivilesDeAmbiente.Ruta`); reacción a `ShotFiredEvent` y a `Estimulo.Amenaza`; refugios marcados en el nivel. 100 `ClipPropio` de rutina distintos (§4 A).
- **Piloto**: salud y rescate, obreros, niños (24 tipos) en Play con video.
- **Integración**: `GenteDeNivel` en ≥3 niveles (la ciudad de `OperacionBuilder.CiudadDeCubos` más dos); no reemplaza `CivilesDeAmbiente`, convive con tope común; matar civiles se registra, sin cambiar reglas de misión. Escena `SC_Vida_Plaza`.
- **Entregables**: atlas y video cada 20; `play.tsv`; `familias.md`; `estado.md`.

### 8.3 Encargo de la sesión Soldados (`claude/vida-soldados`, `SP.Vida.Tropa`, `VIDA-SOL`)
- **Meta**: 50 tipos verificados en Play, cada uno con su animación y su código; 60 candidatos (§6.3).
- **Cuerpo**: anfitrión `Soldier` con el rig humano y `AC_Soldado` para la locomoción base; equipo que cambia la silueta colgado de huesos humanoides (`MallaProcedural`); `ClipPropio` como capa en `LateUpdate` con `BrazoIk` (patrón `AnimacionDeAccion`, `SoldierGrenadeAnim`). `ICuerpoVida` envuelve el rig. Animación probada con `P_Soldier_Base`.
- **Código**: una clase por tipo `Soldado_<Id> : SoldadoVida, IConductaDeIA` asignada a `AiBrain.Conducta` (sin editar `AiBrain`); decisiones con `Planificador` y un dominio propio que agrega acciones a `DominioDeSoldado.Hechos`. `Codigo` SOL-01…SOL-60 con indicativo, visible en HUD y minimapa. Armas nuevas como `IWeapon` propio sobre `ProjectilePool`.
- **Distinción**: §4 más un hecho de arena por tipo en `VIDA-SOL-ARENA` (ej.: morterista no dispara a <8 m y su proyectil cae en arco; camillero arrastra a un caído a cobertura en <15 s; abanderado baja 30 % la dispersión de aliados a 10 m). El hecho de un tipo debe fallar con cualquier otro tipo puesto en su lugar.
- **Piloto**: una familia entera (Apoyo de fuego) más médico y escudero, en Play con video.
- **Integración**: ambos bandos; enganche único en `SoldierClasses.Para` por prefijo; los directores de campaña y Dominio los reparten con tope por tipo; apagado de fábrica. Escena `SC_Vida_Cuartel` (desfile y polígono).
- **Entregables**: atlas y video cada 10; `play.tsv`; tabla código–arma–conducta–hecho; `estado.md`.

### 8.4 Encargo de la sesión Zombis (`claude/vida-zombis`, `SP.Vida.Plaga`, `VIDA-ZOM`)
- **Meta**: ≥50 tipos verificados en Play, cada uno con un ataque distinto de §7 (60 + 6 de reserva).
- **Base**: `ZombiVida : SP.Zombis.Infectado` (`Paso`, `Aparecer`, `Mitigar`, `DatoDeRed`, `Replicar`, `Retirar`), creado con `Infectado.Crear<T>`; cuerpo Bípedo propio (y Cuadrúpedo o Cadena donde el ataque lo pide) con la pieza que delata el ataque. Aviso ≥0,8 s con sonido y luz en todo ataque.
- **Ataque**: `IAtaqueVida { Entrega; Efecto; Alcance; Aviso; Enfriamiento; bool Puede(...); void Iniciar(...); void Paso(dt); }` en carpeta propia, una clase por ataque. Proyectil, marca, charco, fuego y mina por `CampoDePeligros`; nubes, hielo, electricidad, ondas y zonas en un `CampoDeEfectos` propio (tope 32, avanzado por la autoridad). Estados de la víctima (lento, pegado, cegado, sordo, sin curación, vida máxima reducida, arma trabada, marcado, infectado) en `EstadosDeVictima` propio; cada estado cambia una magnitud medida del `SupervivienteZombi`; los consumos son enganches de una línea. Efectos con `SP.Vfx` y `SP.Efectos`.
- **Distinción**: §4; `VIDA-ZOM-HUELLA` mide cada ataque en la arena de grilla y `VIDA-ZOM-CONTRA` el contra con un bot. Los efectos de pantalla (ceguera, tinta, HUD apagado) se prueban por el valor del estado y por captura con `XVFB`.
- **Piloto**: ácido, humo y explosivo (los tres que nombró el usuario: tipos 1, 6 y 11) más un agarre y un sentido, en Play con video.
- **Integración**: entran a las olas y a la campaña de Sal Negra como `BestiarioEnOlas`/`BestiarioEnCampana`, con tope simultáneo por tipo y funcionando en red (`DatoDeRed`/`Replicar`); ficha en la pantalla del bestiario con su contra. Escena `SC_Vida_Plaga` (desfile y polígono).
- **Entregables**: atlas y video cada 10 (cada ataque ejecutándose); `play.tsv`; tabla tipo–entrega–efecto–huella–contra; `estado.md`.

## 9. Orden de trabajo y reportes
| Fase | Qué | Sale cuando |
|---|---|---|
| F0 | Rama, Unity, importación, `Vida/Comun` textual, tarea horaria | compila |
| F1 | Arquitecto solo: esqueletos, catálogo, fábrica, todas las pruebas incluidas `-CONTROL` y `-PLAY`, escena banco, modo de bot, **piloto del encargo** | piloto verificado **en Play** con video y atlas; umbrales congelados |
| F2 | `familias.md`: cada tipo con nombre, rasgo propio, firma y contra o reacción, revisado por 2 agentes contra solapes | lista completa sin firmas repetidas |
| F3 | Tandas: un autor por familia (solo `Vista/Familias/Familia_<X>.cs`, su ficha, su conducta y `.meta`), 3 verificadores, 1 integrador que corre edición y Play | tanda ≥90 % verificada en Play antes de abrir la siguiente |
| F4 | Reposición con familias nuevas hasta la meta; revisión ciega; lo flojo se rehace | `Verificados` ≥ meta |
| F5 | Integración real, rendimiento con 100, atlas y video finales, `porton.sh` | todo en verde y empujado |

Tandas: animales 6 de ~9 familias; civiles 3 de 5; soldados 5 de 2; zombis 6 de 2. Skills y plugins externos solo tras leer licencia y contenido completo (reglas de `PLAN_FASE_MIL.md` §9).

**Reportes**, cada hora en punto (America/Argentina/Buenos_Aires), en `Docs/FASE_VIDA/<cat>/progreso.md` y al usuario: `hora | escritos | distintos en edición | verificados en Play | variantes | fallan | ritmo | faltan | fin estimado | problemas`. Solo "verificados en Play" va contra la meta. `estado.md` tras cada tanda, con lo flojo y lo no verificado dicho de frente.

## 10. Riesgos
- Llegar rápido al número con tipos casi iguales: lo frenan `-CONTROL`, el contraste contra todos, la revisión ciega y el conteo por Play. Si el conteo va muy por delante de Play, se para de escribir.
- 300 animales creíbles por código son figuras de bloques con buena silueta y marcha, no modelos realistas.
- Efectos sobre pantalla, sonido y red de los zombis requieren enganches en `SupervivienteZombi` y HUD: pocos, de una línea, listados.
- Peces y aves no usan NavMesh: volumen de agua y altura de vuelo propios; en niveles sin agua no aparecen peces.
- Cuatro sesiones implementan el Bípedo por separado: se unifica al fusionar; el contrato `ICuerpoVida` lo hace reemplazable.
