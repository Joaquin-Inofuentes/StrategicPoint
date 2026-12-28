using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Vida.Fauna;
using SP.Vida.Plaga;
using SP.Zombis;
using SP.Zombis.Olas;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Los catalogos Vida dentro del juego: encendidos de fabrica, con su opcion, repartidos por lugar y sin estorbar.
    public static partial class ChecksCoherencia
    {
        static void ConPreferencias(System.Action prueba, params string[] claves)
        {
            var previas = claves.Select(c => PlayerPrefs.HasKey(c) ? PlayerPrefs.GetInt(c) : (int?)null).ToArray();
            bool plaga = PlagaEnJuego.Activa, fauna = FaunaDeNivel.Activo;
            try { prueba(); }
            finally
            {
                PlagaEnJuego.Activa = plaga; FaunaDeNivel.Activo = fauna;
                for (int i = 0; i < claves.Length; i++) if (previas[i].HasValue) PlayerPrefs.SetInt(claves[i], previas[i].Value); else PlayerPrefs.DeleteKey(claves[i]);
                PlayerPrefs.Save();
            }
        }

        [Coherencia("TOT-VIDAJ-OPCIONES Plaga y fauna encendidas de fabrica y con su interruptor en CONTENIDO")]
        static List<string> VidajOpciones()
        {
            var f = new List<string>();
            var panel = new GameObject("Ajustes", typeof(RectTransform));
            try
            {
                ConPreferencias(() =>
                {
                    PlayerPrefs.DeleteKey(PlagaEnJuego.Clave); PlayerPrefs.DeleteKey(FaunaDeNivel.Clave);
                    // La propiedad guarda en memoria lo leido: se vuelve a leer como en un arranque limpio.
                    foreach (var t in new[] { typeof(PlagaEnJuego), typeof(FaunaDeNivel) })
                        t.GetMethod("Reiniciar", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, null);
                    if (!PlagaEnJuego.Activa) f.Add("La Plaga apagada de fabrica");
                    if (!FaunaDeNivel.Activo) f.Add("la fauna apagada de fabrica");
                    SP.UI.PanelAjustesExtra.Preparar(panel);
                    foreach (var (nombre, clave) in new[] { (SP.UI.PanelAjustesExtra.BotonPlaga, PlagaEnJuego.Clave), (SP.UI.PanelAjustesExtra.BotonFauna, FaunaDeNivel.Clave) })
                    {
                        var b = SP.Core.BuscarHijo.Ruta(panel.transform, nombre)?.GetComponent<Button>();
                        if (b == null) { f.Add("falta " + nombre); continue; }
                        b.onClick.Invoke();
                        if (PlayerPrefs.GetInt(clave, 1) != 0) f.Add(nombre + " no apaga");
                        b.onClick.Invoke();
                        if (PlayerPrefs.GetInt(clave, 0) != 1) f.Add(nombre + " no vuelve a prender");
                    }
                }, PlagaEnJuego.Clave, FaunaDeNivel.Clave);
            }
            finally { Object.DestroyImmediate(panel); }
            return f;
        }

        [Coherencia("TOT-VIDAJ-PLAGA-REPARTO cada capitulo y arena sortea solo sus familias")]
        static List<string> VidajReparto()
        {
            var f = new List<string>();
            var existentes = new HashSet<string>(FabricaZombi.Fichas.Familias);
            var lugares = new List<(string, string[])>();
            for (int c = 1; c <= ModoZombi.CantidadDeCapitulos; c++) lugares.Add(("cap " + c, RepartoDePlaga.DeCapitulo(c)));
            foreach (var a in new[] { "Estacion", "Playa", "Represa" }) lugares.Add((a, RepartoDePlaga.DeArena(a)));
            var usadas = new HashSet<string>();
            foreach (var (lugar, familias) in lugares)
                foreach (var fam in familias) { if (!existentes.Contains(fam)) f.Add(lugar + ": familia inexistente " + fam); usadas.Add(fam); }
            foreach (var fam in existentes) if (!usadas.Contains(fam)) f.Add("familia que no sale en ningun lado: " + fam);
            return f;
        }

        [Coherencia("TOT-VIDAJ-PLAGA-JUEGO la Plaga sale en capitulo y olas con las familias del lugar, y apagada no sale")]
        static List<string> VidajPlagaEnPartida()
        {
            var f = new List<string>();
            ConPreferencias(() =>
            {
                foreach (bool si in new[] { true, false })
                {
                    PlagaEnJuego.Activa = si;
                    var cap = PartidaConPlaga(3, 1);
                    if (si && cap.vistos.Count == 0) f.Add("capitulo 3: no salio ninguno");
                    if (!si && cap.vistos.Count > 0) f.Add("capitulo 3 apagada: salieron " + cap.vistos.Count);
                    foreach (var fam in cap.vistos.Values) if (!RepartoDePlaga.DeCapitulo(3).Contains(fam)) f.Add("capitulo 3: familia ajena " + fam);
                    var ola = OlasConPlaga("Playa", 1, 3);
                    if (si && ola.vistos.Count == 0) f.Add("olas: no salio ninguno");
                    if (!si && ola.vistos.Count > 0) f.Add("olas apagada: salieron " + ola.vistos.Count);
                    foreach (var fam in ola.vistos.Values) if (!RepartoDePlaga.DeArena("Playa").Contains(fam)) f.Add("playa: familia ajena " + fam);
                }
            }, PlagaEnJuego.Clave);
            return f;
        }

        [Coherencia("TOT-VIDAJ-PLAGA-RED las areas de La Plaga viajan al cliente y un paquete raro se ignora")]
        static List<string> VidajRed()
        {
            var f = new List<string>();
            CampoDeEfectos.Limpiar();
            try
            {
                CampoDeEfectos.Agregar(new Zona { Pos = new Vector3(3f, 0.5f, -7f), Radio = 4f, Aspecto = Aspecto.Nube, Vida = 6f, Color = Color.green });
                CampoDeEfectos.Agregar(new Zona { Forma = Forma.Cono, Pos = Vector3.one, Dir = new Vector3(1f, 0f, 1f), Radio = 5f, Angulo = 60f, Aspecto = Aspecto.Fuego, Vida = 2f });
                byte[] Paquete()
                {
                    var m = new MemoryStream();
                    using (var w = new BinaryWriter(m, System.Text.Encoding.UTF8, true)) PlagaEnRed.Escribir(w);
                    return m.ToArray();
                }
                void Leer(byte[] p) { using var r = new BinaryReader(new MemoryStream(p)); PlagaEnRed.Leer(r); }
                var paquete = Paquete();
                CampoDeEfectos.Limpiar();
                Leer(paquete);
                if (CampoDeEfectos.Zonas.Count != 2) f.Add("llegaron " + CampoDeEfectos.Zonas.Count + " de 2");
                if (!Paquete().SequenceEqual(paquete)) f.Add("el cliente no vuelve a armar los mismos bytes");
                var roto = (byte[])paquete.Clone(); roto[1 + 4] = 200;   // forma de la primera zona
                Leer(roto);
                if (CampoDeEfectos.Zonas.Count != 1) f.Add("una forma desconocida no se descarto");
                Leer(new byte[] { 0 });
                if (CampoDeEfectos.Zonas.Count != 0) f.Add("las areas vencidas quedan dibujadas en el cliente");
            }
            finally { CampoDeEfectos.Limpiar(); }
            return f;
        }

        [Coherencia("TOT-VIDAJ-FAUNA-PAISAJE puebla con su densidad y no frena balas, vista ni pasos; el tiro de zombis la hiere")]
        static List<string> VidajFauna()
        {
            var f = new List<string>();
            var fuentes = new List<NavMeshBuildSource> { new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(60f, 0.2f, 60f), transform = Matrix4x4.TRS(new Vector3(500f, -0.1f, 500f), Quaternion.identity, Vector3.one) } };
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(new Vector3(500f, 0f, 500f), new Vector3(70f, 10f, 70f)), Vector3.zero, Quaternion.identity);
            var previa = NavMesh.CalculateTriangulation();
            var malla = NavMesh.AddNavMeshData(datos);
            var go = new GameObject("fauna");
            try
            {
                var fauna = go.AddComponent<FaunaDeNivel>();
                int n = fauna.Poblar("SC_Zombi_N4");
                if (n <= 0 || n > FaunaDeNivel.Densidad["SC_Zombi_N4"]) f.Add("N4 poblo " + n + " (tope " + FaunaDeNivel.Densidad["SC_Zombi_N4"] + ")");
                foreach (var a in fauna.Animales)
                {
                    // Sin colision activa no la ve ninguna consulta del juego, tampoco las que miran triggers: no puede mover el balance.
                    if (a.GetComponentsInChildren<Collider>().Any(x => x.enabled)) { f.Add(a.Ficha.Id + ": colision encendida"); break; }
                    if (SP.Core.ActorRegistry.All.Any(x => x != null && x.gameObject == a.gameObject)) { f.Add(a.Ficha.Id + ": esta en el registro de actores"); break; }
                    if (a.Ficha.Reaccion == "embiste" || a.Ficha.Reaccion == "ataca") { f.Add(a.Ficha.Id + ": especie que carga o ataca"); break; }
                }
                if (n > 0)
                {
                    var victima = fauna.Animales[0];
                    Physics.SyncTransforms();
                    var c = victima.transform.TransformPoint(victima.GetComponent<CapsuleCollider>().center);
                    if (!Vision.Libre(c + Vector3.left * 3f, c + Vector3.right * 3f) && previa.vertices.Length == 0) f.Add("un animal tapa la vista");
                    if (Physics.Raycast(c + Vector3.up * 5f, Vector3.down, out var h, 6f, ~0, QueryTriggerInteraction.Collide) && h.collider.GetComponentInParent<AnimalVida>() != null) f.Add("el apuntado ve un animal");
                    if (Physics.OverlapSphere(c, 1f, ~0, QueryTriggerInteraction.Collide).Any(x => x.GetComponentInParent<AnimalVida>() != null)) f.Add("una consulta de area ve un animal");
                    int antes = victima.Vida.Current;
                    fauna.Tiro(null, c + Vector3.left * 3f, c + Vector3.right * 3f);
                    if (victima.Vida.Current >= antes) f.Add("el tiro que lo cruza no lo hiere");
                }
                foreach (var escena in FaunaDeNivel.Densidad)
                    if (escena.Value > FaunaDeNivel.MaxActivos) f.Add(escena.Key + " pasa el tope");
            }
            finally { Object.DestroyImmediate(go); malla.Remove(); }
            return f;
        }

        // Banda jugable de La Plaga (10 semillas por lugar): todos los capitulos terminan, como mucho 4 caidas y 0,5 derrotas
        // por partida, y cada arena llega a las 10 olas en 7 de 10 o mas. El primer ajuste (arenas 4/4/7) no la cumplia.
        [Coherencia("TOT-VIDAJ-PLAGA-BANDA con La Plaga capitulos y arenas quedan en una banda jugable")]
        static List<string> VidajBanda()
        {
            var f = new List<string>();
            ConPreferencias(() =>
            {
                PlagaEnJuego.Activa = true;
                int caidas = 0, derrotas = 0, partidas = 0;
                for (int c = 1; c <= ModoZombi.CantidadDeCapitulos; c++)
                    for (int s = 1; s <= 10; s++)
                    {
                        var r = PartidaConPlaga(c, s);
                        partidas++; caidas += r.caidas; derrotas += r.derrotas;
                        if (!r.termino) f.Add($"capitulo {c} semilla {s}: no termino");
                    }
                if (caidas > 4f * partidas) f.Add($"caidas {caidas} en {partidas} partidas (banda: 4 por partida)");
                if (derrotas > 0.5f * partidas) f.Add($"derrotas {derrotas} en {partidas} partidas (banda: 0,5 por partida)");
                foreach (var id in new[] { "Estacion", "Playa", "Represa" })
                {
                    int ganadas = 0;
                    for (int s = 1; s <= 10; s++) if (OlasConPlaga(id, s, AutoPartidaOlas.Olas).termino) ganadas++;
                    if (ganadas < 7) f.Add($"{id}: {ganadas}/10 llegan a {AutoPartidaOlas.Olas} olas (banda: 7)");
                }
                Debug.Log($"[VidaJuego] banda: caidas {caidas} derrotas {derrotas} en {partidas} partidas");
            }, PlagaEnJuego.Clave);
            return f;
        }

        // ------------------------------------------------------------ partidas automaticas con La Plaga contada
        struct ResultadoVida
        {
            public bool termino; public int caidas, derrotas, olas; public float tiempo;
            public Dictionary<int, string> vistos; public int dano;
        }

        static void Anotar(Dictionary<int, string> vistos, List<Infectado> especiales)
        {
            for (int i = 0; i < especiales.Count; i++) if (especiales[i] is ZombiVida z) vistos[z.Id] = z.Ficha.Familia;
        }

        static ResultadoVida PartidaConPlaga(int capitulo, int semilla) => EnCapitulo(capitulo, (juego, n) =>
        {
            var r = new ResultadoVida { vistos = new Dictionary<int, string>() };
            n.Automatico = true;
            n.Empezar();
            while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 4) { n.Paso(0.05f); Anotar(r.vistos, n.Especiales); }
            r.termino = n.Fase == FaseDelNivel.Completado; r.caidas = n.Caidas; r.derrotas = n.Derrotas; r.tiempo = n.Tiempo;
            r.dano = EstadosDeVictima.DanoPorAutor.Values.Sum();
            return r;
        }, semilla);

        static ResultadoVida OlasConPlaga(string id, int semilla, int olas)
        {
            var r = new ResultadoVida { vistos = new Dictionary<int, string>() };
            // ConArena no borra lo que arma: sin esto cada corrida juega encima de las arenas anteriores.
            var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var previos = new HashSet<GameObject>(escena.GetRootGameObjects());
            ConArena(id, a =>
            {
                a.Automatico = true;
                while (a.Superadas < olas && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 1800f) { a.Paso(0.05f); Anotar(r.vistos, a.Especiales); }
                r.termino = a.Superadas >= olas; r.olas = a.Superadas; r.tiempo = a.Tiempo;
                r.dano = EstadosDeVictima.DanoPorAutor.Values.Sum();
                return null;
            }, semilla);
            foreach (var go in escena.GetRootGameObjects()) if (!previos.Contains(go)) Object.DestroyImmediate(go);
            return r;
        }

        // Balance antes/despues con las mismas semillas. Informe en Docs/FASE_TOTAL/sub/sub24_balance.tsv.
        //   -executeMethod SP.EditorTools.ChecksCoherencia.MedirVidaJuego
        public static void MedirVidaJuego()
        {
            const string Ruta = "Docs/FASE_TOTAL/sub/sub24_balance.tsv";
            var t = new System.Text.StringBuilder("lugar\tsemilla\tplaga\ttermino\tcaidas\tderrotas\tolas\ttiempo\tplaga_vistos\tplaga_dano\n");
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            ConPreferencias(() =>
            {
                void Fila(string lugar, int semilla, bool si, ResultadoVida r)
                {
                    t.Append($"{lugar}\t{semilla}\t{(si ? "si" : "no")}\t{(r.termino ? 1 : 0)}\t{r.caidas}\t{r.derrotas}\t{r.olas}\t{r.tiempo.ToString("0", inv)}\t{r.vistos.Count}\t{r.dano}\n");
                    File.WriteAllText(Ruta, t.ToString());
                    Debug.Log($"[VidaJuego] {lugar} s{semilla} plaga={si} termino={r.termino} caidas={r.caidas} olas={r.olas} t={r.tiempo:0}");
                }
                foreach (bool si in new[] { false, true })
                {
                    PlagaEnJuego.Activa = si;
                    for (int c = 1; c <= ModoZombi.CantidadDeCapitulos; c++)
                        for (int s = 1; s <= 10; s++) Fila("cap" + c, s, si, PartidaConPlaga(c, s));
                    foreach (var id in new[] { "Estacion", "Playa", "Represa" })
                        for (int s = 1; s <= 10; s++) Fila(id, s, si, OlasConPlaga(id, s, AutoPartidaOlas.Olas));
                }
            }, PlagaEnJuego.Clave);
            EditorApplication.Exit(0);
        }
    }
}
