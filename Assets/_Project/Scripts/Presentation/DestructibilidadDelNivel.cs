using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Vehicles;

namespace SP.Presentation
{
    // #402 ("todos los objetos se tienen que poder destruir"): el nivel se arma por codigo y cada builder decidia por su cuenta si una pieza llevaba ObstacleMarker.
    // Resultado: la mitad de los props (palets, postes, setos, jardineras, puestos) eran inmortales. Esta pasada, unica y compartida, reparte tres categorias:
    //   A. destructible: todo collider con malla a menos de 60 m de la plaza (o dentro de la mansion) que no sea estructura y no tenga logica propia -> ObstacleMarker
    //      con vida proporcional a su volumen (se parte en trozos con el Fragmentador, que ya tiene tope de cupo).
    //   C. indestructible por diseno: suelo, calles, edificios, losas, muros portantes, torres y pasarelas (la lista de nombres de abajo y el tamano).
    //   D. con logica propia (terminales, compuertas, heli...): no se toca.
    // Se corre desde AjustesDeNivelNov08.Aplicar (al cargar y cada 3 s), una sola vez por collider.
    public static class DestructibilidadDelNivel
    {
        public static readonly Vector3 Plaza = new Vector3(322f, 0f, 226f);
        public const float Alcance = 60f;
        public static int Convertidos { get; private set; }
        public static int Indestructibilizados { get; private set; }
        static readonly HashSet<int> vistos = new HashSet<int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { vistos.Clear(); vigilantes.Clear(); Convertidos = 0; Indestructibilizados = 0; ListaDeConvertidos.Clear(); }
        // Para auditar (Bug710a): que objetos convirtio la regla automatica.
        public static readonly List<GameObject> ListaDeConvertidos = new List<GameObject>();

        static readonly string[] Estructura =
        {
            "Ground", "Suelo", "Losa", "Muro", "Torre_", "Mansion_", "Edificio", "Calle", "Acera", "Cordon", "Vereda", "Pared", "Techo", "Piso", "Escalon", "Rampa",
            "Fusionados", "Zocalo", "Cornisa", "Medianera", "Tabique", "Pilastra", "Portico", "Azotea", "Jamba", "Hoja_", "Reja", "Baranda", "Parapeto", "Claraboya",
            "Terreno", "Cielo", "Limite", "Borde", "P1_", "P2_", "PB_", "P3_", "Entrada", "Vidriera", "Escalera", "Cuerpo", "Pasarela", "Soportal", "Patio_Muro",
            "Cimientos", "Fundacion", "Viaducto", "Puente", "Tunel", "Avenida", "Plataforma", "Cerco_Ciudad", "Barrera_Mapa", "Limite_Mapa",
        };

        // C2 (2026-12-14, pedido del usuario: "todo todo destructible, excepto los limites del mundo"): sin radio de 60 m alrededor de la plaza.
        public const bool Total = true;
        public static bool EnAlcance(Bounds b) =>
            Total || new Vector2(b.center.x - Plaza.x, b.center.z - Plaza.z).magnitude < Alcance || SP.Operacion.MansionGeometria.Dentro(b.center, 2f);

        // Revision Opus (2026-11-11): el mobiliario de la mansion se llama PB_*/P1_*/P2_*/Azotea_* y esos prefijos son de ESTRUCTURA: ninguna de las 32 piezas
        // (sofas, mesas, piano, barra, mostrador, equipos de la azotea) era destructible aunque el #402 pedia "todo". Estas son props con nombre propio.
        static readonly string[] Mobiliario = { "PB_Sofa", "PB_Mostrador", "PB_Mampara", "P1_Mesa", "P1_Cajon", "P1_Aparador", "P1_Banco_Galeria", "P2_Sofa", "P2_Piano", "P2_Barra", "Azotea_Equipo" };

        public static bool EsMobiliario(Transform t)
        {
            string n = t.name;
            foreach (var m in Mobiliario) if (n.StartsWith(m, System.StringComparison.Ordinal)) return true;
            return false;
        }

        // C2: lo UNICO que no se rompe es el limite del mundo y el suelo base (si no, el jugador caeria al vacio). Ver LimiteODeSuelo.
        static readonly string[] Limites = { "Ground", "Terreno", "Cielo", "Limite", "Borde", "Barrera_Mapa", "Limite_Mapa", "Cerco_Ciudad", "Cierre", "Skybox", "KillZone", "Invisible" };
        static readonly string[] SuelosPlanos = { "Suelo", "Calle", "Acera", "Cordon", "Vereda", "Losa", "Piso", "Avenida", "Asfalto", "Fusionados", "Plataforma" };
        // Losas elevadas de la mansion (entrepisos y azotea): sostienen la ruta de la mision (2.o piso, azotea, heli). Se rompen sus muros, fachadas,
        // columnas y mobiliario, no la losa. Es la unica excepcion estructural fuera de los limites del mundo; queda documentada en la auditoria.
        static readonly string[] LosasDeLaMansion = { "P1_Piso", "P2_Piso", "PB_Piso", "P1_Losa", "P2_Losa", "Azotea_Piso", "Azotea_Losa", "Entrepiso" };

