using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Mision;
using SP.Niveles;
using SP.Player;
using SP.Red;
using SP.Tropa;

namespace SP.Campana
{
    // Interpreta una mision de la libreta sobre cualquier mapa. No conoce ninguna mision en particular: solo los ocho tipos de objetivo.
    public sealed class DirectorDeMision : DirectorDeNivelBase
    {
        public const float RadioDeZona = 8f, RadioDeAyuda = 6f, DistanciaDeSalida = 34f, SegundosParaPerderElLugar = 20f, EsperaDeRezagados = 25f;
        public const float SeguridadAlAparecer = 16f, FraccionAlLevantarse = 0.5f;
        public const int TopeDeRivales = 14, VidaDeRival = 150, VidaDeVecino = 90;

        public MisionDeActo Mision { get; private set; }
        public int Cuenta { get; private set; }          // evacuados, auxiliados o puntos vistos del objetivo en curso
        public int Salvados { get; private set; }        // en toda la mision: es lo que anota la libreta
        public int Perdidos { get; private set; }
        public float Avance => zona != null ? zona.Progreso : 0f;
        public ObjetivoDeMision Objetivo => Mision != null && FaseCruda < Mision.Objetivos.Length ? Mision.Objetivos[FaseCruda] : null;
        public IReadOnlyList<Soldier> Gente => gente;
        public IReadOnlyList<Vector3> PorReconocer => reconocer;

        LugaresDeMapa lugares;
        GameObject prefabAliado;
        ZonaDeObjetivo zona;
        Oleadas oleadas;
        Asalto asalto;
        readonly List<Soldier> gente = new List<Soldier>();       // vecinos o heridos del objetivo en curso
        readonly List<Vector3> reconocer = new List<Vector3>();
        ushort vistos;
        float abandono, espera;
        int creados;
        public MonstruosDeMision Monstruos { get; private set; }   // null: esta mision o este objetivo no los lleva

        protected override string ClaveDeNivel => Mision != null ? Mision.Id : "MISION";
        protected override int IdDeProgreso => MisionActiva.IdDeProgresoBase + (Mision != null ? Mision.Numero : 0);

        public void Configurar(MisionDeActo mision, LugaresDeMapa dondeEsta, GameObject aliado, GameObject enemigo, Transform raiz)
        {
            Mision = mision; lugares = dondeEsta; prefabAliado = aliado; prefabEnemigo = enemigo;
            raizEnemigos = raiz != null ? raiz : transform;
        }

        public Vector3 En(Lugar l) => EnLaMalla(lugares.En(l), 14f);

        static Vector3 EnLaMalla(Vector3 p, float radio) => NavMesh.SamplePosition(p, out var hit, radio, NavMesh.AllAreas) ? hit.position : p;

        protected override void DefinirFases()
        {
            zona = new GameObject("ZonaDeMision").AddComponent<ZonaDeObjetivo>();
            zona.transform.SetParent(transform, false);
            zona.radio = RadioDeZona; zona.altura = 5f;
            Cuenta = Salvados = Perdidos = creados = 0;
            for (int i = 0; i < Mision.Objetivos.Length; i++)
            {
                var o = Mision.Objetivos[i];
                var f = AgregarFase(o.Tipo.ToString().ToLowerInvariant() + i, o.Texto, () => PuntoDe(o), dt => Cumplir(o, dt));
                f.alEntrar = () => Empezar(o);
                f.alForzar = () => Resolver(o);
                f.limite = o.Limite;
                f.motivoAlAgotar = "NO LLEGARON A TIEMPO";
            }
        }

