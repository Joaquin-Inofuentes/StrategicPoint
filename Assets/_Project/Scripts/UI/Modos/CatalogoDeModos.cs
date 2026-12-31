using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Core;

namespace SP.UI.Modos
{
    // [fase 3] Un nivel o mapa de un modo. Elegirlo ENTRA DIRECTO: Preparar deja listos los ajustes del modo y se carga la escena.
    public sealed class Mapa
    {
        public string Id;            // minuscula y sin espacios: con este id se anota el record (Records.Anotar(modo, mapa, ...))
        public string Nombre;
        public Func<string> Detalle;  // renglon que cambia (CONTINUAR · OBJETIVO 4/6); null = nada
        public string NombreCompleto { get { string d = Detalle != null ? Detalle() : null; return string.IsNullOrEmpty(d) ? Nombre : Nombre + " · " + d; } }
        public string Escena;        // escena que carga (las pruebas comprueban que este en el build)
        public string IdDeRecord;    // "CONTINUAR" anota en el mapa que retoma (null = Id)
        public Action Preparar;      // ajustes estaticos que antes ponia la ventana del modo
        public Func<bool> Cargar;    // null = SceneLoader.Cargar(Escena). Devuelve false si no pudo (partida guardada rota)
        public Func<string> Bloqueo; // null o "" = abierto; si no, el motivo ("GANÁ EL NIVEL 2")
        public Func<bool> Visible;   // null = siempre (CONTINUAR solo aparece si hay partida guardada)
        public Func<bool> Hecho;     // null = no lleva marca; true = ya se completo (la ficha lo dice)
        public bool Completado => Hecho != null && Hecho();
        public string Record => IdDeRecord ?? Id;
        public string MotivoDeBloqueo => Bloqueo != null ? Bloqueo() ?? "" : "";
        public bool Abierto => MotivoDeBloqueo.Length == 0;
        public bool SeVe => Visible == null || Visible();
    }

    // Ajuste del modo que antes vivia en una pantalla intermedia (dificultad, duracion...). Va en la misma pantalla de mapas: tocarlo
    // pasa a la opcion siguiente.
    public sealed class Opcion
    {
        public string Id;
        public Func<string> Texto;
        public Action Cambiar;
        public Func<bool> Abierta;   // la opcion abre una ventana propia: mientras este abierta, la pantalla de mapas no atiende teclas
    }

    // Lista unica de modos de la pantalla de seleccion, con sus niveles o mapas. Los ids de modo y de mapa de aca son los que usan
    // PartidaActual.Elegir y Records (minuscula, sin espacios).
    public sealed class Modo
    {
        public string Id, Nombre, Descripcion;
        public string Boton;       // boton original del menu principal que se recoge (sigue de molde para las ventanas de los modulos)
        public string[] Escenas;   // escenas que abre, para las pruebas
        public Color Color;
        public Mapa[] Mapas = Array.Empty<Mapa>();        // vacio = modo de consulta: abre su ventana (diario, bestiario, galerias, sala)
        public Opcion[] Opciones = Array.Empty<Opcion>();
        public bool EsDeConsulta => Mapas.Length == 0;
        public Mapa MapaPorId(string id) => Array.Find(Mapas, m => m.Id == id);
    }

    public static class CatalogoDeModos
    {
        public const string PrefAbierto = "sp_modo_abierto_", PrefGanado = "sp_modo_ganado_";
        public const string IdTutorial = "tutorial", MapaTutorialSimple = "simple", MapaTutorialCompleto = "completo";

        static Modo[] todos;
        public static Modo[] Todos => todos ?? (todos = Armar());
        public static Modo PorId(string id) => Array.Find(Todos, m => m.Id == id);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => todos = null;

        static bool NivelesDev => Array.IndexOf(Environment.GetCommandLineArgs(), SP.Presentation.MainMenuController.ArgumentoNivelesDev) >= 0;

