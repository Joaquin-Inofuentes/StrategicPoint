using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Presentation;
using SP.Red;
using SP.Tropa;
using SP.Zombis;

namespace SP.EditorTools
{
    // SAL-*: Sal Negra con la escuadra y el motor de la campana. La partida entera de cada capitulo se juega en Play con PartidaDeSalNegra.
    public static partial class ChecksCoherencia
    {
        static List<string> SalConCapitulo(System.Action<NivelZombi, List<string>> prueba, int capitulo = 1)
        {
            var f = new List<string>();
            Sesion.Reiniciar(); ActorRegistry.Clear();
            var nivel = (capitulo == 1 ? BuilderZombiNivel1.Armar() : capitulo <= 3 ? BuilderZombiCampana.Armar(capitulo) : capitulo <= 5 ? BuilderZombiLinea.Armar(capitulo) : BuilderZombiFinal.Armar(capitulo)).Nivel;
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            bool reservas = WeaponHolder.ReservasActivas;
            try
            {
                Infectado.ComoSoldados = true;
                nivel.Reparto = (n, i) =>
                {
                    var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
                    {
                        Prefab = aliado, Padre = n.transform, Nombre = "Soldado_" + (i + 1) + "_" + NivelZombi.Nombres[i], Bando = TeamId.Player,
                        Clase = SalNegraDirector.Clases[i], Vida = SupervivienteZombi.VidaMaxima, Punto = n.Salidas[i].position, Rumbo = Quaternion.identity, RadioDeMalla = 1f,
                    });
                    var z = s.gameObject.AddComponent<SupervivienteZombi>();
                    z.Jugador = i; z.Nombre = NivelZombi.Nombres[i];
                    z.Encarnar(s);
                    z.Teletransportar(n.Salidas[i].position);
                    return z;
                };
                nivel.Preparar(7);
                nivel.Director.Activo = false;
                prueba(nivel, f);
            }
            finally
            {
                Infectado.ComoSoldados = false;
                WeaponHolder.ReservasActivas = reservas;
                nivel.Desarmar();
                Infectado.Vivos.Clear();
                Sesion.Reiniciar(); ActorRegistry.Clear();
            }
            return f;
        }

        [Coherencia("SAL-SISTEMAS-01")]
        static List<string> SalSistemas()
        {
            var f = new List<string>();
            var p = Resources.Load<GameObject>(SistemasDeCampana.Ruta);
            if (p == null) return new List<string> { "falta el prefab: correr SP/Campana/Hornear sistemas" };
            void Uno<T>() where T : Component { int n = p.GetComponentsInChildren<T>(true).Length; if (n != 1) f.Add($"{typeof(T).Name}: hay {n}, va 1"); }
            Uno<PlayerInputDriver>(); Uno<PlayerBrain>(); Uno<CameraRig>(); Uno<WorldSimulationDriver>(); Uno<ProjectilePool>(); Uno<GameOutcomeController>(); Uno<PauseController>(); Uno<SP.UI.RosterView>();
            if (p.GetComponentsInChildren<BattleManager>(true).Length > 0) f.Add("trae el BattleManager: ganaria al matar a todos");
            if (p.GetComponentsInChildren<Soldier>(true).Any(s => s.Team == TeamId.Player)) f.Add("trae soldados: la escuadra la pone cada modo");
            if (p.GetComponentsInChildren<Component>(true).Any(c => c == null)) f.Add("tiene componentes perdidos");
            var s2 = p.GetComponent<SistemasDeCampana>();
            if (s2.prefabAliado == null || s2.prefabEnemigo == null) f.Add("sin los prefabs de soldado");
            // Puesto en una escena, el minimapa dibuja: la camara y el marco comparten textura.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var puestos = SistemasDeCampana.Poner(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            var mini = Object.FindAnyObjectByType<SP.UI.MinimapFollow>(FindObjectsInactive.Include);
            var marco = mini != null && mini.MinimapRect != null ? mini.MinimapRect.GetComponent<UnityEngine.UI.RawImage>() : null;
            if (puestos.Minimapa == null || marco == null || marco.texture != puestos.Minimapa || mini.MinimapCamera.targetTexture != puestos.Minimapa) f.Add("el minimapa sale blanco: sin textura");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return f;
        }