        // D2 (2026-12-15, pedido del usuario): en la MANSION (la que hay que subir) solo son indestructibles los muros perimetrales (casco), las escaleras
        // (torres de escalera y escaleras de servicio) y las losas base (entrepisos/azotea: si caen, el jugador cae al vacio y se corta la mision).
        // TODO lo demas (columnas, muros interiores, tabiques, rejas, mobiliario, equipos, jardineras, portico...) se rompe en trozos chicos.
        public const string MotivoPerimetral = "muro perimetral de la mansion", MotivoEscalera = "escalera de la mansion", MotivoLosa = "losa base de la mansion";
        public static string EstructuraDeMansion(Collider c)
        {
            var b = c.bounds;
            if (!SP.Operacion.MansionGeometria.Dentro(b.center, 3f) || b.center.y > 30f) return null;
            for (var t = c.transform; t != null; t = t.parent)
            {
                string n = t.name;
                if (n == "Casco") return MotivoPerimetral;
                if (n == "Escaleras" || n.StartsWith("Torre_", System.StringComparison.Ordinal) || n.StartsWith("Servicio_Escalera", System.StringComparison.Ordinal) || n.StartsWith("Servicio_Rellano", System.StringComparison.Ordinal)) return MotivoEscalera;
                if (n == "Losas") return MotivoLosa;
            }
            return null;
        }

