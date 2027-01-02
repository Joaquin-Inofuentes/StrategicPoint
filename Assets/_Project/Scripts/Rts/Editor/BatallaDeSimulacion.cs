using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Ai;
using SP.Combat;
using SP.Rts;

namespace SP.EditorTools
{
    // Los dos casos de SimulacionDeBatalla y sus medidas.
    static class BatallaDeSimulacion
    {
        const int PorSegundo = GrabadorDeJuego.PorSegundo;
        const float SegundosDeInactivo = 10f;
        public const string Columnas = "modo\tmapa\tsemilla\tprimer_disparo\ta_cubierto_pct\tmetros_aproximacion\tmetros_combate\tgranadas\thuidas\tretiradas\t" +
            "vivos_azul\tvivos_rojo\tfin_s\tinactivos\tinactivo_max_s";
        public static SonidosDelVideo Sonidos;

        static readonly TipoDeUnidad[] Bando =
        {
            TipoDeUnidad.Fusilero, TipoDeUnidad.Fusilero, TipoDeUnidad.Asalto, TipoDeUnidad.Fusilero, TipoDeUnidad.Ametrallador, TipoDeUnidad.Fusilero,
            TipoDeUnidad.Asalto, TipoDeUnidad.Fusilero, TipoDeUnidad.Francotirador, TipoDeUnidad.Fusilero,
        };

        static readonly Vector3 Frente = new Vector3(1f, 0f, 1f).normalized, Costado = new Vector3(1f, 0f, -1f).normalized;
        static RtsDirector director;
        static RtsControles controles;

        static string N(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

        static IEnumerator Cargar(bool viejo, int mapa, int semilla)
        {
            var anterior = director;
            Random.InitState(semilla);
            CombateRts.Apagado = viejo;
            RtsAjustes.Mapa = mapa;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Rts/SC_RTS.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 600 && (RtsDirector.Activo == null || RtsDirector.Activo == anterior); i++) yield return null;
            yield return SimulacionDeBatalla.Cuadros(5);
            director = RtsDirector.Activo;
            controles = director != null ? director.GetComponent<RtsControles>() : null;
            if (controles == null) throw new System.Exception("[SimulacionDeBatalla] no arranco SC_RTS");
            controles.LeerEntrada = false;
            director.Comandantes.Clear();
            director.TropaAutomatica = false;
            director.RevelarTodo = true;
            Random.InitState(semilla);
        }

        // ------------------------------------------------------------ 30 contra 30
        sealed class Medida
        {
            public RtsUnidad U;
            public Vector3 Antes;
            public float Inactivo, PeorInactivo;
        }

