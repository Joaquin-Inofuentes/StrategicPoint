using System.Collections.Generic;
using SP.Presentation;
using SP.UI;
using UnityEngine;

namespace SP.EditorTools
{
    // P3.9 y P3.11 (7.F): limpieza en juego, lenguaje de luz y briefing. Escenario sintetico, sin Play.
    public static partial class ChecksCoherencia
    {
        static GameObject CuboLim(string nombre, Vector3 pos, Vector3 tam, List<GameObject> creados)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre; g.transform.position = pos; g.transform.localScale = tam;
            creados.Add(g);
            return g;
        }

        static void ConPisoLim(System.Action<List<GameObject>> prueba)
        {
            var creados = new List<GameObject>();
            try { CuboLim("Piso", new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), creados); prueba(creados); }
            finally { foreach (var g in creados) if (g != null) Object.DestroyImmediate(g); }
        }

        static bool VisibleLim(GameObject g) => g.GetComponent<Renderer>().enabled;

        [Coherencia("COH-LIM-01")]
        public static List<string> Lim01_Solapes()
        {
            var f = new List<string>();
            ConPisoLim(c =>
            {
                var a = CuboLim("P_Env_Caja", new Vector3(0f, 0.5f, 0f), Vector3.one, c);
                var b = CuboLim("P_Env_Caja (1)", new Vector3(0.05f, 0.5f, 0f), Vector3.one, c);
                var cob = CuboLim("P_Env_Caja (2)", new Vector3(0f, 0.5f, 0f), Vector3.one, c);
                cob.AddComponent<ObstacleMarker>();
                AjustesDeNivelCoherencia.Aplicar(c);
                if (!VisibleLim(a) || VisibleLim(b)) f.Add("el casi duplicado no quedo apagado (o se apago el original)");
                if (!VisibleLim(cob)) f.Add("toco una cobertura (ObstacleMarker)");
                if (AjustesDeNivelCoherencia.Aplicar(c).Total != 0) f.Add("no es idempotente");
            });
            return f;
        }

        [Coherencia("COH-LIM-02")]
        public static List<string> Lim02_Ruta()
        {
            var f = new List<string>();
            ConPisoLim(c =>
            {
                var enRuta = CuboLim("P_Env_Neumaticos", new Vector3(0.5f, 0.4f, 5f), Vector3.one * 0.8f, c);
                var fuera = CuboLim("P_Env_Barril", new Vector3(5f, 0.4f, 5f), Vector3.one * 0.8f, c);
                var ruta = new[] { Vector3.zero, new Vector3(0f, 0f, 20f) };
                if (AjustesDeNivelCoherencia.DespejarRuta(c, ruta) != 1 || VisibleLim(enRuta) || !VisibleLim(fuera)) f.Add("el barrido de la ruta no apago exactamente el prop que estorba");
                if (enRuta.GetComponent<Collider>().enabled) f.Add("el prop apagado sigue chocando");
            });
            return f;
        }

        [Coherencia("COH-LIM-03")]
        public static List<string> Lim03_Flotantes()
        {
            var f = new List<string>();
            ConPisoLim(c =>
            {
                var flota = CuboLim("P_Env_Caja", new Vector3(3f, 1.5f, 3f), Vector3.one, c);
                var nada = CuboLim("P_Env_Barril", new Vector3(100f, 4f, 100f), Vector3.one, c);
                var cartel = CuboLim("P_Env_Cartel", new Vector3(-3f, 2f, 3f), Vector3.one, c);
                AjustesDeNivelCoherencia.Aplicar(c);
                float hueco = flota.GetComponent<Renderer>().bounds.min.y;
                if (Mathf.Abs(hueco) > AjustesDeNivelCoherencia.HuecoMaximo) f.Add($"el flotante sigue a {hueco:0.00} m del piso");
                if (VisibleLim(nada)) f.Add("el prop sin apoyo posible sigue visible");
                if (Mathf.Abs(cartel.transform.position.y - 2f) > 0.01f || !VisibleLim(cartel)) f.Add("toco un elevado por diseno");
            });
            return f;
        }

        [Coherencia("COH-LIM-04")]
        public static List<string> Lim04_Paleta()
        {
            var f = new List<string>();
            if (!AjustesDeNivelCoherencia.FueraDePaleta(new Color(1f, 0f, 1f))) f.Add("no detecta magenta neon");
            foreach (var c in new[] { Color.red, SenaleticaDeNivel.Ambar, Color.cyan, new Color(0.3f, 0.45f, 0.25f) })
                if (AjustesDeNivelCoherencia.FueraDePaleta(c)) f.Add($"marca como fuera de paleta un color del lenguaje de luz o natural: {c}");
            if (AjustesDeNivelCoherencia.FueraDePaleta(AjustesDeNivelCoherencia.Corregido(new Color(1f, 0f, 1f)))) f.Add("el corregido sigue fuera de paleta");
            return f;
        }

        // El piloto (J8) es quien comprueba que no hay atascos; aca solo que las escenas alcanzadas son las tres de la campana.
        [Coherencia("COH-LIM-05")]
        public static List<string> Lim05_Alcance()
        {
            var f = new List<string>();
            foreach (var s in new[] { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Operacion_Ruta" })
                if (!AjustesDeNivelCoherencia.EsEscenaDeLimpieza(s)) f.Add(s + " no se limpia");
            foreach (var s in new[] { "SC_MainMenu", "SC_Loading" })
                if (AjustesDeNivelCoherencia.EsEscenaDeLimpieza(s)) f.Add(s + " no deberia tocarse");
            return f;
        }

        [Coherencia("COH-LIM-07")]
        public static List<string> Lim07_LuzYBriefing()
        {
            var f = new List<string>();
            var baliza = SenaleticaDeNivel.CrearBaliza();
            try
            {
                var luz = baliza.GetComponentInChildren<Light>();
                if (luz == null || luz.color != SenaleticaDeNivel.Ambar) f.Add("la baliza no tiene luz ambar");
                if (baliza.GetComponentInChildren<Collider>() != null) f.Add("la baliza estorba (tiene collider)");
                if (Vector3.Distance(SenaleticaDeNivel.PosicionDeBaliza(Vector3.zero), Vector3.zero) >= SenaleticaDeNivel.DistanciaMaxima) f.Add("la baliza queda lejos del objetivo");
            }
            finally { Object.DestroyImmediate(baliza); }
            foreach (var escena in new[] { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio" })
            {
                var l = BriefingDeNivel.LineasDe(escena);
                if (l == null || l.Length == 0 || l.Length > 3) { f.Add(escena + ": briefing ausente o de mas de 3 lineas"); continue; }
                foreach (var x in l) if (!SP.Core.Loc.TieneEntrada(x)) f.Add($"{escena}: sin traduccion '{x}'");
            }
            if (SP.Core.Loc.IdiomaDeArranque(new[] { "-bot", "n1" }, 1) != SP.Core.Idioma.Es) f.Add("el piloto no graba en espanol");
            if (SP.Core.Loc.IdiomaDeArranque(new string[0], 0) != SP.Core.Idioma.Es) f.Add("sin preferencia en ingles no arranca en espanol");
            return f;
        }
    }
}
