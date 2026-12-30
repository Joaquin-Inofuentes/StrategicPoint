using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Rts
{
    // Lo que cambia entre dificultades.
    public sealed class PerfilDeIA
    {
        public string Nombre;
        public float Ingreso, Reaccion, PrimerAtaque;
        public int Obreros, Ola, OlaExtra, Torretas, Cuarteles;
        public bool Mejoras, Vehiculos;

        // Lo que el menu le cuenta al jugador: la ventaja o desventaja de recursos del rival se declara.
        public string Resumen
        {
            get
            {
                int pct = Mathf.RoundToInt((Ingreso - 1f) * 100f);
                string ingreso = pct == 0 ? "recolecta igual que vos" : pct > 0 ? "recolecta " + pct + "% mas que vos" : "recolecta " + -pct + "% menos que vos";
                return "El rival " + ingreso + " y prepara su primer ataque a los " + Mathf.RoundToInt(PrimerAtaque / 60f) + " minutos.";
            }
        }

        public static readonly PerfilDeIA[] Todos =
        {
            new PerfilDeIA { Nombre = "FACIL", Ingreso = 0.7f, Reaccion = 3f, PrimerAtaque = 360f, Obreros = 7, Ola = 8, OlaExtra = 2, Torretas = 1, Cuarteles = 1, Mejoras = false, Vehiculos = false },
            new PerfilDeIA { Nombre = "NORMAL", Ingreso = 1f, Reaccion = 1.5f, PrimerAtaque = 240f, Obreros = 10, Ola = 10, OlaExtra = 4, Torretas = 2, Cuarteles = 2, Mejoras = true, Vehiculos = true },
            new PerfilDeIA { Nombre = "DIFICIL", Ingreso = 1.35f, Reaccion = 0.7f, PrimerAtaque = 200f, Obreros = 13, Ola = 12, OlaExtra = 6, Torretas = 2, Cuarteles = 3, Mejoras = true, Vehiculos = true },
        };
    }

    // Comandante rival: economia, construccion, tropas, mejoras, defensa y oleadas. Juega con las mismas reglas que el jugador.
    public sealed class RtsIA
    {
        public const float EsperaMaximaDeOla = 90f;
        public const int CupoMinimoDeAtaque = 6;
        public readonly TeamId Bando;
        public readonly PerfilDeIA Perfil;
        public int Ataques { get; private set; }
        public float MomentoDelPrimerAtaque { get; private set; } = -1f;   // -1: todavia no ataco
        readonly RtsDirector d;
        float reloj, proximoAtaque;
        int producidas;
        bool atacando;
        readonly List<RtsUnidad> obreros = new List<RtsUnidad>(), ejercito = new List<RtsUnidad>();

        public RtsIA(RtsDirector director, TeamId bando, int dificultad)
        {
            d = director; Bando = bando;
            Perfil = PerfilDeIA.Todos[Mathf.Clamp(dificultad, 0, 2)];
            d.Bando(bando).FactorDeIngreso = Perfil.Ingreso;
            proximoAtaque = Perfil.PrimerAtaque;
        }

        Vector3 Casa => d.Mapa.Bases[(int)Bando];

        public void Tick(float dt)
        {
            reloj -= dt;
            if (reloj > 0f) return;
            reloj = Perfil.Reaccion;
            obreros.Clear(); ejercito.Clear();
            foreach (var u in d.Unidades)
            {
                if (u.Bando != Bando || !u.Viva) continue;
                (u.Tipo == TipoDeUnidad.Obrero ? obreros : ejercito).Add(u);
            }
            Economia();
            Obras();
            Tropas();
            Mejorar();
            Guerra();
        }

        void Economia()
        {
            var centro = d.Buscar(Bando, TipoDeEdificio.Centro);
            if (centro != null && obreros.Count + centro.Cola.Count < Perfil.Obreros) d.Entrenar(centro, TipoDeUnidad.Obrero);
            int enCombustible = 0;
            foreach (var o in obreros) if (o.Orden == Orden.Recolectar && o.Veta != null && o.Veta.Tipo == TipoDeRecurso.Combustible) enCombustible++;
            var b = d.Bando(Bando);
            int quiero = b.Combustible > 400 ? 1 : Mathf.Max(2, obreros.Count / 3);
            foreach (var o in obreros)
            {
                if (o.Orden == Orden.Construir) continue;
                if (o.Orden != Orden.Recolectar)
                {
                    var tipo = enCombustible < quiero ? TipoDeRecurso.Combustible : TipoDeRecurso.Chatarra;
                    var v = d.VetaCercana(Casa, tipo) ?? d.VetaCercana(Casa, null);
                    d.Recolectar(o, v);
                    if (tipo == TipoDeRecurso.Combustible) enCombustible++;
                }
                else if (enCombustible < quiero && o.Veta != null && o.Veta.Tipo == TipoDeRecurso.Chatarra && o.Carga == 0)
                {
                    var v = d.VetaCercana(Casa, TipoDeRecurso.Combustible);
                    if (v != null) { d.Recolectar(o, v); enCombustible++; }
                }
            }
        }

        int Cuantos(TipoDeEdificio t)
        {
            int n = 0;
            foreach (var e in d.Edificios) if (e.Bando == Bando && e.Tipo == t && e.Viva) n++;
            return n;
        }

        void Obras()
        {
            // Una obra por vez; la sin terminar recupera obrero si el suyo murio.
            foreach (var e in d.Edificios)
            {
                if (e.Bando != Bando || e.Listo || !e.Viva) continue;
                foreach (var o in obreros) if (o.Obra == e) return;
                var libre = Obrero(e.Posicion);
                if (libre != null) d.Levantar(libre, e);
                return;
            }
            if (d.CupoTotal(Bando) < RtsCatalogo.CupoMaximo && d.CupoTotal(Bando) - d.CupoUsado(Bando) < 5) { Levantar(TipoDeEdificio.Vivienda, -10f); return; }
            if (Cuantos(TipoDeEdificio.Cuartel) == 0) { Levantar(TipoDeEdificio.Cuartel, 12f); return; }
            if (Cuantos(TipoDeEdificio.Torreta) < Perfil.Torretas && d.Tiempo > 100f) { Levantar(TipoDeEdificio.Torreta, 16f); return; }
            if (Perfil.Mejoras && Cuantos(TipoDeEdificio.Arsenal) == 0 && d.Tiempo > 90f) { Levantar(TipoDeEdificio.Arsenal, -4f); return; }
            if (Perfil.Vehiculos && Cuantos(TipoDeEdificio.Fabrica) == 0 && d.Tiempo > 160f) { Levantar(TipoDeEdificio.Fabrica, 10f); return; }
            if (Cuantos(TipoDeEdificio.Cuartel) < Perfil.Cuarteles && d.Bando(Bando).Chatarra > 350) Levantar(TipoDeEdificio.Cuartel, 6f);
        }

        RtsUnidad Obrero(Vector3 p)
        {
            RtsUnidad mejor = null;
            float x = float.MaxValue;
            foreach (var o in obreros)
            {
                if (o.Orden == Orden.Construir) continue;
                float dd = (o.Posicion - p).sqrMagnitude + (o.Carga > 0 ? 400f : 0f);
                if (dd < x) { x = dd; mejor = o; }
            }
            return mejor;
        }

        // Busca sitio en anillos alrededor de la base, empezando hacia el frente ('avance' > 0) o hacia atras.
        public Vector3? Sitio(TipoDeEdificio t, float avance)
        {
            var frente = -Casa.normalized;
            var centro = Casa + frente * avance;
            for (float r = 0f; r <= 34f; r += 3f)
                for (int i = 0; i < (r == 0f ? 1 : 16); i++)
                {
                    var p = centro + Quaternion.Euler(0f, i * 22.5f, 0f) * frente * r;
                    if (d.PuedeUbicar(t, p)) return p;
                }
            return null;
        }

        void Levantar(TipoDeEdificio t, float avance)
        {
            if (!d.RequisitosDe(Bando, t) || !d.Bando(Bando).Alcanza(RtsCatalogo.De(t).Costo)) return;
            var p = Sitio(t, avance);
            if (!p.HasValue) return;
            var o = Obrero(p.Value);
            if (o != null) d.Construir(Bando, t, p.Value, new[] { o });
        }

        static readonly TipoDeUnidad[] Infanteria = { TipoDeUnidad.Fusilero, TipoDeUnidad.Fusilero, TipoDeUnidad.Asalto, TipoDeUnidad.Fusilero, TipoDeUnidad.Francotirador, TipoDeUnidad.Medico, TipoDeUnidad.Asalto, TipoDeUnidad.Ametrallador, TipoDeUnidad.Fusilero, TipoDeUnidad.Granadero };

        // Con la opcion prendida, uno de cada cuatro reclutas es un tipo especializado del Cuartel; los dos bandos usan la misma regla.
        const int UnEspecialistaCada = 4;
        static TipoDeUnidad[] delCuartel;
        TipoDeUnidad Especialista()
        {
            if (delCuartel == null)
            {
                var l = new List<TipoDeUnidad>();
                foreach (var f in SP.Tropa.CatalogoDeTropa.Tipos) if (RtsCatalogo.ProductorDe(f.Familia) == TipoDeEdificio.Cuartel) l.Add(RtsCatalogo.De(f.Clase));
                delCuartel = l.ToArray();
            }
            return delCuartel[producidas / UnEspecialistaCada * 5 % delCuartel.Length];
        }

        void Tropas()
        {
            var b = d.Bando(Bando);
            // Ahorra para la primera fabrica antes de seguir sacando infanteria.
            bool ahorrando = Perfil.Vehiculos && d.Tiempo > 160f && Cuantos(TipoDeEdificio.Fabrica) == 0 && ejercito.Count >= 8;
            foreach (var e in d.Edificios)
            {
                if (e.Bando != Bando || !e.Listo || e.Cola.Count >= 2 || !e.Viva) continue;
                if (e.Tipo == TipoDeEdificio.Fabrica)
                {
                    if (!d.Entrenar(e, TipoDeUnidad.Tanque) && b.Chatarra > 250) d.Entrenar(e, TipoDeUnidad.Todoterreno);
                }
                else if (e.Tipo == TipoDeEdificio.Cuartel && !ahorrando)
                {
                    var t = SP.Tropa.EspecialistasDelRival.Activos && producidas % UnEspecialistaCada == UnEspecialistaCada - 1 ? Especialista() : Infanteria[producidas % Infanteria.Length];
                    var f = RtsCatalogo.De(t);
                    if ((f.Requiere.HasValue && !d.TieneEdificio(Bando, f.Requiere.Value)) || b.Combustible < f.Costo.Combustible) t = TipoDeUnidad.Fusilero;
                    if (d.Entrenar(e, t)) producidas++;
                }
            }
        }

        static readonly Mejora[] OrdenDeMejoras = { Mejora.Municion1, Mejora.Blindaje1, Mejora.Cosecha, Mejora.Marcha, Mejora.Asedio, Mejora.Municion2, Mejora.Blindaje2, Mejora.Optica };

        void Mejorar()
        {
            if (!Perfil.Mejoras) return;
            var a = d.Buscar(Bando, TipoDeEdificio.Arsenal);
            if (a == null || a.Cola.Count > 0 || ejercito.Count < 5) return;
            foreach (var m in OrdenDeMejoras) if (d.Investigar(a, m)) return;
        }

        void Guerra()
        {
            var rival = RtsDirector.Rival(Bando);
            // Defensa: alguien pegandole a un edificio propio.
            foreach (var e in d.Edificios)
            {
                if (e.Bando != Bando || d.Tiempo - e.UltimoGolpe > 6f) continue;
                foreach (var u in ejercito)
                    if (u.Orden == Orden.Quieto || (Vector3.Distance(u.Posicion, e.Posicion) < 50f && u.Orden != Orden.Atacar))
                        if (Vector3.Distance(u.Destino, e.Posicion) > 10f || u.Orden == Orden.Quieto) d.Ordenar(u, Orden.AtacarMover, e.Posicion + (-e.Posicion).normalized * (e.Radio + 2f));
                return;
            }
            int cupo = 0;
            foreach (var u in ejercito) cupo += u.Ficha.Cupo;
            int umbral = Mathf.Min(Perfil.Ola + Perfil.OlaExtra * Ataques, 30);
            // Si no junta la ola (la estan frenando), sale igual con lo que tenga: un rival que nunca ataca no juega.
            bool tarde = d.Tiempo >= proximoAtaque + EsperaMaximaDeOla && cupo >= CupoMinimoDeAtaque;
            if (!atacando && d.Tiempo >= proximoAtaque && (cupo >= umbral || tarde || d.CupoTotal(Bando) - d.CupoUsado(Bando) < 2 && d.CupoTotal(Bando) >= RtsCatalogo.CupoMaximo))
            {
                atacando = true;
                if (Ataques++ == 0) MomentoDelPrimerAtaque = d.Tiempo;
            }
            if (!atacando) return;
            if (cupo < 5) { atacando = false; proximoAtaque = d.Tiempo + 60f; return; }
            var objetivo = d.Buscar(rival, TipoDeEdificio.Centro, false);
            if (objetivo == null) return;
            var punto = objetivo.Posicion + (Casa - objetivo.Posicion).normalized * (objetivo.Radio + 3f);
            foreach (var u in ejercito)
                if (u.Orden == Orden.Quieto || (u.Orden == Orden.AtacarMover && Vector3.Distance(u.Destino, punto) > 14f))
                {
                    if (Vector3.Distance(u.Posicion, objetivo.Posicion) < 22f) d.Atacar(u, objetivo);
                    else d.Ordenar(u, Orden.AtacarMover, punto + new Vector3((u.Posicion.x % 3f), 0f, (u.Posicion.z % 3f)));
                }
        }
    }
}
