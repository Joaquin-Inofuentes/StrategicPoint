using UnityEngine;

namespace SP.Moba
{
    // Conducta externa opcional (GOAP, Ai/Goap/Modos): true = este turno ya lo decidio.
    public interface IConductaDeBot { bool Pensar(SimMoba s); }

    // Cerebro de un heroe. Tambien el del jugador, pero en ese caso queda apagado (Activo = false).
    public sealed class BotMoba
    {
        public bool Activo = true;
        public readonly int Puesto;        // 0 superior, 1 central, 2 y 3 inferior, 4 selva
        public int Carril;
        public string Estado = "carril";
        public IConductaDeBot Conducta;
        readonly UnidadHeroe yo;
        readonly Dificultad dif;
        float proximo;
        bool retirandose;

        public BotMoba(UnidadHeroe h, int puesto, Dificultad d)
        {
            yo = h; Puesto = puesto; dif = d;
            Carril = puesto == 0 ? 0 : puesto == 1 ? 1 : puesto <= 3 ? 2 : 1;
        }

        float Reaccion => dif == Dificultad.Facil ? 0.75f : dif == Dificultad.Normal ? 0.35f : 0.15f;
        float Retirada => dif == Dificultad.Facil ? 0.18f : dif == Dificultad.Normal ? 0.27f : 0.33f;

        public void Muerto(SimMoba s) { retirandose = false; if (Activo) Comprar(s); }

        void Comprar(SimMoba s)
        {
            var lista = yo.Datos.Compras;
            while (yo.Objetos.Count < DatosMoba.Casillas && s.Comprar(yo, lista[Mathf.Min(yo.Objetos.Count, lista.Length - 1)])) { }
        }

        public void Paso(SimMoba s, float dt)
        {
            if (!Activo) return;
            proximo -= dt;
            if (proximo > 0f) return;
            proximo = Reaccion * (0.8f + 0.4f * (float)s.Azar.NextDouble());
            Pensar(s);
        }

