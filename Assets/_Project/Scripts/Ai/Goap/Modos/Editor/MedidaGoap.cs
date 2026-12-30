using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Niveles;
using SP.Player;

namespace SP.EditorTools
{
    // Segunda vuelta de sub01: juega en modo Play, con el mismo bot, partidas alternando GOAP encendido y apagado.
    //   -executeMethod SP.EditorTools.MedidaGoap.Correr -goapescena SC_Dominio -pilotodominio -goappartidas 10 -goapsalida carpeta   (sin -quit)
    //   Siempre con XVFB=1: en modo Play y -nographics el Editor se cae al dibujar.
    //   ... -goapfotos   : una sola partida con GOAP, con capturas de los oficiales y su plan.
    // En un nivel de campaña el bot es este: suelta al soldado manejado y manda la escuadra al objetivo del nivel.
    public static class MedidaGoap
    {
        const string Clave = "sp_medida_goap";

        static int partida;
        static bool cargando, activa;
        static MonoBehaviour anterior, director;
        static float inicio, ordenes, foto;
        static double limiteReal;
        static int dano, danoEnemigo, bajas, bajasEnemigas, planes, maxAgentes, fotos, fase, forzadas;
        static float faseEn;
        const float SegundosPorFase = 60f;
        static readonly List<IDisposable> oidos = new List<IDisposable>();
        static readonly HashSet<string> vistas = new HashSet<string>();

        static string Arg(string nombre, string porDefecto = null)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : porDefecto;
        }

        static bool ConFotos => Array.IndexOf(Environment.GetCommandLineArgs(), "-goapfotos") >= 0;
        static string Escena => Arg("-goapescena", "SC_Dominio");
        static string Salida => Arg("-goapsalida", "Logs/goap_medidas");
        static int Partidas => ConFotos ? 1 : int.Parse(Arg("-goappartidas", "10")) * 2;
        static float Tope => float.Parse(Arg("-goaptope", "900"), CultureInfo.InvariantCulture);

        public static void Correr()
        {
            Directory.CreateDirectory(Salida);
            SessionState.SetBool(Clave, true);
            // -goapdesde N: retoma desde la partida N (cada par de partidas comparte semilla) si el Editor se cayo.
            SessionState.SetInt(Clave + "_partida", int.Parse(Arg("-goapdesde", "0")));
            FijarPreferencias();
            DominioDesafioMedio();
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{Escena}.unity");
            EditorApplication.isPlaying = true;
        }

        // El "piloto medio" de la banda de equilibrio.
        static void DominioDesafioMedio() => AjustesDePartida.Dificultad = NivelDificultad.Medio;

        // Las preferencias del Editor quedan guardadas entre corridas: las que cambian como se juega se borran (= valor de
        // fabrica) antes de medir, se imprimen y al salir vuelven a como estaban.
        static string[] Enteras => new[]
        {
            SP.Adaptativa.Adaptacion.Clave, "sp_dificultad_v2", AjustesDePartida.ClaveDeDificultad, AjustesDePartida.ClaveDeMeta,
            AjustesDePartida.ClaveDeMinutos, SP.Bestiario.BestiarioEnCampana.Clave, SP.Bestiario.NeutralesDeBestiario.Clave,
            InterruptorGoap.Preferencia, SP.Ambiente.ClimaEnModos.Clave("SC_Nivel3"), SP.Ambiente.TormentaDeCuenca.Clave,
        };
        static readonly string[] Decimales = { "ajuste_dano_propio", "ajuste_dano_enemigo" };

