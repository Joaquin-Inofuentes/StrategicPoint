using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Horda;
using SP.Player;
using SP.Red;
using SP.Tropa;

namespace SP.EditorTools
{
    // UNI-CAMPANA-*: LA LIBRETA. Todo son datos: las pruebas recorren las misiones que haya.
    public static partial class ChecksCoherencia
    {
        [Coherencia("UNI-CAMPANA-01")]
        static List<string> UniLibreta()
        {
            var f = new List<string>();
            if (Libreta.Actos.Count != 5) f.Add($"{Libreta.Actos.Count} actos");
            foreach (var a in Libreta.Actos)
            {
                if (a.Campanas.Length < 2) f.Add($"acto {a.Numero}: {a.Campanas.Length} campanas");
                if (new[] { a.Titulo, a.Inspiracion, a.Quien, a.Contexto, a.Cierre }.Any(string.IsNullOrWhiteSpace)) f.Add($"acto {a.Numero}: falta texto");
            }
            var ids = new HashSet<string>(); var formas = new HashSet<string>();
            foreach (var m in Libreta.Misiones)
            {
                if (!ids.Add(m.Id)) f.Add($"{m.Id}: repetido");
                if (Libreta.Por(m.Numero) != m || Libreta.Por(m.Id) != m) f.Add($"{m.Id}: no se encuentra por numero o id");
                if (!Libreta.Mapas.Contains(m.Mapa)) f.Add($"{m.Id}: mapa {m.Mapa}");
                if (m.Objetivos.Length < 2) f.Add($"{m.Id}: un solo objetivo");
                // Ninguna mision es otra con el nombre cambiado.
                if (!formas.Add(m.Mapa + m.Clima + string.Join(",", m.Objetivos.Select(o => o.Tipo + "@" + o.Donde)))) f.Add($"{m.Id}: igual a otra mision");
                foreach (var o in m.Objetivos)
                {
                    if (string.IsNullOrWhiteSpace(o.Texto) || o.Texto.Length > 56) f.Add($"{m.Id}: texto de {o.Tipo} de {o.Texto?.Length} letras");
                    bool pelea = o.Tipo == TipoDeObjetivo.Tomar || o.Tipo == TipoDeObjetivo.Aguantar || o.Tipo == TipoDeObjetivo.Limpiar || o.Tipo == TipoDeObjetivo.Sabotear;
                    if (pelea != o.Rivales.Length > 0) f.Add($"{m.Id}: {o.Tipo} con {o.Rivales.Length} rivales");
                    bool cuenta = o.Tipo == TipoDeObjetivo.Evacuar || o.Tipo == TipoDeObjetivo.Auxiliar || o.Tipo == TipoDeObjetivo.Reconocer || o.Tipo == TipoDeObjetivo.Aguantar;
                    if (cuenta && (o.Cantidad < 1 || o.Tipo == TipoDeObjetivo.Reconocer && o.Cantidad > 4)) f.Add($"{m.Id}: {o.Tipo} de {o.Cantidad}");
                }
            }
            return f;
        }

        // Ficcion inspirada y con respeto: sin personas reales ni gentilicios como enemigo, y sin apodos.
        static readonly string[] PalabrasQueNoVan = { "galtieri", "thatcher", "menendez", "belgrano", "sheffield", "gurkha", "ingles", "inglés", "británicos al", "yanqui", "charlie", "vietcong",
            "saddam", "milosevic", "mladic", "serbio", "croata", "bosnio", "iraqu", "iraki", "exterminar", "aniquil", "masacr", "matá a", "venganza" };

        [Coherencia("UNI-CAMPANA-02")]
        static List<string> UniRespeto()
        {
            var f = new List<string>();
            foreach (var m in Libreta.Misiones)
            {
                string todo = (m.Titulo + " " + m.Antes + " " + m.Despues + " " + string.Join(" ", m.Objetivos.Select(o => o.Texto))).ToLowerInvariant();
                foreach (var p in PalabrasQueNoVan) if (todo.Contains(p)) f.Add($"{m.Id}: dice \"{p}\"");
            }
            foreach (var a in Libreta.Actos)
            {
                int cuida = a.Campanas.SelectMany(c => c.Misiones).Count(m => m.Objetivos.Any(o => o.Tipo == TipoDeObjetivo.Auxiliar || o.Tipo == TipoDeObjetivo.Evacuar));
                if (cuida < 4) f.Add($"acto {a.Numero}: solo {cuida} misiones son de cuidar gente");
            }
            var malvinas = Libreta.Actos[1];
            if (!malvinas.Contexto.Contains("649") || !malvinas.Contexto.Contains("ficción")) f.Add("Malvinas sin su contexto");
            return f;
        }