        void Pensar(SimMoba s)
        {
            if (Conducta != null && Conducta.Pensar(s)) return;
            if (yo.Regresando > 0f)
            {
                if (s.MasCercano(yo.Pos, 10f, x => x.Bando != yo.Bando && x is UnidadHeroe) == null) return;
                yo.Regresando = 0f;
            }
            bool enBase = s.EnLaFuente(yo, yo.Bando);
            if (enBase) Comprar(s);
            Vector2 casa = MapaMoba.Bases[(int)yo.Bando];
            var enemigo = s.MasCercano(yo.Pos, 15f, x => x.Bando != yo.Bando && x is UnidadHeroe) as UnidadHeroe;

            if (yo.Fraccion < Retirada) retirandose = true;
            if (enBase && yo.Fraccion > 0.9f) retirandose = false;
            if (yo.Fraccion > 0.7f && retirandose && !enBase && enemigo == null) retirandose = false;
            if (!retirandose && enBase && yo.Fraccion < 0.8f) { Estado = "curando"; s.OrdenMover(yo, casa + new Vector2(yo.Bando == Bando.Aurora ? 3 : -3, 0)); return; }

            if (retirandose)
            {
                Estado = "retirada";
                Habilidades(s, enemigo, true);
                if (enemigo == null && !enBase && Vector2.Distance(yo.Pos, casa) > 35f && s.Tiempo - yo.UltimoDano > 4f) s.OrdenRegresar(yo);
                else s.OrdenMover(yo, casa);
                return;
            }

            // Torre enemiga: solo se entra con tropa que aguante los tiros.
            var torre = s.MasCercano(yo.Pos, 14f, x => x.EsEstructura && x.Bando != yo.Bando);
            bool cubierto = torre == null || TropaBajo(s, torre) >= 1;
            if (torre != null && torre.Tipo == TipoDeUnidad.Torre && SimMoba.Distancia(torre, yo) < torre.Alcance + 1.5f && (!cubierto || (torre.Objetivo == yo && yo.Fraccion < 0.8f)) && dif != Dificultad.Facil)
            {
                Estado = "salir de torre";
                Vector2 fuera = yo.Pos + (yo.Pos - torre.Pos).normalized * 6f;
                s.OrdenMover(yo, fuera);
                return;
            }

            if (enemigo != null)
            {
                float mios = Fuerza(s, yo.Bando, enemigo.Pos), suyos = Fuerza(s, (Bando)(1 - (int)yo.Bando), enemigo.Pos);
                bool bajoSuTorre = torre != null && torre.Tipo == TipoDeUnidad.Torre && Vector2.Distance(enemigo.Pos, torre.Pos) < torre.Alcance;
                bool vale = (mios >= suyos * (dif == Dificultad.Facil ? 0.7f : 0.9f) || enemigo.Fraccion < 0.3f) && (!bajoSuTorre || (cubierto && enemigo.Fraccion < 0.35f));
                float d = SimMoba.Distancia(yo, enemigo);
                if (vale && d < yo.Alcance + 7f)
                {
                    Estado = "pelea";
                    var blanco = dif == Dificultad.Facil ? enemigo : MasDebil(s, yo.Alcance + 5f) ?? enemigo;
                    Habilidades(s, blanco, false);
                    // Los de distancia se alejan entre tiro y tiro de los que pegan de cerca.
                    if (dif == Dificultad.Dificil && yo.Datos.Distancia && !blanco.Datos.Distancia && SimMoba.Distancia(yo, blanco) < 5f && yo.ProximoAtaque > 0.25f)
                        s.OrdenMover(yo, yo.Pos + (yo.Pos - blanco.Pos).normalized * 4f);
                    else s.OrdenAtacar(yo, blanco);
                    return;
                }
                if (suyos > mios * 1.4f && d < 9f)
                {
                    Estado = "replegarse";
                    Habilidades(s, enemigo, true);
                    s.OrdenMover(yo, yo.Pos + (casa - yo.Pos).normalized * 8f);
                    return;
                }
            }

            // Con oro para algo grande y lejos de todo, vuelve a comprar.
            if (!enBase && enemigo == null && yo.Oro > 1600f && yo.Objetos.Count < DatosMoba.Casillas && s.Tiempo - yo.UltimoDano > 5f && yo.Fraccion < 0.65f) { Estado = "comprar"; s.OrdenRegresar(yo); return; }

            // Defensa del nucleo.
            var invasor = s.MasCercano(s.Nucleos[(int)yo.Bando].Pos, 26f, x => x.Bando != yo.Bando && x.Bando != Bando.Neutral);
            if (invasor != null && Vector2.Distance(yo.Pos, casa) < 90f) { Estado = "defensa"; Habilidades(s, invasor as UnidadHeroe, false, invasor); s.OrdenAvanzar(yo, invasor.Pos); return; }

            if (Puesto == 4 && s.Tiempo < 720f && Selva(s)) return;
            Empujar(s, torre, cubierto);
        }

        bool Selva(SimMoba s)
        {
            int mejor = -1;
            float d = float.MaxValue;
            for (int i = 0; i < 6; i++)
            {
                if (!s.HayMonstruo(i)) continue;
                if (i >= 4 && (yo.NivelDeHeroe < 8 || AliadosCerca(s, s.Monstruo(i).Pos, 25f) < 2)) continue;
                if (i < 4 && (i < 2) != (yo.Bando == Bando.Aurora)) continue;
                float e = Vector2.Distance(yo.Pos, s.Monstruo(i).Pos);
                if (i >= 4) e -= 30f;
                if (e < d) { d = e; mejor = i; }
            }
            if (mejor < 0 || yo.Fraccion < 0.45f) return false;
            var m = s.Monstruo(mejor);
            Estado = "selva";
            if (SimMoba.Distancia(yo, m) < yo.Alcance + 3f) { Habilidades(s, null, false, m); s.OrdenAtacar(yo, m); }
            else s.OrdenMover(yo, m.Pos);
            return true;
        }

