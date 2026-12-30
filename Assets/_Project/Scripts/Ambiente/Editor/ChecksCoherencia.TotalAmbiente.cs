using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEditor.AI;
using UnityEngine;
using UnityEngine.AI;
using SP.Ambiente;
using SP.Combat;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Las pruebas TOT-AMB-* del plan §9. Corren con ChecksTotal.CorrerTodos -tot TOT-AMB y con la coherencia.
    public static partial class ChecksCoherencia
    {
        const float DtDeAmbiente = 1f / 30f;

        static GameObject SueloDeAmbiente(Vector3 tam)
        {
            var s = GameObject.CreatePrimitive(PrimitiveType.Cube);
            s.transform.position = new Vector3(0f, -0.5f, 0f); s.transform.localScale = new Vector3(tam.x, 1f, tam.z);
            return s;
        }

        static void LimpiarAmbiente()
        {
            LimpiarPeligros();
            foreach (var g in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) Object.DestroyImmediate(g);
        }

        // Segundos entre que el peligro puede verse venir para ese blanco y el primer dano.
        static float SegundosDeAvisoHasta(Peligro p, Health blanco, System.Func<bool> avisando, float tope = 30f)
        {
            int vida = blanco.Current;
            float aviso = 0f;
            for (float t = 0f; t < tope; t += DtDeAmbiente)
            {
                Physics.SyncTransforms();
                bool antes = avisando();
                p.Paso(DtDeAmbiente);
                if (antes || avisando()) aviso += DtDeAmbiente;
                if (blanco.Current < vida) return aviso;
            }
            return -1f;
        }

        [Coherencia("TOT-AMB-AVISO todo peligro avisa 3 s o mas antes de poder danar")]
        static string TotAmbAviso()
        {
            var medidas = new Dictionary<string, float>();
            LimpiarAmbiente();
            {
                var tren = PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-40f, 0f, 0f); t.Destino = new Vector3(40f, 0f, 0f); t.Espera = 1f; });
                var m = MunecoDeAmbiente(Vector3.zero);
                medidas["tren"] = SegundosDeAvisoHasta(tren, m, () => tren.Peligroso && tren.Aviso(m.transform.position) != null);
            }
            LimpiarAmbiente();
            {
                var t = PeligroDePrueba<Tornado>(x => { });
                var m = MunecoDeAmbiente(new Vector3(1f, 0f, 0f));   // ya en el nucleo: el peor caso
                medidas["tornado"] = SegundosDeAvisoHasta(t, m, () => t.Aviso(m.transform.position) != null);
            }
            LimpiarAmbiente();
            {
                var h = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.Tamano = new Vector3(20f, 10f, 20f); x.Objetos = 60; x.SegundosDeCalma = 1f; });
                var ms = new List<Health>();
                for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++) ms.Add(MunecoDeAmbiente(new Vector3(i * 2f, 0f, j * 2f)));
                float aviso = 0f, medido = -1f;
                for (float t = 0f; t < 40f && medido < 0f; t += DtDeAmbiente)
                {
                    Physics.SyncTransforms(); h.Paso(DtDeAmbiente);
                    if (h.Fase == FaseDelHuracan.Aviso) aviso += DtDeAmbiente;
                    if (ms.Any(m => m.Current < 100)) medido = aviso;
                }
                medidas["huracan (escombros)"] = medido;
            }
            foreach (var equipo in new[] { Bando.Enemigo, Bando.Aliado })
            {
                LimpiarAmbiente(); SueloDeAmbiente(new Vector3(100f, 1f, 100f));
                var heli = PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.EntreRafagas = 0.5f; x.Equipo = equipo; });
                var m = MunecoDeAmbiente(Vector3.zero);
                if (equipo == Bando.Enemigo) m.gameObject.AddComponent<SP.Zombis.SupervivienteZombi>().enabled = false;
                else m.gameObject.AddComponent<SP.Zombis.Infectado>().enabled = false;
                medidas["helicoptero " + equipo] = SegundosDeAvisoHasta(heli, m, () => heli.Fase == FaseDelHeli.Fijando || heli.Fase == FaseDelHeli.Rafaga);
            }
            LimpiarAmbiente(); SueloDeAmbiente(new Vector3(100f, 1f, 100f));
            {
                var heli = PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.RadioDeOrbita = 0f; });
                var m = MunecoDeAmbiente(new Vector3(3f, 0f, 0f));
                heli.Salud.TakeDamage(5000, 1);
                medidas["helicoptero que cae"] = SegundosDeAvisoHasta(heli, m, () => heli.Fase == FaseDelHeli.Cayendo && heli.Aviso(m.transform.position) != null);
            }
            LimpiarAmbiente();
            string texto = string.Join(", ", medidas.Select(x => $"{x.Key} {x.Value:0.00}s"));
            Debug.Log("[Ambiente] aviso antes del dano: " + texto);
            return medidas.Values.All(v => v >= 3f - 2f * DtDeAmbiente) ? null : texto;
        }

        [Coherencia("TOT-AMB-REENTRADA quien sale del tornado y vuelve tiene otra vez 3 s antes del dano")]
        static string TotAmbReentrada()
        {
            LimpiarAmbiente();
            var t = PeligroDePrueba<Tornado>(x => { x.Arrastre = 0f; x.Giro = 0f; });
            var m = MunecoDeAmbiente(new Vector3(1f, 0f, 0f));
            CorrerPeligro(t, 6f);
            if (m.Current >= 100) return "no dano la primera vez: la prueba no prueba nada";
            m.transform.position = new Vector3(60f, 0f, 0f);
            CorrerPeligro(t, 1f);
            int vida = m.Current;
            m.transform.position = new Vector3(1f, 0f, 0f);
            float sinDano = 0f;
            for (; sinDano < 10f && m.Current == vida; sinDano += DtDeAmbiente) { Physics.SyncTransforms(); t.Paso(DtDeAmbiente); }
            Debug.Log($"[Ambiente] reentrada al tornado: {sinDano:0.00}s hasta el primer dano");
            LimpiarAmbiente();
            return sinDano >= 3f - 2f * DtDeAmbiente && sinDano < 10f ? null : $"primer dano a los {sinDano:0.00}s de volver";
        }

        [Coherencia("TOT-AMB-PAREJO cada peligro dana a aliados, enemigos y neutrales con la misma regla")]
        static string TotAmbParejo()
        {
            List<Health> Tres(Vector3[] donde)
            {
                var l = donde.Select(p => MunecoDeAmbiente(p)).ToList();
                l[0].gameObject.AddComponent<SP.Zombis.SupervivienteZombi>().enabled = false;   // aliado
                l[1].gameObject.AddComponent<SP.Zombis.Infectado>().enabled = false;            // enemigo
                return l;                                                                      // el tercero es neutral
            }
            string Igual(string peligro, List<Health> l)
                => l.All(h => h.Current == l[0].Current) && l[0].Current < 100 ? null : $"{peligro}: aliado {l[0].Current}, enemigo {l[1].Current}, neutral {l[2].Current}";

            LimpiarAmbiente();
            var tren = PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-40f, 0f, 0f); t.Destino = new Vector3(40f, 0f, 0f); t.Espera = 0.5f; });
            var a = Tres(new[] { new Vector3(-3f, 0f, 0f), Vector3.zero, new Vector3(3f, 0f, 0f) });
            CorrerPeligro(tren, 10f);
            var f = Igual("tren", a);
            if (f != null) return f;

            LimpiarAmbiente();
            var tornado = PeligroDePrueba<Tornado>(x => { });
            var b = Tres(new[] { new Vector3(2f, 0f, 0f), new Vector3(-2f, 0f, 0f), new Vector3(0f, 0f, 2f) });
            CorrerPeligro(tornado, 6f);
            if ((f = Igual("tornado", b)) != null) return f;

            LimpiarAmbiente();
            var huracan = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.Objetos = 0; });
            var c = Tres(new[] { new Vector3(0f, 0f, -8f), Vector3.zero, new Vector3(0f, 0f, 8f) });
            CorrerPeligro(huracan, huracan.SegundosDeCalma + huracan.SegundosDeAviso + 2f);
            if (c.Any(h => Mathf.Abs(h.transform.position.x - c[0].transform.position.x) > 0.01f) || c[0].transform.position.x < 3f)
                return "huracan: empuje distinto " + string.Join("/", c.Select(h => h.transform.position.x.ToString("0.00")));

            LimpiarAmbiente(); SueloDeAmbiente(new Vector3(100f, 1f, 100f));
            var heli = PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.EntreRafagas = 0.5f; x.Dispersion = 0f; x.TirosPorRafaga = 4; });
            var d = Tres(new[] { Vector3.zero, Vector3.zero, Vector3.zero });
            CorrerPeligro(heli, 6f);
            f = Igual("helicoptero", d);
            LimpiarAmbiente();
            return f;
        }

        [Coherencia("TOT-AMB-REFUGIO dentro de un resguardo no hay dano ni empuje del huracan ni del tornado")]
        static string TotAmbRefugio()
        {
            // El mismo punto, con y sin resguardo (comparar dos munecos no sirve: el tornado arrastra al de afuera adentro).
            var punto = new Vector3(2f, 0f, 0f);
            string Probar(string peligro, bool conResguardo)
            {
                LimpiarAmbiente();
                Peligro p = peligro == "tornado" ? (Peligro)PeligroDePrueba<Tornado>(x => { })
                    : PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.Tamano = new Vector3(20f, 10f, 20f); x.Objetos = 60; x.SegundosDeCalma = 1f; });
                if (conResguardo) Resguardo.Crear(null, punto + Vector3.up * 1.5f, new Vector3(3f, 3f, 3f));
                var cuerpos = new List<Health>();
                for (int i = 0; i < 9; i++) cuerpos.Add(MunecoDeAmbiente(punto + new Vector3((i % 3 - 1) * 0.6f, 0f, (i / 3 - 1) * 0.6f)));
                var antes = cuerpos.Select(c => c.transform.position).ToList();
                CorrerPeligro(p, 20f);
                float movido = 0f; int dano = 0;
                for (int i = 0; i < 9; i++) { movido = Mathf.Max(movido, (cuerpos[i].transform.position - antes[i]).magnitude); dano += 100 - cuerpos[i].Current; }
                Debug.Log($"[Ambiente] resguardo: {peligro} {(conResguardo ? "adentro" : "sin resguardo")}: movidos hasta {movido:0.00} m, dano total {dano}");
                if (conResguardo) return movido > 0.001f || dano > 0 ? $"{peligro}: adentro movido {movido} y dano {dano}" : null;
                return movido < 0.5f || dano == 0 ? $"{peligro}: sin resguardo no paso nada ({movido} m, {dano}): la prueba no prueba nada" : null;
            }
            string f = Probar("tornado", false) ?? Probar("tornado", true) ?? Probar("huracan", false) ?? Probar("huracan", true);
            LimpiarAmbiente();
            return f;
        }

        [Coherencia("TOT-AMB-PARED una pared entre el actor y el viento protege del empuje y de los escombros del huracan")]
        static string TotAmbPared()
        {
            (float movido, int dano) Probar(bool conPared)
            {
                LimpiarAmbiente();
                var h = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.Tamano = new Vector3(20f, 10f, 20f); x.Objetos = 60; x.SegundosDeCalma = 1f; x.Direccion = Vector3.right; x.RafagasAntesDelOjo = 99; });
                if (conPared)
                {
                    var pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pared.transform.position = new Vector3(-1.2f, 2f, 0f); pared.transform.localScale = new Vector3(0.4f, 4f, 8f);
                }
                var cuerpos = new List<Health>();
                for (int i = -3; i <= 3; i++) cuerpos.Add(MunecoDeAmbiente(new Vector3(0f, 0f, i * 0.8f)));
                var antes = cuerpos.Select(c => c.transform.position).ToList();
                CorrerPeligro(h, 40f);
                float movido = 0f; int dano = 0;
                for (int i = 0; i < cuerpos.Count; i++) { movido = Mathf.Max(movido, (cuerpos[i].transform.position - antes[i]).magnitude); dano += 100 - cuerpos[i].Current; }
                return (movido, dano);
            }
            var sin = Probar(false);
            var con = Probar(true);
            LimpiarAmbiente();
            Debug.Log($"[Ambiente] pared: sin ella movidos {sin.movido:0.00} m y dano {sin.dano}; con ella {con.movido:0.00} m y dano {con.dano}");
            if (sin.dano == 0 || sin.movido < 0.5f) return "sin pared no paso nada: la prueba no prueba nada";
            return con.dano == 0 && con.movido < 0.001f ? null : $"detras de la pared: movido {con.movido:0.00} m, dano {con.dano}";
        }

        [Coherencia("TOT-AMB-TREN cumple el horario en 10 pasadas, mata en la via y no a 2 m del borde")]
        static string TotAmbTren()
        {
            LimpiarAmbiente();
            var tren = PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-60f, 0f, 0f); t.Destino = new Vector3(60f, 0f, 0f); t.Espera = 4f; t.Desfase = 0f; });
            var alBorde = MunecoDeAmbiente(new Vector3(0f, 0f, TrenPeligroso.Ancho * 0.5f + 2f));
            var salidas = new List<float>();
            float periodo = tren.Espera + tren.SegundosDeAviso + (tren.Largo + tren.LargoDelTren) / tren.Velocidad, t0 = 0f, peor = 0f;
            Health enLaVia = MunecoDeAmbiente(Vector3.zero);
            int muertos = 0;
            for (float t = 0f; salidas.Count < 10 && t < 200f; t += DtDeAmbiente)
            {
                var antes = tren.Fase;
                Physics.SyncTransforms(); tren.Paso(DtDeAmbiente); t0 += DtDeAmbiente;
                if (antes != FaseDelTren.Paso && tren.Fase == FaseDelTren.Paso) salidas.Add(t0);
                if (antes == FaseDelTren.Paso && tren.Fase == FaseDelTren.Espera)
                {
                    if (!enLaVia.IsAlive) muertos++;
                    Object.DestroyImmediate(enLaVia.gameObject); enLaVia = MunecoDeAmbiente(Vector3.zero);
                }
            }
            if (salidas.Count < 10) return "solo " + salidas.Count + " pasadas";
            for (int i = 0; i < 10; i++) peor = Mathf.Max(peor, Mathf.Abs(salidas[i] - (tren.Espera + tren.SegundosDeAviso + i * periodo)));
            Debug.Log($"[Ambiente] tren: periodo {periodo:0.00}s, peor desvio del horario en 10 pasadas {peor:0.000}s, atropellos {muertos}");
            string f = peor >= 0.5f ? $"desvio de horario {peor:0.00}s" : muertos < 9 ? "no mato al de la via: " + muertos : alBorde.Current != 100 ? "dano a 2 m del borde" : null;
            LimpiarAmbiente();
            return f;
        }

        [Coherencia("TOT-AMB-VIENTO una granada con viento cruzado cae desviada lo esperado (10 %)")]
        static string TotAmbViento()
        {
            LimpiarAmbiente();
            SueloDeAmbiente(new Vector3(200f, 1f, 200f));
            var origen = new Vector3(0f, 1.6f, 0f);
            var v = new Vector3(0f, 4f, 12f);
            var camino = new List<Vector3>();
            Physics.SyncTransforms();
            Granada.Simular(origen, v, null, camino, out var sinViento, out _);
            if (Mathf.Abs(sinViento.x) > 0.001f) return "sin viento se desvio";
            var h = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Objetos = 0; x.Centro = Vector3.zero; x.Direccion = Vector3.right; x.VientoBase = 10f; });
            h.Paso(DtDeAmbiente);
            Granada.Simular(origen, v, null, camino, out var conViento, out _);
            float t = (camino.Count - 1) * 0.04f, esperado = 0.5f * 10f * Viento.DerivaDeGranadaPorMs * t * t;
            // La granada de verdad, no solo la vista previa.
            var g = Granada.Lanzar(origen, v, null);
            var avanzar = typeof(Granada).GetMethod("Avanzar", BindingFlags.NonPublic | BindingFlags.Instance);
            var args = new object[] { 0.02f };
            for (float s = 0f; s < t - 0.03f; s += 0.02f) { Physics.SyncTransforms(); avanzar.Invoke(g, args); }
            float real = g.transform.position.x;
            Object.DestroyImmediate(g.gameObject);
            Debug.Log($"[Ambiente] granada con 10 m/s cruzado: vista previa {conViento.x:0.00} m, lanzada {real:0.00} m, esperado {esperado:0.00} m en {t:0.00}s");
            LimpiarAmbiente();
            return Mathf.Abs(conViento.x - esperado) <= esperado * 0.1f && Mathf.Abs(real - esperado) <= esperado * 0.1f ? null
                : $"previa {conViento.x:0.00}, real {real:0.00}, esperado {esperado:0.00}";
        }

        [Coherencia("TOT-AMB-HUMO el humo y los efectos que leen el viento del juego sienten el de los peligros")]
        static string TotAmbHumo()
        {
            LimpiarAmbiente();
            var punto = new Vector3(0f, 1f, 0f);
            var antes = SP.Efectos.CB28_Viento.VientoEn(punto);
            var h = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Objetos = 0; x.Centro = Vector3.zero; x.Direccion = Vector3.right; x.VientoBase = 10f; });
            h.Paso(DtDeAmbiente);
            var suma = SP.Efectos.CB28_Viento.VientoEn(punto) - antes;
            LimpiarAmbiente();
            return (suma - Vector3.right * 10f).magnitude < 0.5f ? null : "el viento del peligro no llega: " + suma;
        }

        [Coherencia("TOT-AMB-NAV nadie queda fuera del NavMesh ni bajo el piso tras ser empujado, 20 corridas")]
        static string TotAmbNav()
        {
            var azar = new System.Random(20);
            float arrastre = 0f;
            for (int corrida = 0; corrida < 20; corrida++)
            {
                LimpiarAmbiente();
                SueloDeAmbiente(new Vector3(24f, 1f, 24f));
                var piso = new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(24f, 1f, 24f), transform = Matrix4x4.TRS(new Vector3(0f, -0.5f, 0f), Quaternion.identity, Vector3.one), area = 0 };
                var datos = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), new List<NavMeshBuildSource> { piso }, new Bounds(Vector3.zero, new Vector3(60f, 20f, 60f)), Vector3.zero, Quaternion.identity);
                var malla = NavMesh.AddNavMeshData(datos);
                try
                {
                    var cuerpos = new List<Health>();
                    for (int i = 0; i < 6; i++) cuerpos.Add(MunecoDeAmbiente(new Vector3((float)azar.NextDouble() * 18f - 9f, 0f, (float)azar.NextDouble() * 18f - 9f)));
                    var cc = new GameObject("cc").AddComponent<CharacterController>();
                    cc.transform.position = new Vector3(8f, 0.1f, (float)azar.NextDouble() * 10f - 5f);
                    cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.9f, 0f); Afectables.Refrescar(cc);
                    var hc = cc.gameObject.AddComponent<Health>(); hc.Initialize(4000001, 100000); cuerpos.Add(hc);
                    foreach (var h in cuerpos) if (!Afectables.SobreLaMalla(h.transform.position)) return "corrida " + corrida + ": arranca fuera de la malla " + h.transform.position;
                    // Un tornado FUERA del piso tira hacia el borde, y el huracan empuja hacia el otro borde.
                    float a = (float)azar.NextDouble() * Mathf.PI * 2f;
                    var tornado = PeligroDePrueba<Tornado>(x => { x.Radio = 30f; x.Arrastre = 9f; x.DanoPorGolpe = 0; });
                    tornado.transform.position = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 18f;
                    var huracan = PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Objetos = 0; x.Centro = Vector3.zero; x.SegundosDeCalma = 0.5f; x.Direccion = new Vector3(Mathf.Cos(a + 2f), 0f, Mathf.Sin(a + 2f)); });
                    for (float t = 0f; t < 8f; t += DtDeAmbiente)
                    {
                        Physics.SyncTransforms(); tornado.Paso(DtDeAmbiente); huracan.Paso(DtDeAmbiente);
                        var modo = Physics.simulationMode; Physics.simulationMode = SimulationMode.Script; Physics.Simulate(DtDeAmbiente); Physics.simulationMode = modo;
                        foreach (var h in cuerpos)
                        {
                            var p = h.transform.position;
                            if (p.y < -0.1f || !Afectables.SobreLaMalla(p)) return $"corrida {corrida}: {h.name} quedo en {p}";
                        }
                    }
                    arrastre += tornado.ArrastreAcumulado;
                }
                finally { malla.Remove(); }
            }
            LimpiarAmbiente();
            Debug.Log($"[Ambiente] NavMesh: 20 corridas, {arrastre:0} m de arrastre acumulado");
            return arrastre > 100f ? null : "casi no arrastro a nadie: " + arrastre;
        }

        [Coherencia("TOT-AMB-FASES el huracan recorre sus fases en orden; visibilidad, oido, agua y empuje cambian como se declara")]
        static string TotAmbFases()
        {
            LimpiarAmbiente();
            var h = PeligroDePrueba<Huracan>(x => { x.Objetos = 0; x.Centro = Vector3.zero; x.RafagasAntesDelOjo = 2; x.Direccion = Vector3.right; x.Agua = true; });
            var vistas = new List<string>();
            var antes = h.Fase;
            float enFase = 0f;
            string Nombre() => h.Fase + (h.DeVuelta ? "-vuelta" : "");
            vistas.Add(Nombre());
            // Que las fases de verdad se distingan: si lo declarado fuera igual en todas, comparar contra ello no probaria nada.
            const FaseDelHuracan calma = FaseDelHuracan.Calma, aviso = FaseDelHuracan.Aviso, rafaga = FaseDelHuracan.Rafaga, ojo = FaseDelHuracan.Ojo;
            if (!(Huracan.NieblaDe(ojo) < Huracan.NieblaDe(calma) && Huracan.NieblaDe(calma) < Huracan.NieblaDe(aviso) && Huracan.NieblaDe(aviso) < Huracan.NieblaDe(rafaga))) return "la visibilidad no cambia entre fases";
            if (!(Huracan.OidoDe(ojo) > Huracan.OidoDe(calma) && Huracan.OidoDe(calma) > Huracan.OidoDe(aviso) && Huracan.OidoDe(aviso) > Huracan.OidoDe(rafaga))) return "el oido no cambia entre fases";
            if (!(Huracan.AguaDe(rafaga) > Huracan.AguaDe(aviso) && Huracan.AguaDe(aviso) > Huracan.AguaDe(calma) && Huracan.AguaDe(rafaga) > Huracan.AguaDe(ojo))) return "el agua no sube con las rafagas";
            var lamina = h.transform.Find("Agua");
            if (lamina == null) return "no hay agua a la vista";
            string falla = null;
            for (float t = 0f; t < 80f && vistas.Count < 14; t += DtDeAmbiente)
            {
                h.Paso(DtDeAmbiente); enFase += DtDeAmbiente;
                if (h.Fase != antes) { antes = h.Fase; enFase = 0f; vistas.Add(Nombre()); }
                if (enFase < 2.5f) continue;   // los cambios se funden
                if (Mathf.Abs(RenderSettings.fogDensity - Huracan.NieblaDe(h.Fase)) > 0.0005f) falla = $"niebla en {Nombre()}: {RenderSettings.fogDensity}";
                if (!Mathf.Approximately(Peligro.FactorDeOido(Vector3.zero), Huracan.OidoDe(h.Fase))) falla = $"oido en {Nombre()}";
                if (Mathf.Abs(h.NivelDeAgua - Huracan.AguaDe(h.Fase)) > 0.005f || Mathf.Abs(lamina.position.y - h.NivelDeAgua) > 0.001f) falla = $"agua en {Nombre()}: {h.NivelDeAgua} a {lamina.position.y}";
                float empuje = h.Fase == FaseDelHuracan.Ojo ? 0f : Mathf.Lerp(h.EmpujeBase, h.EmpujeDeRafaga, h.Intensidad);
                if (Mathf.Abs(empuje - h.EmpujeDe(h.Fase)) > 0.01f) falla = $"empuje en {Nombre()}: {empuje} != {h.EmpujeDe(h.Fase)}";
                if (h.Fase == FaseDelHuracan.Ojo && h.VientoEn(Vector3.zero).magnitude > 0.01f) falla = "hay viento en el ojo";
                if (h.Fase == FaseDelHuracan.Rafaga && h.VientoEn(Vector3.zero).x * (h.DeVuelta ? -1f : 1f) < h.VientoDeRafaga - 0.1f) falla = "la rafaga sopla mal en " + Nombre();
                if (falla != null) break;
            }
            string orden = string.Join(" ", vistas);
            Debug.Log("[Ambiente] fases: " + orden);
            LimpiarAmbiente();
            // Y el nivel del caserio la tiene puesta.
            var temporal = new GameObject("Nivel").AddComponent<NivelTemporal>();
            temporal.Armar();
            if (falla == null && !temporal.Huracan.Agua) falla = "el nivel del temporal no tiene agua";
            LimpiarAmbiente();
            const string esperado = "Calma Aviso Rafaga Calma Aviso Rafaga Ojo Aviso-vuelta Rafaga-vuelta Calma-vuelta Aviso-vuelta Rafaga-vuelta Ojo-vuelta Aviso";
            return falla ?? (orden == esperado ? null : "orden: " + orden);
        }

        // A02-51: lo declarado por fase tiene que llegar a los enemigos de verdad, no solo a los de la demo.
        [Coherencia("TOT-AMB-OIDO con la rafaga encima, un soldado enemigo no oye el tiro que en calma lo pone a perseguir")]
        static string TotAmbOido()
        {
            LimpiarAmbiente();
            return ConInfluencia(creados =>
            {
                const float distancia = 30f;   // oye a 48 m; con rafaga, a 21,6
                string Probar(FaseDelHuracan? fase)
                {
                    Huracan h = null;
                    if (fase.HasValue)
                    {
                        h = PeligroDePrueba<Huracan>(x => { x.Objetos = 0; x.Centro = Vector3.zero; x.Direccion = Vector3.right; });
                        for (float t = 0f; t < 60f && h.Fase != fase.Value; t += DtDeAmbiente) h.Paso(DtDeAmbiente);
                        if (h.Fase != fase.Value) return "el huracan no llego a " + fase.Value;
                        creados.Add(h.gameObject);
                    }
                    var enemigo = SoldadoDeInfluencia(creados, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
                    var tirador = SoldadoDeInfluencia(creados, TeamId.Player, new Vector3(0f, 0.8f, distancia), false);
                    enemigo.Brain.Bootstrap();
                    SP.Core.EventBus.Instance.Publish(new SP.Core.ShotFiredEvent(tirador.Id));
                    bool oyo = enemigo.Brain.State == SP.Ai.AiState.Chase;
                    Object.DestroyImmediate(enemigo.gameObject); Object.DestroyImmediate(tirador.gameObject);
                    if (h != null) Object.DestroyImmediate(h.gameObject);
                    creados.Clear();
                    bool debia = fase != FaseDelHuracan.Rafaga;
                    return oyo == debia ? null : $"{(fase.HasValue ? fase.Value.ToString() : "sin huracan")}: {(oyo ? "oyo" : "no oyo")} el tiro a {distancia} m";
                }
                return Probar(null) ?? Probar(FaseDelHuracan.Calma) ?? Probar(FaseDelHuracan.Rafaga);
            });
        }

        [Coherencia("TOT-AMB-COSTO cada peligro cuesta 0,3 ms por paso o menos y respeta sus topes")]
        static string TotAmbCosto()
        {
            var costos = new Dictionary<string, double>();
            void Medir(string nombre, System.Func<Peligro> crear)
            {
                LimpiarAmbiente(); SueloDeAmbiente(new Vector3(120f, 1f, 120f));
                for (int i = 0; i < 20; i++) MunecoDeAmbiente(new Vector3((i % 5) * 4f - 8f, 0f, (i / 5) * 4f - 8f)).Initialize(4100000 + i, 1000000);
                var p = crear();
                Physics.SyncTransforms();
                for (int i = 0; i < 60; i++) p.Paso(DtDeAmbiente);   // calentar
                var reloj = Stopwatch.StartNew();
                for (int i = 0; i < 600; i++) p.Paso(DtDeAmbiente);
                costos[nombre] = reloj.Elapsed.TotalMilliseconds / 600.0;
            }
            Medir("tren", () => PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-60f, 0f, 0f); t.Destino = new Vector3(60f, 0f, 0f); t.Espera = 1f; }));
            Medir("tornado", () => PeligroDePrueba<Tornado>(x => { }));
            Medir("huracan", () => PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.SegundosDeCalma = 1f; }));
            Medir("helicoptero", () => PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.EntreRafagas = 0.5f; }));
            LimpiarAmbiente();
            string texto = string.Join(", ", costos.Select(x => $"{x.Key} {x.Value:0.000} ms"));
            Debug.Log($"[Ambiente] costo por paso (Editor, sin graficos, 20 cuerpos): {texto}");
            var t2 = PeligroDePrueba<Tornado>(x => { });
            var particulas = t2.GetComponentsInChildren<ParticleSystem>().Sum(s => s.main.maxParticles);
            bool topes = t2.Escombros <= 36 && particulas <= 200;
            LimpiarAmbiente();
            return !topes ? "se paso de los topes: " + t2.Escombros + " escombros, " + particulas + " particulas" : costos.Values.All(c => c <= 0.3) ? null : texto;
        }

        // A08-07: la oleada entera (40 livianos + 16 con anfitrion, plan §13), sobre el NavMesh y con paredes.
        [Coherencia("TOT-AMB-COSTO-OLEADA huracan y tornado cuestan 0,3 ms o menos con 56 cuerpos sobre el NavMesh")]
        static string TotAmbCostoOleada()
        {
            var fallas = new List<string>();
            var textos = new List<string>();
            void Medir(string nombre, System.Func<Peligro> crear)
            {
                LimpiarAmbiente();
                SueloDeAmbiente(new Vector3(60f, 1f, 60f));
                for (int i = -2; i <= 2; i++)
                {
                    var pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pared.transform.position = new Vector3(i * 9f, 1.5f, 13f); pared.transform.localScale = new Vector3(3f, 3f, 0.5f);
                }
                var piso = new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(60f, 1f, 60f), transform = Matrix4x4.TRS(new Vector3(0f, -0.5f, 0f), Quaternion.identity, Vector3.one), area = 0 };
                var datos = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), new List<NavMeshBuildSource> { piso }, new Bounds(Vector3.zero, new Vector3(80f, 20f, 80f)), Vector3.zero, Quaternion.identity);
                var malla = NavMesh.AddNavMeshData(datos);
                try
                {
                    // Como en el juego: CharacterController solo tienen los supervivientes y el jugador (4); infectados y soldados no.
                    for (int i = 0; i < 56; i++)
                    {
                        var pos = new Vector3((i % 8) * 2.4f - 8.4f, 0.1f, (i / 8) * 2.4f - 7.2f);
                        if (i % 14 != 0) { MunecoDeAmbiente(pos).Initialize(4200000 + i, 1000000); continue; }
                        var cc = new GameObject("cc").AddComponent<CharacterController>();
                        cc.transform.position = pos;
                        cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.9f, 0f); Afectables.Refrescar(cc);
                        cc.gameObject.AddComponent<Health>().Initialize(4200000 + i, 1000000);
                    }
                    var p = crear();
                    // Mediana del p95 de cinco tandas de 600 pasos. Antes: 600 pasos de calentamiento, para que las cinco midan la
                    // multitud ya apinada (el caso caro); y memoria limpia antes de cada tanda.
                    MedirPasos(new[] { p }, 600, 0, null);
                    var p95 = new List<double>();
                    var todo = new List<double>();
                    for (int tanda = 0; tanda < 5; tanda++)
                    {
                        System.GC.Collect(); System.GC.WaitForPendingFinalizers(); System.GC.Collect();
                        var ms = MedirPasos(new[] { p }, 0, 600, null);
                        p95.Add(Percentil(ms, 0.95)); todo.AddRange(ms);
                    }
                    double mediana = Percentil(p95, 0.5);
                    string texto1 = $"{nombre}: {Resumen(todo)}, mediana de p95 {mediana:0.000}";
                    textos.Add(texto1);
                    if (mediana > 0.3) fallas.Add(texto1);
                }
                finally { malla.Remove(); }
            }
            Medir("huracan", () => PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Centro = Vector3.zero; x.Tamano = new Vector3(70f, 20f, 70f); x.SegundosDeCalma = 0.2f; x.SegundosDeAviso = 0.2f; x.SegundosDeRafaga = 120f; }));
            Medir("tornado", () => PeligroDePrueba<Tornado>(x => { x.DanoPorGolpe = 0; }));
            LimpiarAmbiente();
            string texto = string.Join(" | ", textos);
            Debug.Log("[Ambiente] costo con oleada de 56: " + texto);
            return fallas.Count == 0 ? null : string.Join(" | ", fallas);
        }

        // Con multitud las consultas van por turnos, pero el movimiento no puede ir a saltos: lo mismo por cuadro que de a pocos.
        [Coherencia("TOT-AMB-SALTO en una multitud de 56 nadie se mueve a saltos: por cuadro, no mas que lo que da la velocidad del peligro")]
        static string TotAmbSalto()
        {
            const float dt = 1f / 60f;
            var fallas = new List<string>();
            var textos = new List<string>();
            void Medir(string nombre, float velocidadMaxima, System.Func<Peligro> crear)
            {
                LimpiarAmbiente(); SueloDeAmbiente(new Vector3(60f, 1f, 60f));
                var piso = new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(60f, 1f, 60f), transform = Matrix4x4.TRS(new Vector3(0f, -0.5f, 0f), Quaternion.identity, Vector3.one), area = 0 };
                var malla = NavMesh.AddNavMeshData(UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), new List<NavMeshBuildSource> { piso }, new Bounds(Vector3.zero, new Vector3(80f, 20f, 80f)), Vector3.zero, Quaternion.identity));
                try
                {
                    var cuerpos = new List<Health>();
                    for (int i = 0; i < 56; i++) { var h = MunecoDeAmbiente(new Vector3((i % 8) * 2.4f - 8.4f, 0.1f, (i / 8) * 2.4f - 7.2f)); h.Initialize(4500000 + i, 1000000); cuerpos.Add(h); }
                    var p = crear();
                    var antes = cuerpos.Select(c => c.transform.position).ToArray();
                    float salto = 0f, total = 0f;
                    for (int k = 0; k < 360; k++)
                    {
                        Physics.SyncTransforms(); p.Paso(dt);
                        for (int i = 0; i < cuerpos.Count; i++)
                        {
                            var d = cuerpos[i].transform.position - antes[i]; antes[i] = cuerpos[i].transform.position; d.y = 0f;
                            salto = Mathf.Max(salto, d.magnitude); total += d.magnitude;
                        }
                    }
                    float tope = velocidadMaxima * dt * 1.05f;
                    textos.Add($"{nombre}: salto maximo {salto:0.000} m (tope {tope:0.000}), recorrido total {total:0} m");
                    if (salto > tope || total < 20f) fallas.Add(textos[textos.Count - 1]);
                }
                finally { malla.Remove(); }
            }
            Medir("huracan", new GameObject("medida").AddComponent<Huracan>().EmpujeDeRafaga, () => PeligroDePrueba<Huracan>(x => { x.Niebla = false; x.Objetos = 0; x.Centro = Vector3.zero; x.Tamano = new Vector3(70f, 20f, 70f); x.SegundosDeCalma = 0.2f; x.SegundosDeAviso = 0.2f; x.SegundosDeRafaga = 120f; }));
            Medir("tornado", 2f * 6f + 5.5f, () => PeligroDePrueba<Tornado>(x => { x.DanoPorGolpe = 0; }));
            LimpiarAmbiente();
            Debug.Log("[Ambiente] salto por cuadro a 60: " + string.Join(" | ", textos));
            return fallas.Count == 0 ? null : string.Join(" | ", fallas);
        }

        // A08-04: el tope de "2 activos a la vez" existe por el presupuesto (2 x 0,3 ms). Los dos niveles que colocan mas de dos
        // peligros se miden enteros: la suma por paso tiene que entrar en ese mismo presupuesto, y la cantidad colocada queda fija.
        [Coherencia("TOT-AMB-COSTO-NIVEL las vias (4 peligros) y el temporal (3) entran en 0,6 ms por paso, el presupuesto de 2 activos")]
        static string TotAmbCostoNivel()
        {
            var fallas = new List<string>();
            var textos = new List<string>();
            void Medir<T>(string nombre, int esperados, System.Action<T> preparar) where T : NivelAmbiente
            {
                LimpiarAmbiente();
                var nivel = new GameObject(nombre).AddComponent<T>();
                nivel.Armar();
                preparar?.Invoke(nivel);
                int maximo = 0;
                var ms = MedirPasos(nivel.Peligros, 30, 2700, () => maximo = Mathf.Max(maximo, Amenazando(nivel.Peligros)));
                textos.Add($"{nombre}: {nivel.Peligros.Count} colocados, hasta {maximo} amenazando, {Resumen(ms)}");
                if (nivel.Peligros.Count != esperados) fallas.Add(nombre + " coloca " + nivel.Peligros.Count);
                if (Percentil(ms, 0.95) > 0.6) fallas.Add(nombre + " " + Resumen(ms));
            }
            Medir<NivelVias>("vias", 4, null);
            Medir<NivelTemporal>("temporal", 3, n => n.Interacciones.Last().Al());   // el generador trae el helicoptero aliado
            LimpiarAmbiente();
            Debug.Log("[Ambiente] costo por nivel: " + string.Join(" | ", textos));
            return fallas.Count == 0 ? null : string.Join(" | ", fallas);
        }

        static int Amenazando(IEnumerable<Peligro> peligros) => peligros.Count(p =>
            p is TrenPeligroso t ? t.Peligroso :
            p is Huracan h ? h.Fase == FaseDelHuracan.Aviso || h.Fase == FaseDelHuracan.Rafaga :
            p is HelicopteroDeAtaque a ? a.Fase == FaseDelHeli.Fijando || a.Fase == FaseDelHeli.Rafaga || a.Fase == FaseDelHeli.Cayendo :
            p is Tornado);

        // ms de cada paso sumando todos los peligros (sin contar el SyncTransforms, que el juego hace igual).
        static List<double> MedirPasos(IEnumerable<Peligro> peligros, int calentar, int pasos, System.Action despues)
        {
            var ms = new List<double>(pasos);
            var lista = peligros.ToList();
            var reloj = new Stopwatch();
            for (int i = -calentar; i < pasos; i++)
            {
                Physics.SyncTransforms();
                reloj.Restart();
                foreach (var p in lista) p.Paso(DtDeAmbiente);
                reloj.Stop();
                if (i >= 0) { ms.Add(reloj.Elapsed.TotalMilliseconds); despues?.Invoke(); }
            }
            return ms;
        }

        static double Percentil(List<double> v, double q)
        {
            var o = v.OrderBy(x => x).ToList();
            return o[Mathf.Clamp((int)(q * o.Count), 0, o.Count - 1)];
        }

        static string Resumen(List<double> ms) => $"media {ms.Average():0.000} p95 {Percentil(ms, 0.95):0.000} max {ms.Max():0.000} ms";
    }
}