        // G1 (2026-12-15, bugs #64-#78, regla CORREGIDA de la Operacion; reemplaza a la de C2 "todo destruible" para estas categorias). En TODAS las escenas de la
        // Operacion (SC_Operacion y las aditivas Cuarteles/Ciudad/Ruta) NO se rompen, ni a tiros, ni con granadas, cohetes, tanque o carga del jugador:
        //   - casas y edificios de la ciudad y del cuartel, CON su techo (Edificio_*, Comando, Comedor, Parque_Motor, Barraca_*, Garita, Cochera_*, Silo_*, Bunker_*, Techo_*);
        //   - muros, portones y accesos atados a un objetivo de explosivos o de interaccion (Muralla_*, CD_* del centro de datos, Cierre_*, Relleno_*, Muro/Dintel_Salida_*,
        //     Porton_*, Brecha_*, Reserva_Muro_* de los puestos, Cuartel_* perimetrales e internos);
        //   - las celdas y su cercado (P2_Celda*, P2_Barrote*, P2_Reja*).
        // La MISION sigue pudiendo derribar las suyas (Demoler: la carga del porton, el muro de salida del centro de datos). Sigue valiendo lo de la mansion (D2):
        // perimetro, escaleras y losas base indestructibles; columnas, tabiques interiores y mobiliario se rompen. Torres, props, vehiculos, arboles, arbustos,
        // vallas y mobiliario son destructibles. Debris: siempre chico (<= 0,4 m, tope 64 por rotura, con pool).
        static readonly System.Text.RegularExpressions.Regex PropioCasa = new System.Text.RegularExpressions.Regex(
            @"^(Edificio(_|\d|$)|Comando$|Comedor$|Parque_Motor$|Barraca(_|$)|Garita|Cochera(_|$)|Casa(_|\d|$)|Galpon|Casilla|Hangar|Silo(_|\d|$)|Bunker(_|$)|Techo|Cubierta)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        static readonly System.Text.RegularExpressions.Regex AncestroCasa = new System.Text.RegularExpressions.Regex(
            @"^(P_Op_Ciudad_Edificio_\d+|Edificio_\d+|Casa(_|\d)\d*)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        static readonly System.Text.RegularExpressions.Regex MuroDeObjetivo = new System.Text.RegularExpressions.Regex(
            @"^(Muralla|CD_|Cierre|Relleno_(Entrada|Lateral)|Muro_Salida|Dintel_Salida|Porton|Brecha_|Reserva_Muro|Cuartel_)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        static readonly System.Text.RegularExpressions.Regex Celda = new System.Text.RegularExpressions.Regex(@"^P2_(Celda|Barrote|Reja)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        public const string MotivoCasa = "casa/edificio con su techo (indestructible G1)", MotivoMuroDeObjetivo = "muro/porton de objetivo (explosivos o interaccion) (indestructible G1)", MotivoCelda = "celda y su cercado (indestructible G1)";

        public static bool EsEscenaDeOperacion(Collider c) => c != null && c.gameObject.scene.name != null && c.gameObject.scene.name.StartsWith("SC_Operacion", System.StringComparison.Ordinal);

        public static string PorDiseno(Collider c)
        {
            if (!EsEscenaDeOperacion(c)) return null;
            if (c.GetComponentInParent<Fragmento>() != null) return null;
            string n = c.name;
            if (Celda.IsMatch(n)) return MotivoCelda;
            if (MuroDeObjetivo.IsMatch(n)) return MotivoMuroDeObjetivo;
            if (PropioCasa.IsMatch(n)) return MotivoCasa;
            for (var t = c.transform.parent; t != null; t = t.parent) if (AncestroCasa.IsMatch(t.name)) return MotivoCasa;
            return null;
        }

        public static string LimiteODeSuelo(Collider c)
        {
            if (c is TerrainCollider) return "terreno base";
            var mansion = EstructuraDeMansion(c);
            if (mansion != null) return mansion;
            var porDiseno = PorDiseno(c);
            if (porDiseno != null) return porDiseno;
            var b = c.bounds;
            if (Mathf.Max(b.size.x, b.size.z) > 150f) return "limite del mundo (plano enorme)";
            for (var t = c.transform; t != null; t = t.parent)
            {
                string n = t.name;
                // G2: un ANCESTRO llamado Terreno_Ambiente / BordeDeLaRuta / Campamento... agrupa props chicos (rocas, cactus, barriles, faroles, sacos): no son limite del mundo.
                // Solo cuenta por ancestro si la pieza es grande (muros de cierre, bordes) o si el nombre es propio del collider.
                if (t != c.transform && Mathf.Max(b.size.x, b.size.z) < 8f) continue;
                foreach (var l in Limites) if (n.StartsWith(l, System.StringComparison.OrdinalIgnoreCase) || n.IndexOf("_" + l, System.StringComparison.OrdinalIgnoreCase) >= 0) return "limite del mundo";
            }
            string nombre = c.name;
            bool plano = b.size.y < 1.6f && b.center.y < 1.8f;
            // G2: "Callejon_Cajon" (un cajon) no es "Calle": el prefijo debe terminar ahi (fin, '_', digito o mayuscula), no seguir con minuscula.
            if (plano) foreach (var sfx in SuelosPlanos) if (nombre.StartsWith(sfx, System.StringComparison.OrdinalIgnoreCase) && (nombre.Length == sfx.Length || !char.IsLower(nombre[sfx.Length]))) return "suelo base";
            foreach (var l in LosasDeLaMansion) if (nombre.StartsWith(l, System.StringComparison.OrdinalIgnoreCase)) return "losa estructural de la mansion";
            return null;
        }

        public static bool EsEstructural(Collider c) => LimiteODeSuelo(c) != null;

        // Vida segun lo que es: edificios y torres aguantan mucho mas que un cajon.
        public static int VidaSegun(Collider c)
        {
            string n = c.transform.root == c.transform ? c.name : c.name;
            var b = c.bounds.size; float vol = b.x * b.y * b.z;
            for (var t = c.transform; t != null; t = t.parent)
            {
                string m = t.name;
                if (m.StartsWith("Casa") || m.StartsWith("Cuartel") || m.StartsWith("Galpon") || m.StartsWith("Casilla") || m.StartsWith("Edificio") || m.StartsWith("Mansion_")) return 650;
                if (m.StartsWith("Torre")) return 520;
                if (m.StartsWith("Contenedor")) return 380;
                if (m.StartsWith("Muro") || m.StartsWith("Jersey") || m.StartsWith("Pared") || m.StartsWith("Reserva_Muro")) return 420;
            }
            return Mathf.Clamp(Mathf.RoundToInt(vol * 40f), 120, 500);
        }

        // Algo con comportamiento propio de gameplay (terminal, compuerta, heli, baliza, escudo...): su ciclo de vida lo maneja otro sistema.
        // C2: piezas que cuelgan de un objeto con logica pero que no son el objetivo de nada (un farol, la pata de un reflector, los muros de
        // reserva de un bunker, el techo del centro de datos): se destruyen como cualquier obstaculo.
        static readonly System.Text.RegularExpressions.Regex PiezasSueltas = new System.Text.RegularExpressions.Regex(@"^(Lampara|Reflector_Pata)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        public static bool TieneLogicaPropia(Collider c)
        {
            if (PiezasSueltas.IsMatch(c.name)) return false;
            foreach (var mb in c.GetComponentsInParent<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                var tipo = mb.GetType();
                if (tipo == typeof(ObstacleMarker)) continue;
                string ns = tipo.Namespace ?? "";
                if (ns.StartsWith("SP.", System.StringComparison.Ordinal) && tipo.Name != "MarcaEquipoMovido") return true;
            }
            return c.attachedRigidbody != null;
        }

        public static bool YaEsDestructible(Collider c) =>
            c.GetComponentInParent<ObstacleMarker>() != null || c.GetComponentInParent<SP.Operacion.TorreDestruible>() != null
            || c.GetComponentInParent<Vehicle>() != null || c.GetComponentInParent<Soldier>() != null;

        // Version para el editor: aplica sin recordar 'vistos' (herramienta de auditoria sobre escenas abiertas).
        public static int AplicarEnEditor() { vistos.Clear(); int antes = Convertidos; Aplicar(); return Convertidos - antes; }

        public static void Aplicar()
        {
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
            {
                if (c == null || c.isTrigger || !c.enabled) continue;
                if (!vistos.Add(c.GetHashCode())) continue;
                // G1: lo indestructible por diseno (casas, muros de objetivo, celdas) se vuelve indestructible aunque el builder o C2 le hubieran dado vida.
                if (PorDiseno(c) != null)
                {
                    var pm = c.GetComponentInParent<ObstacleMarker>();
                    if (pm != null && pm.EsDestruible && pm.GetComponent<SP.Operacion.TorreDestruible>() == null) { pm.ConfigurarIndestructible(); Indestructibilizados++; }
                    continue;
                }
                if ((c.GetComponent<MeshRenderer>() == null && c.GetComponentInChildren<MeshRenderer>(true) == null) || !EnAlcance(c.bounds)) continue;
                // C2: un ObstacleMarker "indestructible" (999999, de los builders de blockout/escenas) que NO es limite ni suelo ni logica de mision se vuelve rompible.
                var previo = c.GetComponentInParent<ObstacleMarker>();
                if (previo != null && !previo.EsDestruible && !EsEstructural(c) && !TieneLogicaPropia(c) && c.GetComponentInParent<Vehicle>() == null && c.GetComponentInParent<Soldier>() == null)
                { previo.ConfigurarVida(VidaSegun(c)); Convertidos++; ListaDeConvertidos.Add(c.gameObject); continue; }
                if (YaEsDestructible(c) || EsEstructural(c) || TieneLogicaPropia(c)) continue;
                var m = c.gameObject.AddComponent<ObstacleMarker>();
                m.ConfigurarVida(VidaSegun(c));
                Convertidos++; ListaDeConvertidos.Add(c.gameObject);
            }
        }
        // C2: las escenas que NO son la Operacion (tutorial, SC_Gameplay, blockouts) no tenian la pasada: se aplica al cargar y cada 5 s (los vistos no se repiten).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void SuscribirOtrasEscenas()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargarOtraEscena;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargarOtraEscena;
            AlCargarOtraEscena(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), UnityEngine.SceneManagement.LoadSceneMode.Single);
        }