        void Empujar(SimMoba s, Unidad torre, bool cubierto)
        {
            // Avanzada la partida, el equipo se junta en el carril mas roto.
            int carril = Carril;
            if (s.Tiempo > 720f)
            {
                int mejor = 99;
                for (int c = 0; c < 3; c++)
                {
                    int quedan = 0;
                    for (int t = 0; t < 3; t++) if (s.HayTorre((Bando)(1 - (int)yo.Bando), c, t)) quedan++;
                    int puntaje = quedan * 4 + (c == 1 ? 0 : 1);
                    if (puntaje < mejor) { mejor = puntaje; carril = c; }
                }
            }
            if (torre != null && cubierto && s.Vulnerable(torre) && SimMoba.Distancia(yo, torre) < yo.Alcance + 6f)
            {
                Estado = "asedio";
                s.OrdenAtacar(yo, torre);
                return;
            }
            // Rematar tropa; el que mejor juega espera al golpe justo.
            var tropa = s.MasCercano(yo.Pos, yo.Alcance + 6f, x => x.Bando != yo.Bando && x.Tipo == TipoDeUnidad.Tropa && x.Vida < yo.Ataque * (dif == Dificultad.Facil ? 0.8f : 1.1f));
            if (tropa != null && (dif != Dificultad.Facil || s.Azar.NextDouble() < 0.4)) { Estado = "rematar"; s.OrdenAtacar(yo, tropa); return; }

            // Frente: la tropa propia mas adelantada del carril.
            float frente = 0f;
            bool hay = false;
            foreach (var u in s.Unidades)
                if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando == yo.Bando && u.Carril == carril)
                {
                    float a = MapaMoba.Avance(carril, yo.Bando, u.Pos);
                    if (a > frente) { frente = a; hay = true; }
                }
            if (!hay) frente = 40f;
            float atras = yo.Datos.Distancia ? 4f : 1f;
            Vector2 puesto = MapaMoba.PuntoDeCarril(carril, yo.Bando, frente - atras);
            var cerca = s.MasCercano(yo.Pos, yo.Alcance + 4f, x => x.Bando != yo.Bando && x.Tipo == TipoDeUnidad.Tropa);
            if (cerca != null && Vector2.Distance(yo.Pos, puesto) < 12f)
            {
                Estado = "farmear";
                if (yo.Mana > yo.ManaMax * 0.55f) Habilidades(s, null, false, cerca);
                s.OrdenAtacar(yo, cerca);
                return;
            }
            Estado = "carril";
            s.OrdenAvanzar(yo, puesto);
        }