        public static IEnumerator Batalla(bool viejo, int mapa, int semilla, int segundos, StringBuilder resumen)
        {
            yield return Cargar(viejo, mapa, semilla);
            var d = director;
            var tropa = Formar(d, semilla);
            controles.Foco = Vector3.zero; controles.Distancia = 46f;
            yield return SimulacionDeBatalla.Cuadros(30);
            string modo = viejo ? "antes" : "despues";
            if (GrabadorDeJuego.Pedido) EmpezarVideo(modo, viejo);
            AiBrain.ReiniciarContadoresGranadaIA();
            float inicio = Time.time;
            foreach (var m in tropa) d.Ordenar(m.U, Orden.AtacarMover, new Vector3(-m.U.Posicion.x, 0f, -m.U.Posicion.z));

            var tsv = new StringBuilder("segundo\tvivos_azul\tvivos_rojo\ta_cubierto_pct\tmetros_aproximacion\tmetros_combate\tgranadas\thuidas\n");
            var medida = new ModeloDeCobertura();
            float aproximacion = 0f, combate = 0f, primer = -1f, fin = -1f, cubiertos = 0f;
            int muestras = 0, azul = 30, rojo = 30;
            for (int cuadro = 1; cuadro <= segundos * PorSegundo; cuadro++)
            {
                yield return SimulacionDeBatalla.Cuadros(1);
                bool disparando = primer >= 0f;
                foreach (var m in tropa)
                {
                    var u = m.U;
                    if (!u.Viva) continue;
                    var paso = u.Posicion - m.Antes; paso.y = 0f;
                    m.Antes = u.Posicion;
                    if (disparando) combate += paso.magnitude; else aproximacion += paso.magnitude;
                    float tiro = Mathf.Max(u.Soldado.Weapon.TiempoDelUltimoDisparo, d.Combate.UltimoTiroDeFrancotirador(u));
                    if (!disparando && tiro > inicio) primer = (Time.time - inicio);
                    // Parado, sin disparar y con un enemigo al alcance.
                    bool parado = paso.magnitude < 0.5f / PorSegundo && Time.time - tiro > 0.5f && Cercano(tropa, u, out _) <= u.Ficha.Alcance;
                    m.Inactivo = parado ? m.Inactivo + 1f / PorSegundo : 0f;
                    m.PeorInactivo = Mathf.Max(m.PeorInactivo, m.Inactivo);
                    if (SimulacionDeBatalla.Diagnostico && (cuadro % (5 * PorSegundo) == 0 && cuadro <= 20 * PorSegundo || Mathf.Abs(m.Inactivo - SegundosDeInactivo) < 0.5f / PorSegundo))
                        Debug.Log($"[diag] t={cuadro / PorSegundo} {u.Bando} inactivo={m.Inactivo:0} {d.Combate.Describir(u)}");
                }
                if (GrabadorDeJuego.Pedido) Seguir(tropa);
                if (cuadro % (5 * PorSegundo) == 0) Empujar(d, tropa);
                if (cuadro % PorSegundo != 0) continue;
                float pct = Contar(d, medida, tropa, out azul, out rojo);
                if (primer >= 0f && azul > 0 && rojo > 0) { cubiertos += pct; muestras++; }
                if (fin < 0f && (azul == 0 || rojo == 0)) fin = cuadro / PorSegundo;
                tsv.Append(cuadro / PorSegundo).Append('\t').Append(azul).Append('\t').Append(rojo).Append('\t').Append(N(pct)).Append('\t')
                    .Append(N(aproximacion / 60f)).Append('\t').Append(N(combate / 60f)).Append('\t').Append(AiBrain.GranadasLanzadasPorIA).Append('\t')
                    .Append(AiBrain.HuidasDeGranada + d.Combate.Esquivadas).Append('\n');
                if (fin >= 0f && cuadro / PorSegundo >= fin + 3f && !GrabadorDeJuego.Pedido) break;
            }
            if (SimulacionDeBatalla.Diagnostico) Debug.Log("[motivos] orden,timeout,sinTiro,flanco,nuevo,suelta,granada = " + string.Join(",", d.Combate.Motivos));
            int inactivos = 0;
            float peor = 0f;
            foreach (var m in tropa) { if (m.PeorInactivo > SegundosDeInactivo) inactivos++; peor = Mathf.Max(peor, m.PeorInactivo); }
            File.WriteAllText($"Logs/sim/batalla_{modo}_m{mapa}_s{semilla}.tsv", tsv.ToString());
            resumen.Append(modo).Append('\t').Append(mapa).Append('\t').Append(semilla).Append('\t').Append(N(primer)).Append('\t')
                .Append(N(cubiertos / Mathf.Max(1, muestras))).Append('\t').Append(N(aproximacion / 60f)).Append('\t').Append(N(combate / 60f)).Append('\t')
                .Append(AiBrain.GranadasLanzadasPorIA).Append('\t').Append(AiBrain.HuidasDeGranada + d.Combate.Esquivadas).Append('\t').Append(d.Combate.Retiradas).Append('\t')
                .Append(azul).Append('\t').Append(rojo).Append('\t').Append(N(fin)).Append('\t').Append(inactivos).Append('\t').Append(N(peor)).Append('\n');
            Debug.Log("[SimulacionDeBatalla] " + resumen);
            TerminarVideo();
        }

        // Hace de comandante: al que llego y quedo sin nadie a tiro lo manda hacia el enemigo mas cercano (si no, dos restos no se encuentran).
        static void Empujar(RtsDirector d, List<Medida> tropa)
        {
            foreach (var m in tropa)
                if (m.U.Viva && m.U.Orden == Orden.Quieto && Cercano(tropa, m.U, out var rival) > m.U.Ficha.Alcance && rival != default)
                    d.Ordenar(m.U, Orden.AtacarMover, rival);
        }

        // 30 por bando en 5 filas de 6, sobre la diagonal del mapa y mirandose. La semilla corre un poco a cada uno.
        static List<Medida> Formar(RtsDirector d, int semilla)
        {
            var azar = new System.Random(semilla);
            var lista = new List<Medida>(60);
            for (int i = 0; i < 30; i++)
            {
                var p = Frente * -(27f + i / 6 * 2.5f) + Costado * ((i % 6 - 2.5f) * 3.2f + (float)azar.NextDouble() - 0.5f);
                foreach (var (bando, donde) in new[] { (TeamId.Player, p), (TeamId.Enemy, -p) })
                {
                    var u = d.CrearUnidad(bando, Bando[i % Bando.Length], donde);
                    if (u != null) lista.Add(new Medida { U = u, Antes = u.Posicion });
                }
            }
            return lista;
        }

        static float Cercano(List<Medida> tropa, RtsUnidad u, out Vector3 rival)
        {
            float mejor = float.MaxValue;
            rival = default;
            foreach (var m in tropa)
            {
                var o = m.U;
                if (o.Bando == u.Bando || !o.Viva) continue;
                float x = (o.Posicion - u.Posicion).sqrMagnitude;
                if (x < mejor) { mejor = x; rival = o.Posicion; }
            }
            return Mathf.Sqrt(mejor);
        }