        // ---------------------------------------------------------------- objetivos
        void Empezar(ObjetivoDeMision o)
        {
            var centro = En(o.Donde);
            zona.transform.position = centro;
            zona.Reiniciar();
            gente.Clear(); reconocer.Clear();
            oleadas = null; asalto = null; Cuenta = 0; vistos = 0; abandono = 0f; espera = 0f;
            if (!Sesion.TengoAutoridad) return;
            // Desde su objetivo hasta el final de la mision: uno corto no los deja sin salir.
            var manada = MonstruosDeCampana.De(Mision);
            int cual = Array.IndexOf(Mision.Objetivos, o), desde = MonstruosDeCampana.ObjetivoDe(Mision);
            if (manada == null || desde < 0 || cual < desde) Monstruos = null;
            else if (cual == desde)
                Monstruos = new MonstruosDeMision(manada, Dificultad.Cantidad(manada.Cantidad), Mision.Numero + 1);
            switch (o.Tipo)
            {
                case TipoDeObjetivo.Tomar:
                case TipoDeObjetivo.Sabotear: Guarnecer(o, centro); break;
                case TipoDeObjetivo.Limpiar: asalto = new Asalto("Rival_" + Mision.Id, centro, TandasDeAsalto(o), (nombre, pos) => Rival(o, pos, centro), PosicionDelEquipo); break;
                case TipoDeObjetivo.Aguantar: oleadas = new Oleadas(TandasDeDefensa(o), (tanda, n) => RivalDeOleada(o, tanda, n, centro), TopeDeRivales) { EsperaSinEnemigos = 3f }; break;
                case TipoDeObjetivo.Evacuar: Aparecer(o.Cantidad, centro, false); break;
                case TipoDeObjetivo.Auxiliar: Aparecer(o.Cantidad, centro, true); break;
                case TipoDeObjetivo.Reconocer: SumarPuntos(o.Cantidad); break;
            }
        }

        bool Cumplir(ObjetivoDeMision o, float dt)
        {
            if (!Sesion.TengoAutoridad) return false;   // la fase la dicta el anfitrion (Replicar)
            if (Monstruos != null && PosicionDelEquipo() is Vector3 equipo) Monstruos.Tick(dt, equipo, prefabEnemigo, raizEnemigos, (t, s) => Avisar(t, s));
            switch (o.Tipo)
            {
                case TipoDeObjetivo.Llegar: return zona.HayAliado;
                case TipoDeObjetivo.Tomar: return zona.Tomada(dt, o.Segundos);
                case TipoDeObjetivo.Sabotear:
                    if (!zona.Tomada(dt, o.Segundos)) return false;
                    if (Application.isPlaying) CB24_Mortero.Impactar(zona.transform.position);
                    return true;
                case TipoDeObjetivo.Limpiar: asalto.Tick(); return asalto.Completo;
                case TipoDeObjetivo.Aguantar: return Resistir(o, dt);
                case TipoDeObjetivo.Evacuar: return Acompanar(o);
                case TipoDeObjetivo.Auxiliar: return Levantar(o);
                default: return MirarPuntos();
            }
        }

        // Pasa cuando se cumplio el tiempo y salieron todas las tandas. Un lugar tomado por el rival sin nadie propio se pierde.
        bool Resistir(ObjetivoDeMision o, float dt)
        {
            oleadas.Tick(dt);
            bool solo = zona.Contar(TeamId.Enemy) > 0 && !zona.HayAliado;
            abandono = solo ? abandono + dt : 0f;
            if (abandono >= SegundosParaPerderElLugar) { Perder("SE PERDIO EL LUGAR", CausaDeDerrota.ObjetivoFallido); return false; }
            zona.Tomada(zona.HayAliado ? dt : 0f, o.Segundos);
            if (zona.Progreso < o.Segundos || !oleadas.TodasLanzadas) return false;
            // Un rezagado que no encuentra el camino no deja la mision colgada: aguantado el tiempo, se lo espera un rato y se sigue.
            espera += dt;
            return oleadas.Vivos <= 1 || espera >= EsperaDeRezagados;
        }

