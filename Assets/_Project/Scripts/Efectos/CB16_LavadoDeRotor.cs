using System.Collections.Generic;
using SP.Core;
using SP.Mision;
using SP.Presentation;
using SP.Operacion;
using SP.Vehicles;
using UnityEngine;

namespace SP.Efectos
{
    // CB-16: lavado de rotor (P2.15). Helicoptero a menos de 15 m del suelo: anillo de polvo, hojas o gotas segun la
    // superficie, empuje al humo y supresion (menos precision) para quien este debajo.
    public sealed class CB16_LavadoDeRotor : EfectoDeCampo
    {
        public const float AlturaDeEfecto = 15f, RadioDeInfluencia = 6f, RadioDeEmpuje = 12f;
        const float IntervaloDeBusqueda = 0.5f, IntervaloDeMedida = 0.1f;

        public override string Codigo => "CB-16";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(500, 4, 100f);
        public override int Instancias => anillos.Count;

        sealed class Anillo
        {
            public Transform Heli;
            public Vector3 Piso;
            public SuperficieDeCampo Superficie;
            public float Altura, Medir, MedirSuelo, Emitir, Sonido;
            public int Zona;
        }

        // Helicopteros que no son Vehicle ni el de extraccion (guiones de nivel). Se anotan y se olvidan solos.
        static readonly List<Transform> anotados = new List<Transform>(4);

        readonly List<Anillo> anillos = new List<Anillo>(4);
        readonly Dictionary<Vehicle, bool> esHelicoptero = new Dictionary<Vehicle, bool>();
        readonly System.Random azar = new System.Random(1601);
        EmisorDeVehiculo polvo, hojas, gotas;
        float hastaBuscar;

        public static void Registrar(Transform helicoptero)
        {
            if (helicoptero != null && !anotados.Contains(helicoptero)) anotados.Add(helicoptero);
        }

        public static void Olvidar(Transform helicoptero) => anotados.Remove(helicoptero);

        // Velocidad (m/s) con la que el rotor empuja humo u hojas en ese punto. Cero si no hay helicoptero cerca.
        public static Vector3 Empuje(Vector3 punto)
        {
            var efecto = DirectorDeEfectos.Efecto<CB16_LavadoDeRotor>();
            if (efecto == null) return Vector3.zero;
            var total = Vector3.zero;
            foreach (var a in efecto.anillos)
            {
                var d = punto - a.Piso;
                d.y = 0f;
                float dist = d.magnitude;
                if (dist >= RadioDeEmpuje || dist < 0.01f) continue;
                total += d / dist * (4f * (1f - dist / RadioDeEmpuje) * (1f - a.Altura / AlturaDeEfecto));
            }
            return total;
        }

