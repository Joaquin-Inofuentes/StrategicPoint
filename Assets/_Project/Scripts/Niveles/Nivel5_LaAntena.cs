using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.UI;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;
using SP.Operacion;
using SP.Player;
using SP.Presentation;

namespace SP.Niveles
{
    // Director de N5 LA ANTENA (7.G). Fases: (1) valle bajo francotiradores, (2) silenciar 2 morteros, (3) subir y conectar la antena,
    // (4) sostener la transmision contra 3 frentes, (5) bengalas de victoria.
    public sealed class Nivel5_LaAntena : DirectorDeNivelBase
    {
        public const float SegundosDeSabotaje = 3f, SegundosDeConexion = 3f;
        public const float SegundosDeTransmision = 90f, FactorConOficial = 0.5f, SegundosParaPerderLaCima = 20f, SegundosDeBengalas = 4f;
        public const float RadioDeUso = 4f, DistanciaDeAparicion = 25f;
        public const float SegundosAntesDeBuscarAlOficial = 30f, SegundosSinAliadoParaVolver = 8f;
        // A01 (punto 8): el generador de la antena se cae a mitad de la transmision y hay que ir a arrancarlo; sin enemigos
        // en la cima, la oleada siguiente no se hace esperar.
        public const float SegundosParaArrancar = 3f, EsperaEntreOleadasSinEnemigos = 7f;
        public static readonly float[] CortesDelGenerador = { 0.35f, 0.7f };
        public static readonly Vector3 GeneradorDesdeLaAntena = new Vector3(9f, 0f, -6f);
        const string ClaveDeUso = "n5_uso", ClaveDeTransmision = "n5_transmision";
        const int TopeDeOleada = 9;

        protected override string ClaveDeNivel => "N5";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel5;

        readonly Soldier[] morteros = new Soldier[2];
        readonly float[] sabotaje = new float[2];
        float conexion, reloj, sinAliado, sinAliadoEnLaCima, bengalas;
        int evento, apariciones;
        bool vallePoblado, avisoDeTorretas;
        Oleadas oleadas;
        Soldier oficial;
        float relojDelOficial, arranque;
        int cortes;

        public bool GeneradorCaido { get; private set; }

        public float Transmision { get; private set; }          // segundos transmitidos
        public float TiempoSinAliado => sinAliado;
        public int Silenciados { get { int n = 0; for (int i = 0; i < morteros.Length; i++) if (!Vivo(morteros[i])) n++; return n; } }
        public Soldier Oficial => oficial;

        // ---------------------------------------------------------------- reglas puras
        // La transmision solo avanza con alguien de la escuadra en la cima; con el oficial vivo, a la mitad.
        public static float Avance(float dt, bool hayAliado, bool oficialVivo) => !hayAliado ? 0f : oficialVivo ? dt * FactorConOficial : dt;

        // Segundos seguidos de cima ocupada por el enemigo y sin nadie de la escuadra.
        public static float Ocupacion(float acumulado, float dt, bool hayEnemigo, bool hayAliado) => hayEnemigo && !hayAliado ? acumulado + dt : 0f;