        // A cubierto se mide igual en los dos casos: un obstaculo lo tapa del rival mas cercano (a menos de 35 m).
        static float Contar(RtsDirector d, ModeloDeCobertura m, List<Medida> tropa, out int azul, out int rojo)
        {
            CombateRts.Llenar(d, m);
            azul = rojo = 0;
            int cubiertos = 0;
            foreach (var x in tropa)
            {
                var u = x.U;
                if (!u.Viva) continue;
                if (u.Bando == TeamId.Player) azul++; else rojo++;
                float cerca = Cercano(tropa, u, out var rival);
                bool tapado = cerca <= 35f && m.Tapa(u.Posicion, rival);
                if (tapado) cubiertos++;
                if (SimulacionDeBatalla.Diagnostico)
                    Debug.Log($"[cub] {(tapado ? "SI" : "NO")} {(cerca > 35f ? "lejos" : "cerca")} {d.Combate.Describir(u)}");
            }
            return 100f * cubiertos / Mathf.Max(1, azul + rojo);
        }

        // La camara va al centro de los que estan peleando (a menos de 20 m de un rival).
        static void Seguir(List<Medida> tropa)
        {
            Vector3 suma = Vector3.zero;
            int n = 0;
            foreach (var m in tropa)
            {
                if (!m.U.Viva || Cercano(tropa, m.U, out _) > 20f) continue;
                suma += m.U.Posicion; n++;
            }
            if (n > 0) controles.Foco = Vector3.Lerp(controles.Foco, suma / n, 0.03f);
            controles.Distancia = Mathf.Lerp(controles.Distancia, 34f, 0.01f);
        }

        // ------------------------------------------------------------ 8 que cruzan frente a 8 apostados
        public static IEnumerator Cruce(bool viejo, int mapa, int semilla, StringBuilder salida)
        {
            yield return Cargar(viejo, mapa, semilla);
            var d = director;
            var azules = new List<RtsUnidad>();
            var rojos = new List<RtsUnidad>();
            var metas = new List<Vector3>();
            var azar = new System.Random(semilla);
            for (int i = 0; i < 8; i++)
            {
                float lado = i * 1.8f + (float)azar.NextDouble() * 0.6f;
                azules.Add(d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, Frente * (-6f - i % 2 * 1.5f) + Costado * (-26f + lado)));
                metas.Add(Frente * (-6f - i % 2 * 1.5f) + Costado * (10f + lado));
                rojos.Add(d.CrearUnidad(TeamId.Enemy, TipoDeUnidad.Fusilero, Frente * 5f + Costado * ((i - 3.5f) * 3f)));
            }
            yield return SimulacionDeBatalla.Cuadros(15);
            foreach (var r in rojos) d.Mantener(r);
            for (int i = 0; i < azules.Count; i++) d.Ordenar(azules[i], Orden.Mover, metas[i]);
            var llego = new bool[azules.Count];
            for (int cuadro = 0; cuadro < 30 * PorSegundo; cuadro++)
            {
                yield return SimulacionDeBatalla.Cuadros(1);
                for (int i = 0; i < azules.Count; i++)
                {
                    var a = azules[i].Posicion - metas[i]; a.y = 0f;
                    llego[i] |= azules[i].Viva && a.magnitude < 3f;
                    if (SimulacionDeBatalla.Diagnostico && cuadro % (3 * PorSegundo) == 0 && azules[i].Viva)
                        Debug.Log($"[diag] cruce t={cuadro / PorSegundo} meta={metas[i].x:0},{metas[i].z:0} {d.Combate.Describir(azules[i])}");
                }
            }
            int n = 0, vivos = 0, vivosRojos = 0;
            for (int i = 0; i < azules.Count; i++) { if (llego[i]) n++; if (azules[i].Viva) vivos++; if (rojos[i].Viva) vivosRojos++; }
            salida.Append(viejo ? "antes" : "despues").Append('\t').Append(mapa).Append('\t').Append(semilla).Append('\t')
                .Append(n).Append('\t').Append(vivos).Append('\t').Append(vivosRojos).Append('\n');
        }

        // ------------------------------------------------------------ video
        static void EmpezarVideo(string nombre, bool viejo)
        {
            GrabadorDeJuego.EmpezarSiSePidio(nombre);
            Sonidos = new SonidosDelVideo(GrabadorDeJuego.Raiz, nombre);
            File.WriteAllText(Path.Combine(GrabadorDeJuego.Raiz, nombre, "rotulos.tsv"),
                "0\t100000\ttitulo\t" + (viejo ? "ANTES: comportamiento anterior (30 contra 30)" : "DESPUES: cobertura y fuego (30 contra 30)") + "\n");
        }

        public static void TerminarVideo()
        {
            Sonidos?.Dispose(); Sonidos = null;
            GrabadorDeJuego.Terminar();
        }
    }
}
