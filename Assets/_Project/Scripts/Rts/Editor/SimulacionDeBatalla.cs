using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Ai;
using SP.Combat;
using SP.Rts;

namespace SP.EditorTools
{
    // Fase 8: 30 contra 30 en CANTERA ROJA, sin economia. Escribe un TSV por segundo y, con SP_VIDEO, graba la batalla.
    // Correr SIN -quit:
    //   Tools/Linux/unity_cola.sh batalla -nographics -executeMethod SP.EditorTools.SimulacionDeBatalla.Correr [-rtsviejo]
    //   SP_VIDEO=<carpeta> XVFB=1 Tools/Linux/unity_cola.sh batalla -executeMethod SP.EditorTools.SimulacionDeBatalla.Correr [-rtsviejo]
    // Opciones: -rtsviejo (comportamiento anterior), -simsegundos n (60), -simsemilla n (8), -simsalida <archivo.tsv>.
    public static class SimulacionDeBatalla
    {
        const string Clave = "sp_simular_batalla";
        const int PorSegundo = GrabadorDeJuego.PorSegundo;
        static IEnumerator rutina;

        static readonly TipoDeUnidad[] Bando =
        {
            TipoDeUnidad.Fusilero, TipoDeUnidad.Fusilero, TipoDeUnidad.Asalto, TipoDeUnidad.Fusilero, TipoDeUnidad.Ametrallador, TipoDeUnidad.Fusilero,
            TipoDeUnidad.Asalto, TipoDeUnidad.Fusilero, TipoDeUnidad.Francotirador, TipoDeUnidad.Fusilero,
        };

        static bool Hay(string nombre) => Array.IndexOf(Environment.GetCommandLineArgs(), nombre) >= 0;
        static string Valor(string nombre, string porDefecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : porDefecto;
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            GrabadorDeJuego.PrepararPantalla();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null) { Application.runInBackground = true; rutina = Recorrer(); }
            bool sigue, mal = false;
            try
            {
                GrabadorDeJuego.Cuadro();
                EditorApplication.QueuePlayerLoopUpdate();
                sigue = rutina.MoveNext();
            }
            catch (Exception e) { Debug.LogException(e); sigue = false; mal = true; }
            if (sigue) return;
            GrabadorDeJuego.Terminar();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(mal ? 1 : 0);
        }

        // Un paso por cuadro del juego (Editor.update puede llamar varias veces en el mismo).
        static IEnumerator Cuadros(int n)
        {
            for (int hasta = Time.frameCount + n; Time.frameCount < hasta;) yield return null;
        }