        // Los cuatro son soldados de la fabrica, con su clase, y los infectados son rivales que las balas y la mira de siempre encuentran.
        [Coherencia("SAL-ESCUADRA-01")]
        static List<string> SalEscuadra() => SalConCapitulo((n, f) =>
        {
            for (int i = 0; i < 4; i++)
            {
                var s = n.Supervivientes[i];
                if (!s.EsSoldado || s.Salud != s.Cuerpo.Health) { f.Add(s.Nombre + ": no es un soldado"); continue; }
                if (s.Cuerpo.Clase != SalNegraDirector.Clases[i]) f.Add(s.Nombre + ": clase " + s.Cuerpo.Clase);
                if (s.GetComponent<CharacterController>() != null || s.GetComponent<CuerpoDeSuperviviente>() != null) f.Add(s.Nombre + ": arrastra el cuerpo viejo");
                if (ActorRegistry.FindById(s.Cuerpo.Id) != s.Cuerpo) f.Add(s.Nombre + ": no esta en el registro");
            }
            var inf = n.Horda.Aparecer(n.Supervivientes[0].transform.position + Vector3.forward * 6f);
            var a = inf.Anfitrion;
            if (a == null || a.Team != TeamId.Enemy || inf.Id != a.Id) { f.Add("el infectado no es un rival"); return; }
            if (!ActorRegistry.All.Contains(a)) f.Add("el infectado vivo no esta en el registro");
            if (Mathf.Abs(a.transform.position.y - inf.transform.position.y - SoldierMotor.PivoteSobrePiso) > 0.01f) f.Add("el blanco no esta a la altura del pecho");
            inf.Alerta = false;
            inf.Salud.TakeDamage(10, n.Supervivientes[0].Cuerpo.Id);
            if (!inf.Alerta) f.Add("un tiro no lo despierta");
            inf.Salud.TakeDamage(1, n.Supervivientes[0].Cuerpo.Id, true);
            if (inf.Salud.IsAlive) f.Add("un tiro en la cabeza no tumba al infectado comun");
            inf.Retirar();
            if (ActorRegistry.All.Contains(a)) f.Add("el infectado guardado sigue en el registro");
            var c = n.CrearCampanero(n.Supervivientes[0].transform.position + Vector3.forward * 9f);
            c.Salud.TakeDamage(30, n.Supervivientes[0].Cuerpo.Id, true);
            if (!c.Salud.IsAlive) f.Add("un tiro en la cabeza mata de una a un especial");
        });