        bool Acompanar(ObjetivoDeMision o)
        {
            var salida = En(Lugar.Base);
            int vivos = 0, a_salvo = 0;
            foreach (var s in gente)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                vivos++;
                if (Plano(s.transform.position, salida) <= RadioDeZona) { a_salvo++; continue; }
                var c = s.Brain;
                if (c == null || c.State == SP.Ai.AiState.Follow) continue;
                var guia = PropioCerca(s.transform.position, RadioDeAyuda);
                if (guia != null) c.IssueFollowOrder(guia, new Vector3((s.Id % 3 - 1) * 1.4f, 0f, -2f - s.Id % 2));
            }
            Cuenta = a_salvo;
            if (vivos * 2 < gente.Count) { Perder("NO LLEGARON: ERAN LOS QUE HABIA QUE CUIDAR", CausaDeDerrota.CivilMuerto); return false; }
            if (vivos == 0 || a_salvo < vivos) return false;
            Anotar(a_salvo);
            foreach (var s in gente) if (s != null && s.Brain != null) s.Brain.CancelOrder();
            return true;
        }

        // Los heridos estan caidos: los levanta el medico o cualquiera con [E], el mismo auxilio de todo el juego.
        bool Levantar(ObjetivoDeMision o)
        {
            int de_pie = 0, murieron = 0;
            foreach (var s in gente)
            {
                if (s == null || s.Health == null || s.Health.MuerteDefinitiva) { murieron++; continue; }
                if (!s.Health.IsAlive) continue;
                de_pie++;
                if (s.Brain != null && s.Brain.State == SP.Ai.AiState.Patrol) s.Brain.IssueMoveOrder(En(Lugar.Base));
            }
            Cuenta = de_pie;
            // Esperan estabilizados a que lleguen; el que se levanta y vuelve a caer tiene los 10 s de cualquiera.
            if (murieron * 2 > gente.Count) { Perder("NO LLEGARON: ERAN LOS QUE HABIA QUE CUIDAR", CausaDeDerrota.CivilMuerto); return false; }
            if (de_pie == 0 || de_pie + murieron < gente.Count) return false;
            Anotar(de_pie);
            return true;
        }

        bool MirarPuntos()
        {
            for (int i = 0; i < reconocer.Count; i++)
            {
                if ((vistos & (1 << i)) != 0) continue;
                zona.transform.position = reconocer[i];
                if (!zona.HayAliado) continue;
                vistos |= (ushort)(1 << i);
                Cuenta++;
                if (Application.isPlaying && Cuenta < reconocer.Count) Avisar($"PUNTO {Cuenta}/{reconocer.Count}", 2.5f);
            }
            return Cuenta >= reconocer.Count;
        }

        Vector3 PuntoDe(ObjetivoDeMision o)
        {
            switch (o.Tipo)
            {
                case TipoDeObjetivo.Limpiar: return asalto != null ? asalto.Punto : En(o.Donde);
                case TipoDeObjetivo.Reconocer:
                    var yo = PosicionDelEquipo() ?? En(Lugar.Base);
                    var mejor = En(o.Donde); float d = float.MaxValue;
                    for (int i = 0; i < reconocer.Count; i++)
                        if ((vistos & (1 << i)) == 0 && Plano(reconocer[i], yo) < d) { d = Plano(reconocer[i], yo); mejor = reconocer[i]; }
                    return mejor;
                case TipoDeObjetivo.Evacuar:
                    // Primero a buscarlos; cuando ya vienen todos detras, a la base.
                    foreach (var s in gente)
                        if (s != null && s.Health.IsAlive && s.Brain != null && s.Brain.State != SP.Ai.AiState.Follow && Plano(s.transform.position, En(Lugar.Base)) > RadioDeZona) return s.transform.position;
                    return En(Lugar.Base);
                case TipoDeObjetivo.Auxiliar:
                    foreach (var s in gente) if (Reanimacion.EstaCaido(s)) return s.transform.position;
                    return En(o.Donde);
                default: return En(o.Donde);
            }
        }