        static IEnumerator Recorrer()
        {
            bool viejo = Hay("-rtsviejo");
            string nombre = viejo ? "antes" : "despues";
            int segundos = int.Parse(Valor("-simsegundos", "60"));
            Time.captureDeltaTime = 1f / PorSegundo;
            UnityEngine.Random.InitState(int.Parse(Valor("-simsemilla", "8")));
            CombateRts.Apagado = viejo;
            RtsAjustes.Mapa = 1;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Rts/SC_RTS.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (var e = Cuadros(5); e.MoveNext();) yield return null;
            var d = RtsDirector.Activo;
            var c = d != null ? d.GetComponent<RtsControles>() : null;
            if (c == null) throw new Exception("[SimulacionDeBatalla] no arranco SC_RTS");
            c.LeerEntrada = false;
            d.Comandantes.Clear();
            d.TropaAutomatica = false;
            d.RevelarTodo = true;
            var tropa = Formar(d);
            c.Foco = Vector3.zero; c.Distancia = 46f;
            for (var e = Cuadros(30); e.MoveNext();) yield return null;
            GrabadorDeJuego.EmpezarSiSePidio(nombre);
            AiBrain.ReiniciarContadoresGranadaIA();
            foreach (var u in tropa) d.Ordenar(u, Orden.AtacarMover, new Vector3(-u.Posicion.x, 0f, -u.Posicion.z));

            var tsv = new StringBuilder("segundo\tvivos_azul\tvivos_rojo\ta_cubierto_pct\tmetros_por_unidad\tgranadas\thuidas\n");
            var medida = new ModeloDeCobertura();
            var antes = new Vector3[tropa.Count];
            for (int i = 0; i < tropa.Count; i++) antes[i] = tropa[i].Posicion;
            float metros = 0f;
            for (int cuadro = 1; cuadro <= segundos * PorSegundo; cuadro++)
            {
                for (var e = Cuadros(1); e.MoveNext();) yield return null;
                for (int i = 0; i < tropa.Count; i++)
                {
                    if (!tropa[i].Viva) continue;
                    var paso = tropa[i].Posicion - antes[i]; paso.y = 0f;
                    metros += paso.magnitude;
                    antes[i] = tropa[i].Posicion;
                }
                Seguir(c, tropa);
                if (cuadro % PorSegundo == 0) tsv.Append(Fila(d, medida, tropa, cuadro / PorSegundo, metros));
            }
            var salida = Valor("-simsalida", GrabadorDeJuego.Pedido ? Path.Combine(GrabadorDeJuego.Raiz, "batalla_" + nombre + ".tsv") : "Logs/batalla_" + nombre + ".tsv");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(salida)));
            File.WriteAllText(salida, tsv.ToString());
            Debug.Log("[SimulacionDeBatalla] " + salida + "\n" + tsv);
        }

        // 30 por bando en 5 filas de 6, sobre la diagonal del mapa y mirandose.
        static List<RtsUnidad> Formar(RtsDirector d)
        {
            var lista = new List<RtsUnidad>(60);
            var frente = new Vector3(1f, 0f, 1f).normalized;
            var costado = new Vector3(1f, 0f, -1f).normalized;
            for (int i = 0; i < 30; i++)
            {
                var p = frente * -(27f + i / 6 * 2.5f) + costado * ((i % 6 - 2.5f) * 3.2f);
                foreach (var (bando, donde) in new[] { (TeamId.Player, p), (TeamId.Enemy, -p) })
                {
                    var u = d.CrearUnidad(bando, Bando[i % Bando.Length], donde);
                    if (u != null) lista.Add(u);
                }
            }
            return lista;
        }

        // La camara va al centro de los que estan peleando (a menos de 25 m de un rival).
        static void Seguir(RtsControles c, List<RtsUnidad> tropa)
        {
            Vector3 suma = Vector3.zero;
            int n = 0;
            foreach (var u in tropa)
            {
                if (!u.Viva || Cercano(tropa, u, out var rival) > 25f) continue;
                suma += u.Posicion; n++;
            }
            if (n > 0) c.Foco = Vector3.Lerp(c.Foco, suma / n, 0.03f);
            c.Distancia = Mathf.Lerp(c.Distancia, 40f, 0.01f);
        }

        static float Cercano(List<RtsUnidad> tropa, RtsUnidad u, out Vector3 rival)
        {
            float mejor = float.MaxValue;
            rival = default;
            foreach (var o in tropa)
            {
                if (o.Bando == u.Bando || !o.Viva) continue;
                float x = (o.Posicion - u.Posicion).sqrMagnitude;
                if (x < mejor) { mejor = x; rival = o.Posicion; }
            }
            return Mathf.Sqrt(mejor);
        }

        // A cubierto se mide igual en los dos casos: el obstaculo lo tapa del rival mas cercano (a menos de 35 m).
        static string Fila(RtsDirector d, ModeloDeCobertura m, List<RtsUnidad> tropa, int segundo, float metros)
        {
            CombateRts.Llenar(d, m);
            int azul = 0, rojo = 0, cubiertos = 0;
            foreach (var u in tropa)
            {
                if (!u.Viva) continue;
                if (u.Bando == TeamId.Player) azul++; else rojo++;
                if (Cercano(tropa, u, out var rival) <= 35f && m.Tapa(u.Posicion, rival)) cubiertos++;
            }
            int huidas = AiBrain.HuidasDeGranada + (d.Combate != null ? d.Combate.Retiradas : 0);
            return string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2}\t{3:0}\t{4:0.0}\t{5}\t{6}\n",
                segundo, azul, rojo, 100f * cubiertos / Mathf.Max(1, azul + rojo), metros / tropa.Count, AiBrain.GranadasLanzadasPorIA, huidas);
        }
    }
}