        protected override void AlIniciar()
        {
            hastaBuscar = 0f;
            polvo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "PolvoDeRotor", Maximo = 320, VidaMin = 0.6f, VidaMax = 1.3f, TamanoMin = 0.5f, TamanoMax = 1.1f, CrecimientoFinal = 2f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            hojas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HojasDeRotor", Maximo = 100, VidaMin = 0.8f, VidaMax = 1.6f, TamanoMin = 0.08f, TamanoMax = 0.18f, Color = new Color(0.3f, 0.32f, 0.14f), Gravedad = 0.5f, AlfaFinal = 0.4f });
            gotas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "GotasDeRotor", Maximo = 80, VidaMin = 0.3f, VidaMax = 0.7f, TamanoMin = 0.05f, TamanoMax = 0.1f, Color = new Color(0.55f, 0.65f, 0.72f, 0.8f), Gravedad = 1f, Estirada = true });
        }

        protected override void AlTick(float dt)
        {
            hastaBuscar -= dt;
            if (hastaBuscar <= 0f)
            {
                hastaBuscar = IntervaloDeBusqueda;
                Buscar();
            }

            for (int i = anillos.Count - 1; i >= 0; i--)
            {
                var a = anillos[i];
                if (a.Heli == null || !a.Heli.gameObject.activeInHierarchy) { Cerrar(i); continue; }
                a.Medir -= dt;
                a.MedirSuelo -= dt;
                if (a.Medir <= 0f)
                {
                    a.Medir = IntervaloDeMedida;
                    if (!Medir(a)) { Cerrar(i); continue; }
                }
                Soplar(a, dt);
                a.Sonido -= dt;
                if (a.Sonido <= 0f && SonidoDeCampo.Lazo(SfxKind.RotorCercano, a.Heli.position, 0.6f * (1f - a.Altura / AlturaDeEfecto) + 0.15f))
                    a.Sonido = SonidoDeCampo.SegundosDeLazo;
            }
        }

        void Buscar()
        {
            var extraccion = Helicoptero.Instancia;
            if (extraccion != null && extraccion.Vueltas > Helicoptero.VueltasEnEspera) Sumar(extraccion.transform);
            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null) continue;
                if (!esHelicoptero.TryGetValue(v, out var es))
                    esHelicoptero[v] = es = v.GetComponent<HelicopteroEnemigo>() != null || v.GetComponent<HeliDeDescarga>() != null;
                if (es && !v.IsDestroyed) Sumar(v.transform);
            }
            for (int i = anotados.Count - 1; i >= 0; i--)
            {
                if (anotados[i] == null) anotados.RemoveAt(i);
                else Sumar(anotados[i]);
            }
        }

        void Sumar(Transform heli)
        {
            if (anillos.Count >= Tope.Instancias || !heli.gameObject.activeInHierarchy || !EnRango(heli.position)) return;
            foreach (var x in anillos)
                if (x.Heli == heli) return;
            var a = new Anillo { Heli = heli };
            if (!Medir(a)) return;
            anillos.Add(a);
            ContarDisparo();
        }

        // false si ya no sopla: muy alto, sin piso debajo o fuera de rango.
        bool Medir(Anillo a)
        {
            var p = a.Heli.position;
            if (!EnRango(p)) return false;
            float y;
            // El de extraccion ya mide su piso ignorando sus propios colliders (no es un Vehicle).
            if (a.Heli.TryGetComponent<Helicoptero>(out var extraccion) && extraccion.Altura < 900f) y = extraccion.PuntoDePiso.y;
            else if (!PisoReal.Altura(p, out y, out _, 0.5f, AlturaDeEfecto + 2f)) return false;
            a.Altura = Mathf.Max(0f, p.y - y);
            if (a.Altura >= AlturaDeEfecto) return false;
            a.Piso = new Vector3(p.x, y, p.z);
            if (a.MedirSuelo <= 0f)
            {
                a.MedirSuelo = IntervaloDeBusqueda;
                a.Superficie = Contexto.SuperficieEn(a.Piso + Vector3.up * 0.2f);
            }
            var centro = a.Piso + Vector3.up;
            if (a.Zona == 0 || !InfluenciaDeCampo.Mover(a.Zona, centro, RadioDeInfluencia))
                a.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Supresion, centro, RadioDeInfluencia, 0f);
            return true;
        }

        void Soplar(Anillo a, float dt)
        {
            float fuerza = 1f - a.Altura / AlturaDeEfecto;
            float radio = Mathf.Lerp(7f, 3.5f, fuerza);
            a.Emitir += dt * Mathf.Lerp(25f, 110f, fuerza) * Intensidad;
            var color = PaletaDeCampo.DeSuperficie(a.Superficie);
            bool mojado = a.Superficie == SuperficieDeCampo.Agua || a.Superficie == SuperficieDeCampo.Barro;
            bool verde = a.Superficie == SuperficieDeCampo.Pasto || a.Superficie == SuperficieDeCampo.Tierra || a.Superficie == SuperficieDeCampo.Barro;
            // El polvo de asfalto u hormigon apenas se nota: menos opaco que el de tierra.
            float alfa = a.Superficie == SuperficieDeCampo.Asfalto || a.Superficie == SuperficieDeCampo.Hormigon || mojado ? 0.18f : 0.38f;
            while (a.Emitir >= 1f)
            {
                a.Emitir -= 1f;
                float ang = (float)azar.NextDouble() * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                var punto = a.Piso + dir * radio * Entre(0.85f, 1.15f) + Vector3.up * 0.25f;
                var salida = dir * Entre(2.5f, 5f) * (0.4f + fuerza) + Vector3.up * Entre(0.1f, 0.9f);
                if (mojado && azar.Next(3) == 0) gotas.Emitir(punto, salida + Vector3.up * 1.6f, 1);
                else if (verde && azar.Next(6) == 0) hojas.Emitir(punto, salida + Vector3.up * 2f, 1);
                else EmitirPolvo(punto, salida, new Color(color.r, color.g, color.b, alfa));
            }
        }

        void EmitirPolvo(Vector3 punto, Vector3 velocidad, Color color) => polvo.Emitir(punto, velocidad, 1, color);

        void Cerrar(int i)
        {
            if (anillos[i].Zona != 0) InfluenciaDeCampo.Quitar(anillos[i].Zona);
            anillos.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            while (anillos.Count > 0) Cerrar(anillos.Count - 1);
            esHelicoptero.Clear();
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => anotados.Clear();
    }
}