        // ---------------------------------------------------------------- fases
        protected override void DefinirFases()
        {
            conexion = reloj = sinAliado = sinAliadoEnLaCima = bengalas = relojDelOficial = 0f;
            Transmision = 0f;
            arranque = 0f; cortes = 0; GeneradorCaido = false;
            evento = apariciones = 0;
            oleadas = null;
            oficial = null;
            vallePoblado = avisoDeTorretas = false;
            for (int i = 0; i < 2; i++) { morteros[i] = null; sabotaje[i] = 0f; }

            var valle = AgregarFase("valle", "CRUZÁ EL VALLE BAJO LOS FRANCOTIRADORES", () => Punto("M_Obj_1"), _ =>
            {
                if (!vallePoblado && Despertar(-75f)) PoblarValle();
                return AliadoCerca(Punto("M_Obj_1"), 6f);
            });
            // No se repuebla al reanudar: en la fase de morteros lo hace su alEntrar; despues ya estaban limpios (y los
            // operadores revivian al montarse dos cuadros mas tarde).
            valle.alRestaurar = () => { };

            var baterias = AgregarFase("morteros", "MATÁ AL OPERADOR O SABOTEÁ LOS 2 MORTEROS CON [E]", PuntoDeMortero, TickMorteros);
            baterias.alEntrar = () => { if (!vallePoblado) PoblarValle(); };
            baterias.alForzar = () => { for (int i = 0; i < 2; i++) Silenciar(i); };

            var tomar = AgregarFase("tomar", "SUBÍ A LA CIMA Y CONECTÁ LA ANTENA CON [E]", () => Punto("M_Antena"), TickConexion);
            tomar.alEntrar = PoblarCima;

            var resistir = AgregarFase("resistir", "SOSTENÉ LA ANTENA MIENTRAS TRANSMITE", PuntoDeResistencia, TickResistencia);
            resistir.alEntrar = EmpezarResistencia;
            resistir.alForzar = () => Transmision = SegundosDeTransmision;

            var victoria = AgregarFase("bengalas", "DATOS ENVIADOS: MIRÁ LAS BENGALAS", () => Punto("M_Antena"), dt => (bengalas += dt) >= SegundosDeBengalas);
            victoria.alEntrar = LanzarBengalas;
        }

        // ---------------------------------------------------------------- fase 1: valle
        void PoblarValle()
        {
            vallePoblado = true;
            Francotirador("M_Nido_1", 1);
            Francotirador("M_Nido_2", 2);
            for (int i = 1; i <= 3; i++) EnMarcador("Enemigo_Valle_" + i, "M_Aparicion_valle_" + i);
            var dron = EnMarcador("Dron_Valle", "M_Aparicion_valle_4");
            if (dron != null) EnemigoDron.Aplicar(dron);
            // Los morteros ya estan emplazados: se ven venir desde el valle.
            for (int i = 0; i < 2; i++)
            {
                morteros[i] = EnMarcador("Mortero_N5_" + (i + 1), "M_Mortero_" + (i + 1));
                if (morteros[i] != null) EnemigoMortero.Aplicar(morteros[i]);
            }
        }

        void Francotirador(string marcador, int n)
        {
            var s = EnMarcador("Enemigo_Nido_" + n, marcador);
            if (s != null) EnemigoFrancotirador.Aplicar(s);
        }

        // ---------------------------------------------------------------- fase 2: morteros
        Vector3 PuntoDeMortero()
        {
            var yo = PosicionDeLaEscuadra();
            var mejor = Punto("M_Mortero_1"); float d = float.MaxValue;
            for (int i = 0; i < 2; i++)
            {
                if (!Vivo(morteros[i])) continue;
                var p = Punto("M_Mortero_" + (i + 1));
                float m = (p - yo).sqrMagnitude;
                if (m < d) { d = m; mejor = p; }
            }
            return mejor;
        }

        bool TickMorteros(float dt)
        {
            bool cerca = false;
            for (int i = 0; i < 2; i++)
            {
                if (!Vivo(morteros[i])) continue;
                var p = Punto("M_Mortero_" + (i + 1));
                if (!AliadoCerca(p, RadioDeUso)) continue;
                cerca = true;
                sabotaje[i] = Usar(dt, sabotaje[i], SegundosDeSabotaje, "SABOTEAR EL MORTERO");
                if (sabotaje[i] >= SegundosDeSabotaje) Silenciar(i);
            }
            if (!cerca) AvisoUnico.Fijo(ClaveDeUso, null);
            if (Silenciados < 2) return false;
            AvisoUnico.Fijo(ClaveDeUso, null);
            return true;
        }

        void Silenciar(int i)
        {
            var s = morteros[i];
            if (Vivo(s)) s.Health.AplicarDanoDeGuion(s.Health.Current);
            morteros[i] = null;
            GameLog.Line($"[N5] Mortero {i + 1} silenciado");
        }

        // ---------------------------------------------------------------- fase 3: tomar la antena
        void PoblarCima()
        {
            for (int i = 1; i <= 3; i++) Aparecer("Enemigo_Cima_" + i, "cima", i - 1, null);
        }