        // Caer, desangrarse, levantarse por el camino de la campana y morir a los 10 s; el que vuelve en el refugio vuelve entero.
        // Antes media la regla propia (45 s, la segunda vez la mitad, a la tercera muere en el acto) y solo pedia que el reloj bajara. Ahora mide el
        // tiempo: en la primera, la segunda y la tercera caida, a los 9,5 s se lo puede levantar y a los 10,5 s no. El reloj es el comun.
        [Coherencia("SAL-CAIDA-01")]
        static List<string> SalCaida() => SalConCapitulo((n, f) =>
        {
            var s = n.Supervivientes[1];
            void Avanzar(SupervivienteZombi x, float segundos) { for (float t = 0f; t < segundos - 0.001f; t += 0.05f) { CaidasDeCampana.Tick(0.05f); x.Paso(0.05f); } }
            void Tumbar() { s.Salud.TakeDamage(100000, -1); Avanzar(s, 0.05f); }
            CaidasDeCampana.Reiniciar();
            for (int vez = 1; vez <= 3; vez++)
            {
                Tumbar();
                if (s.Estado != EstadoDeSuperviviente.Caido || s.Cuerpo.RestoDeCaida <= 0f) f.Add($"caida {vez}: {s.Estado}, reloj {s.Cuerpo.RestoDeCaida:0.0}");
                float antes = s.Desangre; Avanzar(s, 1f);
                if (s.Desangre >= antes) f.Add("no se desangra");
                antes = s.Desangre; s.Cuerpo.Auxilio = 0.5f; Avanzar(s, 0.1f);
                if (s.Desangre < antes) f.Add("se desangra mientras lo levantan");
                s.Cuerpo.Auxilio = 0f; Avanzar(s, 8.4f);
                if (s.Estado != EstadoDeSuperviviente.Caido) f.Add($"caida {vez}: a los 9,5 s ya esta {s.Estado}");
                if (!Reanimacion.Ejecutar(s.Cuerpo, 0.5f)) f.Add("el auxilio de la campana no lo levanta");
                s.Paso(0.05f);
                if (!s.EnPie || s.Cuerpo.RestoDeCaida >= 0f) f.Add($"levantado {vez}: {s.Estado}");
            }
            Tumbar(); Avanzar(s, 10.5f);
            if (s.Estado != EstadoDeSuperviviente.Muerto || !s.Salud.MuerteDefinitiva || Reanimacion.Ejecutar(s.Cuerpo)) f.Add("a los 10,5 s sin auxilio todavia se lo puede levantar");
            s.Reponer(n.Salidas[1].position, SupervivienteZombi.VidaMaxima);
            if (!s.EnPie || !s.Salud.IsAlive || s.Caidas != 0) f.Add("el rescatado no vuelve entero");
            var otro = n.Supervivientes[2];
            otro.Salud.TakeDamage(100000, -1); otro.Paso(0.05f);
            Avanzar(otro, 8f);   // un companero tarda 4 s: empieza a los 8 y el reloj lo espera
            for (int i = 0; i < 100 && !otro.Salud.IsAlive; i++) { otro.Reanimar(0.05f); Avanzar(otro, 0.05f); }
            otro.Paso(0.05f);
            if (!otro.EnPie) f.Add("un companero no lo levanta");
        });

        // Con un bulto o agarrado no se tira ni se camina; el puesto 0 es siempre el de quien maneja la persona y el elenco vuelve a su orden.
        [Coherencia("SAL-MANDO-01")]
        static List<string> SalMando() => SalConCapitulo((n, f) =>
        {
            var s = n.Supervivientes[0];
            s.Cargando = true; s.Paso(0.05f);
            if (!s.Cuerpo.Weapon.Trabada || s.Cuerpo.Weapon.TryFire(s.transform.position + Vector3.up, Vector3.forward)) f.Add("tira con las manos ocupadas");
            if (s.Cuerpo.Motor.FactorDeBuff >= 1f) f.Add("no va mas despacio con el bulto");
            s.Cargando = false; s.Paso(0.05f);
            if (s.Cuerpo.Weapon.Trabada || s.Cuerpo.Motor.FactorDeBuff != 1f) f.Add("soltado el bulto sigue trabado");
            var z = n.CrearAnzuelo(s.transform.position + Vector3.forward * 8f);
            s.Agarrado(z); s.Paso(0.05f);
            if (s.Cuerpo.Motor.MoveSpeed != 0f) f.Add("agarrado camina");
            s.Soltado(z); s.Paso(0.05f);
            if (s.Cuerpo.Motor.MoveSpeed <= 0f) f.Add("suelto no camina");

            var elias = n.Supervivientes[3];
            n.TomarMando(elias);
            if (n.Supervivientes[0] != elias || elias.Jugador != 0 || s.Jugador != 3 || n.Lider() != elias) f.Add("cambiar de cuerpo no cambia el puesto");
            n.OrdenarElenco();
            for (int i = 0; i < 4; i++) if (n.Supervivientes[i].Nombre != NivelZombi.Nombres[i] || n.Supervivientes[i].Jugador != i) f.Add("el elenco no vuelve a su orden: " + n.Supervivientes[i].Nombre);
        });

