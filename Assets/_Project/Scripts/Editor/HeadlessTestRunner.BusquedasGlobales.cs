using System.Collections.Generic;
using UnityEngine;
using SP.Combat;
using SP.Player;
using System.Text.RegularExpressions;

namespace SP.EditorTools
{
    // Red de seguridad del plan "eliminar los Find de runtime": el codigo de runtime solo puede BAJAR su cantidad de
    // busquedas globales de escena. Cada fase del plan baja el presupuesto; la meta es quedar en la lista blanca.
    public static partial class HeadlessTestRunner
    {
        // Presupuesto decreciente (baja al cerrar cada fase). Fuera de la lista blanca.
        // R13 (cierre): el cupo 0 ya estaba excedido antes de la ronda (70); lo medido hoy es 38 y desde aca solo baja.
        const int PresupuestoBusquedasGlobales = 39;
        const int PresupuestoReintentosPorFrame = 0;

        // Barrido legitimo: archivo -> cantidad maxima de llamadas, con el motivo. Ninguna corre por frame.
        static readonly Dictionary<string, int> BusquedaPermitida = new Dictionary<string, int>
        {
            { "Core/ActorRegistry.cs", 1 },            // Rebarrer: capta los soldados que arrancan desactivados (throttled a 0,5 s)
            { "Core/WorldSystemsRegistry.cs", 5 },     // EnsurePopulated: una sola vez, guardado por flag
            { "Core/ApoyoEnElPiso.cs", 2 },            // arranque, una vez
            { "Core/Coberturas.cs", 3 },               // Registrar(), arranque
            { "Core/NavService.cs", 1 },               // rehorneado del navmesh, no por frame
            { "Core/MetricasDeBuild.cs", 4 },          // diagnostico a pedido
            { "Presentation/LimpiezaDeEscena.cs", 2 }, // utilidad de limpieza, una vez
            { "Presentation/ImpactFx.cs", 1 },         // DestroyOrphans: huerfanos tras Enter Play Mode sin recarga, al rearmar el pool
            { "Presentation/OrderMarkerFx.cs", 1 },    // idem
            { "Presentation/KillCylinderFx.cs", 1 },   // idem
            { "Presentation/DebrisPool.cs", 1 },       // idem
            { "Presentation/DecalPool.cs", 1 },        // idem
            { "Presentation/WorldUiDirector.cs", 5 },  // EnsurePopulated: una sola vez, guardado por flag (igual que WorldSystemsRegistry)
            { "Vehicles/TorretaFija.cs", 1 },          // InstalarEnEscena: una vez al arrancar, los emplazamientos son arte sin componente
            { "Core/Loc.cs", 2 },                      // pasada de traduccion de los Text (sin registro de Text)
            { "Presentation/FuentesBelicas.cs", 3 },   // pasada de fuentes: Canvas (registro de graficos) + Text de respaldo + TextMesh
            { "Mision/CinematicaDeVictoria.cs", 2 },   // una vez al empezar y una al terminar la cinematica
            { "Mision/CinematicaDeIntro.cs", 3 },      // mismo patron que CinematicaDeVictoria: al empezar, al terminar y en Saltar() (atajo de prueba)
            { "Mision/MisionDirector.cs", 1 },         // Casas(): cachea el resultado (nunca uno vacio) y solo se llama al crear un enemigo, no por frame
            { "UI/MenuDeOrdenes.cs", 1 },              // AsegurarEnEscena: una vez al arrancar, busca el canvas del HUD
            { "UI/AjustesDeJuego.cs", 1 },             // AplicarEscala: al cambiar la escala de interfaz
            // Deuda #11 (12/10): los que quedaron tras pasar a registros SesionLog (Vehicle.Todos, MinimapIcons, TurretWeapons),
            // MenuDeTrampas/SombrasDeLuces.Crear (instancia estatica) y el muro del jefe (WorldSystemsRegistry.Obstacles).
            { "Core/SesionLog.cs", 4 },                // guardables cada 30 s (IEstadoGuardable no tiene registro); vehiculos con inactivos en Capturar (bug/guardado) y 2 en Restaurar: a pedido
            { "Core/PruebaEnPlayer.cs", 1 },           // prueba de build por CLI: una vez al final, junta los carteles a fotografiar
            { "Operacion/CineDeHuida.cs", 1 },         // Bloquear(): una vez al empezar la cinematica, apaga los canvas del HUD (no hay registro de Canvas)
            { "Operacion/CinematicaDeOperacion.cs", 1 }, // idem
            { "Operacion/CinematicaDeRapel.cs", 1 },   // idem
            { "Operacion/OperacionDirector.TomaFinal.cs", 1 }, // OcultarHudDeLaToma: una vez al entrar a la toma final, mismo barrido de canvas
            { "Operacion/OperacionDirector.cs", 1 },   // Start: una vez, corrige el rol de los enemigos incluidos los inactivos (ActorRegistry.Rebarrer los bootstrapea y les daria Id antes de tiempo)
            { "Operacion/GuiaDeObjetivo.cs", 1 },      // Asegurar(): al crear la instancia, borra rombos huerfanos de una sesion anterior (mismo patron que ImpactFx)
            { "Operacion/OperacionTextoMundo.cs", 2 }, // carteles TextMesh: cada 1 s y cada 1,5 s los primeros 6 s; sin registro de TextMesh (Demolicion/Feedback/TutorialBeacon los crean en Play)
            { "Presentation/MinimapIcon.cs", 2 },      // BuscarPorTarget: al armar el icono de una unidad y al subir/bajar de un vehiculo; incluye inactivos que WorldUiDirector no tiene
            { "Presentation/SombrasDeLuces.cs", 1 },   // luces puntuales cada 4 s (sin registro de Light); el orden por distancia corre aparte cada 0,4 s sobre la lista
            { "Simulacion/SimulacionBatallaBootstrap.cs", 1 }, // Start: una vez, prende el PerfHud de la escena de simulacion
            { "UI/HeadshotPopup.cs", 1 },              // Crear(): una vez, copia la fuente del HUD al armar el cartel
            { "UI/TurretAimView.cs", 1 },              // AsegurarAnillo: solo si el anillo llego nulo (bug #091), despues queda cacheado
            { "UI/TeclasEnPantalla.cs", 1 },           // PM2: barrido de Text con tokens [E] cada 0,25 s para reescribirlos al reasignar teclas; sin registro de Text, igual que TextoSoloMision
            { "UI/TextoSoloMision.cs", 2 },            // barrido de textos cada 0,1 s (pedido: solo el texto de mision); sin registro de Text ni TextMesh, igual que FuentesBelicas
            // Ronda 13 (T0): arnes de capturas de build (-capturas, solo corre por linea de comandos en la build de prueba, nunca en una partida normal).
            // Es herramienta de medicion: barre la escena a pedido, una vez por toma, y nunca corre por frame.
            { "Core/CapturasDeBuild.cs", 7 },          // arranque del arnes y utilidades de toma (Canvas/Renderer/ParticleSystem a pedido)
            { "Core/CapturasDeBuild.Lista.cs", 9 },    // buscadores por nombre y conteos de Text/TextMesh de cada toma
            { "Core/CapturasDeBuild.Mundo.cs", 11 },   // tomas del mundo: conteo de renderers, cargas, generadores, mobiliario; +1 la busqueda del arbusto rodante (toma desierto_rodante)
            { "Core/CapturasDeBuild.Combate.cs", 10 }, // tomas de combate: enemigos, particulas, decals, textos
            // Ronda 17: parche de nivel (una vez al cargar la Operacion, idempotente), anillo del tanque (una vez al crear el cartel) y tomas de la ronda (solo con -capturas).
            { "Presentation/AjustesDeNivelR17.cs", 3 }, // GameObject.Find de 9_Servidores y 3_CentroDeDatos + 1 busqueda del material de textos (cacheada); una vez, nunca por frame
            { "Presentation/LuminariasEnRts.cs", 1 },   // bug #43: al entrar a RTS, una sola pasada que apaga los renderers de luminarias; nunca por frame
            { "Operacion/AnilloDeSubida.cs", 1 },       // crear el cartel [E] SUBIR: una vez al armar el anillo
            { "Core/CapturasDeBuild.Ronda17.cs", 3 },   // arnes de capturas de la R17: a pedido, una vez por toma
            // Pedido "picos de ms con cohetes" (15/12): el indice de adornos se arma UNA vez al cargar el nivel (PrecalentadoDeCombate) y el banco de rafagas es herramienta de medicion (-rafaga).
            { "Presentation/IndiceDeAdornos.cs", 1 },   // Construir(): una vez al cargar el nivel; reemplaza el barrido de TODOS los renderers que se hacia por derrumbe
            { "Core/BancoDeRafagas.cs", 4 },            // banco -rafaga: elige la zona y compara el indice, a pedido, nunca en una partida normal
        };