        bool TickConexion(float dt)
        {
            if (!avisoDeTorretas && AliadoEnAltura(Punto("M_Antena"), 22f))
            {
                avisoDeTorretas = true;
                Avisar("HAY 2 TORRETAS EN LA CIMA: USALAS CON [E]", 4f);
            }
            if (!AliadoCerca(Punto("M_Antena"), RadioDeUso)) { AvisoUnico.Fijo(ClaveDeUso, null); return false; }
            conexion = Usar(dt, conexion, SegundosDeConexion, "CONECTAR LA ANTENA");
            if (conexion < SegundosDeConexion) return false;
            AvisoUnico.Fijo(ClaveDeUso, null);
            return true;
        }

        static bool AliadoEnAltura(Vector3 cima, float radio)
        {
            var yo = Poseido();
            if (yo == null) return false;
            var d = yo.transform.position - cima;
            return d.y > -2.5f && d.x * d.x + d.z * d.z <= radio * radio;
        }

        // ---------------------------------------------------------------- fase 4: resistir
        void EmpezarResistencia()
        {
            if (Application.isPlaying) SP.Mensajeria.Suena.En(SfxKind.SirenaDeBase, Punto("M_Antena"), 0.9f, 1f);
            EnemigoOficial.Refuerzos = Refuerzos;
            var destino = Punto("M_Antena");
            oleadas = new Oleadas(new[]
            {
                new Oleada(3f, 3, 1.5f, "norte"), new Oleada(18f, 3, 1.5f, "este"), new Oleada(18f, 3, 1.5f, "oeste"),
                new Oleada(20f, 4, 1.2f, "norte"), new Oleada(20f, 3, 1.2f, "este"), new Oleada(20f, 3, 1.2f, "oeste"),
                new Oleada(20f, 4, 1.2f, "norte"), new Oleada(16f, 3, 1.2f, "este"), new Oleada(16f, 4, 1.2f, "oeste"),
                new Oleada(16f, 4, 1.2f, "norte"),
            }, (o, n) => Aparecer("Enemigo_Frente_" + (n + 1), o.Zona, n, destino), TopeDeOleada)
            { EsperaSinEnemigos = EsperaEntreOleadasSinEnemigos };
        }

        bool TickResistencia(float dt)
        {
            reloj += dt;
            oleadas?.Tick(dt);
            Eventos();

            bool hayAliado = zonaFinal == null || zonaFinal.HayAliado;
            bool hayEnemigo = zonaFinal != null && zonaFinal.Contar(TeamId.Enemy) > 0;
            sinAliadoEnLaCima = hayAliado ? 0f : sinAliadoEnLaCima + dt;
            sinAliado = Ocupacion(sinAliado, dt, hayEnemigo, hayAliado);
            if (sinAliado >= SegundosParaPerderLaCima) { LimpiarResistencia(); Perder("EL ENEMIGO TOMÓ LA CIMA: NO QUEDÓ NADIE DEFENDIENDO LA ANTENA"); return false; }

            bool hayOficial = Vivo(oficial);
            if (hayOficial) relojDelOficial += dt;
            TickDelGenerador(dt);
            if (!GeneradorCaido) Transmision += Avance(dt, hayAliado, hayOficial);
            if (Transmision >= SegundosDeTransmision) { AvisoUnico.Fijo(ClaveDeUso, null); return true; }

            string texto = "TRANSMITIENDO " + Mathf.FloorToInt(Transmision / SegundosDeTransmision * 100f) + " %";
            if (sinAliado > 0f) texto += " · VOLVÉ A LA CIMA " + Mathf.CeilToInt(SegundosParaPerderLaCima - sinAliado);
            else if (!hayAliado) texto += " · EN PAUSA: VOLVÉ A LA CIMA";
            else if (GeneradorCaido) texto += " · SIN ENERGÍA: ARRANCÁ EL GENERADOR";
            else if (hayOficial) texto += " · EL OFICIAL INTERFIERE";
            AvisoUnico.Fijo(ClaveDeTransmision, texto);
            return false;
        }