        // A pie, como una persona: el recorrido entero de cada capitulo, sin teletransportes. Una cuesta sin marcar es una pared para el motor de campana.
        [Coherencia("SAL-A-PIE-01")]
        static List<string> SalAPie()
        {
            var f = new List<string>();
            for (int cap = 1; cap <= ModoZombi.CantidadDeCapitulos; cap++)
            {
                int capitulo = cap;
                f.AddRange(SalConCapitulo((n, g) =>
                {
                    var rampas = SalNegraDirector.MarcarRampas(n);
                    if ((capitulo == 3 || capitulo == 7) && rampas.Count == 0) g.Add($"capitulo {capitulo}: su rampa no quedo marcada");
                    var s = n.Supervivientes[0].Cuerpo;
                    foreach (var r in rampas)
                    {
                        var eje = r.arriba - r.abajo; eje.y = 0f; float largo = eje.magnitude; eje.Normalize();
                        foreach (var p in n.Arena.GetComponentsInChildren<PuertaZombi>(true)) { p.Poner(true); for (int i = 0; i < 80; i++) p.Paso(0.1f); }
                        s.transform.position = r.abajo - eje * 1.2f + Vector3.up * SoldierMotor.PivoteSobrePiso;
                        Physics.SyncTransforms();
                        float t = 0f, meta = r.alturaDelFinal + SoldierMotor.PivoteSobrePiso;
                        while (t < 8f && Vector3.Dot(s.transform.position - r.abajo, eje) < largo + 0.8f) { s.Motor.Move(eje, 0.033f); s.Motor.TickVertical(0.033f); Physics.SyncTransforms(); t += 0.033f; }
                        if (Mathf.Abs(s.transform.position.y - meta) > 0.4f || t >= 8f) g.Add($"capitulo {capitulo}: caminando no se sube la rampa (queda en y {s.transform.position.y:0.0}, tiene que llegar a {meta:0.0}, a {Vector3.Dot(s.transform.position - r.abajo, eje):0.0} de {largo:0.0} m)");
                    }
                }, cap));
            }
            return f;
        }

        // Los companeros van adonde los necesita el puzle, auxilian y entran al refugio con las ordenes de siempre.
        [Coherencia("SAL-COMPANEROS-01")]
        static List<string> SalCompaneros() => SalConCapitulo((n, f) =>
        {
            var m = new MandoDeCompaneros(n, () => default);
            var caido = n.Supervivientes[0];
            caido.Salud.TakeDamage(100000, -1); caido.Paso(0.05f);
            int van = 0, usan = 0;
            for (int i = 1; i < 4; i++)
            {
                var c = m.Comandar(i, null, 0.05f);
                if (n.Supervivientes[i].Cuerpo.Brain.State == AiState.MovingToOrder) van++;
                if (c.Usar) usan++;
            }
            if (van + usan != 1) f.Add($"al caido van {van} y lo levantan {usan}: tiene que ir uno solo");
            var cerca = n.Supervivientes[2];
            cerca.Teletransportar(caido.transform.position + Vector3.right * 1.2f);
            if (!m.Comandar(2, null, 0.05f).Usar) f.Add("el que esta al lado no lo levanta");
            if (!cerca.Cuerpo.Motor.Retenido) f.Add("se mueve mientras lo levanta");
            n.TomarMando(cerca); m.Comandar(0, null, 0.05f);
            if (cerca.Cuerpo.Motor.Retenido || cerca.Cuerpo.Brain.Pasivo) f.Add("al tomar su mando queda clavado");
        });