        // Salta el objetivo dejando el mundo como si se hubiera cumplido (REINTENTAR y pruebas).
        void Resolver(ObjetivoDeMision o)
        {
            oleadas?.Cancelar();
            foreach (var s in gente)
            {
                if (s == null) continue;
                if (Reanimacion.EstaCaido(s)) Reanimacion.Ejecutar(s, FraccionAlLevantarse);
                Salvados++;
            }
        }

        void Anotar(int cuantos)
        {
            Salvados += cuantos;
            Perdidos += gente.Count - cuantos;
            GameLog.Line($"[Campana] {Mision.Id}: {cuantos} de {gente.Count} a salvo");
        }

        // ---------------------------------------------------------------- gente y rivales
        void Aparecer(int cuantos, Vector3 centro, bool heridos)
        {
            for (int i = 0; i < cuantos; i++)
            {
                var p = centro + Quaternion.Euler(0f, i * 360f / cuantos, 0f) * Vector3.forward * (2f + i % 2 * 1.6f);
                var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
                {
                    Prefab = prefabAliado, Padre = raizEnemigos, Nombre = (heridos ? "Herido_" : "Vecino_") + (++creados), Bando = TeamId.Player,
                    Clase = heridos ? ClaseDeTropa.Miliciano : ClaseDeTropa.SinDefinir, Rol = heridos ? (RoleType?)null : RoleType.Civilian,
                    Vida = VidaDeVecino, Punto = EnLaMalla(p, 5f), Rumbo = Quaternion.Euler(0f, i * 67f, 0f), RadioDeMalla = 5f,
                });
                if (s == null) continue;
                if (s.Brain != null && !heridos) s.Brain.Pasivo = true;
                if (heridos) { s.Health.AplicarDanoDeGuion(s.Health.Current); s.Estabilizado = true; }   // lo tiene que ir a buscar el equipo
                gente.Add(s);
            }
        }

        void SumarPuntos(int cuantos)
        {
            foreach (var l in new[] { Lugar.Oeste, Lugar.Centro, Lugar.Este, Lugar.Lejos })
                if (reconocer.Count < cuantos) reconocer.Add(En(l));
        }

        // Los que cuidan el lugar, repartidos alrededor. Con especial, el ultimo.
        void Guarnecer(ObjetivoDeMision o, Vector3 centro)
        {
            int n = Dificultad.Cantidad(o.Rivales.Length);
            for (int i = 0; i < n; i++)
            {
                var s = Rival(o, centro + Quaternion.Euler(0f, i * 360f / n, 0f) * Vector3.forward * (4f + i % 2 * 3f), centro);
                if (s != null && i == n - 1) ComposicionDeEnemigos.Aplicar(o.Refuerzo, s);
            }
        }

        static Especial[][] TandasDeAsalto(ObjetivoDeMision o)
        {
            int n = Mathf.Max(2, Dificultad.Cantidad(o.Rivales.Length));
            var ultima = new Especial[Mathf.Max(2, n - 1)];
            ultima[ultima.Length - 1] = o.Refuerzo;
            return new[] { new Especial[n], ultima };
        }

        static List<Oleada> TandasDeDefensa(ObjetivoDeMision o)
        {
            var l = new List<Oleada>();
            for (int i = 0; i < o.Cantidad; i++)
                l.Add(new Oleada(i == 0 ? 4f : o.Segundos / o.Cantidad * 0.8f, Dificultad.Cantidad(o.Rivales.Length + i), 1.2f, i == o.Cantidad - 1 ? "ultima" : null));
            return l;
        }

        Soldier RivalDeOleada(ObjetivoDeMision o, Oleada tanda, int n, Vector3 centro)
        {
            var frente = En(Lugar.Frente) - centro; frente.y = 0f;
            var rumbo = frente.sqrMagnitude > 1f ? frente.normalized : Vector3.forward;
            var p = centro + Quaternion.Euler(0f, (n % 5 - 2) * 22f, 0f) * rumbo * DistanciaDeSalida;
            var s = Rival(o, Lejos(p, centro), centro);
            if (s != null && tanda.Zona == "ultima" && o.Refuerzo != Especial.Ninguno && ComposicionDeEnemigos.Aplicar(o.Refuerzo, s)) tanda.Zona = null;   // uno solo
            return s;
        }

        // Nadie aparece encima del equipo.
        Vector3 Lejos(Vector3 p, Vector3 centro)
        {
            var yo = PosicionDelEquipo();
            if (yo.HasValue && Plano(p, yo.Value) < SeguridadAlAparecer) p = centro + (p - yo.Value).normalized * DistanciaDeSalida;
            return EnLaMalla(p, 10f);
        }

        int turno;
        Soldier Rival(ObjetivoDeMision o, Vector3 pos, Vector3 hacia)
        {
            var clase = o.Rivales[turno++ % o.Rivales.Length];
            return CrearEnemigo($"Rival_{Mision.Id}_{++creados}", pos, 180f, Mathf.RoundToInt(VidaDeRival * CatalogoDeTropa.De(clase).Aguante), hacia, clase);
        }

        // ---------------------------------------------------------------- equipo
        static float Plano(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        // El propio en pie mas cercano: en co-op puede ser el de cualquiera de los jugadores.
        Soldier PropioCerca(Vector3 p, float radio) => ActorRegistry.FindNearest(p, s => s.Team == TeamId.Player && s.Role != RoleType.Civilian && !gente.Contains(s)
            && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && Plano(s.transform.position, p) <= radio);

        static Vector3? PosicionDelEquipo()
        {
            var d = PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            if (yo != null) return yo.transform.position;
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) return s.transform.position;
            return null;
        }

        // ---------------------------------------------------------------- red
        public EstadoDeMision Capturar() => new EstadoDeMision
        {
            Mision = (byte)Mision.Numero, Fase = (byte)FaseCruda, Cuenta = (byte)Mathf.Min(255, Cuenta), Vistos = vistos,
            Reloj = Reloj, Avance = Avance, Restante = TiempoRestante, Terminada = Terminado, Victoria = Victoria,
        };

        // En quien no simula: avanza hasta la fase del anfitrion y copia los contadores.
        public void Replicar(in EstadoDeMision e)
        {
            Iniciar();
            while (!Terminado && FaseCruda < e.Fase && FaseCruda < CantidadDeFases) SiguienteSinEfectos();
            Cuenta = e.Cuenta; vistos = e.Vistos;
            if (Objetivo != null && Objetivo.Tipo == TipoDeObjetivo.Reconocer && reconocer.Count == 0) SumarPuntos(Objetivo.Cantidad);
            if (!e.Terminada || Terminado) return;
            if (e.Victoria) Ganar(); else Perder("LA ESCUADRA NO PUDO", CausaDeDerrota.ObjetivoFallido);
        }

        // Lo que se lee en el cartel: "SACÁ A LAS FAMILIAS · 2/4".
        public override string TextoObjetivo
        {
            get
            {
                var o = Objetivo;
                if (o == null) return "";
                switch (o.Tipo)
                {
                    case TipoDeObjetivo.Evacuar: case TipoDeObjetivo.Auxiliar: return $"{o.Texto} · {Cuenta}/{(gente.Count > 0 ? gente.Count : o.Cantidad)}";
                    case TipoDeObjetivo.Reconocer: return $"{o.Texto} · {Cuenta}/{o.Cantidad}";
                    case TipoDeObjetivo.Tomar: case TipoDeObjetivo.Sabotear: case TipoDeObjetivo.Aguantar:
                        return Avance > 0f ? $"{o.Texto} · {Mathf.Min(100, Mathf.RoundToInt(100f * Avance / o.Segundos))}%" : o.Texto;
                    default: return o.Texto;
                }
            }
        }

        protected override string NotaDeVictoria => (Salvados > 0 ? "A salvo: " + Salvados + (Perdidos > 0 ? "   ·   Faltaron: " + Perdidos : "") + "\n" : "") + "“" + Mision.Despues + "”";
    }
}