        // Si el oficial lleva demasiado tiempo interfiriendo, el objetivo pasa a ser el; si la cima queda sola, vuelve a la antena.
        Vector3 PuntoDeResistencia()
            => GeneradorCaido ? PuntoDelGenerador
             : Vivo(oficial) && relojDelOficial >= SegundosAntesDeBuscarAlOficial && sinAliadoEnLaCima < SegundosSinAliadoParaVolver
                ? oficial.transform.position - Vector3.up * SoldierMotor.PivoteSobrePiso
                : Punto("M_Antena");

        public Vector3 PuntoDelGenerador => Punto("M_Antena") + GeneradorDesdeLaAntena;

        void TickDelGenerador(float dt)
        {
            if (!GeneradorCaido)
            {
                if (cortes >= CortesDelGenerador.Length || Transmision < CortesDelGenerador[cortes] * SegundosDeTransmision) return;
                cortes++;
                GeneradorCaido = true;
                arranque = 0f;
                Avisar("SE PARÓ EL GENERADOR: IR A ARRANCARLO", 4f);
                if (Application.isPlaying) SP.Mensajeria.Suena.En(SfxKind.SirenaDeBase, PuntoDelGenerador, 0.7f, 1f);
                GameLog.Line($"[N5] Generador caido ({cortes}/{CortesDelGenerador.Length})");
                return;
            }
            if (!AliadoCerca(PuntoDelGenerador, RadioDeUso)) { AvisoUnico.Fijo(ClaveDeUso, null); return; }
            arranque = Usar(dt, arranque, SegundosParaArrancar, "ARRANCAR EL GENERADOR");
            if (arranque < SegundosParaArrancar) return;
            GeneradorCaido = false;
            AvisoUnico.Fijo(ClaveDeUso, null);
            GameLog.Line("[N5] Generador arrancado");
        }

        // Especiales a horas fijas de la resistencia.
        void Eventos()
        {
            if (evento == 0 && reloj >= 8f) { evento++; Drones(2); Avisar("DRONES SOBRE LA CIMA", 3f); }
            else if (evento == 1 && reloj >= 18f) { evento++; LlamarOficial(); }
            else if (evento == 2 && reloj >= 30f) { evento++; Drones(4); Avisar("ENJAMBRE DE DRONES", 3f); }
            else if (evento == 3 && reloj >= 45f) { evento++; LlamarMula(); }
            else if (evento == 4 && reloj >= 65f) { evento++; Drones(3); }
        }

        void Drones(int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                var s = Aparecer("Dron_N5_" + (apariciones + 1), "dron", i, null);
                if (s != null) EnemigoDron.Aplicar(s);
            }
        }

        void LlamarOficial()
        {
            oficial = Aparecer("Oficial_N5", "oficial", 0, null);
            if (oficial == null) return;
            EnemigoOficial.Aplicar(oficial);
            Avisar("UN OFICIAL INTERFIERE LA SEÑAL: BAJALO", 4f);
        }

        void LlamarMula()
        {
            var s = Aparecer("Mula_N5", "norte", 1, null);
            if (s == null) return;
            EnemigoMula.Aplicar(s);
            Avisar("MULA SUBIENDO POR LA RAMPA NORTE", 3f);
        }

        int Refuerzos(Vector3 punto, int cantidad)
        {
            int n = 0;
            string[] frentes = { "norte", "este", "oeste" };
            for (int i = 0; i < cantidad; i++)
                if (Aparecer("Enemigo_Refuerzo_" + (apariciones + 1), frentes[i % 3], i, Punto("M_Antena")) != null) n++;
            return n;
        }

        void LimpiarResistencia()
        {
            oleadas?.Cancelar();
            EnemigoOficial.Refuerzos = null;
            AvisoUnico.Fijo(ClaveDeTransmision, null);
        }

