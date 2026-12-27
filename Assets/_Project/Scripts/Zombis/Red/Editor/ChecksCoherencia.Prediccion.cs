using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    // Prediccion del movimiento propio. El "cliente" es un superviviente aparte sobre el mismo escenario (no hay dos niveles en un proceso).
    public static partial class ChecksCoherencia
    {
        // Mundo minimo del cliente: solo su puesto, puesto donde dice la foto.
        sealed class MundoFantasma : IMundoEnRed
        {
            public SupervivienteZombi[] Equipos;
            public IReadOnlyList<SupervivienteZombi> Equipo => Equipos;
            public EstadoDeRed Capturar() => null;
            public void Replicar(EstadoDeRed e) => Equipos[1].Teletransportar(e.Personas[1].Pos.Valor);
            public void PasoDeCliente(float dt) { }
            public event Action<string> AlAvisar { add { } remove { } }
            public event Action<string> AlSonar { add { } remove { } }
        }

        sealed class Errores
        {
            public float Medio, P95, Maximo;
            public int Muestras;
            public override string ToString() => $"medio {Medio * 100f:0} cm, p95 {P95 * 100f:0} cm, maximo {Maximo * 100f:0} cm ({Muestras} muestras)";
        }

        // Error = distancia entre donde se vio el cliente despues de su orden N y donde la autoridad lo dejo al aplicar la orden N.
        static string Caminata(Condicion red, bool predecir, Errores errores, out float recorrido)
        {
            float camino = 0f;
            string falla = EnCapitulo<string>(2, (juego, n) =>
            {
                var simulada = new RedSimulada(17) { Latencia = red.Latencia, Variacion = red.Variacion, Perdida = red.Perdida };
                var sala = ArmarSala(simulada, 1, 4f);
                var h = sala[0]; var c = sala[1];
                Sesion.Abrir(h);
                h.Empezar(2, 7);
                var go = new GameObject("Fantasma");
                go.transform.position = n.Salidas[1].position;
                var cc = go.AddComponent<CharacterController>();
                cc.height = 2f; cc.radius = 0.3f;
                var yo = go.AddComponent<SupervivienteZombi>();
                yo.Jugador = 1; yo.SeLevantaSolo = false; yo.Preparar(); yo.Teletransportar(n.Salidas[1].position);
                foreach (var s in n.Supervivientes) Physics.IgnoreCollision(cc, s.GetComponent<CharacterController>());
                var anfitrion = new JuegoEnRed(h, n);
                var cliente = new JuegoEnRed(c, new MundoFantasma { Equipos = new[] { n.Supervivientes[0], yo } }) { Predecir = predecir };
                var azar = new System.Random(3);
                var comando = new ComandoDeJugador();
                var visto = new Dictionary<uint, Vector3>();
                var verdad = new Dictionary<uint, Vector3>();
                Vector3 anterior = n.Supervivientes[1].transform.position;
                for (int tic = 0; tic < 1800; tic++)   // un minuto
                {
                    if (tic % 30 == 0)
                        comando = new ComandoDeJugador { Mover = new Vector2(azar.Next(-1, 2), azar.Next(4) == 0 ? 0f : 1f), Rumbo = azar.Next(360) };
                    simulada.Avanzar(DtTotal);
                    h.Paso(DtTotal); c.Paso(DtTotal);
                    c.EnviarComando(c.JugadorLocal, comando);
                    cliente.Paso(DtTotal);
                    if (c.UltimoEnviado > 0 && cliente.Replica != null) visto[c.UltimoEnviado] = yo.transform.position;
                    n.Paso(DtTotal);
                    anfitrion.Paso(DtTotal);
                    var p = n.Supervivientes[1].transform.position;
                    if (h.Aplicado(1) > 0) verdad[h.Aplicado(1)] = p;
                    camino += Vector3.Distance(p, anterior); anterior = p;
                }
                var lista = new List<float>();
                foreach (var par in visto)
                    if (par.Key > 90 && verdad.TryGetValue(par.Key, out var v)) { var d = par.Value - v; d.y = 0f; lista.Add(d.magnitude); }
                UnityEngine.Object.DestroyImmediate(go);
                if (lista.Count < 1000) return "pocas muestras: " + lista.Count;
                lista.Sort();
                foreach (var d in lista) errores.Medio += d / lista.Count;
                errores.P95 = lista[(int)(lista.Count * 0.95f)]; errores.Maximo = lista[lista.Count - 1]; errores.Muestras = lista.Count;
                return null;
            });
            recorrido = camino;
            return falla;
        }

        [Coherencia("TOT-RED-SIMULADA-PREDICCION a 200 ms el cliente se mueve ya y, tras reconciliar, su error de posicion queda acotado")]
        static string RedSimuladaPrediccion()
        {
            var con = new Errores(); var sin = new Errores();
            string falla = Caminata(Mala, true, con, out float camino);
            if (falla != null) return falla;
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            falla = Caminata(Mala, false, sin, out _);
            if (falla != null) return falla;
            Debug.Log($"[RedTotal] prediccion [{Mala}] recorrido {camino:0} m: con prediccion {con}; sin prediccion {sin}");
            if (camino < 60f) return "casi no camino: " + camino;
            if (con.P95 > 0.6f || con.Maximo > 2f) return "error sin acotar: " + con;
            return con.Medio < sin.Medio * 0.35f ? null : $"predecir no mejora lo suficiente: {con} contra {sin}";
        }
    }
}