        static void FijarPreferencias()
        {
            foreach (var k in Enteras) Guardar(k, PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k).ToString(CultureInfo.InvariantCulture) : "");
            foreach (var k in Decimales) Guardar(k, PlayerPrefs.HasKey(k) ? PlayerPrefs.GetFloat(k).ToString("R", CultureInfo.InvariantCulture) : "");
            PlayerPrefs.Save();
        }

        static void Guardar(string k, string v)
        {
            SessionState.SetString(Clave + k, v);
            Debug.Log($"[Medida] preferencia {k}: habia '{v}', se mide de fabrica");
            PlayerPrefs.DeleteKey(k);
        }

        static void RestaurarPreferencias()
        {
            foreach (var k in Enteras)
            {
                var v = SessionState.GetString(Clave + k, "");
                if (v.Length == 0) PlayerPrefs.DeleteKey(k); else PlayerPrefs.SetInt(k, int.Parse(v, CultureInfo.InvariantCulture));
            }
            foreach (var k in Decimales)
            {
                var v = SessionState.GetString(Clave + k, "");
                if (v.Length == 0) PlayerPrefs.DeleteKey(k); else PlayerPrefs.SetFloat(k, float.Parse(v, CultureInfo.InvariantCulture));
            }
            PlayerPrefs.Save();
        }

        // La semilla y el paso fijo se ponen antes de que la escena despierte, no despues del primer cuadro.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void SembrarAlArrancar()
        {
            if (SessionState.GetBool(Clave, false)) Sembrar(SessionState.GetInt(Clave + "_partida", 0));
        }

        static void Sembrar(int cual)
        {
            UnityEngine.Random.InitState(1000 + cual / 2);
            Time.captureDeltaTime = 0.05f;
            InterruptorGoap.Forzado = ConFotos || cual % 2 == 0;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            partida = SessionState.GetInt(Clave + "_partida", 0);
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static bool GoapEnEsta => ConFotos || partida % 2 == 0;
        static int Semilla => 1000 + partida / 2;

        static MonoBehaviour DirectorActual() =>
            DominioDirector.Activo != null ? DominioDirector.Activo : GuiaDeNivel.Actual as DirectorDeNivelBase;

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.05f;
            EditorApplication.QueuePlayerLoopUpdate();
            InterruptorGoap.Forzado = GoapEnEsta;
            if (limiteReal == 0) limiteReal = EditorApplication.timeSinceStartup + 900;
            if (EditorApplication.timeSinceStartup > limiteReal) { Debug.Log("[Medida] partida colgada"); Salir(2); return; }

            var d = DirectorActual();
            if (!activa)
            {
                if (d == null || d == anterior) return;
                Empezar(d);
                return;
            }
            float t = Time.time - inicio;
            maxAgentes = Mathf.Max(maxAgentes, ActivadorGoap.Elegidos.Count);
            if (!(director is DominioDirector)) Mandar((DirectorDeNivelBase)director);
            if (ConFotos) Fotos(t);
            var nivel = (DirectorDeNivelBase)director;
            var dom = director as DominioDirector;
            bool fin = dom != null ? dom.Tablero.Fase == FaseDePartida.Terminada : nivel.Terminado;
            if (ConFotos && (fotos >= 4 || t > 240f)) fin = true;
            if (fin || t >= Tope) Terminar(t, fin);
        }

        static void Empezar(MonoBehaviour d)
        {
            director = d;
            activa = true;
            inicio = Time.time; ordenes = 0f; foto = 0f;
            dano = danoEnemigo = bajas = bajasEnemigas = maxAgentes = 0;
            planes = ActivadorGoap.PlanesRegistrados;
            fase = -1; forzadas = 0;
            limiteReal = EditorApplication.timeSinceStartup + 900;
            oidos.Add(EventBus.Instance.Subscribe<DamageTakenEvent>(e =>
            {
                var s = Por(e.TargetId);
                if (s == null) return;
                if (s.Team == TeamId.Player) dano += e.Amount; else danoEnemigo += e.Amount;
            }));
            oidos.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(e =>
            {
                var s = Por(e.ActorId);
                if (s == null || s.Role == RoleType.Civilian) return;
                if (s.Team == TeamId.Player) bajas++; else bajasEnemigas++;
            }));
        }

        static Soldier Por(int id)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != null && todos[i].Id == id) return todos[i];
            return null;
        }

        // Bot de campaña: nadie maneja; cada 2 s los que no tienen blanco van al objetivo de la fase. El bot no usa [E] ni
        // conduce: una fase que no sale en SegundosPorFase se salta (ForzarSiguiente) y se cuenta.
        static void Mandar(DirectorDeNivelBase d)
        {
            var drv = PlayerInputDriver.Activo;
            if (drv != null && drv.enabled)
            {
                var actual = drv.Brain != null ? drv.Brain.Current : null;
                drv.enabled = false;
                SP.Ai.AjustesDeEscuadra.Lider = null;
                if (actual != null && actual.Brain != null) actual.Brain.IsPossessedByPlayer = false;
            }
            if (d.FaseCruda != fase) { fase = d.FaseCruda; faseEn = Time.time; }
            else if (!d.Terminado && Time.time - faseEn >= SegundosPorFase) { forzadas++; faseEn = Time.time; d.ForzarSiguiente(); }
            if (Time.time < ordenes) return;
            ordenes = Time.time + 2f;
            var meta = d.PuntoObjetivo();
            int n = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || !s.Health.IsAlive || s.Brain == null || s.Brain.CurrentTarget != null) continue;
                var p = meta + new Vector3((n % 3 - 1) * 2f, 0f, -(n / 3) * 2f);
                n++;
                if ((s.transform.position - p).sqrMagnitude > 9f) OrderService.IssueMoveOrder(s, p);
            }
        }

        static void Terminar(float t, bool fin)
        {
            foreach (var o in oidos) o.Dispose();
            oidos.Clear();
            var dom = director as DominioDirector;
            var nivel = (DirectorDeNivelBase)director;
            string resultado = dom != null
                ? (dom.Tablero.Fase == FaseDePartida.Terminada ? "gana " + dom.Tablero.Ganador : "sin terminar")
                : (nivel.Terminado ? (nivel.Victoria ? "victoria" : "derrota") : "sin terminar");
            string extra = dom != null ? $"{dom.Tablero.Puntos(TeamId.Player)}\t{dom.Tablero.Puntos(TeamId.Enemy)}" : $"{nivel.FaseCruda}\t{nivel.CantidadDeFases}";
            var linea = string.Join("\t", Semilla, GoapEnEsta ? "con" : "sin", resultado, t.ToString("0", CultureInfo.InvariantCulture), extra,
                bajas, bajasEnemigas, dano, danoEnemigo, maxAgentes, ActivadorGoap.PlanesRegistrados - planes, dom != null ? 0 : forzadas);
            Debug.Log("[Medida] " + linea);
            if (!ConFotos) File.AppendAllText($"{Salida}/{Escena}.tsv", linea + "\n");
            partida++;
            activa = false;
            anterior = director;
            if (partida >= Partidas) { Salir(0); return; }
            RelojDeJuego.PedirEscala(1f);
            ServicioGoap.Reiniciar();
            ActivadorGoap.Reiniciar();
            Sembrar(partida);
            SceneManager.LoadScene(Escena);
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            RestaurarPreferencias();
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }

        // Camara puesta sobre un oficial con plan, con el plan escrito encima (la interfaz de juego no sale en la foto).
        static void Fotos(float t)
        {
            if (t < foto) return;
            foreach (var e in ActivadorGoap.Elegidos)
            {
                var a = e.Agente;
                if (!a.TienePlan) continue;
                var plan = a.ActoDelPlan(0).ToString();
                for (int i = 1; i < a.LargoDelPlan; i++) plan += " > " + a.ActoDelPlan(i);
                if (!vistas.Add(plan) && fotos > 0) continue;
                Foto(e.Soldado, $"{a.Meta}: {plan}");
                foto = t + 6f;
                return;
            }
        }

        static void Foto(Soldier s, string texto)
        {
            const int w = 1280, h = 720;
            var rotulo = new GameObject("Rotulo").AddComponent<TextMesh>();
            rotulo.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            rotulo.GetComponent<MeshRenderer>().sharedMaterial = rotulo.font.material;
            rotulo.text = "GOAP " + s.name + "\n" + texto;
            rotulo.anchor = TextAnchor.LowerCenter; rotulo.alignment = TextAlignment.Center;
            rotulo.characterSize = 0.08f; rotulo.fontSize = 64; rotulo.color = Color.yellow;
            var go = new GameObject("CamaraDeFoto");
            var cam = go.AddComponent<Camera>();
            var p = s.transform.position;
            var atras = -s.transform.forward; atras.y = 0f;
            go.transform.position = p + atras.normalized * 9f + Vector3.up * 6f;
            go.transform.LookAt(p + s.transform.forward * 3f);
            cam.fieldOfView = 55f;
            rotulo.transform.position = p + Vector3.up * 2f;
            rotulo.transform.rotation = go.transform.rotation;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            var previa = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = previa;
            var nombre = $"{Salida}/{Escena}_{++fotos}.jpg";
            File.WriteAllBytes(nombre, tex.EncodeToJPG(85));
            Debug.Log($"[Medida] foto {nombre}: {s.name} {texto}");
            cam.targetTexture = null;
            UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(tex);
            UnityEngine.Object.Destroy(go); UnityEngine.Object.Destroy(rotulo.gameObject);
        }
    }
}
