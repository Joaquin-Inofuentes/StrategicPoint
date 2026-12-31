using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Secuencias;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        const float DtSec = 1f / 30f;

        // Duracion esperada. La lancha: la mitad desde la fase 4 (tramos de 450 m en vez de 900).
        static float MinimoDe(string id) => id == "lancha" ? 120f : 240f;
        static float MaximoDe(string id) => id == "lancha" ? 240f : 480f;

        static string ConMision<T>(System.Func<T, string> prueba, int semilla = 1234) where T : Secuencia
        {
            var go = new GameObject("Mision");
            string clave = null;
            int antes = 0, comodidad = PlayerPrefs.GetInt(Secuencia.ClaveDeComodidad, 0);
            PlayerPrefs.SetInt(Secuencia.ClaveDeComodidad, 0);
            try
            {
                var s = go.AddComponent<T>();
                clave = "sp_secuencia_" + s.Id;
                antes = PlayerPrefs.GetInt(clave, 0);
                s.Automatico = true;
                s.Semilla = semilla;
                s.Armar();
                return prueba(s);
            }
            finally
            {
                go.GetComponent<T>()?.Liberar();
                Object.DestroyImmediate(go);
                if (clave != null) { if (antes == 0) PlayerPrefs.DeleteKey(clave); else PlayerPrefs.SetInt(clave, antes); PlayerPrefs.Save(); }
                PlayerPrefs.SetInt(Secuencia.ClaveDeComodidad, comodidad);
            }
        }

        static void Volar(Secuencia s, System.Func<bool> hasta, bool piloto, float tope = 700f)
        {
            for (float t = 0f; t < tope && !hasta(); t += DtSec)
            {
                var c = new Control();
                if (piloto) s.Pilotar(ref c);
                s.Paso(c, DtSec);
            }
        }

        static string Completa<T>(int bajasMinimas) where T : Secuencia => ConMision<T>(s =>
        {
            s.EmpezarConIntro();
            Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 60f);
            if (s.Fase != FaseDeSecuencia.Jugando) return "la cinematica de entrada no termina";
            Volar(s, () => s.Fase == FaseDeSecuencia.Completada || s.Caidas >= 5, true);
            string resumen = $"tiempo={s.Tiempo:0}s bajas={s.Bajas} caidas={s.Caidas} dano={s.DanoRecibido:0} avance={s.Avance:0} escolta={s.Escoltado:0}";
            Debug.Log("[Secuencias] " + s.Id + " " + resumen);
            if (s.Fase != FaseDeSecuencia.Completada) return "el piloto no la termina: " + resumen;
            if (s.Caidas > 1) return "demasiado dura para el piloto: " + resumen;
            if (s.PuntoActual != s.PuntosDeControl.Length) return "no paso los puntos de control";
            if (s.Bajas < bajasMinimas) return "casi no hay combate: " + resumen;
            // Fase 4 (pedido D): los tramos de la lancha pasaron a la mitad, asi que su duracion esperada tambien.
            if (s.Tiempo < MinimoDe(s.Id) || s.Tiempo > MaximoDe(s.Id)) return "duracion fuera de rango: " + resumen;
            return null;
        });

        [Coherencia("COH-SEC-01 moto: el piloto automatico la termina con cinematicas y puntos de control")]
        static string SecuenciaMoto() => Completa<MisionMoto>(12);

        [Coherencia("COH-SEC-02 lancha: el piloto automatico la termina y hunde la barcaza")]
        static string SecuenciaLancha() => Completa<MisionLancha>(10);

        [Coherencia("COH-SEC-03 artillero: el piloto automatico la termina y salva el convoy")]
        static string SecuenciaArtillero() => Completa<MisionArtillero>(20);

        static string Castiga<T>() where T : Secuencia => ConMision<T>(s =>
        {
            Volar(s, () => s.Caidas > 0 || s.Fase == FaseDeSecuencia.Final, false, 250f);
            return s.Caidas > 0 ? null : $"sin tocar nada no se pierde (vida {s.Vida:0}, avance {s.Avance:0})";
        });

        [Coherencia("COH-SEC-04 sin jugar (ni esquivar ni tirar) las tres se pierden")]
        static List<string> SecuenciasCastigan() =>
            new[] { Castiga<MisionMoto>(), Castiga<MisionLancha>(), Castiga<MisionArtillero>() }.Where(x => x != null).ToList();

        static string Reintenta<T>() where T : Secuencia => ConMision<T>(s =>
        {
            float punto = s.PuntosDeControl[0];
            Volar(s, () => s.Avance >= punto + 120f, true, 120f);
            if (s.PuntoActual < 1) return s.Id + ": no llega al primer punto";
            s.Herir(1000f);
            Volar(s, () => s.Fase == FaseDeSecuencia.Caido, false, 1f);
            if (s.Fase != FaseDeSecuencia.Caido) return s.Id + ": no cae";
            Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 6f);
            if (s.Vida < 99f || Mathf.Abs(s.Avance - punto) > 1f) return $"{s.Id}: no vuelve al punto (vida {s.Vida:0}, avance {s.Avance:0})";
            if (s.Blancos.Any(b => b.Vivo && b.Tipo != "mina")) return s.Id + ": quedan enemigos viejos";
            Volar(s, () => s.Fase == FaseDeSecuencia.Completada || s.Caidas >= 5, true);
            return s.Fase == FaseDeSecuencia.Completada ? null : s.Id + ": tras reintentar no se puede terminar";
        });

        [Coherencia("COH-SEC-05 al caer se vuelve al punto de control y se puede terminar")]
        static List<string> SecuenciasReintentan() =>
            new[] { Reintenta<MisionMoto>(), Reintenta<MisionLancha>(), Reintenta<MisionArtillero>() }.Where(x => x != null).ToList();

        [Coherencia("COH-SEC-06 escenas en la build y boton con las tres misiones en el menu")]
        static List<string> SecuenciasEnElMenu()
        {
            var fallas = new List<string>();
            for (int i = 0; i < Catalogo.Escenas.Length; i++)
                if (!File.Exists(BuilderSecuencias.Ruta(i)) || !EditorBuildSettings.scenes.Any(e => e.enabled && e.path == BuilderSecuencias.Ruta(i))) fallas.Add("falta la escena " + Catalogo.Escenas[i]);
            var lienzo = new GameObject("Lienzo", typeof(RectTransform));
            var modelo = new GameObject("PlayButton", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
            modelo.transform.SetParent(lienzo.transform, false);
            ((RectTransform)modelo.transform).sizeDelta = new Vector2(300f, 58f);
            var boton = MenuDeSecuencias.Agregar(lienzo.transform, modelo);
            var panel = MenuDeSecuencias.Abrir(lienzo.transform, boton);
            foreach (var escena in Catalogo.Escenas) if (panel.transform.Find(escena) == null) fallas.Add("sin boton " + escena);
            Object.DestroyImmediate(lienzo);
            return fallas;
        }

        // ------------------------------------------------------------ dificultad y duracion (plan §10): bot medio, 10 semillas
        const int Semillas = 10;

        struct Corrida { public bool Gana; public float Tiempo, Dano; public int Caidas; }

        static readonly Dictionary<System.Type, Corrida[]> medias = new Dictionary<System.Type, Corrida[]>();

        static Corrida JugarMedio<T>(int semilla, bool aFondo = false) where T : Secuencia
        {
            var r = new Corrida();
            ConMision<T>(s =>
            {
                s.Piloto = Habilidad.Media;
                // En el helicoptero W/S es la altura, no el acelerador: ahi el jugador no puede apurar el recorrido.
                for (float t = 0f; t < 700f && s.Fase != FaseDeSecuencia.Final && s.Caidas < 8; t += DtSec)
                {
                    var c = new Control();
                    s.Pilotar(ref c);
                    if (aFondo && !(s is MisionArtillero)) c.Marcha = 1f;
                    s.Paso(c, DtSec);
                }
                r = new Corrida { Gana = s.Fase == FaseDeSecuencia.Final, Tiempo = s.Tiempo, Dano = s.DanoRecibido, Caidas = s.Caidas };
                Debug.Log($"[Secuencias] bot medio {s.Id} semilla {semilla}: gana={r.Gana} tiempo={r.Tiempo:0}s dano={r.Dano:0} caidas={r.Caidas} avance={s.Avance:0}/{s.Meta:0} escolta={s.Escoltado:0} vida={s.Vida:0} bajas={s.Bajas}");
                return null;
            }, semilla);
            return r;
        }

        // Las corridas se calculan una vez y las comparten las dos comprobaciones.
        static Corrida[] Medias<T>() where T : Secuencia
        {
            if (medias.TryGetValue(typeof(T), out var c)) return c;
            c = new Corrida[Semillas];
            for (int i = 0; i < Semillas; i++) c[i] = JugarMedio<T>(100 + i);
            return medias[typeof(T)] = c;
        }

        static List<string> DeLasTres(System.Func<string, Corrida[], string> revisar)
        {
            var fallas = new List<string>();
            foreach (var (id, c) in new[] { ("moto", Medias<MisionMoto>()), ("lancha", Medias<MisionLancha>()), ("artillero", Medias<MisionArtillero>()) })
            {
                var f = revisar(id, c);
                if (f != null) fallas.Add(id + ": " + f);
            }
            return fallas;
        }

        [Coherencia("TOT-SEC-COMPLETA-BOT un bot medio termina cada mision en 10 semillas y recibe dano")]
        static List<string> SecuenciasBotMedio()
        {
            medias.Clear();
            return DeLasTres((id, c) =>
            {
                int ganadas = c.Count(x => x.Gana), heridas = c.Count(x => x.Dano > 0f);
                string medido = $"gana {ganadas}/{Semillas}, con dano {heridas}/{Semillas}, dano medio {c.Average(x => x.Dano):0}, caidas {c.Sum(x => x.Caidas)}";
                Debug.Log("[Secuencias] " + id + " " + medido);
                return ganadas == Semillas && heridas == Semillas && c.Average(x => x.Dano) >= 25f ? null : medido;
            });
        }

        [Coherencia("TOT-SEC-DURACION con el bot medio cada mision dura entre 4 y 8 minutos (la lancha, de tramos a la mitad, entre 2 y 4)")]
        static List<string> SecuenciasDuracion() => DeLasTres((id, c) =>
        {
            float min = c.Min(x => x.Tiempo), max = c.Max(x => x.Tiempo);
            Debug.Log($"[Secuencias] {id} duracion {min:0}-{max:0}s");
            return min >= MinimoDe(id) && max <= MaximoDe(id) ? null : $"dura {min:0}-{max:0}s";
        });

        static string SinHacerNada<T>() where T : Secuencia
        {
            for (int i = 0; i < Semillas; i++)
            {
                string f = ConMision<T>(s =>
                {
                    Volar(s, () => s.Caidas > 0 || s.Fase == FaseDeSecuencia.Final, false, 600f);
                    return s.Caidas > 0 ? null : $"{s.Id} semilla {s.Semilla}: sin tocar nada no se pierde (vida {s.Vida:0})";
                }, 100 + i);
                if (f != null) return f;
            }
            return null;
        }

        [Coherencia("TOT-SEC-COMPLETA-PIERDE sin hacer nada se pierde en las 10 semillas")]
        static List<string> SecuenciasCastiganSemillas() =>
            new[] { SinHacerNada<MisionMoto>(), SinHacerNada<MisionLancha>(), SinHacerNada<MisionArtillero>() }.Where(x => x != null).ToList();

        static string Huella<T>() where T : Secuencia
        {
            string Una()
            {
                string h = null;
                ConMision<T>(s =>
                {
                    s.Piloto = Habilidad.Media;
                    Volar(s, () => s.Avance >= s.Meta * 0.4f || s.Caidas >= 3, true);
                    h = $"{s.Avance:0.000} {s.Vida:0.000} {s.DanoRecibido:0.000} {s.Bajas} {s.Caidas} {s.Lateral:0.000}";
                    return null;
                }, 77);
                return h;
            }
            string a = Una(), b = Una();
            if (a != b) return typeof(T).Name + ": " + a + " / " + b;
            string otra = null;
            ConMision<T>(s =>
            {
                s.Piloto = Habilidad.Media;
                Volar(s, () => s.Avance >= s.Meta * 0.4f || s.Caidas >= 3, true);
                otra = $"{s.Avance:0.000} {s.Vida:0.000} {s.DanoRecibido:0.000} {s.Bajas} {s.Caidas} {s.Lateral:0.000}";
                return null;
            }, 78);
            return a != otra ? null : typeof(T).Name + ": otra semilla da exactamente la misma partida";
        }

        [Coherencia("TOT-SEC-REPETIBLE misma semilla y mismos comandos, mismo resultado")]
        static List<string> SecuenciasRepetibles() =>
            new[] { Huella<MisionMoto>(), Huella<MisionLancha>(), Huella<MisionArtillero>() }.Where(x => x != null).ToList();

        static string Arco<T>(float rumboBase, Vector2 rumbo, Vector2 elevacion) where T : Secuencia => ConMision<T>(s =>
        {
            var azar = new System.Random(5);
            for (int i = 0; i < 900; i++)
            {
                var c = new Control { Rumbo = azar.Next(-720, 720), Elevacion = azar.Next(-360, 360), Disparar = true };
                s.Paso(c, DtSec);
                if (s.Fase != FaseDeSecuencia.Jugando) break;
                var d = s.Camara.transform.forward;
                float r = Mathf.DeltaAngle(rumboBase, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), e = Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
                if (r < rumbo.x - 0.5f || r > rumbo.y + 0.5f || e < elevacion.x - 0.5f || e > elevacion.y + 0.5f) return $"{s.Id}: fuera de arco ({r:0}, {e:0})";
            }
            return null;
        });

        // En los extremos del arco (y en el medio) la linea de tiro no cruza ninguna pieza del vehiculo propio.
        static string Libre<T>(Vector2 rumbo, Vector2 elevacion) where T : Secuencia => ConMision<T>(s =>
        {
            foreach (var r in new[] { rumbo.x, rumbo.x * 0.5f, 0f, rumbo.y * 0.5f, rumbo.y })
                foreach (var e in new[] { elevacion.x, 0f, elevacion.y })
                {
                    s.Paso(new Control { Rumbo = r, Elevacion = e }, DtSec);
                    var d = s.Camara.transform.forward;
                    var tiro = new Ray(s.BocaDelArma + d * 0.05f, d);
                    foreach (var pieza in s.VehiculoPropio.GetComponentsInChildren<MeshRenderer>())
                    {
                        // En la caja local de la pieza, para no inflar las piezas giradas.
                        var t = pieza.transform;
                        var local = new Ray(t.InverseTransformPoint(tiro.origin), t.InverseTransformDirection(tiro.direction));
                        if (pieza.GetComponent<MeshFilter>().sharedMesh.bounds.IntersectRay(local, out float dist) && dist < 6f)
                            return $"{s.Id}: con rumbo {r:0} y elevacion {e:0} el tiro cruza {pieza.name}";
                    }
                }
            return null;
        });

        [Coherencia("TOT-SEC-ARCO-PROPIO el tiro no atraviesa el vehiculo propio en todo el arco")]
        static List<string> SecuenciasArcoPropio() => new[]
        {
            Libre<MisionMoto>(new Vector2(-75f, 75f), new Vector2(-30f, 20f)),
            Libre<MisionLancha>(new Vector2(-110f, 110f), new Vector2(-25f, 22f)),
            Libre<MisionArtillero>(new Vector2(-70f, 70f), new Vector2(-60f, 8f)),
        }.Where(x => x != null).ToList();

        [Coherencia("TOT-SEC-ARCO el arma nunca apunta fuera de su arco")]
        static List<string> SecuenciasArco() => new[]
        {
            Arco<MisionMoto>(0f, new Vector2(-75f, 75f), new Vector2(-30f, 20f)),
            Arco<MisionLancha>(0f, new Vector2(-110f, 110f), new Vector2(-25f, 22f)),
            Arco<MisionArtillero>(-90f, new Vector2(-70f, 70f), new Vector2(-60f, 8f)),
        }.Where(x => x != null).ToList();

        static string Recalienta<T>() where T : Secuencia => ConMision<T>(s =>
        {
            float t = 0f;
            for (; t < 20f && !s.Recalentado; t += DtSec) s.Paso(new Control { Disparar = true }, DtSec);
            if (!s.Recalentado || t < 3f) return $"{s.Id}: con el gatillo apretado se recalienta a los {t:0.0}s (recalentada={s.Recalentado})";
            for (float e = 0f; e < 3f; e += DtSec) s.Paso(new Control(), DtSec);
            return s.Recalentado ? s.Id + ": no se enfria" : null;
        });

        [Coherencia("COH-SEC-13 el arma se recalienta con fuego seguido y se enfria al soltar")]
        static List<string> SecuenciasRecalientan() =>
            new[] { Recalienta<MisionMoto>(), Recalienta<MisionLancha>(), Recalienta<MisionArtillero>() }.Where(x => x != null).ToList();

        static float Choque(MisionMoto s, float marcha)
        {
            // Primer obstaculo del camino: se llega de frente, sin saltar, con la marcha pedida.
            var o = s.Obstaculos[0];
            float dano = 0f;
            for (int i = 0; i < 900 && !o.Tocado; i++)
            {
                float antes = s.DanoRecibido;
                s.Paso(new Control { Marcha = marcha, Lado = Mathf.Clamp((o.X - s.Lateral) * 2f, -1f, 1f) }, DtSec);
                if (o.Tocado) dano = s.DanoRecibido - antes;
            }
            return o.Tocado ? dano : -1f;
        }

        [Coherencia("TOT-SEC-MOTO la moto no sale del corredor; chocar rapido dana mas y chocar frenando solo frena")]
        static string SecuenciasMotoChoque()
        {
            float lento = -1f, normal = -1f, rapido = -1f;
            ConMision<MisionMoto>(s => { lento = Choque(s, -1f); return null; });
            ConMision<MisionMoto>(s => { normal = Choque(s, 0f); return null; });
            ConMision<MisionMoto>(s => { rapido = Choque(s, 1f); return null; });
            // Los disparos enemigos empiezan antes del primer obstaculo pero no coinciden en el mismo cuadro del choque.
            if (lento != 0f) return $"frenando el choque dana {lento:0}";
            if (!(normal > 0f && rapido > normal)) return $"el dano no crece con la velocidad (normal {normal:0}, rapido {rapido:0})";
            return ConMision<MisionMoto>(s =>
            {
                for (int i = 0; i < 600 && s.Fase == FaseDeSecuencia.Jugando; i++)
                {
                    s.Paso(new Control { Lado = i / 90 % 2 == 0 ? 1f : -1f }, DtSec);
                    var p = s.transform.Find("Moto").position;
                    if (Mathf.Abs(p.x - MisionMoto.Centro(p.z)) > 5.01f) return $"sale del corredor ({p.x - MisionMoto.Centro(p.z):0.0})";
                }
                return null;
            });
        }

        static string Limpia<T>() where T : Secuencia => ConMision<T>(s =>
        {
            float punto = s.PuntosDeControl[s.PuntosDeControl.Length - 1];
            Volar(s, () => s.Blancos.Any(b => b.Aviso > 0f) && s.Avance > punto * 0.3f, true);
            s.Herir(1000f);
            Volar(s, () => s.Fase == FaseDeSecuencia.Caido, false, 1f);
            Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 6f);
            foreach (Transform h in s.transform)
                if (h.name == "Aviso" && h.gameObject.activeSelf) return s.Id + ": quedan marcas de aviso tras volver";
            if (s is MisionLancha l && l.Minas.Any(m => m.Suelta)) return "quedan minas que solto la barcaza";
            int bajas = s.Bajas;
            Volar(s, () => false, false, 1f);
            return s.Bajas == bajas ? null : s.Id + ": cuenta bajas sin disparar";
        });

        [Coherencia("TOT-SEC-CONTROL al volver al punto de control no quedan marcas ni minas sueltas")]
        static List<string> SecuenciasControlLimpio() =>
            new[] { Limpia<MisionMoto>(), Limpia<MisionLancha>(), Limpia<MisionArtillero>() }.Where(x => x != null).ToList();

        // Maneja con el piloto experto hasta un punto del recorrido.
        static bool Llegar(Secuencia s, float avance)
        {
            Volar(s, () => s.Avance >= avance || s.Caidas > 0, true);
            return s.Caidas == 0;
        }

        [Coherencia("TOT-SEC-MOTO-BOSQUE troncos, rampas, vados y un tornado que cruza el sendero")]
        static List<string> SecuenciasMotoBosque()
        {
            var fallas = new List<string>();
            ConMision<MisionMoto>(s =>
            {
                if (s.Obstaculos.Count(o => o.Saltable) < 10) fallas.Add("casi no hay troncos");
                if (s.Rampas.Count < 3 || s.Vados.Count < 3 || MisionMoto.ZonasDeTornado.Length < 2) fallas.Add("faltan rampas, vados o tornados");

                var v = s.Vados[0];
                if (!Llegar(s, v.Desde + 18f)) { fallas.Add("no llega al vado"); return null; }
                float antes = s.Avance;
                s.Paso(new Control { Marcha = 1f }, DtSec);
                float kmh = (s.Avance - antes) / DtSec;
                if (!s.EnElVado || kmh > MisionMoto.VelocidadEnElVado + 1f) fallas.Add($"el vado no frena ({kmh:0.0} m/s)");

                var rampa = s.Rampas[0];
                if (!Llegar(s, rampa.Z + 25f)) { fallas.Add("no pasa la primera rampa"); return null; }
                var camion = s.Obstaculos.First(o => o.Alto > 0f && Mathf.Abs(o.Z - rampa.Z - 9f) < 1f);
                if (!rampa.Usada || camion.Tocado) fallas.Add($"con la rampa no salta el camion (usada={rampa.Usada}, choco={camion.Tocado})");

                float z = MisionMoto.ZonasDeTornado[0];
                if (!Llegar(s, z - 140f) || s.Tornado == null) { fallas.Add("no aparece el tornado"); return null; }
                float lado0 = s.Tornado.transform.position.x - MisionMoto.Centro(z), empuje = 0f;
                while (s.Tornado != null && s.Avance < z + 20f && s.Caidas == 0)
                {
                    empuje = Mathf.Max(empuje, Mathf.Abs(s.Tornado.VientoEn(new Vector3(MisionMoto.Centro(s.Avance) + s.Lateral, 0f, s.Avance)).x));
                    var c = new Control(); s.Pilotar(ref c); s.Paso(c, DtSec);
                }
                if (s.Tornado == null) { fallas.Add("el tornado desaparece antes de cruzar"); return null; }
                float lado1 = s.Tornado.transform.position.x - MisionMoto.Centro(z);
                if (Mathf.Sign(lado0) == Mathf.Sign(lado1)) fallas.Add($"no cruza el sendero ({lado0:0} -> {lado1:0})");
                if (empuje < 2f) fallas.Add($"el viento no empuja la moto ({empuje:0.0} m/s)");
                return null;
            });
            ConMision<MisionMoto>(s =>
            {
                // Sin rampa: saltar comun contra el camion no alcanza.
                var rampa = s.Rampas[0];
                if (!Llegar(s, rampa.Z - 70f)) return null;
                var camion = s.Obstaculos.First(o => o.Alto > 0f && Mathf.Abs(o.Z - rampa.Z - 9f) < 1f);
                float lejos = rampa.X > 0f ? -4.5f : 4.5f;
                for (int i = 0; i < 300 && !camion.Tocado && s.Avance < camion.Z + 2f; i++)
                    s.Paso(new Control { Lado = Mathf.Clamp((lejos - s.Lateral) * 2f, -1f, 1f), Saltar = camion.Z - s.Avance < 8f }, DtSec);
                if (!camion.Tocado) fallas.Add("sin rampa igual pasa el camion");
                return null;
            });
            return fallas;
        }

        [Coherencia("TOT-SEC-HELI-TREN se persigue un tren y aparece un helicoptero rival; si el tren llega, el convoy lo paga")]
        static List<string> SecuenciasTrenYRival()
        {
            var fallas = new List<string>();
            ConMision<MisionArtillero>(s =>
            {
                if (!Llegar(s, MisionArtillero.SalidaDelTren + 40f) || s.Locomotora == null) { fallas.Add("no aparece el tren"); return null; }
                if (!s.Blancos.Any(b => b.Tipo == "vagon")) fallas.Add("el tren no tiene vagones");
                float z0 = s.Locomotora.T.position.z - s.Avance;
                Volar(s, () => false, true, 2f);
                if (s.Locomotora.Vivo && s.Locomotora.T.position.z - s.Avance >= z0) fallas.Add("no se lo alcanza: el tren no se acerca");
                if (!Llegar(s, MisionArtillero.SalidaDelRival + 40f) || s.Rival == null) { fallas.Add("no aparece el helicoptero rival"); return null; }
                if (!Llegar(s, MisionArtillero.PasoDelTren + 20f)) { fallas.Add("cae antes del paso"); return null; }
                if (!s.TrenDetenido || s.TrenLlego) fallas.Add("el piloto experto no para el tren");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                // Sin tocar el gatillo desde que sale el tren: llega al paso y embiste.
                if (!Llegar(s, MisionArtillero.SalidaDelTren + 20f)) return null;
                for (float t = 0f; t < 120f && !s.TrenLlego && s.Fase == FaseDeSecuencia.Jugando; t += DtSec)
                {
                    float antes = s.Escoltado;
                    var c = new Control(); s.Pilotar(ref c); c.Disparar = false;
                    s.Paso(c, DtSec);
                    if (s.TrenLlego && antes - s.Escoltado < 30f && s.Escoltado > 0f) fallas.Add($"el tren llega y el convoy casi no sufre ({antes:0} -> {s.Escoltado:0})");
                }
                if (!s.TrenLlego && s.Fase == FaseDeSecuencia.Jugando) fallas.Add("sin disparar el tren no llega");
                return null;
            });
            return fallas;
        }

        [Coherencia("TOT-SEC-LANCHA minas flotantes, tiradores en la orilla y oleaje que mueve la mira")]
        static List<string> SecuenciasLanchaRio()
        {
            var fallas = new List<string>();
            ConMision<MisionLancha>(s =>
            {
                if (s.Minas.Count < 10) fallas.Add("casi no hay minas");
                bool nido = false, mina = false;
                Volar(s, () => { foreach (var b in s.Blancos) { nido |= b.Tipo == "nido" && Mathf.Abs(b.T.position.x - MisionLancha.Centro(b.T.position.z)) > 13f; mina |= b.Tipo == "mina"; } return nido && mina; }, true, 60f);
                if (!nido) fallas.Add("no hay tiradores en la orilla");
                if (!mina) fallas.Add("no aparecen minas flotantes");
                float Vaiven()
                {
                    float min = 999f, max = -999f;
                    for (int i = 0; i < 90; i++)
                    {
                        s.Paso(new Control(), DtSec);
                        float e = Mathf.Asin(s.Camara.transform.forward.y) * Mathf.Rad2Deg;
                        min = Mathf.Min(min, e); max = Mathf.Max(max, e);
                    }
                    return max - min;
                }
                float suelto = Vaiven();
                s.PonerComodidad(true);
                float estable = Vaiven();
                if (suelto < 1f) fallas.Add($"el oleaje casi no mueve la mira ({suelto:0.0} grados)");
                if (estable > 0.05f) fallas.Add($"con horizonte estable la mira se sigue moviendo ({estable:0.0})");
                return null;
            });
            return fallas;
        }

        // Que aparecio y donde, en los primeros 1200 m.
        static string Guion<T>(int semilla) where T : Secuencia
        {
            var vistos = new HashSet<int>();
            var h = new System.Text.StringBuilder();
            ConMision<T>(s =>
            {
                Volar(s, () =>
                {
                    foreach (var b in s.Blancos) if (vistos.Add(b.Numero)) h.Append(b.Tipo).Append('@').Append(Mathf.RoundToInt(s.Avance / 25f)).Append(' ');
                    return s.Avance >= 1200f || s.Caidas > 0;
                }, true);
                return null;
            }, semilla);
            return h.ToString();
        }

        [Coherencia("TOT-SEC-SEMILLAS la semilla cambia que aparece y cuando, la duracion varia y el bot medio cae a veces")]
        static List<string> SecuenciasSemillas()
        {
            var fallas = DeLasTres((id, c) =>
            {
                int caidas = c.Sum(x => x.Caidas);
                float spread = c.Max(x => x.Tiempo) - c.Min(x => x.Tiempo);
                Debug.Log($"[Secuencias] {id} semillas: caidas {caidas}, diferencia de duracion {spread:0}s");
                if (caidas == 0) return "el bot medio no cae nunca";
                return spread >= 4f ? null : $"todas duran lo mismo ({spread:0.0}s)";
            });
            foreach (var (id, distintos) in new[] {
                ("moto", new[] { Guion<MisionMoto>(100), Guion<MisionMoto>(101), Guion<MisionMoto>(102) }),
                ("lancha", new[] { Guion<MisionLancha>(100), Guion<MisionLancha>(101), Guion<MisionLancha>(102) }),
                ("artillero", new[] { Guion<MisionArtillero>(100), Guion<MisionArtillero>(101), Guion<MisionArtillero>(102) }) })
                if (distintos.Distinct().Count() < 3) fallas.Add(id + ": dos semillas traen las mismas apariciones");
            return fallas;
        }

        [Coherencia("TOT-SEC-DURACION-A-FONDO acelerando siempre, cada mision sigue durando entre 4 y 8 minutos (la lancha entre 2 y 4) y se puede ganar")]
        static List<string> SecuenciasDuracionAFondo()
        {
            var fallas = new List<string>();
            foreach (var (id, jugar) in new (string, System.Func<int, Corrida>)[] { ("moto", n => JugarMedio<MisionMoto>(n, true)), ("lancha", n => JugarMedio<MisionLancha>(n, true)) })
            {
                var c = Enumerable.Range(100, Semillas).Select(jugar).ToArray();
                float min = c.Min(x => x.Tiempo), max = c.Max(x => x.Tiempo);
                Debug.Log($"[Secuencias] {id} a fondo: {min:0}-{max:0}s, gana {c.Count(x => x.Gana)}/{Semillas}, caidas {c.Sum(x => x.Caidas)}");
                if (min < MinimoDe(id) || max > MaximoDe(id) || c.Any(x => !x.Gana)) fallas.Add($"{id}: dura {min:0}-{max:0}s, gana {c.Count(x => x.Gana)}/{Semillas}");
            }
            return fallas;
        }

        [Coherencia("TOT-SEC-SEMILLA-DE-PARTIDA al jugar cada partida sortea semilla; la fija es solo para pruebas")]
        static string SecuenciasSemillaDePartida()
        {
            var vistas = new HashSet<int>();
            for (int i = 0; i < 20; i++) vistas.Add(Secuencia.ElegirSemilla(false));
            if (vistas.Count < 20) return "repite semilla al jugar: " + vistas.Count + " distintas de 20";
            return Secuencia.ElegirSemilla(true) == Secuencia.SemillaDePrueba ? null : "el piloto automatico no usa la semilla de prueba";
        }

        static string Reusa<T>() where T : Secuencia => ConMision<T>(s =>
        {
            Volar(s, () => s.Tiempo >= 90f || s.Fase == FaseDeSecuencia.Final, true);
            return s.ParticulasPedidas > s.ParticulasCreadas * 4 && s.ParticulasCreadas <= 440 ? null
                : $"{s.Id}: {s.ParticulasCreadas} objetos para {s.ParticulasPedidas} particulas";
        });

        [Coherencia("TOT-SEC-PARTICULAS las particulas se reutilizan y no pasan de su tope")]
        static List<string> SecuenciasParticulas() =>
            new[] { Reusa<MisionMoto>(), Reusa<MisionLancha>(), Reusa<MisionArtillero>() }.Where(x => x != null).ToList();

        [Coherencia("TOT-SEC-HURACAN un tramo del rio bajo huracan: rafagas anunciadas que empujan la lancha y sacuden la mira")]
        static List<string> SecuenciasHuracan()
        {
            var fallas = new List<string>();
            ConMision<MisionLancha>(s =>
            {
                if (!Llegar(s, MisionLancha.HuracanDesde + 20f) || s.Huracan == null) { fallas.Add("no aparece el huracan"); return null; }
                bool aviso = false;
                float deriva = 0f, previo = s.Lateral;
                for (float t = 0f; t < 40f && s.Huracan != null && s.Fase == FaseDeSecuencia.Jugando; t += DtSec)
                {
                    var fase = s.Huracan.Fase;
                    aviso |= fase == SP.Ambiente.FaseDelHuracan.Aviso;
                    // Entre rafagas se vuelve al medio del rio; durante la rafaga no se toca el timon.
                    // El arma la sigue usando el piloto, para no hundirse a mitad de la medicion.
                    var c = new Control(); s.Pilotar(ref c);
                    c.Lado = fase == SP.Ambiente.FaseDelHuracan.Rafaga ? 0f : Mathf.Clamp(-s.Lateral, -1f, 1f);
                    s.Paso(c, DtSec);
                    if (fase == SP.Ambiente.FaseDelHuracan.Rafaga) deriva += Mathf.Abs(s.Lateral - previo);
                    previo = s.Lateral;
                }
                if (!aviso) fallas.Add("las rafagas no se anuncian");
if (deriva < 3f) fallas.Add($"las rafagas casi no empujan ({deriva:0.0} m)");
                return null;
            });
            ConMision<MisionLancha>(s =>
            {
                if (!Llegar(s, MisionLancha.HuracanHasta + 30f)) { fallas.Add("el piloto no cruza el huracan"); return null; }
                if (s.Huracan != null || SP.Ambiente.Peligro.Activos.Any(p => p != null && p is SP.Ambiente.Huracan)) fallas.Add("el huracan no se va al salir del tramo");
                return null;
            });
            return fallas;
        }

        static string PorComando<T>() where T : Secuencia
        {
            string Jugar(bool porComando)
            {
                string h = null;
                ConMision<T>(s =>
                {
                    s.Piloto = Habilidad.Media;
                    for (int i = 0; i < 1800; i++)
                    {
                        var c = new Control();
                        s.Pilotar(ref c);
                        if (porComando) s.Paso(s.AComando(c), DtSec); else s.Paso(c, DtSec);
                    }
                    h = $"{s.Avance:0.00} {s.Vida:0.0} {s.DanoRecibido:0.0} {s.Bajas} {s.Lateral:0.00}";
                    return null;
                });
                return h;
            }
            string directo = Jugar(false), comando = Jugar(true);
            return directo == comando ? null : typeof(T).Name + ": " + directo + " / " + comando;
        }

        [Coherencia("TOT-SEC-COMANDO la partida jugada por ComandoDeJugador es la misma que por control directo")]
        static List<string> SecuenciasPorComando() =>
            new[] { PorComando<MisionMoto>(), PorComando<MisionLancha>(), PorComando<MisionArtillero>() }.Where(x => x != null).ToList();

        static Button BotonDelHud(Secuencia s, string nombre) => s.Hud.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == nombre);

        [Coherencia("TOT-SEC-CAMPANA la historia lanza cada mision con un metodo y recibe victoria o derrota")]
        static List<string> SecuenciasDesdeLaHistoria()
        {
            var fallas = new List<string>();
            foreach (var id in new[] { "moto", "lancha", "artillero" })
                if (MisionDeCampana.Indice(id) < 0) fallas.Add("sin mision " + id);
            bool? gano = null;
            try
            {
                MisionDeCampana.Preparar("moto", g => gano = g);
                ConMision<MisionMoto>(s =>
                {
                    // Fase 3: la ventana de pausa ya no es de este modo sino la comun (PauseController), que le pregunta al modo
                    // el rotulo de la salida y la ejecuta. Antes se media sobre los botones de la ventana propia ("ABANDONAR
                    // MISION" presente, "MENU PRINCIPAL" ausente, y el clic); ahora se mide lo mismo por esa interfaz: en campana
                    // la salida que se ofrece es abandonar (no el menu) y ejecutarla avisa derrota. No es mas debil: la
                    // pausa comun usa exactamente estos dos miembros (ver TOT-PAUSA-ANFITRION, que lo prueba con el panel real).
                    var anf = (SP.Presentation.IAnfitrionDePausa)s;
                    if (anf.RotuloDeSalida != "ABANDONAR MISIÓN") fallas.Add("la pausa no ofrece abandonar");
                    else anf.Salir();
                    return null;
                });
                if (gano != false) fallas.Add("abandonar no avisa derrota");
                gano = null;
                MisionDeCampana.Preparar("moto", g => gano = g);
                ConMision<MisionMoto>(s =>
                {
                    s.Hud.Final();
                    var b = BotonDelHud(s, "CONTINUAR");
                    if (b == null || BotonDelHud(s, "SIGUIENTE MISION") != null) fallas.Add("la pantalla final no ofrece solo continuar");
                    else b.onClick.Invoke();
                    return null;
                });
                if (gano != true) fallas.Add("continuar no avisa victoria");
                if (MisionDeCampana.Es("moto")) fallas.Add("queda anotada tras terminar");
            }
            finally { MisionDeCampana.Cancelar(); }
            return fallas;
        }

        static string Lleva<T>(float velocidadMinima) where T : Secuencia => ConMision<T>(s =>
        {
            float a = s.Avance;
            for (int i = 0; i < 90; i++) s.Paso(new Control { Marcha = 1f }, DtSec);
            float conW = s.Avance - a; a = s.Avance;
            for (int i = 0; i < 90; i++) s.Paso(new Control { Marcha = -1f }, DtSec);
            if (Mathf.Abs(conW - (s.Avance - a)) > 4f || conW < velocidadMinima * 3f) return $"{s.Id}: W/S cambian la marcha ({conW:0.0} contra {s.Avance - a:0.0} m en 3 s)";
            for (int i = 0; i < 45; i++) s.Paso(new Control { Lado = 1f }, DtSec);
            float esquiva = s.Lateral;
            if (esquiva < 3f) return $"{s.Id}: la esquiva casi no mueve ({esquiva:0.0})";
            for (int i = 0; i < 60; i++) s.Paso(new Control(), DtSec);
            return s.Lateral < esquiva - 1f ? null : $"{s.Id}: sin pedido no vuelve a su puesto ({esquiva:0.0} -> {s.Lateral:0.0})";
        });

        [Coherencia("TOT-SEC-COMPANERO en la lancha y el helicoptero maneja el companero y el jugador solo pide esquivar")]
        static List<string> SecuenciasCompanero() => new[] { Lleva<MisionLancha>(15f), Lleva<MisionArtillero>(9f) }.Where(x => x != null).ToList();

        static string SinCrear<T>() where T : Secuencia => ConMision<T>(s =>
        {
            int alCargar = s.BlancosCreados;
            Volar(s, () => s.Fase == FaseDeSecuencia.Final || s.Caidas >= 3, true);
            return s.BlancosCreados == alCargar ? null : $"{s.Id}: {s.BlancosCreados - alCargar} blancos creados en plena partida (reserva chica)";
        });

        [Coherencia("TOT-SEC-RESERVA los enemigos se crean al cargar y se reutilizan durante la partida")]
        static List<string> SecuenciasReserva() =>
            new[] { SinCrear<MisionMoto>(), SinCrear<MisionLancha>(), SinCrear<MisionArtillero>() }.Where(x => x != null).ToList();

        [Coherencia("COH-SEC-12 horizonte estable: sin zoom por velocidad ni salto de camara")]
        static string SecuenciasComodidad() => ConMision<MisionMoto>(s =>
        {
            s.PonerComodidad(true);
            float alto = s.Camara.transform.position.y;
            for (int i = 0; i < 90; i++)
            {
                s.Paso(new Control { Marcha = 1f, Saltar = i % 30 == 0 }, DtSec);
                var t = s.Camara.transform;
                if (Mathf.Abs(t.position.y - alto) > 0.01f) return $"la camara sube o baja ({t.position.y - alto:0.00})";
                if (Mathf.Abs(s.Camara.fieldOfView - 68f) > 0.01f) return "cambia el zoom";
                if (Mathf.Abs(Mathf.DeltaAngle(0f, t.eulerAngles.z)) > 0.01f) return "se inclina el horizonte";
            }
            return null;
        });
    }
}