        static int TropaBajo(SimMoba s, Unidad torre)
        {
            int n = 0;
            foreach (var u in s.Unidades) if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando != torre.Bando && (u.Pos - torre.Pos).sqrMagnitude < 121f) n++;
            return n;
        }

        static float Fuerza(SimMoba s, Bando b, Vector2 p)
        {
            float f = 0f;
            foreach (var h in s.Heroes) if (h.Viva && h.Bando == b && (h.Pos - p).sqrMagnitude < 196f) f += h.Fraccion * (1f + h.NivelDeHeroe * 0.12f + h.Objetos.Count * 0.15f);
            foreach (var u in s.Unidades)
            {
                if (!u.Viva || u.Bando != b) continue;
                if (u.Tipo == TipoDeUnidad.Tropa && (u.Pos - p).sqrMagnitude < 64f) f += 0.08f;
                if (u.Tipo == TipoDeUnidad.Torre && (u.Pos - p).sqrMagnitude < 121f) f += 1.2f;
            }
            return f;
        }

        static int AliadosCercaDe(SimMoba s, Bando b, Vector2 p, float r)
        {
            int n = 0;
            foreach (var h in s.Heroes) if (h.Viva && h.Bando == b && (h.Pos - p).sqrMagnitude < r * r) n++;
            return n;
        }

        int AliadosCerca(SimMoba s, Vector2 p, float r) => AliadosCercaDe(s, yo.Bando, p, r);

        UnidadHeroe MasDebil(SimMoba s, float radio)
        {
            UnidadHeroe mejor = null;
            foreach (var h in s.Heroes)
                if (h.Viva && h.Bando != yo.Bando && SimMoba.Distancia(yo, h) < radio && (mejor == null || h.Vida < mejor.Vida)) mejor = h;
            return mejor;
        }

        // blanco: heroe enemigo (o null); otro: tropa o monstruo cuando se farmea.
        void Habilidades(SimMoba s, UnidadHeroe blanco, bool huyendo, Unidad otro = null)
        {
            if (s.Azar.NextDouble() > (dif == Dificultad.Facil ? 0.3f : dif == Dificultad.Normal ? 0.7f : 1f)) return;
            Unidad u = (Unidad)blanco ?? otro;
            Vector2 casa = MapaMoba.Bases[(int)yo.Bando];
            for (int i = 3; i >= 0; i--)
            {
                if (!s.Lista(yo, i)) continue;
                var a = yo.Datos.Habilidades[i];
                if (i == 3 && blanco == null) continue;
                switch (a.Forma)
                {
                    case FormaDeHabilidad.CurarAliado:
                        if (s.Lanzar(yo, i, yo.Pos)) return;
                        break;
                    case FormaDeHabilidad.Mejora:
                    {
                        bool curaDeEquipo = a.Curacion > 0f;
                        if (curaDeEquipo)
                        {
                            foreach (var h in s.Heroes)
                                if (h.Viva && h.Bando == yo.Bando && h.Fraccion < 0.55f && Vector2.Distance(h.Pos, yo.Pos) < a.Radio) { s.Lanzar(yo, i, yo.Pos); return; }
                        }
                        else if (blanco != null && SimMoba.Distancia(yo, blanco) < 10f) { s.Lanzar(yo, i, yo.Pos); return; }
                        break;
                    }
                    case FormaDeHabilidad.Salto:
                        if (huyendo) { if (s.Lanzar(yo, i, yo.Pos + (casa - yo.Pos).normalized * a.Alcance)) return; }
                        else if (blanco != null && SimMoba.Distancia(yo, blanco) < a.Alcance + 1f && (!yo.Datos.Distancia || blanco.Fraccion < 0.35f))
                        {
                            if (s.Lanzar(yo, i, Apuntar(s, blanco, 40f))) return;
                        }
                        break;
                    default:
                    {
                        if (u == null || !u.Viva || u.EsEstructura) break;
                        float d = Vector2.Distance(yo.Pos, u.Pos);
                        float alcance = a.Forma == FormaDeHabilidad.ZonaPropia ? a.Radio * 0.85f : a.Forma == FormaDeHabilidad.Torreta ? 12f : a.Alcance;
                        // El tiro largo solo remata: nadie lo gasta en un heroe sano desde lejos.
                        if (a.Alcance > 30f) alcance = blanco != null && blanco.Fraccion < 0.45f ? a.Alcance : 18f;
                        if (d > alcance) break;
                        float vel = a.Forma == FormaDeHabilidad.Proyectil ? (a.Alcance > 30f ? 34f : 22f) : 100f;
                        if (s.Lanzar(yo, i, Apuntar(s, u, vel), u)) return;
                        break;
                    }
                }
            }
        }

        Vector2 Apuntar(SimMoba s, Unidad u, float velocidad)
        {
            Vector2 p = u.Pos;
            if (u is UnidadHeroe h && h.Orden != Orden.Nada && dif != Dificultad.Facil && SimMoba.Distancia(yo, u) > 4f)
                p += h.Mira * h.Velocidad * (Vector2.Distance(yo.Pos, u.Pos) / velocidad) * (dif == Dificultad.Dificil ? 1f : 0.5f);
            float error = dif == Dificultad.Facil ? 2.8f : dif == Dificultad.Normal ? 1.1f : 0.25f;
            return p + new Vector2((float)s.Azar.NextDouble() - 0.5f, (float)s.Azar.NextDouble() - 0.5f) * (2f * error);
        }
    }
}
