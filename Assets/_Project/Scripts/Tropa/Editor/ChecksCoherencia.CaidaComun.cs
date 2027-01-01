using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Interaction;
using SP.Mision;
using SP.Player;
using SP.Red;
using SP.Tropa;
using SP.Zombis;

namespace SP.EditorTools
{
    // UNI-CAIDA-05 en adelante: la regla de caidos de los modos donde no se recluta (CaidasDeCampana) y que ninguno se salga de ella.
    // Jugada en cada modo: ChecksCoherencia.CaidaEnPlay.
    public static partial class ChecksCoherencia
    {
        static Soldier CaiSoldado(TeamId bando, Vector3 donde, ClaseDeTropa clase = ClaseDeTropa.Fusilero)
        {
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_" + (bando == TeamId.Player ? "Ally" : "Enemy") + ".prefab"),
                Nombre = $"Cai_{bando}_{ActorRegistry.All.Count}", Bando = bando, Clase = clase, Vida = 100, Punto = donde, Rumbo = Quaternion.identity,
            });
            s.transform.position = donde + Vector3.up * SoldierMotor.PivoteSobrePiso;
            return s;
        }

        // Escena vacia, sin director: lo que le pasa a cualquier modo que no lleve su propia cuenta.
        static List<string> CaiSinDirector(Action<List<string>> prueba)
        {
            var f = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Sesion.Reiniciar(); ActorRegistry.Clear(); CaidasDeCampana.Reiniciar(); EstadoDePartida.Reiniciar();
            try { prueba(f); }
            finally { CaidasDeCampana.Reiniciar(); EstadoDePartida.Reiniciar(); Sesion.Reiniciar(); ActorRegistry.Clear(); }
            return f;
        }

        static void CaiCorrer(float segundos) { for (float t = 0f; t < segundos - 0.001f; t += 0.1f) CaidasDeCampana.Tick(0.1f); }

        static IEnumerable<string> CaiCodigo() => Directory.GetFiles("Assets/_Project/Scripts", "*.cs", SearchOption.AllDirectories)
            .Select(r => r.Replace('\\', '/')).Where(r => !r.Contains("/Editor/"));

        // Un solo tiempo, un solo lugar que mata y ningun modo afuera: lo que no es Dominio ni RTS lo avanza WorldSimulationDriver, y toda escena
        // jugable con mando lo tiene.
        [Coherencia("UNI-CAIDA-05 ningun modo cuenta los caidos por su lado ni con otro tiempo")]
        static List<string> CaiUnaSolaRegla()
        {
            var f = new List<string>();
            if (ReglasDeCaida.SegundosCaido != 10f) f.Add($"la regla dice {ReglasDeCaida.SegundosCaido} s");
            if (SupervivienteZombi.SegundosDeDesangre != ReglasDeCaida.SegundosCaido) f.Add($"las olas clasicas dicen {SupervivienteZombi.SegundosDeDesangre} s");
            // Quien puede escribir cada cosa. Uno nuevo tiene que usar la regla comun o anotarse aca con su motivo.
            var permitidos = new Dictionary<string, string[]>
            {
                ["new CaidasDeTropa("] = new[] { "Tropa/CaidasDeCampana.cs", "Dominio/DominioDirector.cs", "Rts/RtsDirector.cs" },
                ["MorirDeVerdad()"] = new[] { "Tropa/CaidasDeTropa.cs", "Tropa/CaidasDeCampana.cs" /* partida cargada */, "Red/Campana/CoopDeCampana.Invitado.cs" /* lo dice el anfitrion */, "Combat/Health.cs" },
                ["PermitirAuxilio()"] = new[] { "Tropa/CaidasDeCampana.cs", "Zombis/Escuadra/SupervivienteZombi.Soldado.cs" /* rescate y punto de control */, "Combat/Health.cs" },
                ["Estabilizado = true"] = new[] { "Campana/DirectorDeMision.cs" /* heridos a los que hay que ir a buscar */, "Tutorial/TutorialManagerPasosRadial.cs" /* paso de reanimar */ },
                ["RestoDeCaida ="] = new[] { "Tropa/CaidasDeTropa.cs", "Tropa/CaidasDeCampana.cs", "Actors/Soldier.cs", "Red/Campana/CoopDeCampana.Invitado.cs", "Zombis/Escuadra/SupervivienteZombi.Soldado.cs" },
                ["SegundosCaido ="] = new[] { "Tropa/CaidasDeTropa.cs", "Zombis/SupervivienteZombi.cs" /* prototipo: se levanta solo */ },
            };
            var usados = new HashSet<string>();
            foreach (var ruta in CaiCodigo())
            {
                string texto = null;
                foreach (var p in permitidos)
                {
                    texto ??= File.ReadAllText(ruta);
                    if (!texto.Contains(p.Key)) continue;
                    if (p.Value.Any(x => ruta.EndsWith("/" + x, StringComparison.Ordinal))) usados.Add(p.Key + ruta.Substring("Assets/_Project/Scripts".Length));
                    else f.Add($"{ruta} usa \"{p.Key}\"");
                }
            }
            foreach (var p in permitidos) foreach (var x in p.Value) if (!usados.Contains(p.Key + "/" + x)) f.Add($"la lista permite \"{p.Key}\" en {x} y ya no lo usa: sacarlo");
            // Toda escena del juego con mando de soldado simula con el paso comun (Sal Negra trae los sistemas en un prefab: SAL-SISTEMAS-01).
            string Ruta(string script) => CaiCodigo().First(r => r.EndsWith("/" + script, StringComparison.Ordinal));
            string mando = Ruta("PlayerInputDriver.cs"), paso = Ruta("WorldSimulationDriver.cs");
            int miradas = 0;
            foreach (var e in EditorBuildSettings.scenes.Where(x => x.enabled))
            {
                var usa = AssetDatabase.GetDependencies(e.path, true);   // hay escenas en binario: no se pueden leer como texto
                if (!usa.Contains(mando)) continue;
                miradas++;
                if (!usa.Contains(paso)) f.Add($"{e.path}: se maneja un soldado y no corre WorldSimulationDriver: sus caidos no mueren nunca");
            }
            if (miradas < 8) f.Add($"solo {miradas} escenas con mando: la prueba no mira lo que cree");
            return f;
        }

        [Coherencia("UNI-CAIDA-06 sin director, el paso comun da 10 s y despues la muerte, a los dos bandos")]
        static List<string> CaiPasoComun() => CaiSinDirector(f =>
        {
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                var testigo = CaiSoldado(bando, new Vector3(bando == TeamId.Player ? 0f : 400f, 0f, 0f));
                var a = CaiSoldado(bando, testigo.transform.position + Vector3.right * 60f); var b = CaiSoldado(bando, testigo.transform.position + Vector3.right * 90f);
                int avisos = 0; Action<Soldier> oye = s => { if (s == b) avisos++; };
                CaidasDeTropa.AlguienMurioDeVerdad += oye;
                try
                {
                    a.Health.TakeDamage(100000, -1); b.Health.TakeDamage(100000, -1);
                    for (int i = 0; i < 95; i++) WorldSimulationDriver.Step(0.1f);   // el paso de verdad: si alguien lo saca de ahi, esto falla
                    if (!Reanimacion.EstaCaido(a) || !Reanimacion.EstaCaido(b)) { f.Add($"{bando}: a los 9,5 s ya no se lo puede levantar"); continue; }
                    if (!Reanimacion.Ejecutar(a)) f.Add($"{bando}: a los 9,5 s no se levanta");
                    for (int i = 0; i < 10; i++) WorldSimulationDriver.Step(0.1f);
                    if (!a.Health.IsAlive || a.RestoDeCaida >= 0f) f.Add($"{bando}: el levantado sigue con el reloj");
                    if (!b.Health.MuerteDefinitiva || Reanimacion.Ejecutar(b)) f.Add($"{bando}: a los 10,5 s sigue auxiliable");
                    if (avisos != 1) f.Add($"{bando}: {avisos} avisos de la muerte");
                    if (!ActorRegistry.All.Contains(b)) f.Add($"{bando}: el muerto salio del registro (los conteos de la mision lo nombran)");
                }
                finally { CaidasDeTropa.AlguienMurioDeVerdad -= oye; }
            }
        });

        // Mientras lo levantan el reloj espera; el herido que puso la mision no se desangra hasta que lo levantan una vez.
        [Coherencia("UNI-CAIDA-07 auxilio en curso y heridos de la mision")]
        static List<string> CaiEstabilizado() => CaiSinDirector(f =>
        {
            var medico = CaiSoldado(TeamId.Player, Vector3.zero); var a = CaiSoldado(TeamId.Player, Vector3.right); var herido = CaiSoldado(TeamId.Player, Vector3.right * 40f);
            a.Health.TakeDamage(100000, -1); CaiCorrer(9f);
            for (int i = 0; i < 30; i++) { AccionesEnCurso.Reportar(medico, AccionesEnCurso.VerboDeRevivir, a.transform.position, 0.5f, 1f, a.transform); CaidasDeCampana.Tick(0.1f); }
            if (!Reanimacion.EstaCaido(a)) f.Add("murio mientras lo levantaban");
            AccionesEnCurso.Terminar(medico); CaiCorrer(2f);
            if (!a.Health.MuerteDefinitiva) f.Add("dejaron de auxiliarlo y el reloj no siguio");
            herido.Health.AplicarDanoDeGuion(1000); herido.Estabilizado = true;
            // Una cuenta de otra partida, que nadie avanza, le puso su reloj primero: igual tiene que correr el de aca.
            var ajeno = CaiSoldado(TeamId.Player, Vector3.right * 80f);
            ajeno.Health.TakeDamage(100000, -1); new CaidasDeTropa().Caer(ajeno);
            CaiCorrer(60f);
            if (!ajeno.Health.MuerteDefinitiva) f.Add("con un reloj ajeno puesto no muere nunca");
            // Y con la cuenta ajena escuchando las muertes (un director sin dar de baja): levantado y caido en el mismo instante, son otros 10 s.
            var otra = CaiSoldado(TeamId.Player, Vector3.right * 120f); var intrusa = new CaidasDeTropa();
            using (EventBus.Instance.Subscribe<EntityDiedEvent>(e => intrusa.Caer(ActorRegistry.FindById(e.ActorId))))
            {
                otra.Health.TakeDamage(100000, -1); CaiCorrer(9f);
                Reanimacion.Ejecutar(otra); otra.Health.TakeDamage(100000, -1); CaiCorrer(9.5f);
                if (!Reanimacion.EstaCaido(otra)) f.Add("la segunda caida hereda el reloj de la primera");
                CaiCorrer(0.8f);
                if (!otra.Health.MuerteDefinitiva) f.Add("la segunda caida no termina a los 10 s");
            }
            if (!Reanimacion.EstaCaido(herido)) f.Add("el herido de la mision se murio esperando al equipo");
            Reanimacion.Ejecutar(herido); CaiCorrer(0.2f);
            herido.Health.TakeDamage(100000, -1); CaiCorrer(10.3f);
            if (!herido.Health.MuerteDefinitiva) f.Add("levantado y vuelto a caer, no corre su reloj");
        });

        [Coherencia("UNI-CAIDA-08 sin nadie auxiliable se pierde aunque haya calma, y la calma solo levanta a los auxiliables")]
        static List<string> CaiDerrota() => CaiSinDirector(f =>
        {
            var a = CaiSoldado(TeamId.Player, Vector3.zero); var b = CaiSoldado(TeamId.Player, Vector3.right * 5f);
            a.Health.TakeDamage(100000, -1); CaiCorrer(10.3f);
            b.Health.TakeDamage(100000, -1);
            for (int i = 0; i < 60 && !b.Health.IsAlive; i++) { CaidasDeCampana.Tick(0.1f); EstadoDePartida.Tick(0.1f); }
            if (!b.Health.IsAlive || EstadoDePartida.Perdio) f.Add("en calma no se recupera el que todavia se podia levantar");
            if (a.Health.IsAlive) f.Add("la calma levanto a un muerto de verdad");
            b.Health.TakeDamage(100000, -1); CaiCorrer(10.3f);
            for (int i = 0; i < 30; i++) EstadoDePartida.Tick(0.1f);
            if (!EstadoDePartida.Perdio) f.Add("toda la escuadra muerta y la partida sigue");
        });

        [Coherencia("UNI-CAIDA-09 si muere el ultimo con un oficio, lo hace otro: la mision no queda sin salida")]
        static List<string> CaiOficio() => CaiSinDirector(f =>
        {
            var asalto = CaiSoldado(TeamId.Player, Vector3.zero, ClaseDeTropa.Asalto); var otro = CaiSoldado(TeamId.Player, Vector3.right * 3f, ClaseDeTropa.Medico);
            if (asalto.Role != RoleType.Assault || otro.Role == RoleType.Assault) { f.Add("los roles del catalogo cambiaron"); return; }
            if (!RolRequerido.Cumple(asalto, RoleType.Assault) || RolRequerido.Cumple(otro, RoleType.Assault)) f.Add("con el asalto en pie tiene que hacerlo el");
            asalto.Health.TakeDamage(100000, -1); CaiCorrer(5f);
            if (RolRequerido.Cumple(otro, RoleType.Assault)) f.Add("caido y auxiliable: todavia le toca a el");
            CaiCorrer(5.5f);
            if (!RolRequerido.Cumple(otro, RoleType.Assault)) f.Add("murio el asalto y nadie puede poner la carga");
            if (RolRequerido.Cumple(otro, RoleType.Flanker)) f.Add("un oficio que nadie tuvo no queda vacante");
            var carga = new GameObject("Carga").AddComponent<SP.Operacion.CargaExplosiva>();
            if (!carga.PuedeOperar(otro)) f.Add("la carga explosiva no lo acepta");
        });

        // Cargar una partida no resucita a nadie ni le regala los 10 s.
        [Coherencia("UNI-CAIDA-10 la partida guardada recuerda al muerto y lo que le quedaba al caido")]
        static List<string> CaiGuardado() => CaiSinDirector(f =>
        {
            var muerto = CaiSoldado(TeamId.Player, Vector3.zero); var caido = CaiSoldado(TeamId.Player, Vector3.right * 5f); CaiSoldado(TeamId.Player, Vector3.right * 10f);
            muerto.name = "CaiMuerto"; caido.name = "CaiCaido";
            muerto.Health.TakeDamage(100000, -1); CaiCorrer(10.3f);
            caido.Health.TakeDamage(100000, -1); CaiCorrer(6f);
            var foto = JsonUtility.FromJson<EstadoDeSesion>(JsonUtility.ToJson(new GameObject("Registro").AddComponent<SesionLog>().Capturar()));
            var fm = foto.soldados.First(s => s.nombre == "CaiMuerto"); var fc = foto.soldados.First(s => s.nombre == "CaiCaido");
            if (fm.vivo || fm.caida >= 0f) f.Add($"la foto no dice que murio ({fm.caida})");
            if (fc.vivo || Mathf.Abs(fc.caida - 4f) > 0.3f) f.Add($"al caido le quedaban 4 s y la foto dice {fc.caida:0.0}");
            muerto.Health.Initialize(muerto.Id, 100); caido.Health.Initialize(caido.Id, 100); CaiCorrer(0.2f);
            foreach (var (s, x) in new[] { (muerto, fm), (caido, fc) }) { s.Health.RestaurarVida(0); CaidasDeCampana.Restaurar(s, x.caida); }
            if (!muerto.Health.MuerteDefinitiva) f.Add("al cargar, el muerto se puede levantar");
            CaiCorrer(3.5f);
            if (!Reanimacion.EstaCaido(caido)) f.Add("al cargar, el caido pierde tiempo");
            CaiCorrer(1f);
            if (!caido.Health.MuerteDefinitiva) f.Add("al cargar, el caido gana tiempo");
        });

        // Cooperativo: el reloj lo lleva el anfitrion; el invitado ve la misma cuenta y el mismo aviso, y no decide.
        [Coherencia("UNI-CAIDA-RED-01 el invitado ve la cuenta y la muerte del anfitrion")]
        static List<string> CaiRed()
        {
            var f = new List<string>();
            var m = ArmarMesa();
            int nAliado;
            var restos = new List<int>();
            try
            {
                nAliado = CoopDeCampana.NumeroDe(m.Aliado);
                m.Aliado.Health.TakeDamage(100000, -1);
                for (int i = 0; i < 104; i++) { m.Modo.Caidas.Tick(0.1f); m.Correr(0.1f); }
                if (!m.Aliado.Health.MuerteDefinitiva) f.Add("el anfitrion no lo dio por muerto");
                m.Correr(0.5f);
            }
            catch { LevantarMesa(m.Coop, m.Modo); throw; }
            var grabado = m.Grabado; var sala = m.Sala; m.Coop.Desarmar(); ModoEnRed.Quitar(m.Modo); m.Modo.Liberar();
            PlayerInputDriver.ReiniciarActivo(); PlayerBrain.ReiniciarActivo();

            var otro = DomEscenario();
            ActorRegistry.Clear(); SP.Vehicles.Vehicle.Todos.Clear();
            Sesion.Abrir(sala[1]);
            ModoEnRed.Registrar(otro);
            var servicios = new GameObject("Servicios");
            var cerebro = servicios.AddComponent<PlayerBrain>(); cerebro.Registrar();
            var mandos = servicios.AddComponent<PlayerInputDriver>(); mandos.Brain = cerebro; mandos.Registrar();
            var coop = CoopDeCampana.Armar(sala[1]);
            int avisos = 0; Action<Soldier> oye = s => { if (s == CoopDeCampana.SoldadoDe(nAliado)) avisos++; };
            CaidasDeTropa.AlguienMurioDeVerdad += oye;
            CaidasDeCampana.Reiniciar();
            try
            {
                foreach (var (foto, d) in grabado) if (!foto && d[0] == (byte)CoopDeCampana.E.Escena) { sala[1].AlRecibirEvento(d); break; }
                coop.AbrirEscena(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                foreach (var (foto, d) in grabado)
                {
                    if (foto) sala[1].AlRecibirEstado(d, 1); else if (d[0] != (byte)CoopDeCampana.E.Escena) sala[1].AlRecibirEvento(d);
                    CaidasDeCampana.Tick(5f);   // su maquina no cuenta: si contara, moriria antes
                    var s = CoopDeCampana.SoldadoDe(nAliado);
                    if (s == null || s.Health.IsAlive) continue;
                    if (s.Health.MuerteDefinitiva) break;
                    int r = Mathf.CeilToInt(s.RestoDeCaida);
                    if (restos.Count == 0 || restos[restos.Count - 1] != r) restos.Add(r);
                }
                if (restos.Count < 9 || restos[0] != 10 || !restos.SequenceEqual(restos.OrderByDescending(x => x))) f.Add("la cuenta que ve el invitado: " + string.Join(" ", restos));
                var visto = CoopDeCampana.SoldadoDe(nAliado);
                if (visto == null || !visto.Health.MuerteDefinitiva) f.Add("el invitado no lo ve muerto de verdad");
                if (avisos != 1) f.Add($"el invitado avisa la muerte {avisos} veces");
            }
            finally { CaidasDeTropa.AlguienMurioDeVerdad -= oye; LevantarMesa(coop, otro); }
            return f;
        }
    }
}
