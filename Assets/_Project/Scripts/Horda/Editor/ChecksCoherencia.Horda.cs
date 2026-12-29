using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Horda;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // HOR-*: supervivencia por olas con los soldados y las clases de la campana.
    public static partial class ChecksCoherencia
    {
        const string HorRecord = "sp_horda_prueba";

        static HordaDirector HorMontar(string mapa = "SC_Bandera_Cantera")
        {
            var escena = EditorSceneManager.OpenScene(UnityEditor.EditorBuildSettings.scenes.First(s => s.path.EndsWith("/" + mapa + ".unity")).path, OpenSceneMode.Single);
            ActorRegistry.Invalidate();
            HordaActiva.Elegir(mapa);
            var d = HordaActiva.Montar(escena, 5);
            d.Record = HorRecord;
            foreach (var s in ActorRegistry.All.ToArray()) if (s != null) s.Bootstrap();
            d.PrepararHorda();
            return d;
        }

        static void HorCerrar(HordaDirector d)
        {
            if (d != null) { d.Liberar(); RecordDeOlas.Borrar(d.gameObject.scene.name, HorRecord); }
            HordaActiva.Elegir(null);
            Dificultad.SoltarModoDeDominio();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Clear();
        }

        static List<Soldier> HorPropios() => ActorRegistry.All.Where(s => s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health.IsAlive).ToList();

        // En cooperativo el invitado copia la partida: mismas olas, mismos avisos, y ve cuantos faltan sin tener la cola.
        [Coherencia("HOR-RED-01")]
        static List<string> HorRed()
        {
            var f = new List<string>();
            var a = new PartidaDeHorda(4); var b = new PartidaDeHorda(4);
            int empezadas = 0, superadas = 0, terminadas = 0;
            b.Empezo += o => empezadas = o; b.Supero += (o, p) => superadas = o; b.Termino += () => terminadas++;
            void Copiar()
            {
                var datos = Volcar(a.Escribir);
                using var r = new System.IO.BinaryReader(new System.IO.MemoryStream(datos));
                b.Leer(r);
                if (r.BaseStream.Position != datos.Length) f.Add("sobran bytes");
                if (b.Ola != a.Ola || b.Fase != a.Fase || b.Faltan != a.Faltan || b.Bajas != a.Bajas) f.Add($"copia distinta: ola {b.Ola} de {a.Ola}, faltan {b.Faltan} de {a.Faltan}");
            }
            a.LlamarYa(); int vivos = 0;
            for (int i = 0; i < 40; i++) if (a.Tick(0.2f, vivos, 3, false).HasValue) vivos++;
            Copiar();
            if (empezadas != 1 || b.Faltan == 0) f.Add($"no se entero de la ola: {empezadas}, faltan {b.Faltan}");
            for (int i = 0; i < 4000 && a.Superadas == 0; i++) { if (a.Tick(0.2f, vivos, 3, false).HasValue) vivos++; else if (vivos > 0) { vivos--; a.AnotarBaja(); } }
            Copiar(); Copiar();
            if (superadas != 1) f.Add("no se entero de que se supero");
            for (int i = 0; i < 30; i++) a.Tick(0.2f, 0, 0, false);
            Copiar(); Copiar();
            if (terminadas != 1) f.Add($"el final le llego {terminadas} veces");
            return f;
        }

        // El Anzuelo arrastra y el Zancudo salta: la presa no camina ni tira, un companero la suelta pegandoles, y solo tambien se termina.
        [Coherencia("HOR-AGARRE-01")]
        static List<string> HorAgarre()
        {
            var f = new List<string>();
            HordaDirector d = null;
            try
            {
                d = HorMontar();
                var yo = HorPropios()[0];
                foreach (var otro in HorPropios()) if (otro != yo) otro.gameObject.SetActive(false);
                foreach (var especie in new[] { EspecieDeInfectado.Anzuelo, EspecieDeInfectado.Zancudo })
                {
                    yo.Health.Initialize(yo.Id, 5000);
                    float lejos = especie == EspecieDeInfectado.Anzuelo ? 9f : 7f;
                    Vector3? sitio = null;
                    for (int a = 0; a < 360 && sitio == null; a += 15)
                    {
                        var p = yo.transform.position + Quaternion.Euler(0f, a, 0f) * Vector3.forward * lejos;
                        if (UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 1f, UnityEngine.AI.NavMesh.AllAreas) && SP.Enemigos.KitDeEnemigo.LineaLibre(h.position + Vector3.up * 1.4f, yo.transform.position)) sitio = h.position;
                    }
                    if (sitio == null || !d.Aparecer(especie, sitio.Value)) { f.Add(especie + ": no nace"); continue; }
                    var z = ActorRegistry.All.Select(s => s != null ? s.GetComponent<EnemigoInfectado>() : null).Last(x => x != null && x.Especie == especie);
                    EnemigoInfectado aviso = null; z.AlAgarrar = (q, p) => aviso = q;
                    void Correr(float s, System.Func<bool> hasta) { for (float t = 0f; t < s && !hasta(); t += 0.05f) { z.Tick(0.05f); Physics.SyncTransforms(); } }
                    Correr(8f, () => z.Presa != null);
                    if (z.Presa != yo || aviso != z) { f.Add($"{especie}: en 8 s no agarra (a {Vector3.Distance(z.transform.position, yo.transform.position):0.0} m)"); z.Soldado.Health.TakeDamage(9999, yo.Id); z.Tick(0.05f); continue; }
                    if (yo.Motor.MoveSpeed != 0f || yo.Weapon.TryFire(yo.transform.position + Vector3.up, Vector3.forward)) f.Add(especie + ": la presa camina o tira");
                    float antes = Vector3.Distance(z.transform.position, yo.transform.position); int vida = yo.Health.Current;
                    Correr(1.5f, () => false);
                    if (especie == EspecieDeInfectado.Anzuelo && Vector3.Distance(z.transform.position, yo.transform.position) > antes - 1.5f) f.Add("el Anzuelo no arrastra");
                    if (yo.Health.Current >= vida) f.Add(especie + ": no lastima");
                    z.Soldado.Health.TakeDamage(EnemigoInfectado.DanoParaSoltar + 5, -1); z.Tick(0.05f);
                    if (z.Presa != null || yo.Motor.MoveSpeed <= 0f || yo.Weapon.Trabada) f.Add(especie + ": pegandole no la suelta");
                    z.Agarrar(yo); Correr(EnemigoInfectado.SegundosDeAgarre + 1f, () => z.Presa == null);
                    if (z.Presa != null) f.Add(especie + ": estando solo no te suelta nunca");
                    z.Agarrar(yo); z.Soldado.Health.TakeDamage(9999, yo.Id); z.Tick(0.05f);
                    if (yo.Motor.MoveSpeed <= 0f || yo.Weapon.Trabada) f.Add(especie + ": muerto, sigue agarrando");
                }
                // Mareas: cada cinco olas cambia lo que trae.
                var azar = new System.Random(2);
                int Campaneros(Marea m) => PartidaDeHorda.Tanda(12, 3, azar, m).Count(e => e == EspecieDeInfectado.Campanero);
                if (Campaneros(Marea.Campaneros) <= Campaneros(Marea.Ninguna)) f.Add("la marea de campaneros trae los mismos");
                if (CatalogoDeInfectados.VidaEnLaOla(EspecieDeInfectado.Salado, 12, 3, Marea.Salmuera) <= CatalogoDeInfectados.VidaEnLaOla(EspecieDeInfectado.Salado, 12, 3)) f.Add("la salmuera no los endurece");
                for (int ola = 6; ola <= 25; ola++) if (HordaDirector.NombreDe(d.Partida.MareaDe(ola)).Length == 0) f.Add("ola " + ola + " sin marea");
            }
            finally { HorCerrar(d); }
            return f;
        }

        // Las reglas solas: crecen, traen lo nuevo cuando corresponde, no se cuelgan y terminan cuando no queda nadie.
        [Coherencia("HOR-REGLAS-01")]
        static List<string> HorReglas()
        {
            var f = new List<string>();
            var azar = new System.Random(3);
            for (int ola = 1; ola <= 20; ola++)
            {
                var t = PartidaDeHorda.Tanda(ola, 3, azar);
                foreach (var e in t) if (CatalogoDeInfectados.De(e).DesdeOla > ola) f.Add($"ola {ola}: sale {e} antes de tiempo");
                if (ola > 1 && t.Count <= PartidaDeHorda.Tanda(ola - 1, 3, azar).Count - 1) f.Add($"ola {ola}: trae menos que la anterior");
                if (t.Contains(EspecieDeInfectado.Coloso) != (ola % 5 == 0)) f.Add($"ola {ola}: coloso {t.Contains(EspecieDeInfectado.Coloso)}");
            }
            var p = new PartidaDeHorda(1);
            int superadas = 0, premio = 0, salieron = 0, maximo = 0, vivos = 0; bool termino = false;
            p.Supero += (o, x) => { superadas = o; premio += x; };
            p.Termino += () => termino = true;
            for (int i = 0; i < 20000 && superadas < 6; i++)
            {
                if (p.Tick(0.1f, vivos, 3, false).HasValue) { vivos++; salieron++; }
                maximo = Mathf.Max(maximo, vivos);
                if (i % 4 == 0 && vivos > 0) vivos--;
            }
            if (superadas != 6 || premio != Enumerable.Range(1, 6).Sum(PartidaDeHorda.Premio)) f.Add($"6 olas: superadas {superadas}, premio {premio}");
            if (maximo > PartidaDeHorda.TopeDeVivos) f.Add($"{maximo} vivos a la vez");
            // Rezagado: queda uno que no llega nunca.
            p.LlamarYa();
            int antes = superadas; vivos = 0;
            for (int i = 0; i < 4000 && superadas == antes; i++) { if (p.Tick(0.1f, vivos, 3, false).HasValue) vivos++; if (vivos > 1) vivos--; }
            if (superadas == antes) f.Add("un rezagado cuelga la ola");
            for (int i = 0; i < 10; i++) p.Tick(0.1f, 0, 0, true);
            if (termino) f.Add("termina con refuerzos en camino");
            for (int i = 0; i < 30; i++) p.Tick(0.1f, 0, 0, false);
            if (!termino || p.Fase != FaseDeHorda.Terminada) f.Add("sin nadie en pie, no termina");
            return f;
        }

        // En los cuatro mapas: la escuadra es la de la campana, los infectados son soldados enemigos y encuentran por donde llegar.
        [Coherencia("HOR-MAPAS-01")]
        static List<string> HorMapas()
        {
            var f = new List<string>();
            foreach (var mapa in HordaActiva.Mapas)
            {
                HordaDirector d = null;
                try
                {
                    d = HorMontar(mapa);
                    var propios = HorPropios();
                    if (propios.Count < 3) { f.Add($"{mapa}: {propios.Count} propios"); continue; }
                    if (Object.FindObjectsByType<DominioDirector>(FindObjectsSortMode.None).Any(x => x != d && x.enabled)) f.Add($"{mapa}: la partida de puestos sigue encendida");
                    int bien = 0;
                    for (int i = 0; i < 20; i++) if (d.Sitio(out var p)) { bien++; if (Vector3.Distance(p, propios[0].transform.position) < HordaDirector.SeguridadAlAparecer - 1f && propios.Any(s => Vector3.Distance(p, s.transform.position) < HordaDirector.SeguridadAlAparecer - 0.5f)) f.Add($"{mapa}: aparece encima del equipo"); }
                    if (bien < 18) f.Add($"{mapa}: solo {bien} de 20 apariciones con camino");
                    foreach (var e in CatalogoDeInfectados.Todas)
                    {
                        if (!d.Aparecer(e.Especie)) { f.Add($"{mapa}: no nace {e.Nombre}"); continue; }
                        var i = ActorRegistry.All.Select(s => s != null ? s.GetComponent<EnemigoInfectado>() : null).Last(x => x != null && x.Especie == e.Especie);
                        if (i.Soldado.Team != TeamId.Enemy || !i.Montado || i.Soldado.Health.MaxHealth < e.Vida) f.Add($"{mapa}/{e.Nombre}: equipo {i.Soldado.Team}, montado {i.Montado}, vida {i.Soldado.Health.MaxHealth}");
                    }
                }
                finally { HorCerrar(d); }
            }
            return f;
        }

        // Un infectado camina hasta un soldado, avisa y le pega; el que se corre lo esquiva.
        [Coherencia("HOR-ATAQUE-01")]
        static List<string> HorAtaque()
        {
            var f = new List<string>();
            HordaDirector d = null;
            try
            {
                d = HorMontar();
                var yo = HorPropios()[0];
                foreach (var otro in HorPropios()) if (otro != yo) otro.gameObject.SetActive(false);
                if (!d.Sitio(out var lejos) || !d.Aparecer(EspecieDeInfectado.Salado, lejos)) { f.Add("no nace"); return f; }
                var z = ActorRegistry.All.Select(s => s != null ? s.GetComponent<EnemigoInfectado>() : null).First(x => x != null);
                float antes = Vector3.Distance(z.transform.position, yo.transform.position);
                int vida = yo.Health.Current; float t = 0f;
                while (t < 40f && yo.Health.Current == vida) { z.Tick(0.05f); Physics.SyncTransforms(); t += 0.05f; }
                if (yo.Health.Current == vida) { f.Add($"en 40 s no le pega: de {antes:0} a {Vector3.Distance(z.transform.position, yo.transform.position):0.0} m"); return f; }
                if (z.AnticipacionDelUltimoAtaque < 0.79f) f.Add($"pega con {z.AnticipacionDelUltimoAtaque:0.00} s de aviso");
                // La segunda: en cuanto levanta el brazo, se aparta.
                vida = yo.Health.Current; t = 0f;
                while (t < 5f && !z.Avisando) { z.Tick(0.05f); t += 0.05f; }
                yo.transform.position += (yo.transform.position - z.transform.position).normalized * 3f; Physics.SyncTransforms();
                for (int i = 0; i < 18; i++) z.Tick(0.05f);
                if (yo.Health.Current != vida) f.Add("correrse no lo esquiva");
                // Paga y cuenta como baja; el odre lastima al que tiene al lado.
                int creditos = d.Economia.Creditos(TeamId.Player);
                z.Soldado.Health.TakeDamage(9999, yo.Id); z.Tick(0.05f);
                if (d.Partida.Bajas != 1 || d.Economia.Creditos(TeamId.Player) - creditos != z.Ficha.Paga) f.Add($"bajas {d.Partida.Bajas}, pago {d.Economia.Creditos(TeamId.Player) - creditos}");
                d.Aparecer(EspecieDeInfectado.Odre, yo.transform.position + yo.transform.forward * 2f);
                var o = ActorRegistry.All.Select(s => s != null ? s.GetComponent<EnemigoInfectado>() : null).Last(x => x != null && x.Especie == EspecieDeInfectado.Odre);
                vida = yo.Health.Current;
                o.Soldado.Health.TakeDamage(9999, yo.Id); o.Tick(0.05f);
                if (yo.Health.Current >= vida) f.Add("el odre no revienta");
            }
            finally { HorCerrar(d); }
            return f;
        }

        // Se recluta entre olas, el caido espera 10 s y sin nadie en pie se pierde (no llega el relevo gratis de Dominio).
        [Coherencia("HOR-ESCUADRA-01")]
        static List<string> HorEscuadra()
        {
            var f = new List<string>();
            HordaDirector d = null;
            try
            {
                d = HorMontar();
                d.Desplegar();
                int antes = HorPropios().Count;
                var r = d.Tienda.Comprar(TeamId.Player, TipoDeCompra.Fusilero);
                for (int i = 0; i < 200 && HorPropios().Count == antes; i++) d.TickHorda(0.1f);
                if (r != ResultadoDeCompra.Ok || HorPropios().Count != antes + 1) f.Add($"reclutar: {r}, de {antes} a {HorPropios().Count}");
                var caido = HorPropios().Last();
                caido.Health.TakeDamage(9999, -1);
                for (int i = 0; i < 80; i++) d.TickHorda(0.1f);
                if (caido == null || !SP.Player.Reanimacion.EstaCaido(caido)) f.Add("a los 8 s ya no se lo puede levantar");
                for (int i = 0; i < 40; i++) d.TickHorda(0.1f);
                if (caido != null && SP.Player.Reanimacion.EstaCaido(caido)) f.Add("a los 12 s sigue caido");
                foreach (var s in HorPropios()) s.Health.TakeDamage(99999, -1);
                for (int i = 0; i < 120 && d.Partida.Fase != FaseDeHorda.Terminada; i++) d.TickHorda(0.1f);
                if (d.Partida.Fase != FaseDeHorda.Terminada) f.Add("sin nadie en pie, sigue");
            }
            finally { HorCerrar(d); }
            return f;
        }

        // El menu de olas entra en pantalla, sin botones encimados, y los cuatro mapas nuevos estan en el ejecutable.
        [Coherencia("HOR-MENU-01")]
        static List<string> HorMenu()
        {
            var f = new List<string>();
            var (_, lienzo, _) = MenuArmado();
            var panel = MenuDeOlas.Abrir(lienzo, lienzo.Find("PlayButton").GetComponent<UnityEngine.UI.Button>());
            var cajas = panel.GetComponentsInChildren<UnityEngine.UI.Button>(true).Select(b => { var r = (RectTransform)b.transform; return (b.name, r: new Rect(r.anchoredPosition - r.sizeDelta * 0.5f, r.sizeDelta)); }).ToList();
            if (cajas.Count != HordaActiva.Mapas.Length + MenuDeOlas.Arenas.Length + 1) f.Add($"{cajas.Count} botones");
            for (int i = 0; i < cajas.Count; i++)
            {
                var r = cajas[i].r;
                if (r.xMin < -480f || r.xMax > 480f || r.yMin < -270f || r.yMax > 270f) f.Add(cajas[i].name + " se sale de 960x540");
                for (int j = i + 1; j < cajas.Count; j++) if (r.Overlaps(cajas[j].r)) f.Add($"{cajas[i].name} se superpone con {cajas[j].name}");
            }
            foreach (var m in HordaActiva.Mapas) if (!UnityEditor.EditorBuildSettings.scenes.Any(s => s.enabled && s.path.EndsWith("/" + m + ".unity"))) f.Add(m + " no esta en el ejecutable");
            return f;
        }
    }
}