        // "PASO DEL RIO" -> "paso_del_rio"; "MOTO: SENDERO QUEMADO" -> "moto_sendero_quemado".
        public static string Id(string nombre)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char c in nombre.Trim().ToLowerInvariant())
            {
                char x = c;
                switch (c) { case 'á': x = 'a'; break; case 'é': x = 'e'; break; case 'í': x = 'i'; break; case 'ó': x = 'o'; break; case 'ú': case 'ü': x = 'u'; break; case 'ñ': x = 'n'; break; }
                if ((x >= 'a' && x <= 'z') || (x >= '0' && x <= '9')) sb.Append(x);
                else if (sb.Length > 0 && sb[sb.Length - 1] != '_') sb.Append('_');
            }
            return sb.ToString().TrimEnd('_');
        }

        // Los nombres de capitulos, mapas y dificultades vienen de sus modulos en mayusculas sin tilde: aca se les pone al mostrarlos
        // (los ids no cambian: se calculan del nombre original).
        static readonly (string sin, string con)[] Acentos =
        {
            ("CORDON", "CORDÓN"), ("VIA", "VÍA"), ("VIAS", "VÍAS"), ("GALERIA", "GALERÍA"), ("ESTACION", "ESTACIÓN"), ("RIO", "RÍO"), ("HELICOPTERO", "HELICÓPTERO"),
            ("FACIL", "FÁCIL"), ("DIFICIL", "DIFÍCIL"), ("SI", "SÍ"), ("CAPITULO", "CAPÍTULO"), ("TACTICO", "TÁCTICO"), ("VEHICULO", "VEHÍCULO"), ("MENU", "MENÚ"),
            ("RECORD", "RÉCORD"), ("MISION", "MISIÓN"), ("OPERACION", "OPERACIÓN"), ("REFINERIA", "REFINERÍA"), ("CODIGO", "CÓDIGO"), ("ARTILLERIA", "ARTILLERÍA"),
        };

        public static string Tildes(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            var sb = new System.Text.StringBuilder();
            int i = 0;
            while (i < texto.Length)
            {
                if (!char.IsLetter(texto[i])) { sb.Append(texto[i++]); continue; }
                int j = i;
                while (j < texto.Length && char.IsLetter(texto[j])) j++;
                string palabra = texto.Substring(i, j - i);
                foreach (var a in Acentos) if (palabra == a.sin) { palabra = a.con; break; }
                sb.Append(palabra);
                i = j;
            }
            return sb.ToString();
        }

        static Mapa Nivel(string id, string nombre, string escena, Action preparar = null, Func<string> bloqueo = null, Func<bool> hecho = null)
            => new Mapa { Id = id, Nombre = Tildes(nombre), Escena = escena, Preparar = preparar, Bloqueo = bloqueo, Hecho = hecho };

        static Func<bool> Ganado(int idDeProgreso) => () => ProgresoDeNiveles.EstaCompleto(idDeProgreso);

        static Opcion Op(string id, Func<string> texto, Action cambiar) => new Opcion { Id = id, Texto = () => Tildes(texto()), Cambiar = cambiar };

        static Opcion DificultadDePartida() => Op("dificultad", () => "DIFICULTAD: " + Dificultad.Datos(SP.Dominio.AjustesDePartida.Dificultad).Nombre,
            () => SP.Dominio.AjustesDePartida.Dificultad = (NivelDificultad)(((int)SP.Dominio.AjustesDePartida.Dificultad + 1) % 3));

        static Func<string> Requiere(int idDeProgreso, string nombre)
            => () => NivelesDev || ProgresoDeNiveles.EstaCompleto(idDeProgreso) ? "" : "GANÁ EL " + nombre;

        static Modo[] Armar()
        {
            Modo M(string id, string nombre, string descripcion, string boton, Color color, Mapa[] mapas, params string[] escenas)
                => new Modo { Id = id, Nombre = nombre, Descripcion = descripcion, Boton = boton, Color = color, Mapas = mapas ?? Array.Empty<Mapa>(), Escenas = escenas };

            var zombis = Enumerable.Range(1, SP.Zombis.ModoZombi.CantidadDeCapitulos).Select(SP.Zombis.ModoZombi.Escena).ToArray();
            var olas = SP.Zombis.Olas.MenuDeOlas.Arenas.Select(SP.Zombis.Olas.MenuDeOlas.Escena).ToArray();

            // ---- tutorial
            var mapasDeTutorial = new[]
            {
                Nivel(MapaTutorialSimple, "TUTORIAL · LO BÁSICO", "SC_Tutorial", () => SP.Tutorial.TutorialManager.ModoSimple = true, null, Ganado(ProgresoDeNiveles.IdTutorial)),
                Nivel(MapaTutorialCompleto, "TUTORIAL COMPLETO", "SC_Tutorial", () => SP.Tutorial.TutorialManager.ModoSimple = false),
            };

            // ---- campaña (y CONTINUAR la Operacion guardada)
            var mapasDeCampana = new[]
            {
                new Mapa { Id = "continuar", IdDeRecord = "nivel2", Nombre = "CONTINUAR", Escena = "SC_Operacion", Visible = () => PartidaGuardada.HayPartida(), Cargar = () => PartidaGuardada.Continuar(),
                    Detalle = () => PartidaGuardada.UltimaInfo().Texto },
                Nivel("nivel1", "NIVEL 1 · STRATEGIC POINT", "SC_Gameplay", null, null, Ganado(ProgresoDeNiveles.IdNivel1)),
                Nivel("nivel2", "NIVEL 2 · OPERACIÓN CUARTEL", "SC_Operacion", null, null, Ganado(ProgresoDeNiveles.IdOperacion)),
                Nivel("nivel3", "NIVEL 3 · PUENTE CORTADO", "SC_Nivel3", null, Requiere(ProgresoDeNiveles.IdOperacion, "NIVEL 2"), Ganado(ProgresoDeNiveles.IdNivel3)),
                Nivel("nivel4", "NIVEL 4 · REFINERÍA EN LLAMAS", "SC_Nivel4", null, Requiere(ProgresoDeNiveles.IdNivel3, "NIVEL 3"), Ganado(ProgresoDeNiveles.IdNivel4)),
                Nivel("nivel5", "NIVEL 5 · LA ANTENA", "SC_Nivel5", null, Requiere(ProgresoDeNiveles.IdNivel4, "NIVEL 4"), Ganado(ProgresoDeNiveles.IdNivel5)),
            };

            // ---- la libreta: una entrada por mision
            var mapasDeLibreta = SP.Campana.Libreta.Misiones.Select(m =>
            {
                var mision = m;
                return new Mapa
                {
                    Id = "mision_" + (mision.Numero + 1).ToString("00"), Nombre = Tildes((mision.Numero + 1) + ". " + mision.Titulo), Escena = mision.Mapa,
                    Bloqueo = () => SP.Campana.MisionActiva.Abierta(mision) ? "" : "TERMINÁ LA ANTERIOR", Hecho = () => SP.Campana.MisionActiva.Hecha(mision),
                    Cargar = () => { SP.Campana.MisionActiva.Jugar(mision); return true; },
                };
            }).ToArray();

            // ---- zombis: Sal Negra capitulo a capitulo (y CONTINUAR)
            var mapasDeZombis = new List<Mapa>
            {
                new Mapa
                {
                    Id = "continuar", Nombre = "CONTINUAR", Escena = zombis[0],
                    Detalle = () => { var p = SP.Zombis.GuardadoZombi.Leer(); return p != null ? "CAPÍTULO " + p.capitulo : null; },
                    Visible = () => { var p = SP.Zombis.GuardadoZombi.Leer(); return p != null && !p.campanaCompleta; },
                    Cargar = () =>
                    {
                        var p = SP.Zombis.GuardadoZombi.Leer();
                        if (p == null) return false;
                        SP.Zombis.GuardadoZombi.Continuando = true;
                        PartidaActual.Elegir("zombis", "sal_negra_" + p.capitulo);
                        SceneLoader.Cargar(SP.Zombis.ModoZombi.Escena(p.capitulo));
                        return true;
                    },
                },
            };
            for (int i = 1; i <= SP.Zombis.ModoZombi.CantidadDeCapitulos; i++)
            {
                int n = i;
                mapasDeZombis.Add(Nivel("sal_negra_" + n, n + ". " + SP.Zombis.MenuZombi.Titulos[n - 1], zombis[n - 1], () => SP.Zombis.GuardadoZombi.Continuando = false,
                    () => NivelesDev || SP.Zombis.MenuZombi.Desbloqueado(n) ? "" : "GANÁ EL CAPÍTULO " + (n - 1), () => SP.Zombis.ModoZombi.CapituloCompletado(n)));
            }

            // ---- supervivencia por olas: mapas con escuadra y arenas
            var mapasDeOlas = new List<Mapa>();
            for (int i = 0; i < SP.Horda.HordaActiva.Mapas.Length; i++)
            {
                string mapa = SP.Horda.HordaActiva.Mapas[i];
                mapasDeOlas.Add(new Mapa
                {
                    Id = "escuadra_" + Id(SP.Horda.HordaActiva.Titulos[i]), Nombre = Tildes("CON ESCUADRA · " + SP.Horda.HordaActiva.Titulos[i]), Escena = mapa,
                    Cargar = () => { SP.Horda.HordaActiva.Jugar(mapa); return true; },
                });
            }
            for (int i = 0; i < SP.Zombis.Olas.MenuDeOlas.Arenas.Length; i++)
                mapasDeOlas.Add(Nivel("arena_" + Id(SP.Zombis.Olas.MenuDeOlas.Arenas[i]), "ARENA · " + SP.Zombis.Olas.MenuDeOlas.Titulos[i], olas[i],
                    () => { SP.Bestiario.BestiarioEnOlas.Activo = false; SP.Bestiario.BestiarioPoligono.Ficha = null; }));

            // ---- captura la bandera
            var mapasDeBandera = new Mapa[SP.Estandarte.AjustesDeBandera.Escenas.Length];
            for (int i = 0; i < mapasDeBandera.Length; i++)
            {
                int k = i;
                mapasDeBandera[i] = Nivel(Id(SP.Estandarte.AjustesDeBandera.NombresDeMapa[i]), SP.Estandarte.AjustesDeBandera.NombresDeMapa[i], SP.Estandarte.AjustesDeBandera.Escenas[i],
                    () => SP.Estandarte.AjustesDeBandera.Mapa = k);
            }

            // ---- RTS
            var mapasDeRts = new Mapa[SP.Rts.RtsMapa.Nombres.Length];
            for (int i = 0; i < mapasDeRts.Length; i++)
            {
                int k = i;
                mapasDeRts[i] = Nivel(Id(SP.Rts.RtsMapa.Nombres[i]), SP.Rts.RtsMapa.Nombres[i], SP.Rts.RtsDirector.Escena, () => SP.Rts.RtsAjustes.Mapa = k);
            }

            // ---- en vehiculo
            var mapasDeVehiculos = new Mapa[SP.Secuencias.Catalogo.Escenas.Length];
            for (int i = 0; i < mapasDeVehiculos.Length; i++)
            {
                int k = i;
                mapasDeVehiculos[i] = Nivel(SP.Secuencias.Catalogo.Escenas[i].Substring("Secuencia_".Length).ToLowerInvariant(), SP.Secuencias.Catalogo.Nombres[i], SP.Secuencias.Catalogo.Escenas[i],
                    () => SP.Secuencias.MisionDeCampana.Cancelar(), null, () => SP.Secuencias.Catalogo.Completada(k));
            }

            var modos = new[]
            {
                M(IdTutorial, "TUTORIAL", "Aprendé a moverte, disparar y dar órdenes a tu escuadra.", null, new Color(0.2f, 0.45f, 0.62f), mapasDeTutorial, "SC_Tutorial"),
                M("campana", "CAMPAÑA", "Cumplí las misiones de tu escuadra, nivel por nivel.", null, new Color(0.25f, 0.45f, 0.28f), mapasDeCampana,
                    "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5"),
                M("libreta", "LA LIBRETA", "Cinco actos y 45 misiones inspiradas en guerras reales.", null, new Color(0.40f, 0.31f, 0.17f), mapasDeLibreta, SP.Campana.Libreta.Mapas),
                M("zombis", "ZOMBIS", "Sobreviví la noche capítulo a capítulo.", "ZombiButton", new Color(0.46f, 0.2f, 0.17f), mapasDeZombis.ToArray(), zombis),
                M("olas", "SUPERVIVENCIA", "Aguantá las olas de zombis con tu escuadra o en las arenas.", null, new Color(0.5f, 0.24f, 0.12f), mapasDeOlas.ToArray(),
                    olas),   // los mapas "con escuadra" son escenas de bandera y de puestos: figuran en esos modos
                M("cooperativo", "COOPERATIVO", "Armá una sala y jugá con otros.", null, new Color(0.45f, 0.28f, 0.2f), null, zombis[0]),
                M("bandera", "CAPTURA LA BANDERA", "Robá su bandera y traela a tu base.", null, new Color(0.5f, 0.38f, 0.14f), mapasDeBandera, SP.Estandarte.AjustesDeBandera.Escenas),
                M("puestos", "CAPTURA DE PUESTOS", "Tomá puestos, sumá puntos y comprá refuerzos.", null, new Color(0.42f, 0.28f, 0.47f),
                    new[] { Nivel("dominio", "DOMINIO · EL CRUCE", "SC_Dominio", null, null, Ganado(ProgresoDeNiveles.IdDominio)), Nivel("ciudadela_bruma", "DOMINIO II · CIUDADELA BRUMA", SP.Presentation.MainMenuController.EscenaDeBruma, null, null, Ganado(ProgresoDeNiveles.IdBruma)) },
                    "SC_Dominio", "SC_DominioBruma"),
                M("moba", "CRUCE DE VÍAS", "Elegí un héroe y derribá las torres rivales.", "MobaButton", new Color(0.3f, 0.21f, 0.47f),
                    new[] { Nivel("cruce_de_vias", "CRUCE DE VÍAS", SP.Moba.JuegoMoba.Escena, () => SP.Moba.JuegoMoba.EntrarDirecto = true) }, SP.Moba.JuegoMoba.Escena),
                M("rts", "ESTRATEGIA RTS", "Construí la base, juntá recursos y destruí al rival.", "RtsButton", new Color(0.14f, 0.32f, 0.28f), mapasDeRts, SP.Rts.RtsDirector.Escena),
                M("vehiculos", "EN VEHÍCULO", "Manejá la moto o dispará desde la lancha y el helicóptero.", "SecuenciasButton", new Color(0.17f, 0.29f, 0.39f), mapasDeVehiculos, SP.Secuencias.Catalogo.Escenas),
                M("catastrofes", "CATÁSTROFES", "Escapá de trenes, tornados y huracanes.", "AmbienteButton", new Color(0.13f, 0.3f, 0.37f),
                    new[]
                    {
                        Nivel("playa_de_maniobras", "PLAYA DE MANIOBRAS · TRENES", SP.Ambiente.NivelAmbiente.EscenaDeVias),
                        Nivel("ojo_del_temporal", "OJO DEL TEMPORAL · HURACÁN", SP.Ambiente.NivelAmbiente.EscenaDeTemporal),
                    },
                    SP.Ambiente.NivelAmbiente.EscenaDeVias, SP.Ambiente.NivelAmbiente.EscenaDeTemporal),
                M("historia", "DIARIO DE HISTORIA", "Releé los capítulos y conocé a los personajes.", "DiarioButton", new Color(0.33f, 0.27f, 0.13f), null),
                M("bestiario", "BESTIARIO", "Mirá los enemigos y sus trucos antes de enfrentarlos.", null, new Color(0.24f, 0.28f, 0.36f), null, SP.Bestiario.DesfileDeBestiario.Escena),
                M("galerias", "GALERÍAS", "Recorré y probá efectos, piezas, sonidos, zombis y animales.", null, new Color(0.34f, 0.24f, 0.42f), null, SP.Galerias.VisorDeGaleria.Escena),
            };

            // Ajustes que antes vivian en una pantalla intermedia.
            Array.Find(modos, m => m.Id == "campana").Opciones = new[]
            {
                Op("dificultad", () => "DIFICULTAD DEL NIVEL 1: " + Dificultad.Datos(Dificultad.Actual).Nombre, () => Dificultad.Actual = (NivelDificultad)(((int)Dificultad.Actual + 1) % 3)),
            };
            // La libreta en papel (actos, relato de cada mision) se sigue pudiendo leer; empezar una mision desde ahi tambien deja dicha la partida.
            Array.Find(modos, m => m.Id == "libreta").Opciones = new[]
            {
                new Opcion
                {
                    Id = "leer", Texto = () => "LEER LA LIBRETA", Abierta = () => SP.Campana.PantallaDeLibreta.Activa != null,
                    Cambiar = () => SP.Campana.PantallaDeLibreta.Abrir().AlEmpezar = m =>
                    {
                        PartidaActual.Elegir("libreta", "mision_" + (m.Numero + 1).ToString("00"));
                        SP.Campana.MisionActiva.Jugar(m);
                    },
                },
            };
            Array.Find(modos, m => m.Id == "puestos").Opciones = new[]
            {
                Op("duracion", () => "DURACIÓN: " + SP.Dominio.AjustesDePartida.Minutos + " MIN",
                    () => SP.Dominio.AjustesDePartida.Minutos = SP.Dominio.AjustesDePartida.Siguiente(SP.Dominio.AjustesDePartida.Duraciones, SP.Dominio.AjustesDePartida.Minutos)),
                Op("meta", () => "META: " + SP.Dominio.AjustesDePartida.Meta + " PUNTOS",
                    () => SP.Dominio.AjustesDePartida.Meta = SP.Dominio.AjustesDePartida.Siguiente(SP.Dominio.AjustesDePartida.Metas, SP.Dominio.AjustesDePartida.Meta)),
                DificultadDePartida(),
                Op("especialistas", () => SP.Tropa.EspecialistasDelRival.Texto, () => SP.Tropa.EspecialistasDelRival.Activos = !SP.Tropa.EspecialistasDelRival.Activos),
            };
            Array.Find(modos, m => m.Id == "bandera").Opciones = new[]
            {
                Op("capturas", () => "CAPTURAS POR RONDA: " + SP.Estandarte.AjustesDeBandera.CapturasPorRonda,
                    () => SP.Estandarte.AjustesDeBandera.CapturasPorRonda = SP.Estandarte.AjustesDeBandera.Siguiente(SP.Estandarte.AjustesDeBandera.Capturas, SP.Estandarte.AjustesDeBandera.CapturasPorRonda)),
                Op("rondas", () => "RONDAS PARA GANAR: " + SP.Estandarte.AjustesDeBandera.RondasParaGanar,
                    () => SP.Estandarte.AjustesDeBandera.RondasParaGanar = SP.Estandarte.AjustesDeBandera.Siguiente(SP.Estandarte.AjustesDeBandera.Rondas, SP.Estandarte.AjustesDeBandera.RondasParaGanar)),
                Op("minutos", () => "MINUTOS POR RONDA: " + SP.Estandarte.AjustesDeBandera.MinutosPorRonda,
                    () => SP.Estandarte.AjustesDeBandera.MinutosPorRonda = SP.Estandarte.AjustesDeBandera.Siguiente(SP.Estandarte.AjustesDeBandera.Minutos, SP.Estandarte.AjustesDeBandera.MinutosPorRonda)),
                DificultadDePartida(),
            };
            // El heroe y la dificultad del MOBA se elegian en una pantalla propia dentro de la escena: ahora van aca y el mapa entra directo.
            Array.Find(modos, m => m.Id == "moba").Opciones = new[]
            {
                Op("heroe", () => "HÉROE: " + SP.Moba.DatosMoba.Heroes[Mathf.Clamp(PlayerPrefs.GetInt(SP.Moba.JuegoMoba.PrefHeroe, 0), 0, SP.Moba.DatosMoba.Heroes.Length - 1)].Nombre.ToUpperInvariant(),
                    () => { PlayerPrefs.SetInt(SP.Moba.JuegoMoba.PrefHeroe, (Mathf.Clamp(PlayerPrefs.GetInt(SP.Moba.JuegoMoba.PrefHeroe, 0), 0, SP.Moba.DatosMoba.Heroes.Length - 1) + 1) % SP.Moba.DatosMoba.Heroes.Length); PlayerPrefs.Save(); }),
                Op("dificultad", () => "DIFICULTAD: " + new[] { "FÁCIL", "NORMAL", "DIFÍCIL" }[Mathf.Clamp(PlayerPrefs.GetInt(SP.Moba.JuegoMoba.PrefDificultad, 1), 0, 2)],
                    () => { PlayerPrefs.SetInt(SP.Moba.JuegoMoba.PrefDificultad, (Mathf.Clamp(PlayerPrefs.GetInt(SP.Moba.JuegoMoba.PrefDificultad, 1), 0, 2) + 1) % 3); PlayerPrefs.Save(); }),
            };
            Array.Find(modos, m => m.Id == "rts").Opciones = new[]
            {
                Op("dificultad", () => "RIVAL: " + SP.Rts.RtsAjustes.Dificultades[SP.Rts.RtsAjustes.Dificultad],
                    () => SP.Rts.RtsAjustes.Dificultad = (SP.Rts.RtsAjustes.Dificultad + 1) % SP.Rts.RtsAjustes.Dificultades.Length),
            };
            return modos;
        }

        // Entra directo a ese mapa: deja listos los ajustes, avisa que partida es (PartidaActual) y carga. False si estaba bloqueado o no pudo.
        public static bool Entrar(Modo modo, Mapa mapa)
        {
            if (modo == null || mapa == null || !mapa.Abierto) return false;
            // Lo que haya quedado elegido de otro modo (olas con escuadra, mision de la libreta) no se arrastra a esta partida.
            SP.Horda.HordaActiva.Elegir(null);
            SP.Campana.MisionActiva.Soltar();
            mapa.Preparar?.Invoke();
            PartidaActual.Elegir(modo.Id, mapa.Record);
            GameLog.Line("Se eligio " + modo.Id + " / " + mapa.Id + " (" + mapa.Escena + ")");
            bool ok = true;
            SP.UI.Transiciones.CambiarDeEscena(() =>
            {
                if (mapa.Cargar != null) ok = mapa.Cargar();
                else SceneLoader.Cargar(mapa.Escena);
            });
            if (!ok) PartidaActual.Olvidar();
            return ok;
        }

        // Para el fin de partida: si la escena en juego ya no es la del mapa elegido en el menu (SIGUIENTE NIVEL, capitulo siguiente),
        // el id del mapa de ese mismo modo que carga esa escena; null si el modo no tiene ninguno.
        public static string MapaDeEscena(string idDeModo, string escena)
        {
            var modo = PorId(idDeModo);
            if (modo == null) return null;
            foreach (var m in modo.Mapas) if (m.Escena == escena && m.IdDeRecord == null) return m.Id;
            return null;
        }

        public static bool Nuevo(string id) => PlayerPrefs.GetInt(PrefAbierto + id, 0) == 0 && !Completado(id);
        public static void MarcarAbierto(string id) { PlayerPrefs.SetInt(PrefAbierto + id, 1); PlayerPrefs.Save(); }
        public static void MarcarGanado(string id) { PlayerPrefs.SetInt(PrefGanado + id, 1); PlayerPrefs.Save(); }

        // Los modos sin progreso propio guardado (MOBA, RTS, catastrofes) usan la marca que dejan sus pantallas de fin.
        public static bool Completado(string id)
        {
            switch (id)
            {
                case IdTutorial: return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdTutorial);
                case "campana": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdNivel5);
                case "libreta": return SP.Campana.MisionActiva.Hecha(SP.Campana.Libreta.Por(SP.Campana.Libreta.Misiones.Count - 1));
                case "zombis": return SP.Zombis.ModoZombi.CapituloCompletado(SP.Zombis.ModoZombi.CantidadDeCapitulos);
                case "bandera": return ProgresoDeNiveles.EstaCompleto(SP.Estandarte.AjustesDeBandera.IdDeProgreso);
                case "puestos": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdDominio) || ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdBruma);
                case "vehiculos": return Enumerable.Range(0, SP.Secuencias.Catalogo.Escenas.Length).All(SP.Secuencias.Catalogo.Completada);
                default: return PlayerPrefs.GetInt(PrefGanado + id, 0) != 0;
            }
        }
    }
}
