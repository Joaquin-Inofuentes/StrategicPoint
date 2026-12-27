using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Cadena de antenas: cada plato gira de a 45 grados y tiene que apuntar a la siguiente; la ultima, a la luz de la represa.
    public sealed class PuzleAntenas : Puzle
    {
        public readonly int[] Solucion, Puesta;
        readonly Transform[] mandos;
        public Action<int> AlGirar;

        public PuzleAntenas(Transform[] mandos, Vector3 faro, System.Random azar)
        {
            this.mandos = mandos;
            Solucion = new int[mandos.Length]; Puesta = new int[mandos.Length];
            for (int i = 0; i < mandos.Length; i++)
            {
                Vector3 d = (i + 1 < mandos.Length ? mandos[i + 1].position : faro) - mandos[i].position;
                Solucion[i] = Sector(d);
                Puesta[i] = (Solucion[i] + 1 + azar.Next(7)) % 8;   // nunca arranca resuelta
            }
            inicial = (int[])Puesta.Clone();
        }

        readonly int[] inicial;

        public static int Sector(Vector3 d) => (Mathf.RoundToInt(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg / 45f) + 8) % 8;

        // 100 apuntada; baja cuanto mas lejos esta.
        public int Senal(int k)
        {
            int d = Mathf.Abs(Puesta[k] - Solucion[k]);
            return 100 - Mathf.Min(d, 8 - d) * 23;
        }

        public int Alineadas { get { int n = 0; for (int i = 0; i < Puesta.Length; i++) if (Puesta[i] == Solucion[i]) n++; return n; } }
        public override string Estado => $"({Alineadas}/{Puesta.Length} alineadas)";
        public override string Pista => "cada plato mira a la siguiente antena y el último a la luz verde de la represa";

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < mandos.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => mandos[k].position, Radio = 1.7f,
                    Disponible = s => activo() && !Resuelto,
                    Texto = s => $"[E] Girar la antena {k + 1} (señal {Senal(k)}%)",
                    Accion = s => Girar(k)
                });
            }
        }

        public void Girar(int k)
        {
            Puesta[k] = (Puesta[k] + 1) % 8;
            AlGirar?.Invoke(k);
            if (Alineadas == Puesta.Length) Resolver();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            for (int i = 0; i < mandos.Length; i++)
                if (Puesta[i] != Solucion[i]) { paso = PasoDeBot.Frente(mandos[i]); paso.Radio = 0.45f; return true; }
            paso = default;
            return false;
        }

        public override void Reiniciar()
        {
            base.Reiniciar();
            for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = inicial[i]; AlGirar?.Invoke(i); }
        }

        public override void Forzar() { for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = Solucion[i]; AlGirar?.Invoke(i); } Resolver(); }
    }

    // Carga entre dos: uno agarra un asa y la carga solo se mueve mientras otro en pie va al lado. Pesa: los dos caminan mas lento.
    public sealed class PuzleCarga : Puzle
    {
        public const float Alcance = 1.9f, AlLado = 3f, SeSuelta = 4.5f, Llegada = 2.2f, Lastre = 0.3f;
        readonly Transform carga, destino;
        readonly Vector3 origen;
        public SupervivienteZombi Portador { get; private set; }
        public SupervivienteZombi Socio { get; private set; }
        public Action AlAgarrar, AlSoltar;
        Vector3 previaPortador, previaSocio;

        public PuzleCarga(Transform carga, Transform destino)
        {
            this.carga = carga; this.destino = destino;
            origen = carga.position;
        }

        public Transform Carga => carga;
        public override string Estado => Portador == null ? "(hacen falta dos)" : Socio == null ? "(falta el otro extremo)" : $"(a {Mathf.RoundToInt(Plano(carga.position, destino.position))} m)";
        public override string Pista => "uno la agarra y otro camina pegado a él hasta la caja de la radio";

        public override void Usables(List<Usable> lista, Func<bool> activo) => lista.Add(new Usable
        {
            Donde = () => carga.position, Radio = Alcance,
            Disponible = s => activo() && !Resuelto && Portador == null,
            Texto = s => "[E] Agarrar la batería (entre dos)",
            Accion = s => Agarrar(s)
        });

        public void Agarrar(SupervivienteZombi s)
        {
            if (Portador != null || !s.EnPie) return;
            Portador = s; Socio = null; previaPortador = s.transform.position;
            AlAgarrar?.Invoke();
        }

        public void Soltar()
        {
            if (Portador == null) return;
            Portador = null; Socio = null;
            var p = carga.position; p.y = origen.y; carga.position = p;
            AlSoltar?.Invoke();
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto || Portador == null) return;
            if (!Portador.EnPie || Portador.AgarradoPor != null || Plano(Portador.transform.position, carga.position) > SeSuelta) { Soltar(); return; }
            SupervivienteZombi socio = null;
            float mejor = AlLado;
            foreach (var s in equipo)
            {
                float d = Plano(s.transform.position, Portador.transform.position);
                if (s != Portador && s.EnPie && s.AgarradoPor == null && d <= mejor) { mejor = d; socio = s; }
            }
            if (socio != null)
            {
                if (socio != Socio) previaSocio = socio.transform.position;
                Frenar(Portador, previaPortador); Frenar(socio, previaSocio);
                Vector3 medio = (Portador.transform.position + socio.transform.position) * 0.5f;
                medio.y = origen.y + 0.35f;
                carga.position = medio;
                Vector3 eje = socio.transform.position - Portador.transform.position; eje.y = 0f;
                if (eje.sqrMagnitude > 0.04f) carga.rotation = Quaternion.LookRotation(Vector3.Cross(eje.normalized, Vector3.up));
                previaSocio = socio.transform.position;
            }
            Socio = socio;
            previaPortador = Portador.transform.position;
            if (Socio != null && Plano(carga.position, destino.position) <= Llegada) Llegar();
        }

        static void Frenar(SupervivienteZombi s, Vector3 previa)
        {
            var d = s.transform.position - previa; d.y = 0f;
            if (d.magnitude < 1f) s.Arrastrar(-d * Lastre);
        }

        void Llegar()
        {
            carga.SetPositionAndRotation(destino.position, destino.rotation);
            Portador = null; Socio = null;
            Resolver();
        }

        SupervivienteZombi Compañero(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo)
        {
            foreach (var s in equipo) if (s.EnPie && s != quien) return s;
            return null;
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            if (Portador == null) paso = new PasoDeBot { Destino = carga.position, Mira = carga.position, Radio = 1.4f, Usar = true };
            else if (Portador == lider)
                paso = new PasoDeBot { Destino = Socio != null ? destino.position : lider.transform.position, Mira = destino.position, Radio = 0.5f };
            else paso = new PasoDeBot { Destino = Portador.transform.position, Mira = carga.position, Radio = 2f };
            return true;
        }

        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto || Portador == null || Compañero(Portador, equipo) != quien) return false;
            paso = new PasoDeBot { Destino = Portador.transform.position + Portador.transform.right * 1.3f, Mira = carga.position, Radio = 0.9f };
            return true;
        }

        public override void Reiniciar()
        {
            base.Reiniciar();
            Portador = null; Socio = null;
            carga.SetPositionAndRotation(origen, Quaternion.identity);
        }

        public override void Forzar() => Llegar();
    }

    // El jefe de la estacion: se abren los hidrantes cuando El Mojon pasa cerca, y mojado las balas le entran.
    public sealed class PuzleJefe : Puzle
    {
        public const float SegundosDeChorro = 4f, SegundosDeRecarga = 9f, AlcanceDelChorro = 11f, SegundosMojado = 8f;
        readonly Transform[] hidrantes;
        readonly Func<InfectadoMojon> jefe;
        public readonly float[] Chorro, Recarga;
        public Action<int> AlAbrir;
        public Action<int, float> AlChorro;   // hidrante, fraccion restante

        public PuzleJefe(Transform[] hidrantes, Func<InfectadoMojon> jefe)
        {
            this.hidrantes = hidrantes; this.jefe = jefe;
            Chorro = new float[hidrantes.Length]; Recarga = new float[hidrantes.Length];
        }

        InfectadoMojon Vivo { get { var j = jefe(); return j != null && j.Salud.IsAlive ? j : null; } }

        public override string Estado
        {
            get
            {
                var j = Vivo;
                return j == null ? "" : $"(El Mojón {Mathf.CeilToInt(100f * j.Salud.Current / InfectadoMojon.Vida)}%{(j.Mojado > 0f ? " · ¡MOJADO, disparen!" : " · seco: mójenlo")})";
            }
        }
        public override string Pista => "atraiganlo junto a un hidrante y ábranlo: el agua dulce le ablanda la costra";

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < hidrantes.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => hidrantes[k].position, Radio = 1.8f,
                    Disponible = s => activo() && !Resuelto && Recarga[k] <= 0f,
                    Texto = s => "[E] Abrir el hidrante",
                    Accion = s => Abrir(k)
                });
            }
        }

        public void Abrir(int k)
        {
            if (Recarga[k] > 0f) return;
            Chorro[k] = SegundosDeChorro; Recarga[k] = SegundosDeRecarga;
            AlAbrir?.Invoke(k);
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            var j = jefe();
            for (int i = 0; i < hidrantes.Length; i++)
            {
                Recarga[i] -= dt;
                if (Chorro[i] <= 0f) continue;
                Chorro[i] -= dt;
                AlChorro?.Invoke(i, Mathf.Clamp01(Chorro[i] / SegundosDeChorro));
                if (j != null && j.Salud.IsAlive && Plano(j.transform.position, hidrantes[i].position) <= AlcanceDelChorro) j.Mojar(SegundosMojado);
            }
            if (j != null && !j.Salud.IsAlive) Resolver();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            var j = Vivo;
            if (Resuelto || j == null) return false;
            int mejor = -1;
            float md = float.MaxValue;
            for (int i = 0; i < hidrantes.Length; i++)
            {
                // entre los listos, el mas cercano al jefe; si ninguno, el que antes vuelve
                float d = Recarga[i] <= 0f ? Plano(j.transform.position, hidrantes[i].position) : 1000f + Recarga[i];
                if (d < md) { md = d; mejor = i; }
            }
            paso = PasoDeBot.Frente(hidrantes[mejor]);
            paso.Usar = Recarga[mejor] <= 0f && j.Mojado < 1f && md <= AlcanceDelChorro - 1.5f;
            return true;
        }

        public override void Reiniciar()
        {
            base.Reiniciar();
            for (int i = 0; i < hidrantes.Length; i++) { Chorro[i] = 0f; Recarga[i] = 0f; AlChorro?.Invoke(i, 0f); }
        }

        public override void Forzar()
        {
            var j = Vivo;
            if (j != null) { j.Mojar(SegundosMojado); j.Salud.TakeDamage(InfectadoMojon.Vida * 2, -1); }
            Resolver();
        }
    }

    // Relevo en la represa: uno bombea para sostener la presion, otro gira la traba mientras la aguja este en verde y al final se baja la
    // palanca del mando. Bombear y girar se hacen manteniendo [Usar].
    public sealed class PuzleRelevo : Puzle
    {
        public const float Alcance = 1.8f, PorSegundo = 0.16f, Fuga = 0.025f, Verde = 0.45f, SegundosDeTraba = 16f;
        readonly Transform bomba, rueda;
        public readonly PuzlePalanca Mando;
        public float Presion { get; private set; }
        public float Traba { get; private set; }
        public bool Bombeando { get; private set; }
        public bool Girando { get; private set; }
        readonly bool[] bombea = new bool[IdsDeJugador.Maximo], gira = new bool[IdsDeJugador.Maximo];
        SupervivienteZombi enLaBomba;
        public Action<float> AlPresion, AlTraba;

        public PuzleRelevo(Transform bomba, Transform rueda, Transform palanca)
        {
            this.bomba = bomba; this.rueda = rueda;
            Mando = new PuzlePalanca(palanca, "liberar las compuertas") { Puede = () => Traba >= 1f && Presion >= Verde };
            Mando.AlResolver = Resolver;
        }

        public override string Estado => Traba < 1f
            ? $"(presión {Mathf.RoundToInt(Presion * 100f)}%{(Presion >= Verde ? "" : " BAJA")} · traba {Mathf.RoundToInt(Traba * 100f)}%)"
            : Presion >= Verde ? "(traba suelta: al mando)" : "(falta presión: bombeen)";
        public override string Pista => "uno se queda en la bomba, otro gira la traba con la presión arriba de 45% y después se baja el mando";

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            lista.Add(new Usable
            {
                Donde = () => bomba.position, Radio = Alcance, Sostener = 999f,
                Disponible = s => activo() && !Resuelto,
                Texto = s => $"Mantene [E] para bombear (presión {Mathf.RoundToInt(Presion * 100f)}%)",
                Accion = s => { }
            });
            lista.Add(new Usable
            {
                Donde = () => rueda.position, Radio = Alcance, Sostener = 999f,
                Disponible = s => activo() && !Resuelto && Traba < 1f,
                Texto = s => Presion >= Verde ? $"Mantene [E] para girar la traba ({Mathf.RoundToInt(Traba * 100f)}%)" : "La traba no gira sin presión",
                Accion = s => { }
            });
            Mando.Usables(lista, () => activo() && Traba >= 1f);
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            Bombeando = Girando = false; enLaBomba = null;
            foreach (var s in equipo)
            {
                bombea[s.Jugador] = gira[s.Jugador] = false;
                if (!s.EnPie || s.AgarradoPor != null || !Sesion.Actual.TryComando(s.Jugador, out var c) || !c.Usar) continue;
                if (Plano(s.transform.position, bomba.position) <= Alcance) { Bombeando = bombea[s.Jugador] = true; enLaBomba = s; }
                else if (Plano(s.transform.position, rueda.position) <= Alcance) { Girando = gira[s.Jugador] = true; }
            }
            Presion = Mathf.Clamp01(Presion + (Bombeando ? PorSegundo : -Fuga) * dt);
            AlPresion?.Invoke(Presion);
            if (Girando && Traba < 1f && Presion >= Verde)
            {
                Traba = Mathf.Min(1f, Traba + dt / SegundosDeTraba);
                AlTraba?.Invoke(Traba);
            }
        }

        public override float Progreso(int jugador) => bombea[jugador] ? Mathf.Max(0.02f, Presion) : gira[jugador] ? Mathf.Max(0.02f, Traba) : 0f;

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            if (Traba < 1f) paso = PasoDeBot.Frente(rueda, true);
            else if (Presion < Verde + 0.05f && (enLaBomba == null || enLaBomba == lider)) paso = PasoDeBot.Frente(bomba, true);
            else return Mando.ParaElLider(lider, out paso);
            return true;
        }

        // Un solo ayudante: el primer bot en pie despues del lider. Cubre el puesto que el otro no esta atendiendo.
        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            SupervivienteZombi lider = null, ayudante = null;
            foreach (var s in equipo)
            {
                if (!s.EnPie) continue;
                if (lider == null) lider = s;
                else { ayudante = s; break; }
            }
            if (quien != ayudante) return false;
            bool liderEnLaBomba = Plano(lider.transform.position, bomba.position) <= Alcance && Traba < 1f;
            paso = PasoDeBot.Frente(liderEnLaBomba ? rueda : bomba, true);
            return true;
        }

        public override void Reiniciar() { base.Reiniciar(); Mando.Reiniciar(); Presion = Traba = 0f; AlPresion?.Invoke(0f); AlTraba?.Invoke(0f); }
        public override void Forzar() { Presion = Traba = 1f; AlPresion?.Invoke(1f); AlTraba?.Invoke(1f); Mando.Bajar(); }
    }
}