        // ---------------------------------------------------------------- fase 5: victoria
        void LanzarBengalas()
        {
            LimpiarResistencia();
            // La transmision ya salio: durante las bengalas la escuadra no puede caer.
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo(todos[i]) && todos[i].Team == TeamId.Player) todos[i].Health.Invulnerable = true;
            if (!Application.isPlaying) return;
            var p = Punto("M_Antena");
            CB25_Bengala.Lanzar(p + new Vector3(-7f, 2f, 0f));
            CB25_Bengala.Lanzar(p + new Vector3(0f, 2f, 7f));
            CB25_Bengala.Lanzar(p + new Vector3(7f, 2f, 0f));
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            EnemigoOficial.Refuerzos = null;
            AvisoUnico.Fijo(ClaveDeUso, null);
            AvisoUnico.Fijo(ClaveDeTransmision, null);
        }

        // ---------------------------------------------------------------- ayudas
        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive;

        Vector3 Punto(string marcador)
        {
            var m = Marcador(marcador);
            return m != null ? m.position : zonaFinal != null ? zonaFinal.transform.position : transform.position;
        }

        Soldier EnMarcador(string nombre, string marcador)
        {
            var m = Marcador(marcador);
            if (m == null) return null;
            apariciones++;
            return CrearEnemigo(nombre, m.position, m.eulerAngles.y);
        }

        // Aparece en el primer marcador M_Aparicion_<zona>_<n> lejos de la escuadra (si todos estan cerca, en el mas lejano).
        Soldier Aparecer(string nombre, string zona, int turno, Vector3? destino)
        {
            Transform elegido = null; float lejos = -1f;
            for (int i = 0; i < 3; i++)
            {
                var m = Marcador("M_Aparicion_" + zona + "_" + ((turno + i) % 3 + 1));
                if (m == null) continue;
                float d = DistanciaALaEscuadra(m.position);
                if (d > lejos) { lejos = d; elegido = m; }
                if (d >= DistanciaDeAparicion) break;
            }
            if (elegido == null) return null;
            // Zona entera encima de la escuadra: entra por el frente norte.
            if (lejos < DistanciaDeAparicion && zona != "norte") return Aparecer(nombre, "norte", turno, destino);
            apariciones++;
            return CrearEnemigo(nombre, elegido.position, elegido.eulerAngles.y, 180, destino);
        }

        static float DistanciaALaEscuadra(Vector3 p)
        {
            float d = float.MaxValue;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo(todos[i]) && todos[i].Team == TeamId.Player) d = Mathf.Min(d, Vector3.Distance(todos[i].transform.position, p));
            return d;
        }

        static Soldier Poseido()
        {
            var driver = PlayerInputDriver.Activo;
            return driver != null && driver.Brain != null ? driver.Brain.Current : null;
        }

        Vector3 PosicionDeLaEscuadra()
        {
            var yo = Poseido();
            if (yo != null) return yo.transform.position;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo(todos[i]) && todos[i].Team == TeamId.Player) return todos[i].transform.position;
            return transform.position;
        }

        // El soldado manejado (o, sin jugador, cualquiera de la escuadra) junto a un punto del piso.
        static bool AliadoCerca(Vector3 punto, float radio)
        {
            var yo = Poseido();
            if (yo != null) return Junto(yo, punto, radio);
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (todos[i] != null && todos[i].Team == TeamId.Player && Junto(todos[i], punto, radio)) return true;
            return false;
        }

        static bool Junto(Soldier s, Vector3 punto, float radio)
        {
            if (!Vivo(s) || s.Role == RoleType.Civilian) return false;
            var d = s.transform.position - punto;
            return Mathf.Abs(d.y) <= 2.5f && d.x * d.x + d.z * d.z <= radio * radio;
        }

        // Mantener [E]: el avance se conserva al soltar.
        static float Usar(float dt, float progreso, float total, string verbo)
        {
            UiDeInteraccion.MarcarObjetivo();
            if (OperacionTerminal.EMantenida())
            {
                progreso += dt;
                UiDeInteraccion.Marcar();
                AvisoUnico.Fijo(ClaveDeUso, verbo + " " + Mathf.Min(100, Mathf.FloorToInt(progreso / total * 100f)) + " %");
            }
            else AvisoUnico.Fijo(ClaveDeUso, "MANTENÉ [E] PARA " + verbo);
            return progreso;
        }
    }
}