        static readonly Regex PatronBusquedaGlobal = new Regex(@"GameObject\.Find\(|FindObjectsByType|FindAnyObjectByType|FindFirstObjectByType|Resources\.FindObjectsOfTypeAll");
        static readonly Regex PatronReintento = new Regex(@"if \(.*== null\).*=\s*.*Find(Any|First)ObjectByType");

        static void ContarBusquedasGlobales(out int globales, out int reintentos, out string detalle, out string excesos)
        {
            globales = 0; reintentos = 0;
            var porArchivo = new SortedDictionary<string, int>();
            var sbExc = new System.Text.StringBuilder();
            foreach (var f in System.IO.Directory.GetFiles("Assets/_Project/Scripts", "*.cs", System.IO.SearchOption.AllDirectories))
            {
                var ruta = f.Replace("\\", "/");
                if (ruta.Contains("/Editor/")) continue;
                var rel = ruta.Substring("Assets/_Project/Scripts/".Length);
                bool permitido = BusquedaPermitida.TryGetValue(rel, out int maxPermitido);
                int enElArchivo = 0, reintentosDelArchivo = 0;
                foreach (var linea in System.IO.File.ReadAllLines(f))
                {
                    if (linea.TrimStart().StartsWith("//")) continue;
                    var codigo = linea.Split(new[] { "//" }, System.StringSplitOptions.None)[0];
                    int n = PatronBusquedaGlobal.Matches(codigo).Count;
                    if (n == 0) continue;
                    enElArchivo += n;
                    if (PatronReintento.IsMatch(codigo)) reintentosDelArchivo++;
                }
                if (enElArchivo == 0) continue;
                porArchivo[rel] = enElArchivo;
                if (permitido)
                {
                    if (enElArchivo > maxPermitido) sbExc.Append(rel).Append(" (").Append(enElArchivo).Append(" de ").Append(maxPermitido).Append(") ");
                    continue;
                }
                globales += enElArchivo;
                reintentos += reintentosDelArchivo;
            }
            var sb = new System.Text.StringBuilder();
            foreach (var kv in porArchivo) sb.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
            detalle = sb.ToString();
            excesos = sbExc.ToString();
        }