        static readonly List<Soldier> uniEquipo = new List<Soldier>();

        static DirectorDeMision UniMontar(MisionDeActo m)
        {
            bool bandera = m.Mapa.StartsWith("SC_Bandera", System.StringComparison.Ordinal);
            var viejo = bandera ? CtfEscenario() : DomEscenario();
            foreach (var s in ActorRegistry.All.ToArray()) if (s != null) { ActorRegistry.Unregister(s); Object.DestroyImmediate(s.gameObject); }   // la tropa inicial de Bandera
            MisionActiva.Elegir(m);
            var d = MisionActiva.Montar(SceneManager.GetActiveScene(), m);
            viejo.Liberar();
            uniEquipo.Clear();
            for (int i = 0; i < 3; i++)
                uniEquipo.Add(FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = viejo.prefabAliado, Nombre = "Equipo_" + i, Bando = TeamId.Player, Vida = 100000,
                    Clase = i == 0 ? ClaseDeTropa.Medico : ClaseDeTropa.Fusilero, Punto = d.En(Lugar.Base), Rumbo = Quaternion.identity }));
            d.Iniciar();
            return d;
        }

        static void UniDesmontar()
        {
            MisionActiva.Soltar();
            uniEquipo.Clear();
            Dificultad.SoltarModoDeDominio();
            SP.Niveles.GuiaDeNivel.Reiniciar();
            CtfLimpiar();
        }

        static void UniLlevar(Vector3 p) { for (int i = 0; i < uniEquipo.Count; i++) uniEquipo[i].transform.position = p + new Vector3(i * 1.2f - 1.2f, SoldierMotor.PivoteSobrePiso, 0f); }

        // Hace lo que haria un jugador (sin caminar: en edicion no hay navegacion) hasta terminar o quedarse trabado.
        static string UniJugar(DirectorDeMision d, System.Action<DirectorDeMision> alPaso = null)
        {
            int fase = -1; float enFase = 0f;
            while (!d.Terminado)
            {
                if (d.FaseCruda != fase) { fase = d.FaseCruda; enFase = 0f; }
                if ((enFase += 0.5f) > 400f) return $"trabada en {d.TextoObjetivo}";
                var o = d.Objetivo;
                UniLlevar(d.PuntoObjetivo());
                if (o.Tipo == TipoDeObjetivo.Tomar || o.Tipo == TipoDeObjetivo.Aguantar || o.Tipo == TipoDeObjetivo.Sabotear || o.Tipo == TipoDeObjetivo.Limpiar)
                {
                    if (o.Tipo != TipoDeObjetivo.Limpiar) UniLlevar(d.En(o.Donde));
                    foreach (var s in ActorRegistry.All.ToArray()) if (s != null && s.Team == TeamId.Enemy && s.Health.IsAlive) s.Health.TakeDamage(100000, uniEquipo[0].Id);
                }
                else if (o.Tipo == TipoDeObjetivo.Auxiliar) foreach (var s in d.Gente) Reanimacion.Ejecutar(s, 0.5f);
                else if (o.Tipo == TipoDeObjetivo.Evacuar && enFase > 2f) foreach (var s in d.Gente) s.transform.position = d.En(Lugar.Base) + Vector3.up * SoldierMotor.PivoteSobrePiso;
                d.Tick(0.5f);
                alPaso?.Invoke(d);
            }
            return d.Victoria ? null : "derrota: " + d.MotivoDeDerrota;
        }

        // Las 45 misiones se pueden terminar, en sus mapas y con sus reglas.
        [Coherencia("UNI-CAMPANA-03")]
        static List<string> UniTodasSeTerminan()
        {
            var f = new List<string>();
            try
            {
                foreach (var m in Libreta.Misiones)
                {
                    var d = UniMontar(m);
                    int esperados = m.Objetivos.Where(o => o.Tipo == TipoDeObjetivo.Evacuar || o.Tipo == TipoDeObjetivo.Auxiliar).Sum(o => o.Cantidad);
                    var falla = UniJugar(d);
                    if (falla != null) f.Add($"{m.Id}: {falla}");
                    else if (d.Salvados != esperados) f.Add($"{m.Id}: a salvo {d.Salvados} de {esperados}");
                }
            }
            finally { UniDesmontar(); }
            return f;
        }

        // Monstruos por datos: cada campaña tiene su fila, salen donde no hay gente que cuidar, no atacan a los vecinos, y apagada no sale ninguno.
        [Coherencia("UNI-MONSTRUOS-01")]
        static List<string> UniMonstruos()
        {
            var f = new List<string>();
            foreach (var a in Libreta.Actos)
                for (int c = 1; c <= a.Campanas.Length; c++)
                    if (MonstruosDeCampana.Todas.Count(x => x.Acto == a.Numero && x.Campana == c && x.Cantidad > 0 && x.Especies.Length > 0) != 1) f.Add($"acto {a.Numero}, campaña {c}: falta su fila o esta repetida");
            if (MonstruosDeCampana.Todas.Any(x => x.Especies.Any(e => e == EspecieDeInfectado.Anzuelo || e == EspecieDeInfectado.Zancudo))) f.Add("los que agarran quedan para las olas");
            foreach (var m in Libreta.Misiones)
            {
                int i = MonstruosDeCampana.ObjetivoDe(m);
                if (i == 0 || i >= 0 && m.Objetivos.Skip(i).Any(o => o.Tipo == TipoDeObjetivo.Evacuar || o.Tipo == TipoDeObjetivo.Auxiliar)) f.Add($"{m.Id}: salen con gente que cuidar");
            }
            foreach (var m in Libreta.Actos[1].Campanas.SelectMany(c => c.Misiones)) if (MonstruosDeCampana.De(m) != null) f.Add($"{m.Id}: el acto de Malvinas va sin monstruos");
            var mision = Libreta.Por("a1c1m2");
            var fila = MonstruosDeCampana.De(mision);
            if (fila == null) { f.Add("la primera campaña no los lleva"); return f; }
            try
            {
                foreach (bool si in new[] { true, false })
                {
                    fila.Encendido = si;
                    var d = UniMontar(mision);
                    while (d.FaseCruda < MonstruosDeCampana.ObjetivoDe(mision)) d.ForzarSiguiente();
                    UniLlevar(d.PuntoObjetivo());
                    for (int i = 0; i < 40; i++) d.Tick(0.5f);
                    var salidos = ActorRegistry.All.Where(s => s != null && s.GetComponent<EnemigoInfectado>() != null).ToList();
                    int esperados = si ? Dificultad.Cantidad(fila.Cantidad) : 0;
                    if (salidos.Count != esperados) f.Add($"encendido={si}: salieron {salidos.Count} de {esperados}");
                    foreach (var s in salidos) if (Vector3.Distance(s.transform.position, uniEquipo[0].transform.position) < MonstruosDeMision.Seguridad - 2f) f.Add("uno salio encima del equipo");
                    if (!si) continue;
                    var vecino = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = uniEquipo[0].gameObject, Nombre = "Vecino_X", Bando = TeamId.Player, Rol = RoleType.Civilian, Vida = 90, Punto = salidos[0].transform.position + Vector3.right, Rumbo = Quaternion.identity });
                    if (SP.Enemigos.KitDeEnemigo.BuscarBlanco(salidos[0].transform.position, 400f, false) == vecino) f.Add("le van a los vecinos");
                }
            }
            finally { fila.Encendido = true; UniDesmontar(); }
            return f;
        }

        // Se pierde por lo que importa: la gente, el lugar o el tiempo.
        [Coherencia("UNI-CAMPANA-04")]
        static List<string> UniComoSePierde()
        {
            var f = new List<string>();
            try
            {
                var d = UniMontar(Libreta.Por("a1c3m3"));   // evacuar y despues aguantar
                foreach (var s in d.Gente.Take(3)) s.Health.AplicarDanoDeGuion(s.Health.Current);
                d.Tick(0.5f);
                if (!d.Terminado || d.Victoria) f.Add("perder a la mayoria de los vecinos no es derrota");
                d = UniMontar(Libreta.Por("a1c3m3"));
                foreach (var s in d.Gente.Take(1)) s.Health.AplicarDanoDeGuion(s.Health.Current);
                d.Tick(0.5f);
                if (d.Terminado) f.Add("perder a uno de cinco ya es derrota");
                d = UniMontar(Libreta.Por("a4c1m3"));
                for (int i = 0; i < 450 && !d.Terminado; i++) d.Tick(0.5f);
                if (!d.Terminado || d.Victoria) f.Add("el reloj no corre");
                d = UniMontar(Libreta.Por("a5c3m1"));   // aguantar: el equipo se va
                UniLlevar(d.En(Lugar.Base) + Vector3.back * 30f);
                for (int i = 0; i < 400 && !d.Terminado; i++)
                {
                    foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Enemy && s.Health.IsAlive) s.transform.position = d.En(d.Objetivo.Donde) + Vector3.up;
                    d.Tick(0.5f);
                }
                if (!d.Terminado || d.Victoria) f.Add("abandonar el lugar no es derrota");
            }
            finally { UniDesmontar(); }
            return f;
        }

        sealed class UniCliente : ISesion
        {
            public bool EnRed => true; public bool TengoAutoridad => false; public int JugadorLocal => 1;
            public bool EsRemoto(int jugador) => false;
            public void EnviarComando(int jugador, in ComandoDeJugador comando) { }
            public bool TryComando(int jugador, out ComandoDeJugador comando) { comando = default; return false; }
        }

        // Lista para co-op: las fotos del anfitrion, pasadas por bytes, llevan al cliente a la misma fase, la misma cuenta y el mismo final, sin que simule.
        [Coherencia("UNI-CAMPANA-05")]
        static List<string> UniReplica()
        {
            var f = new List<string>();
            try
            {
                foreach (var id in new[] { "a1c1m3", "a2c1m1", "a3c3m2" })
                {
                    var fotos = new List<byte[]>();
                    var anfitrion = UniMontar(Libreta.Por(id));
                    UniJugar(anfitrion, d => { using var s = new MemoryStream(); d.Capturar().Escribir(new BinaryWriter(s)); fotos.Add(s.ToArray()); });
                    var cliente = UniMontar(Libreta.Por(id));
                    foreach (var s in cliente.Gente.ToArray()) FabricaDeSoldados.Retirar(s);
                    Sesion.Abrir(new UniCliente());
                    int soldados = ActorRegistry.All.Count;
                    foreach (var b in fotos)
                    {
                        var e = EstadoDeMision.Leer(new BinaryReader(new MemoryStream(b)));
                        cliente.Replicar(e);
                        cliente.Tick(0.5f);
                        if (!e.Terminada && (cliente.FaseCruda != e.Fase || cliente.Cuenta != e.Cuenta)) { f.Add($"{id}: cliente en {cliente.FaseCruda}/{cliente.Cuenta} y anfitrion en {e.Fase}/{e.Cuenta}"); break; }
                    }
                    if (!cliente.Terminado || !cliente.Victoria) f.Add($"{id}: el cliente no termina");
                    if (ActorRegistry.All.Count > soldados) f.Add($"{id}: el cliente creo soldados por su cuenta");
                    Sesion.Reiniciar();
                }
            }
            finally { Sesion.Reiniciar(); UniDesmontar(); }
            return f;
        }

        // Cada escena trae lo que la mision necesita, y sus lugares se pueden caminar desde la base.
        [Coherencia("UNI-CAMPANA-06")]
        static List<string> UniLugaresDeLosMapas()
        {
            var f = new List<string>();
            var rutas = UnityEditor.EditorBuildSettings.scenes.Where(s => s.enabled).ToDictionary(s => Path.GetFileNameWithoutExtension(s.path), s => s.path);
            foreach (var mapa in Libreta.Mapas)
            {
                if (!rutas.TryGetValue(mapa, out var ruta)) { f.Add($"{mapa}: no esta en el build"); continue; }
                var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
                var d = MisionActiva.Montar(escena, Libreta.Misiones.First(m => m.Mapa == mapa));
                if (d == null) { f.Add($"{mapa}: sin director de donde tomar los lugares"); continue; }
                if (d.prefabEnemigo == null) f.Add($"{mapa}: sin prefab de rival");
                if (escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<DominioDirector>(true)).Any(x => x.enabled)) f.Add($"{mapa}: el director de la partida sigue encendido");
                var camino = new UnityEngine.AI.NavMeshPath();
                foreach (Lugar l in System.Enum.GetValues(typeof(Lugar)))
                {
                    if (l == Lugar.Base) continue;
                    if (!UnityEngine.AI.NavMesh.CalculatePath(d.En(Lugar.Base), d.En(l), UnityEngine.AI.NavMesh.AllAreas, camino) || camino.status != UnityEngine.AI.NavMeshPathStatus.PathComplete)
                        f.Add($"{mapa}: no se llega de la base a {l}");
                }
            }
            UniDesmontar();
            return f;
        }

        // Al ganar se ofrece la mision que sigue; en la ultima y en red, no.
        [Coherencia("UNI-CAMPANA-09")]
        static List<string> UniSiguienteMision()
        {
            var f = new List<string>();
            try
            {
                MisionActiva.Soltar();
                if (MisionActiva.OfrecerSiguiente() != null) f.Add("sin mision activa ofrece otra");
                foreach (var m in Libreta.Misiones)
                {
                    MisionActiva.Elegir(m);
                    var o = MisionActiva.OfrecerSiguiente();
                    var sigue = Libreta.Por(m.Numero + 1);
                    if (sigue == null != (o == null) || o != null && !o.Value.Item1.EndsWith(sigue.Titulo)) f.Add($"{m.Id}: ofrece {o?.Item1}");
                }
                MisionActiva.Elegir(Libreta.Por(0));
                Sesion.Abrir(new UniCliente());
                if (MisionActiva.OfrecerSiguiente() != null) f.Add("en red cada uno cambiaria por su lado");
            }
            finally { Sesion.Reiniciar(); MisionActiva.Soltar(); }
            return f;
        }

        // Lo que puebla cada paisaje existe, no ataca y no incluye chicos.
        [Coherencia("UNI-CAMPANA-08")]
        static List<string> UniPoblacion()
        {
            var f = new List<string>();
            var fauna = SP.Vida.Fauna.FabricaAnimales.Cargar(); var gente = SP.Vida.Gente.CargaCiviles.Catalogo;
            foreach (Paisaje p in System.Enum.GetValues(typeof(Paisaje)))
            {
                var r = PoblacionDePaisaje.De(p);
                if (r.Fauna < 1 || r.Animales.Length == 0) f.Add($"{p}: sin fauna");
                foreach (var id in r.Animales)
                {
                    var a = fauna.Buscar(id);
                    if (a == null) f.Add($"{p}: no existe {id}");
                    else if (a.Reaccion == "ataca" || a.Reaccion == "embiste") f.Add($"{p}: {a.Nombre} ataca");
                }
                foreach (var fam in r.Familias)
                    if (!gente.Todos.Any(c => c.Familia == fam && PoblacionDePaisaje.EsAdulto(c))) f.Add($"{p}: sin adultos en {fam}");
                foreach (var v in r.Vecinos(gente.Todos)) if (v.Edad != "joven" && v.Edad != "adulto" && v.Edad != "mayor" && v.Edad != "anciano") f.Add($"{p}: {v.Nombre} es {v.Edad}");
                if (r.Gente > 0 != r.Familias.Length > 0) f.Add($"{p}: {r.Gente} personas de {r.Familias.Length} familias");
                if (r.Gente + r.Fauna > 24) f.Add($"{p}: {r.Gente + r.Fauna} seres, el tope es 24");
            }
            return f;
        }

        [Coherencia("UNI-CAMPANA-07")]
        static string UniAmbientes()
        {
            var vistos = new List<(string, AmbienteDeMision.Aspecto)>();
            foreach (Paisaje p in System.Enum.GetValues(typeof(Paisaje)))
                foreach (ClimaDeMision c in System.Enum.GetValues(typeof(ClimaDeMision)))
                {
                    var a = AmbienteDeMision.De(p, c);
                    if (a.Hasta < 70f) return $"{p}/{c}: no se ve a mas de {a.Hasta} m";   // los rivales salen a 34 m y tiran a 13
                    float luz = a.Sol.grayscale * a.Intensidad + a.Cielo.grayscale;
                    if (luz < 0.4f) return $"{p}/{c}: demasiado oscuro ({luz:0.00})";
                    vistos.Add(($"{p}/{c}", a));
                }
            for (int i = 0; i < vistos.Count; i++)
                for (int k = i + 1; k < vistos.Count; k++)
                {
                    var a = vistos[i].Item2; var b = vistos[k].Item2;
                    float d = Vector4.Distance(a.Bruma, b.Bruma) + Vector4.Distance(a.Suelo, b.Suelo) + Mathf.Abs(a.Hasta - b.Hasta) / 100f + Mathf.Abs(a.Intensidad - b.Intensidad);
                    if (d < 0.08f) return $"{vistos[i].Item1} se ve igual que {vistos[k].Item1}";
                }
            return null;
        }
    }
}
