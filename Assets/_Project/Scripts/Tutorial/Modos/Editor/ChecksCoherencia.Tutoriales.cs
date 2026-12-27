using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.Ambiente;
using SP.Bestiario;
using SP.Combat;
using SP.Dominio;
using SP.Estandarte;
using SP.Moba;
using SP.Player;
using SP.Rts;
using SP.Secuencias;
using SP.Tutorial.Modos;
using SP.Zombis;
using SP.Zombis.Olas;
using Peligro = SP.Ambiente.Peligro;
using TipoDeUnidad = SP.Rts.TipoDeUnidad;

namespace SP.EditorTools
{
    // TOT-TUT-*: primeros pasos de los modos nuevos. Cada modo se arma como en el juego (sin graficos) y un bot hace, con las
    // mismas acciones que tiene la persona, lo que pide cada paso.
    public static partial class ChecksCoherencia
    {
        // Las pruebas no ensucian lo que el jugador ya vio.
        static T SinTocarGuardado<T>(Func<T> prueba)
        {
            var antes = GuardadoDeModos.Ids.ToDictionary(id => id, id => (GuardadoDeModos.Visto(id), GuardadoDeModos.PasoGuardado(id)));
            try
            {
                GuardadoDeModos.Reactivar();
                return prueba();
            }
            finally
            {
                GuardadoDeModos.Reactivar();
                foreach (var kv in antes)
                {
                    if (kv.Value.Item1) GuardadoDeModos.Marcar(kv.Key);
                    if (kv.Value.Item2 > 0) GuardadoDeModos.GuardarPaso(kv.Key, kv.Value.Item2);
                }
            }
        }

        // "bot" recibe el indice del paso y avanza un poco el juego. La primera revision de cada paso toma la linea de base.
        static string TutCompletar(PrimerosPasos t, Action<int> bot, int vueltas)
        {
            int n = 0;
            while (!t.Terminado)
            {
                int i = t.Indice;
                if (t.Revisar()) continue;
                for (; n < vueltas && t.Indice == i && !t.Terminado; n++) { bot(i); t.Revisar(); }
                if (t.Indice == i && !t.Terminado) return $"{t.Id}: el paso {i + 1} ({t.Pasos[i].Titulo}) no se cumple";
            }
            if (t.Saltado) return t.Id + ": figura saltado";
            return GuardadoDeModos.Visto(t.Id) ? null : t.Id + ": completado y no queda guardado";
        }

        // Arma cada modo, corre la prueba con su tutorial y su bot, y desarma.
        static string TutMoba(Func<PrimerosPasos, Action<int>, SimMoba, string> prueba)
        {
            var (a, c) = JuegoMoba.Equipos(11, 0);
            var sim = new SimMoba(11, a, c, SP.Moba.Dificultad.Normal, SP.Moba.Dificultad.Facil) { GuardarEventos = false };
            var yo = sim.Heroes[0];
            yo.Bot.Activo = false;
            yo.ElijeSusRangos = true;
            var ruta = MapaMoba.Ruta(0, yo.Bando);
            return prueba(SP.Tutorial.Modos.ModoMoba.Crear(sim, () => yo), i =>
            {
                // El bot no cae: aca se prueban las condiciones de los pasos, no el combate.
                if (yo.Viva) yo.Vida = yo.VidaMax;
                switch (i)
                {
                    case 0: if (yo.Orden != SP.Moba.Orden.Mover) sim.OrdenMover(yo, ruta[1]); break;
                    case 1: yo.Mana = yo.ManaMax; sim.Lanzar(yo, 0, yo.Pos + yo.Mira * 4f, sim.MasCercano(yo.Pos, 30f, x => x.Bando != yo.Bando && !x.EsEstructura)); break;
                    case 2: sim.AdelantarTren(); yo.Pos = MapaMoba.Bases[(int)yo.Bando]; break;   // lejos de la via
                    case 3: if (sim.ConvoyActivo) yo.Pos = sim.ConvoyPos; break;
                    case 4: sim.Experiencia(yo, 400); if (SimMoba.PuntosLibres(yo) > 0) sim.SubirRango(yo, sim.RangoSugerido(yo)); break;
                    case 5:
                        foreach (var h in sim.Heroes) if (h.Bando == yo.Bando && h != yo && sim.Relevar(yo, h)) { yo = h; break; }
                        break;
                    case 6: yo.Bot.Activo = true; break;
                }
                sim.Paso(0.05f);
            }, sim);
        }

