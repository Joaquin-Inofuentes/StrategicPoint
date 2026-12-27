using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Efectos;
using SP.Presentation;

namespace SP.EditorTools
{
    // Variantes por arma/bando/superficie/explosivo, avisos de disparo y granada, y crater, vegetacion alta y vidrio roto.
    public static partial class ChecksCoherencia
    {
        static void Distintas(List<string> fallas, string que, IEnumerable<string> firmas)
        {
            var todas = firmas.ToList();
            int iguales = todas.Count - todas.Distinct().Count();
            if (iguales > 0) fallas.Add($"{que}: {iguales} de {todas.Count} repetidas");
        }

        // COH-VAR-D: cada arma y bando, superficie y explosivo se distinguen por forma, color o duracion, no por el tamano.
        [Coherencia("COH-VAR-D")]
        public static List<string> VarD_EstilosDeCombate()
        {
            var f = new List<string>();
            var armas = (WeaponKind[])Enum.GetValues(typeof(WeaponKind));
            var bandos = new[] { TeamId.Player, TeamId.Enemy };
            var superficies = (SuperficieDeCampo[])Enum.GetValues(typeof(SuperficieDeCampo));
            var explosivos = (TipoDeExplosion[])Enum.GetValues(typeof(TipoDeExplosion));
            var armasPorBando = armas.SelectMany(a => bandos.Select(b => (a, b))).ToList();
            Distintas(f, "trazadoras", armasPorBando.Select(x => { var e = EstiloDeFuego.Trazadora(x.a, x.b); return $"{e.Forma} {e.Color}"; }));
            Distintas(f, "fogonazos", armasPorBando.Select(x => { var e = EstiloDeFuego.Fogonazo(x.a, x.b); return $"{e.Forma} {e.Color} {e.Segundos}"; }));
            Distintas(f, "impactos", superficies.Select(s => { var e = EstiloDeFuego.Impacto(s); return $"{e.Sprite} {e.Color} {e.Segundos}"; }));
            Distintas(f, "explosiones", explosivos.Select(t => { var e = EstiloDeFuego.Explosion(t, SuperficieDeCampo.Tierra, null); return $"{e.Fuego} {e.Humo} {e.SegundosDeFuego} {e.SegundosDeHumo} {e.Chispas} {e.AlturaDeTierra}"; }));
            Distintas(f, "explosion por superficie", new[] { SuperficieDeCampo.Tierra, SuperficieDeCampo.Pasto, SuperficieDeCampo.Barro, SuperficieDeCampo.Hormigon, SuperficieDeCampo.Metal, SuperficieDeCampo.Madera, SuperficieDeCampo.Agua }
                .Select(s => { var e = EstiloDeFuego.Explosion(TipoDeExplosion.Canon, s, null); return $"{e.SpriteDeTierra} {e.Tierra}"; }));
            if (EstiloDeFuego.Explosion(TipoDeExplosion.Canon, SuperficieDeCampo.Tierra, TeamId.Player).Fuego == EstiloDeFuego.Explosion(TipoDeExplosion.Canon, SuperficieDeCampo.Tierra, TeamId.Enemy).Fuego)
                f.Add("explosion: el fuego no cambia con el bando");
            foreach (var a in armas)
            {
                var propia = EstiloDeFuego.Trazadora(a, TeamId.Player).Color;
                var ajena = EstiloDeFuego.Trazadora(a, TeamId.Enemy).Color;
                if (!(ajena.r > ajena.b) || !(propia.b + propia.g > 2f * propia.r - 0.01f) && a != WeaponKind.Rocket) f.Add($"trazadora {a}: el bando no se lee (propia {propia}, ajena {ajena})");
            }

            // La bala de verdad toma el estilo.
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                var p = go.AddComponent<Projectile>();
                p.Configure(null, new Vector3(0f, 2f, 0f), Vector3.forward, 1, TeamId.Enemy, 10, Color.white);
                p.PonerEstilo(WeaponKind.Sniper);
                var e = EstiloDeFuego.Trazadora(WeaponKind.Sniper, TeamId.Enemy);
                if (p.ColorVisible != e.Color || p.Estilo.Forma != FormaDeTrazadora.Aguja) f.Add($"la bala no toma el estilo del arma: {p.ColorVisible}");
                p.OnDespawn();
                if (p.Estilo.Halo != 0f) f.Add("la bala reciclada conserva el estilo anterior");
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
            return f;
        }