        static bool EscenaConPasadaPropia(string n) => n.StartsWith("SC_Tutorial", System.StringComparison.Ordinal) || n.StartsWith("SC_Gameplay", System.StringComparison.Ordinal) || n.StartsWith("SC_Blockout", System.StringComparison.Ordinal);

        static void AlCargarOtraEscena(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode modo)
        {
            if (!Application.isPlaying || !EscenaConPasadaPropia(s.name)) return;
            CrearVigilante(s);
        }

        // Sin HideFlags.DontSave: con esa bandera sobrevivia al cambio de escena y volvia rompible todo lo siguiente (la colina de N5).
        public static void CrearVigilante(UnityEngine.SceneManagement.Scene s)
        {
            var go = new GameObject("VigilanteDeDestruccionTotal");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, s);
            vigilantes.Add(go.AddComponent<VigilanteDeDestruccion>());
        }

        static readonly List<VigilanteDeDestruccion> vigilantes = new List<VigilanteDeDestruccion>();
        public static int VigilantesVivos() { vigilantes.RemoveAll(v => v == null); return vigilantes.Count; }
        public static void DestruirVigilantes() { foreach (var v in vigilantes) if (v != null) Object.DestroyImmediate(v.gameObject); vigilantes.Clear(); }

        sealed class VigilanteDeDestruccion : MonoBehaviour
        {
            float proximo;
            void Update() { if (Time.unscaledTime < proximo) return; proximo = Time.unscaledTime + 5f; Aplicar(); }
        }
    }
}