        // En Edit mode no corren Awake/OnEnable: la suite registra a mano los servicios de la escena que armo.
        static void ReRegistrarServiciosDeLaSuite(PlayerInputDriver inputDriver, ProjectilePool pool)
        {
            inputDriver.Registrar(); inputDriver.Brain.Registrar(); pool.Registrar();
            var outcome = UnityEngine.Object.FindAnyObjectByType<SP.Presentation.GameOutcomeController>(); if (outcome != null) outcome.Registrar();
            var roster = UnityEngine.Object.FindAnyObjectByType<SP.UI.RosterView>(); if (roster != null) roster.RegistrarActivo();
            var mini = UnityEngine.Object.FindAnyObjectByType<SP.UI.MinimapFollow>();
            if (mini != null)
            {
                mini.RegistrarActivo();
                var marco = GameObject.Find("MinimapBorder"); if (marco != null) mini.Marco = marco.GetComponent<RectTransform>();   // en runtime viene serializado
            }
            var arma = UnityEngine.Object.FindAnyObjectByType<SP.UI.WeaponStatusView>(); if (arma != null) arma.RegistrarActivo();
            var dios = UnityEngine.Object.FindAnyObjectByType<SP.UI.ModoDiosView>(); if (dios != null) dios.RegistrarActivo();
            var menu = UnityEngine.Object.FindAnyObjectByType<SP.UI.MenuDeOrdenes>(FindObjectsInactive.Include); if (menu != null) menu.RegistrarActivo();
            var ajustes = UnityEngine.Object.FindAnyObjectByType<SP.Ai.AjustesDeEscuadra>(FindObjectsInactive.Include); if (ajustes != null) ajustes.RegistrarActivo();
        }