        // COH-TXT-01: con los subtitulos apagados (de fabrica) no sale ningun aviso escrito de disparo o granada.
        [Coherencia("COH-TXT-01")]
        public static List<string> Txt01_SinAvisosDeDisparoNiGranada()
        {
            var f = new List<string>();
            bool antes = Subtitulos.Activos;
            try
            {
                Subtitulos.Poner(false);
                if (Subtitulos.AvisoDeCombate("VEGA: GRANADA!") != null) f.Add("AvisoDeCombate deja pasar texto con los subtitulos apagados");
                Subtitulos.Poner(true);
                if (Subtitulos.AvisoDeCombate("VEGA: GRANADA!") == null) f.Add("con los subtitulos activos el aviso no sale");
            }
            finally { Subtitulos.Poner(antes); }

            // Todo llamado que escribe en pantalla algo de disparos o granadas tiene que pasar por la compuerta. Quedan afuera las
            // consignas de objetivo (que hacer contra un reflector, un helicoptero o desde una torreta).
            var llamada = new Regex(@"\b(Avisar|RejectOrder|Aviso|AlertQueue\.Push|ModeToast\.Show|AvisoCentral\.Mostrar|AvisoUnico\.Mostrar)\s*\(.*""[^""]*(GRANAD|DISPAR|SUPRESION|Dispar|Granad|dispar)");
            var consignas = new[] { "COHETES", "REFLECTOR", "LATERALES", "AMETRALLADORA FIJA", "Avanzá con" };
            foreach (var archivo in Directory.GetFiles("Assets/_Project/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                if (archivo.Replace('\\', '/').Contains("/Editor/")) continue;
                int n = 0;
                foreach (var linea in File.ReadLines(archivo))
                {
                    n++;
                    if (linea.TrimStart().StartsWith("//", StringComparison.Ordinal) || !llamada.IsMatch(linea)) continue;
                    if (linea.Contains("AvisoDeCombate(") || consignas.Any(linea.Contains)) continue;
                    f.Add($"{Path.GetFileName(archivo)}:{n} avisa sin compuerta: {linea.Trim()}");
                }
            }
            return f;
        }

        // COH-INF-05: el crater frena y, agachado adentro, cubre; la IA sin cobertura se mete y se agacha.
        [Coherencia("COH-INF-05")]
        public static string Inf05_Crater()
        {
            return ConInfluencia(c =>
            {
                var s = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
                float libre = s.Motor.MoveSpeed;
                s.Health.TakeDamage(20, -1);
                int fuera = 100 - s.Health.Current;
                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Crater, new Vector3(5f, 0f, 0f), 1.75f, 0f);
                s.Brain.Tick(0.02f);   // en modo Editor el cerebro se engancha a su soldado en el primer tick
                bool adentro = false;
                for (int i = 0; i < 400 && !adentro; i++) { s.Brain.TickCrater(0.02f); adentro = s.Motor.IsCrouching && s.Brain.EnCrater; }
                if (!adentro) return "la IA no llego al crater: " + s.transform.position;
                int vida = s.Health.Current;
                s.Health.TakeDamage(20, -1);
                int dentro = vida - s.Health.Current;
                s.Motor.SetCrouching(false);
                float enCrater = s.Motor.MoveSpeed;
                return dentro < fuera && Mathf.Abs(enCrater / libre - InfluenciaDeCampo.FactorDeCraterAPie) < 0.01f
                    ? null : $"dano fuera {fuera}, adentro {dentro}; velocidad x{enCrater / libre:0.00}";
            });
        }

        // COH-INF-06: agachado en vegetacion alta no se lo adquiere a 16 m con 40 de vision; de pie o recien disparado, si.
        [Coherencia("COH-INF-06")]
        public static string Inf06_VegetacionOculta()
        {
            return ConInfluencia(c =>
            {
                var visto = SensadoConInfluencia(c, () =>
                {
                    InfluenciaDeCampo.Agregar(TipoDeInfluencia.Vegetacion, new Vector3(0f, 0.8f, 16f), 1.8f, 0f);
                    c[1].GetComponent<SoldierMotor>().SetCrouching(true);
                });
                if (visto != null) return "se lo ve agachado entre los arbustos";
                var p = c[1].transform.position;
                if (InfluenciaDeCampo.FactorDeOcultacion(p, false, 100f) != InfluenciaDeCampo.DeteccionEnVegetacionDePie) return "de pie no oculta lo previsto";
                return InfluenciaDeCampo.FactorDeOcultacion(p, true, 0.5f) == 1f ? null : "disparar no delata";
            });
        }

        // COH-INF-07: el vidrio roto se oye y los pedazos crujen al pisarlos de pie (agachado no).
        [Coherencia("COH-INF-07")]
        public static string Inf07_VidrioRoto()
        {
            return ConInfluencia(c =>
            {
                var director = DirectorDeEfectos.Crear("SC_PruebaVidrio");
                c.Add(director.gameObject);
                InfluenciaDeCampo.Limpiar();
                var oyente = new Vector3(12f, 0f, 0f);
                InfluenciaDeCampo.VidrioRoto(new Vector3(0f, 2f, 0f), Vector3.zero);
                if (!InfluenciaDeCampo.RuidoNuevo(oyente, 0, out _, out int estallido)) return "el estallido no se oye a 12 m";
                float reloj = 0f;
                InfluenciaDeCampo.PisarVidrio(Vector3.zero, true, 0.1f, ref reloj);
                if (InfluenciaDeCampo.RuidoNuevo(oyente, estallido, out _, out _)) return "agachado tambien hace ruido";
                InfluenciaDeCampo.PisarVidrio(Vector3.zero, false, 0.1f, ref reloj);
                return InfluenciaDeCampo.RuidoNuevo(oyente, estallido, out _, out _) ? null : "pisar los pedazos no hace ruido";
            });
        }

        // COH-INF-08: los arbustos altos y crateres puestos en la escena se registran como zonas.
        [Coherencia("COH-INF-08")]
        public static string Inf08_DecoradoRegistrado()
        {
            return ConInfluencia(c =>
            {
                var arbusto = new GameObject("P_Env_Arbusto_Grande (3)"); c.Add(arbusto);
                var crater = new GameObject("P_Env_Crater"); c.Add(crater);
                crater.transform.position = new Vector3(20f, 0f, 0f);
                int n = InfluenciaDeCampo.RegistrarVegetacionYCrateres(new[] { arbusto.transform, crater.transform });
                return n == 2 && InfluenciaDeCampo.EnVegetacionAlta(Vector3.zero) && InfluenciaDeCampo.Consultar(TipoDeInfluencia.Crater, crater.transform.position)
                    ? null : $"registradas {n} de 2";
            });
        }
    }
}