        static string TutRts(Func<PrimerosPasos, Action<int>, RtsDirector, string> prueba)
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            var control = new GameObject("Controles");
            try
            {
                d.Preparar(0);
                var c = control.AddComponent<RtsControles>();
                c.Iniciar(d);
                c.LeerEntrada = false;
                var yo = d.Vista;
                var ia = new RtsIA(d, yo, 1);
                var rival = RtsDirector.Rival(yo);
                return prueba(SP.Tutorial.Modos.ModoRts.Crear(d, c), i =>
                {
                    var obrero = d.Unidades.Find(u => u.Bando == yo && u.Viva && u.Tipo == TipoDeUnidad.Obrero);
                    var soldados = d.Unidades.FindAll(u => u.Bando == yo && u.Viva && u.Tipo != TipoDeUnidad.Obrero);
                    d.Bando(yo).Chatarra = Mathf.Max(d.Bando(yo).Chatarra, 600);
                    switch (i)
                    {
                        case 0: c.SeleccionarObreroLibre(); if (c.Seleccion.Count == 0) c.Seleccionar(new[] { obrero }); break;
                        case 1:
                            var veta = d.VetaCercana(obrero.Posicion, TipoDeRecurso.Combustible);
                            d.Recolectar(obrero, veta);
                            break;
                        case 2:
                            var sitio = ia.Sitio(TipoDeEdificio.Cuartel, 12f);
                            if (sitio.HasValue) d.Construir(yo, TipoDeEdificio.Cuartel, sitio.Value, d.Unidades.FindAll(u => u.Bando == yo));
                            break;
                        case 3:
                            // Sin fisica los obreros no llegan a la obra: se da por terminada (lo que se prueba es entrenar).
                            foreach (var e in d.Edificios) if (e.Bando == yo && !e.Listo) e.Avance = 1f;
                            var cuartel = d.Buscar(yo, TipoDeEdificio.Cuartel);
                            if (cuartel != null && cuartel.Cola.Count == 0) d.Entrenar(cuartel, TipoDeUnidad.Fusilero);
                            break;
                        case 4: foreach (var s in soldados) d.Ordenar(s, SP.Rts.Orden.AtacarMover, d.Mapa.Bases[(int)rival]); break;
                        case 5: c.AlternarArbol(); break;
                        case 6:
                            var centro = d.Buscar(rival, TipoDeEdificio.Centro);
                            if (centro != null) centro.Salud.TakeDamage(999999, -1);
                            break;
                    }
                    d.Avanzar(0.1f);
                }, d);
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                UnityEngine.Object.DestroyImmediate(control);
                UnityEngine.Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) UnityEngine.Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
            }
        }

        static string TutBandera(Func<PrimerosPasos, Action<int>, BanderaDirector, string> prueba)
        {
            var d = CtfEscenario();
            var manejado = OrderService.ManejadoAMano;
            try
            {
                var yo = CtfVivos(TeamId.Player)[0];
                OrderService.ManejadoAMano = yo;
                return prueba(SP.Tutorial.Modos.ModoBandera.Crear(d), i =>
                {
                    switch (i)
                    {
                        case 0: yo.transform.position += Vector3.forward; break;
                        case 1:
                            d.Economia.Subsidiar(TeamId.Player, 500);
                            d.Tienda.Comprar(TeamId.Player, TipoDeCompra.Fusilero);
                            break;
                        case 2: d.GetComponent<MandoDeDominio>().TodosABandera(0); break;
                        case 3: CtfPoner(yo, CtfNorte); d.TickBandera(0.25f); break;
                        case 4: CtfPoner(yo, CtfSur); d.TickBandera(0.25f); break;
                    }
                }, d);
            }
            finally { OrderService.ManejadoAMano = manejado; d.Liberar(); }
        }

        static string TutSecuencia<T>(Func<T, PrimerosPasos> crear, Func<PrimerosPasos, Action<int>, T, string> prueba) where T : Secuencia =>
            ConMision<T>(s =>
            {
                var t = crear(s);
                return prueba(t, i =>
                {
                    var c = new Control();
                    s.Pilotar(ref c);
                    // El piloto juega; algunos pasos piden algo que el no hace solo.
                    if (i == 0) { c.Lado = Mathf.Sin(s.Tiempo * 0.8f) >= 0f ? 1f : -1f; if (s is MisionArtillero) c.Marcha = c.Lado; }
                    if (i == 1) c.Disparar = true;   // la persona tira aunque no tenga a nadie en la mira
                    // Para esquivar un aviso tiene que haber aviso: deja de tirar.
                    if (i < t.Pasos.Count && (t.Pasos[i].Titulo.Contains("LUZ") || t.Pasos[i].Titulo.Contains("COHETES"))) c.Disparar = false;
                    s.Paso(c, DtSec);
                }, s);
            });

        // El bot del modulo no termina estos niveles al commit auditado (COH-AMB-06/07 fallan: queda frenado antes de la primera
        // via y junto al primer bidon). Estas pruebas miran las condiciones de los pasos, asi que el bot de aca se ubica donde
        // hace falta y usa las mismas entradas que la persona (mover, disparar, mantener E). El personaje no muere.
        static string TutAmbiente<T>(Func<T, PrimerosPasos> crear, Action<T, int> hacer, Func<PrimerosPasos, Action<int>, T, string> prueba) where T : NivelAmbiente
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LimpiarPeligros();
            var go = new GameObject("Nivel");
            try
            {
                var n = go.AddComponent<T>();
                n.Automatico = true;
                n.Armar();
                return prueba(crear(n), i => { n.Jugador.Salud.Heal(JugadorAmbiente.VidaMaxima); hacer(n, i); }, n);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); Peligro.Activos.Clear(); }
        }

        const float TutDtAmb = 1f / 30f;

        static void TutUbicar(NivelAmbiente n, Vector3 donde)
        {
            var cc = n.Jugador.GetComponent<CharacterController>();
            cc.enabled = false;
            n.Jugador.transform.position = donde + Vector3.up * 0.1f;
            cc.enabled = true;
            Physics.SyncTransforms();
        }

        static void TutMando(NivelAmbiente n, Vector2 mover = default, bool disparar = false, bool usar = false) =>
            n.Paso(new MandoAmbiente { mover = mover, disparar = disparar, usar = usar }, TutDtAmb);

        static void TutUsar(NivelAmbiente n, SP.Ambiente.Interaccion i) { TutUbicar(n, i.Donde); TutMando(n, usar: true); }

        static void TutVias(NivelVias n, int paso)
        {
            switch (paso)
            {
                case 0: TutMando(n, new Vector2(0f, 1f)); break;
                case 1: TutMando(n, disparar: true); break;
                case 2: TutUbicar(n, new Vector3(0f, 0f, NivelVias.Vias[0] + 6f)); TutMando(n); break;
                case 3: TutUsar(n, n.Interacciones.Take(4).First(x => !x.Hecha)); break;   // las cuatro balizas
                case 4: n.Heli.Salud.TakeDamage(100000, JugadorAmbiente.Id); TutMando(n); break;
                case 5: TutUsar(n, n.Interacciones.Skip(4).First(x => !x.Hecha)); break;   // las dos palancas
                case 6: TutUbicar(n, NivelVias.Cabina); TutMando(n); break;
            }
        }

        static readonly Vector3 TutSotano = new Vector3(-13f, 0f, 16.5f);   // el primer resguardo marcado

        static void TutTemporal(NivelTemporal n, int paso)
        {
            switch (paso)
            {
                case 0: TutMando(n, new Vector2(0f, 1f)); break;
                case 1: TutUsar(n, n.Interacciones[0]); break;
                case 2: TutUbicar(n, TutSotano); TutMando(n); break;
                case 3:
                    // Se queda en el resguardo hasta el ojo y ahi camina.
                    if (n.Huracan.Fase == FaseDelHuracan.Ojo) TutMando(n, new Vector2(0f, -1f));   // sale por el lado abierto
                    else { TutUbicar(n, TutSotano); TutMando(n); }
                    break;
                case 4: TutUsar(n, n.Interacciones.Take(5).First(x => !x.Hecha)); break;
                case 5: TutUsar(n, n.Interacciones[5]); break;
                case 6: TutUbicar(n, new Vector3(0f, 0f, 90f)); TutMando(n); break;   // la pista
            }
        }

        static string TutBestiario(Func<PrimerosPasos, Action<int>, PantallaDeBestiario, string> prueba)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lienzo = new GameObject("Lienzo", typeof(Canvas));
            bool activo = BestiarioEnOlas.Activo;
            try
            {
                BestiarioEnOlas.Activo = false;
                var p = PantallaDeBestiario.Abrir(lienzo.transform, null, null);
                return prueba(SP.Tutorial.Modos.ModoBestiario.Crear(p, null), i =>
                {
                    if (i == 0) p.ElegirFamilia(2);
                    else if (i == 1) p.Mostrar(CatalogoDeEnemigos.Todos[p.Familia * 8 + 3]);
                    else BestiarioEnOlas.Activo = true;
                }, p);
            }
            finally { BestiarioEnOlas.Activo = activo; UnityEngine.Object.DestroyImmediate(lienzo); }
        }

        // La segunda mitad del bestiario: la arena de olas, con los pasos 1-3 ya guardados.
        static string TutBestiarioEnOlas() => ConArena(MenuDeOlas.Arenas[0], a =>
        {
            bool activo = BestiarioEnOlas.Activo;
            try
            {
                BestiarioEnOlas.Activo = true;
                a.Automatico = true;
                GuardadoDeModos.GuardarPaso("bestiario", 3);
                var t = SP.Tutorial.Modos.ModoBestiario.Crear(null, a);
                if (t.Indice != 3) return "no retoma en la arena";
                return TutCompletar(t, i =>
                {
                    if (i == 3 && a.Estado == EstadoDeOlas.Preparacion) a.EmpezarOla();
                    a.Paso(0.05f);
                    // Los bots pelean; la prueba no depende de que les toque justo una criatura del bestiario.
                    if (i == 4) foreach (var e in a.Especiales) if (e is InfectadoDeBestiario && e.Salud.IsAlive) { e.Salud.TakeDamage(999999, -1); break; }
                }, 20000);
            }
            finally { BestiarioEnOlas.Activo = activo; }
        });

        static string TutPoligono(Func<PrimerosPasos, Action<int>, ArenaDeOlas, string> prueba) => ConArena(MenuDeOlas.Arenas[0], a =>
        {
            var antes = BestiarioPoligono.Ficha;
            try
            {
                BestiarioPoligono.Ficha = CatalogoDeEnemigos.Todos[0];
                a.Automatico = true;
                var yo = a.Supervivientes[0];
                return prueba(SP.Tutorial.Modos.ModoPoligono.Crear(a), i =>
                {
                    // Primero se ve vivo (la condicion lo mira entre paso y paso) y en la vuelta siguiente cae.
                    bool estaba = a.Especiales.Exists(e => e is InfectadoDeBestiario && e.Salud.IsAlive);
                    a.Paso(0.05f);
                    if (i == 1) yo.Teletransportar(yo.transform.position + Vector3.forward * 0.4f);
                    if (i >= 2 && estaba) foreach (var e in a.Especiales) if (e is InfectadoDeBestiario && e.Salud.IsAlive) { e.Salud.TakeDamage(999999, -1); break; }
                }, a);
            }
            finally { BestiarioPoligono.Ficha = antes; }
        });

        // Recorre todos los modos: "usar" recibe el tutorial y su bot.
        static List<string> TutTodos(Func<PrimerosPasos, Action<int>, string> usar)
        {
            var f = new List<string>();
            void Sumar(string x) { if (x != null) f.Add(x); }
            Sumar(TutMoba((t, bot, _) => usar(t, bot)));
            Sumar(TutRts((t, bot, _) => usar(t, bot)));
            Sumar(TutBandera((t, bot, _) => usar(t, bot)));
            Sumar(TutSecuencia<MisionMoto>(SP.Tutorial.Modos.ModoMoto.Crear, (t, bot, _) => usar(t, bot)));
            Sumar(TutSecuencia<MisionLancha>(SP.Tutorial.Modos.ModoLancha.Crear, (t, bot, _) => usar(t, bot)));
            Sumar(TutSecuencia<MisionArtillero>(SP.Tutorial.Modos.ModoArtillero.Crear, (t, bot, _) => usar(t, bot)));
            Sumar(TutAmbiente<NivelVias>(SP.Tutorial.Modos.ModoVias.Crear, TutVias, (t, bot, _) => usar(t, bot)));
            Sumar(TutAmbiente<NivelTemporal>(SP.Tutorial.Modos.ModoTemporal.Crear, TutTemporal, (t, bot, _) => usar(t, bot)));
            Sumar(TutBestiario((t, bot, _) => usar(t, bot)));
            Sumar(TutPoligono((t, bot, _) => usar(t, bot)));
            return f;
        }

        [Coherencia("TOT-TUT-01 cada modo nuevo tiene de 4 a 7 pasos con titulo, texto y tecla")]
        static List<string> TutContenido() => SinTocarGuardado(() =>
        {
            var vistos = new List<string>();
            var f = TutTodos((t, _) =>
            {
                vistos.Add(t.Id);
                if (t.Pasos.Count < 4 || t.Pasos.Count > 7) return $"{t.Id}: {t.Pasos.Count} pasos";
                var malo = t.Pasos.FirstOrDefault(p => string.IsNullOrEmpty(p.Titulo) || string.IsNullOrEmpty(p.Texto) || string.IsNullOrEmpty(p.Teclas));
                return malo != null ? t.Id + ": paso incompleto " + malo.Titulo : null;
            });
            foreach (var id in GuardadoDeModos.Ids) if (!vistos.Contains(id)) f.Add("falta el modo " + id);
            return f;
        });

        [Coherencia("TOT-TUT-02 cada condicion se enciende con el estado puesto a mano salvo vehiculos (jugado de verdad: JugarTutoriales)")]
        static List<string> TutBots() => SinTocarGuardado(() =>
        {
            var f = TutTodos((t, bot) =>
            {
                if (t.Id != "bestiario") return TutCompletar(t, bot, t.Id == "moba" ? 60000 : 30000);
                // La pantalla solo cubre los tres primeros pasos; el resto ocurre en la arena (abajo).
                for (int n = 0; n < 100 && t.Indice < 3; n++) { if (!t.Revisar()) bot(t.Indice); }
                return t.Indice == 3 ? null : "bestiario: la pantalla queda en el paso " + (t.Indice + 1);
            });
            GuardadoDeModos.Reactivar();
            var olas = TutBestiarioEnOlas();
            if (olas != null) f.Add(olas);
            return f;
        });

        [Coherencia("TOT-TUT-03 ningun texto supera el ancho del cartel y la tarjeta queda chica")]
        static List<string> TutAncho() => SinTocarGuardado(() => TutTodos((t, _) =>
        {
            var cartel = CartelDeModo.Crear(new GameObject("Raiz").transform, t, Esquina.ArribaIzquierda);
            var f = new List<string>();
            try
            {
                for (int i = 0; i < t.Pasos.Count; i++)
                {
                    cartel.Mostrar();
                    foreach (var x in cartel.Panel.GetComponentsInChildren<Text>())
                    {
                        if (x.name == "Etiqueta" || x.name == "Mas" || x.text.Length == 0) continue;
                        float ancho = x.rectTransform.rect.width;
                        foreach (var palabra in x.text.Split(' '))
                        {
                            var ajustes = x.GetGenerationSettings(new Vector2(10000f, 100f));
                            float w = x.cachedTextGeneratorForLayout.GetPreferredWidth(palabra, ajustes) / x.pixelsPerUnit;
                            if (w > ancho + 0.5f) f.Add($"{t.Id} paso {i + 1}: '{palabra}' mide {w:0} y entran {ancho:0}");
                        }
                        if (x.name == "Titulo" && x.preferredHeight > x.rectTransform.rect.height + 1f) f.Add($"{t.Id} paso {i + 1}: titulo en dos renglones '{x.text}'");
                        if (x.name == "Cabecera" && x.preferredHeight > x.rectTransform.rect.height + 1f) f.Add($"{t.Id}: cabecera en dos renglones '{x.text}'");
                        if (x.name == "Texto" && x.preferredHeight > CartelDeModo.LetraDeTexto * 3.9f) f.Add($"{t.Id} paso {i + 1}: texto de mas de 3 renglones");
                    }
                    float teclas = 0f;
                    var fila = cartel.Panel.Find("Teclas");
                    foreach (RectTransform r in fila) if (r.gameObject.activeSelf) teclas = Mathf.Max(teclas, r.anchoredPosition.x + r.sizeDelta.x * r.localScale.x);
                    if (teclas > CartelDeModo.AnchoUtil) f.Add($"{t.Id} paso {i + 1}: las teclas miden {teclas:0}");
                    if (cartel.Panel.sizeDelta.y > 230f) f.Add($"{t.Id} paso {i + 1}: tarjeta de {cartel.Panel.sizeDelta.y:0} de alto");
                    // Se fuerza el paso siguiente: aca solo se miran los textos.
                    typeof(PrimerosPasos).GetProperty("Indice").SetValue(t, Mathf.Min(i + 1, t.Pasos.Count - 1));
                }
                return f.Count == 0 ? null : string.Join("; ", f);
            }
            finally { UnityEngine.Object.DestroyImmediate(cartel.transform.parent.gameObject); }
        }));

        [Coherencia("TOT-TUT-04 saltar deja el juego en el mismo estado")]
        static string TutSaltar() => SinTocarGuardado(() => TutMoba((t, bot, sim) =>
        {
            for (int i = 0; i < 100; i++) sim.Paso(0.05f);
            string Foto() => $"{sim.Tiempo} {sim.Unidades.Count} {Time.timeScale} " + string.Join(",", sim.Unidades.Select(u => $"{u.Pos.x:0.000}/{u.Pos.y:0.000}/{u.Vida:0.0}"));
            var antes = Foto();
            var cartel = CartelDeModo.Crear(new GameObject("Raiz").transform, t, Esquina.ArribaIzquierda);
            cartel.Saltar();
            if (!t.Terminado || !t.Saltado) return "no quedo saltado";
            if (cartel != null) return "el cartel sigue";
            if (!GuardadoDeModos.Visto(t.Id)) return "saltado y no se guarda";
            return Foto() == antes ? null : "saltar cambio la partida";
        }));

        [Coherencia("TOT-TUT-05 no reaparece tras completarse o saltarse, y se reactiva desde configuraciones")]
        static string TutNoReaparece() => SinTocarGuardado(() =>
        {
            foreach (var id in GuardadoDeModos.Ids)
            {
                if (!Enganche.Corresponde(id)) return id + ": no sale la primera vez";
                var t = new PrimerosPasos(id, "X", new[] { new Paso("A", "B", "W", () => () => true) });
                t.Revisar();
                if (Enganche.Corresponde(id)) return id + ": vuelve a salir tras completarse";
            }
            if (!GuardadoDeModos.HayVistos) return "no figura visto";
            var panel = new GameObject("Ajustes", typeof(RectTransform));
            try
            {
                SP.UI.PanelAjustesExtra.Preparar(panel);
                var boton = SP.Core.BuscarHijo.Ruta(panel.transform, SP.UI.PanelAjustesExtra.BotonTutoriales);
                if (boton == null) return "falta el boton en configuraciones";
                boton.GetComponent<Button>().onClick.Invoke();
                return GuardadoDeModos.Ids.All(Enganche.Corresponde) ? null : "el boton no los reactiva";
            }
            finally { UnityEngine.Object.DestroyImmediate(panel); }
        });
    }
}