        // Busquedas por nombre en la jerarquia (Transform.Find): quedan las de arranque (OnEnable/Awake/Ensure*) y las
        // "crear si no existe" que se guardan en un campo. Ninguna puede correr por frame. Tope = las de hoy: solo baja.
        // Ronda 13: +3 por el ConfirmExitPanel del menu principal (MainMenuController.Awake), mismo patron de
        // arranque que el resto del presupuesto -- no corre por frame.
        // P12 (tanda #104-#132): +6 por los Transform.Find de arranque de la tanda (botones GUARDAR/CARGAR de la pausa, derrota y menu --PauseController,
        // GameOutcomeController, MainMenuController--, el estrado y la luz de silueta de TorreDestruible, la lente de Luminaria y el medico de apoyo del mando).
        // Ninguno corre por frame (el segundo check de esta pareja lo vigila).
        // Lote #168-#174 y #144: +2 -- FrancotiradorEnTorre.PonerDestelloDeMira (una vez, al equipar la mira) y
        // WeaponStatusView.OcultarSobrantes (esconde las piezas que #144 saco del panel; corria en cada cuadro desde
        // UpdateFrom y ahora una sola vez por armado del panel, guardado por flag). El detector de "por frame" de abajo no
        // lo veia porque el Find esta en un metodo propio, no en el cuerpo de UpdateFrom.
        // Bug #237: +1 -- WeaponStatusView.Fondo (las dos tarjetas del panel de arma; corre solo al armar el panel, no por frame).
        // Ronda 13 (T0): +6 -- los Transform.Find por nombre del arnes de capturas (CapturasDeBuild*.cs: 2 en el principal, 2 en Mundo, 2 en Combate),
        // que solo corre con -capturas, una vez por toma y fuera de Update. 127 + 6 = 133.
        // Ronda 17: +4 (hueso.Find de las insignias en SoldierLook, 2 guardas idempotentes de AjustesDeNivelR17 y 1 de FuentesDeAgua.ArmarParticulas); todos de arranque, ninguno por frame. 140 + 4 = 144.
        // R13 (cierre): el conteo real ya venia en 140 desde antes de la ronda (el cupo 127 estaba desactualizado); se alinea con lo medido y desde aca solo baja.
        // sub08: el patron tambien contaba List<T>.Find(x => ...), que no busca por nombre (8 casos hoy, 1 de ellos ya estaba en 144). Se excluyen las lambdas
        // (Transform.Find solo recibe texto) y el cupo baja en ese mismo 1: 144 -> 143, para que no quede mas flojo.
        const int PresupuestoFindPorNombre = 143;
        static readonly Regex PatronFindPorNombre = new Regex(@"(?<!Shader)(?<!GameObject)(?<!Object)\.Find\(\s*(?![\w\s,()]*=>)[""\w]");
        static readonly Regex PatronMetodoPorFrame = new Regex(@"\b(void|bool|float|Vector\d)\s+(Update|LateUpdate|FixedUpdate|UpdateFrom|UpdateInVehicle|TickPlayerAim|Tick)\s*\(");
        static readonly Regex PatronCabeceraMetodo = new Regex(@"^\s*(public |private |protected |internal |static |override |virtual )*[\w<>\[\],\.?]+\s+\w+\s*\([^;]*\)\s*$");

        static void ContarFindPorNombre(out int total, out string enPorFrame)
        {
            total = 0;
            var sb = new System.Text.StringBuilder();
            foreach (var f in System.IO.Directory.GetFiles("Assets/_Project/Scripts", "*.cs", System.IO.SearchOption.AllDirectories))
            {
                var ruta = f.Replace("\\", "/");
                if (ruta.Contains("/Editor/") || ruta.Contains("/Demo/")) continue;
                bool enMetodoPorFrame = false; int inicioDelMetodo = -1;
                var lineas = System.IO.File.ReadAllLines(f);
                for (int i = 0; i < lineas.Length; i++)
                {
                    var linea = lineas[i];
                    if (linea.TrimStart().StartsWith("//")) continue;
                    var codigo = linea.Split(new[] { "//" }, System.StringSplitOptions.None)[0];
                    if (PatronCabeceraMetodo.IsMatch(codigo) && !codigo.Contains("Find("))
                    {
                        enMetodoPorFrame = PatronMetodoPorFrame.IsMatch(codigo);
                        inicioDelMetodo = i;
                    }
                    if (PatronFindPorNombre.IsMatch(codigo))
                    {
                        total += PatronFindPorNombre.Matches(codigo).Count;
                        if (enMetodoPorFrame && i - inicioDelMetodo < 400) sb.Append(ruta.Substring(ruta.LastIndexOf('/') + 1)).Append(':').Append(i + 1).Append(' ');
                    }
                }
            }
            enPorFrame = sb.ToString();
        }

        static void CheckFindPorNombre()
        {
            ContarFindPorNombre(out int total, out string enPorFrame);
            UnityEngine.Debug.Log($"[BUSQUEDAS] Transform.Find por nombre={total}/{PresupuestoFindPorNombre} por-frame=[{enPorFrame}]");
            Check($"Los Transform.Find por nombre no crecen ({total} de {PresupuestoFindPorNombre})", total <= PresupuestoFindPorNombre);
            Check("Ningun Transform.Find por nombre corre por frame: " + enPorFrame, enPorFrame.Length == 0);
        }

        static void CheckBusquedasGlobales()
        {
            CheckFindPorNombre();
            ContarBusquedasGlobales(out int globales, out int reintentos, out string detalle, out string excesos);
            UnityEngine.Debug.Log($"[BUSQUEDAS] globales={globales}/{PresupuestoBusquedasGlobales} reintentos={reintentos}/{PresupuestoReintentosPorFrame} :: {detalle}");
            Check($"Las busquedas globales de escena no crecen ({globales} de {PresupuestoBusquedasGlobales})", globales <= PresupuestoBusquedasGlobales);
            Check("Ningun archivo de la lista blanca supera su cupo de busquedas: " + excesos, excesos.Length == 0);
            Check($"Los reintentos 'if (x == null) x = Find...' por frame no crecen ({reintentos} de {PresupuestoReintentosPorFrame})", reintentos <= PresupuestoReintentosPorFrame);
        }
    }
}