        // Idas y vueltas de rumbo en cuadros seguidos (A-B-A): lo que se ve como un salto de camara.
        static int SalVaivenes(List<float> rumbos)
        {
            int n = 0;
            for (int i = 2; i < rumbos.Count; i++)
            {
                float ida = Mathf.DeltaAngle(rumbos[i - 2], rumbos[i - 1]), vuelta = Mathf.DeltaAngle(rumbos[i - 1], rumbos[i]);
                if (Mathf.Abs(ida) > 8f && Mathf.Abs(vuelta) > 8f && ida * vuelta < 0f) n++;
            }
            return n;
        }

        // El bot que lleva la camara mira lo que usa sin saltar al infectado entre toque y toque, y no suelta al que un pilar tapa un instante.
        [Coherencia("SAL-RUMBO-01")]
        static List<string> SalRumbo() => SalConCapitulo((n, f) =>
        {
            const float dt = 1f / 12f;
            var yo = n.Supervivientes[0];
            typeof(NivelZombi).GetProperty("Fase").SetValue(n, FaseDelNivel.Tablero);
            for (int i = 1; i < 4; i++) { n.Supervivientes[i].Salud.TakeDamage(100000, -1); n.Supervivientes[i].Paso(0.05f); n.Supervivientes[i].Teletransportar(yo.transform.position + Vector3.back * 60f); }
            if (!n.Objetivo(yo, out var puesto, out bool usa, out _, out bool sostener, out _) || !usa || sostener) { f.Add("el tablero ya no se usa a toques: elegir otro puesto para esta prueba"); return; }
            yo.Teletransportar(puesto + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            var ojos = yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
            n.Objetivo(yo, out _, out _, out _, out _, out var mira);
            var atras = yo.transform.position - mira; atras.y = 0f;
            Infectado a = null;
            for (int g = 0; g <= 70 && a == null; g += 10)
                foreach (int lado in new[] { 1, -1 })
                {
                    var p = yo.transform.position + Quaternion.Euler(0f, g * lado, 0f) * atras.normalized * 7f;
                    if (!Vision.Libre(ojos, p)) continue;
                    a = n.Horda.Aparecer(p); a.Alerta = true; break;
                }
            if (a == null || !Vision.Libre(ojos, a.transform.position + Vector3.up * a.AlturaDeBlanco)) { f.Add("no hay de donde mirar al bot: elegir otro puesto para esta prueba"); return; }
            List<float> Jugar(bool persona, out int toques)
            {
                var bot = new BotZombi(n, yo, 7) { SinAtajos = persona };
                var r = new List<float>(); toques = 0;
                for (int i = 0; i < 48; i++) { var c = bot.Comando(dt, true); r.Add(c.Rumbo); if (c.Usar) toques++; }
                return r;
            }
            if (SalVaivenes(Jugar(false, out _)) == 0) f.Add("la prueba no ve el defecto en el bot que salta");
            int van = SalVaivenes(Jugar(true, out int usados));
            if (van > 0) f.Add($"usando algo, el rumbo va y viene {van} veces en 4 s");
            if (usados < 3) f.Add($"en 4 s lo uso {usados} veces: por mirar no acciona");

            // Lejos de todo puesto, con el blanco tapado 0,4 s.
            typeof(NivelZombi).GetProperty("Fase").SetValue(n, FaseDelNivel.Completado);
            var otro = new BotZombi(n, yo, 7) { SinAtajos = true };
            ComandoDeJugador k = default;
            for (int i = 0; i < 24; i++) k = otro.Comando(dt, true);
            float firme = k.Rumbo; bool tiraba = false;
            for (int i = 0; i < 12; i++) tiraba |= otro.Comando(dt, true).Disparar;
            if (!tiraba) f.Add("con el blanco a la vista no tira");
            var pilar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pilar.transform.position = Vector3.Lerp(ojos, a.transform.position, 0.5f); pilar.transform.localScale = new Vector3(3f, 6f, 3f);
            Physics.SyncTransforms();
            float peor = 0f; bool aCiegas = false;
            for (int i = 0; i < 5; i++) { k = otro.Comando(dt, true); peor = Mathf.Max(peor, Mathf.Abs(Mathf.DeltaAngle(firme, k.Rumbo))); if (i >= 3) aCiegas |= k.Disparar; }
            if (peor > 10f) f.Add($"tapado un instante, gira {peor:0} grados");
            if (aCiegas) f.Add("le tira al pilar");
            Object.DestroyImmediate(pilar);
        });

        // El otro puesto de un puzle lo cubre la IA aunque el segundo del grupo sea tu amigo; si no queda IA en pie, le toca al amigo.
        [Coherencia("SAL-AYUDANTE-01")]
        static List<string> SalAyudante() => SalConCapitulo((n, f) =>
        {
            var g = n.Supervivientes;
            System.Func<SupervivienteZombi, bool> amigo = s => s == g[1];
            if (Puzle.Ayudante(g[0], g) != g[1]) f.Add("solo: no ayuda el segundo");
            if (Puzle.Ayudante(g[0], g, amigo) != g[2]) f.Add("en co-op el puesto espera al amigo y los de la IA miran");
            foreach (int i in new[] { 2, 3 }) { g[i].Salud.TakeDamage(100000, -1); g[i].Paso(0.05f); }
            if (Puzle.Ayudante(g[0], g, amigo) != g[1]) f.Add("sin IA en pie no le toca al amigo");
        });

        // En cooperativo: lo del capitulo viaja entero, los puestos los pone el anfitrion y los infectados del invitado tambien son blancos.
        [Coherencia("SAL-RED-01")]
        static List<string> SalRed() => SalConCapitulo((n, f) =>
        {
            for (int i = 1; i <= ModoZombi.CantidadDeCapitulos; i++)
                if (!CampanaEnRed.Valida(i) || CampanaEnRed.Escena(i) != ModoZombi.Escena(i)) f.Add("la partida " + i + " no abre su capitulo");
            n.Abrir(n.PuertaInicio, true);
            n.TomarFusible(1);
            var elias = n.Supervivientes[3];
            n.TomarMando(elias);
            var a = n.Horda.Aparecer(elias.transform.position + Vector3.forward * 7f);
            int numero = a.Numero;
            elias.Cargando = true;
            byte[] foto = n.Capturar().Escribir(), elenco = Volcar(n.EscribirElenco);
            // De vuelta al principio, y llega la foto.
            elias.Cargando = false; n.OrdenarElenco(); n.Abrir(n.PuertaInicio, false); n.FusibleTomado[1] = false; n.Horda.RetirarTodos();
            using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(elenco))) n.LeerElenco(r);
            n.Replicar(EstadoDeRed.Leer(foto));
            if (n.Supervivientes[0] != elias || elias.Jugador != 0) f.Add("los puestos no son los del anfitrion");
            if (!n.FusibleTomado[1] || !n.PuertaInicio.Abierta) f.Add("el puzle no quedo como en el anfitrion");
            if (!elias.Cargando || !elias.Cuerpo.Weapon.Trabada) f.Add("lo que lleva en las manos no viajo");
            var copia = Infectado.Vivos.FirstOrDefault(x => x != a && x.Numero == numero);
            if (copia == null || copia.Anfitrion == null || !ActorRegistry.All.Contains(copia.Anfitrion)) f.Add("el infectado del invitado no es un blanco");
            else if (Infectado.De(copia.Anfitrion) != copia) f.Add("no se encuentra al infectado desde su blanco");
        });

        [Coherencia("SAL-MINIMAPA-01")]
        static List<string> SalMinimapa()
        {
            var f = new List<string>();
            for (int i = 1; i <= ModoZombi.CantidadDeCapitulos; i++)
                if (Resources.Load<GameObject>(FondoDeMinimapa.Carpeta + ModoZombi.Escena(i)) == null) f.Add("capitulo " + i + " sin mapa: correr MinimapaHorneado.CorrerSalNegra");
            return f;
        }
    }
}
