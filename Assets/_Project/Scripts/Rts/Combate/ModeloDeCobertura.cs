using System.Collections.Generic;
using UnityEngine;

namespace SP.Rts
{
    // Un obstaculo visto desde arriba: caja alineada a los ejes (centro, medios lados y alto).
    public struct CajaDeCobertura
    {
        public float X, Z, Mx, Mz, Alto;
        public CajaDeCobertura(float x, float z, float mx, float mz, float alto) { X = x; Z = z; Mx = mx; Mz = mz; Alto = alto; }
    }

    public enum EstadoDeCobertura { Descubierto, Cubierto, SinTiro }

    // Cobertura del RTS: geometria pura, sin escena. Un punto cubre contra un enemigo si desde el hay tiro y con un paso hacia
    // el medio del obstaculo queda tapado (se pelea desde el borde). Sobre un obstaculo bajo se tira por encima.
    // Buscar no pide memoria: los puntos se calculan al vuelo alrededor de las cajas cercanas.
    public sealed class ModeloDeCobertura
    {
        public const float AltoQueTapaElTiro = 1.25f, SeparacionDelBorde = 0.75f, PasoDeResguardo = 2.5f,
            DistanciaAlObstaculo = 2.5f, SeparacionEntrePuestos = 1.4f, HolguraDelTiro = 0.2f, RadioLibre = 0.55f;
        // Cuanto pasa (negativo: le falta) cada puesto de la punta de la cara.
        static readonly float[] Salientes = { -1.7f, -0.9f, -0.2f, 0.5f, 1.3f, 2.2f };

        public readonly List<CajaDeCobertura> Cajas = new List<CajaDeCobertura>(96);
        readonly Dictionary<int, Vector3> reservas = new Dictionary<int, Vector3>(128);
        public float Limite = RtsMapa.Medio - 2f;

        public int Reservas => reservas.Count;
        public bool Reserva(int quien, out Vector3 punto) => reservas.TryGetValue(quien, out punto);
        public void Reservar(int quien, Vector3 punto) => reservas[quien] = punto;
        public void Soltar(int quien) => reservas.Remove(quien);

        public bool Ocupado(Vector3 p, int quien)
        {
            foreach (var r in reservas)
            {
                if (r.Key == quien) continue;
                float dx = r.Value.x - p.x, dz = r.Value.z - p.z;
                if (dx * dx + dz * dz < SeparacionEntrePuestos * SeparacionEntrePuestos) return true;
            }
            return false;
        }

        // El segmento a-b (en planta) toca la caja agrandada en 'holgura'.
        public static bool Cruza(Vector3 a, Vector3 b, in CajaDeCobertura c, float holgura)
        {
            float t0 = 0f, t1 = 1f;
            return Recortar(a.x - c.X, b.x - a.x, c.Mx + holgura, ref t0, ref t1) && Recortar(a.z - c.Z, b.z - a.z, c.Mz + holgura, ref t0, ref t1);
        }

        static bool Recortar(float origen, float delta, float medio, ref float t0, ref float t1)
        {
            if (Mathf.Abs(delta) < 0.0001f) return Mathf.Abs(origen) <= medio;
            float a = (-medio - origen) / delta, b = (medio - origen) / delta;
            if (a > b) { float x = a; a = b; b = x; }
            if (a > t0) t0 = a;
            if (b < t1) t1 = b;
            return t0 <= t1;
        }

        public bool HayTiro(Vector3 desde, Vector3 hasta)
        {
            for (int i = 0; i < Cajas.Count; i++)
                if (Cajas[i].Alto >= AltoQueTapaElTiro && Cruza(desde, hasta, Cajas[i], HolguraDelTiro)) return false;
            return true;
        }

        static float Distancia(Vector3 p, in CajaDeCobertura c)
        {
            float dx = Mathf.Max(0f, Mathf.Abs(p.x - c.X) - c.Mx), dz = Mathf.Max(0f, Mathf.Abs(p.z - c.Z) - c.Mz);
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        // El paso hacia el medio de la cara con el que el soldado se mete detras.
        static Vector3 Resguardo(Vector3 p, in CajaDeCobertura c)
        {
            float dx = p.x - c.X, dz = p.z - c.Z;
            if (Mathf.Abs(dx) - c.Mx > Mathf.Abs(dz) - c.Mz) p.z -= Mathf.Clamp(dz, -PasoDeResguardo, PasoDeResguardo);
            else p.x -= Mathf.Clamp(dx, -PasoDeResguardo, PasoDeResguardo);
            return p;
        }

        public bool Tapa(Vector3 puesto, Vector3 enemigo)
        {
            for (int i = 0; i < Cajas.Count; i++)
            {
                var c = Cajas[i];
                if (Distancia(puesto, c) > DistanciaAlObstaculo) continue;
                if (Cruza(c.Alto >= AltoQueTapaElTiro ? Resguardo(puesto, c) : puesto, enemigo, c, 0f)) return true;
            }
            return false;
        }

        public EstadoDeCobertura Evaluar(Vector3 puesto, Vector3 enemigo)
            => !HayTiro(puesto, enemigo) ? EstadoDeCobertura.SinTiro : Tapa(puesto, enemigo) ? EstadoDeCobertura.Cubierto : EstadoDeCobertura.Descubierto;

        public bool Libre(Vector3 p)
        {
            if (Mathf.Abs(p.x) > Limite || Mathf.Abs(p.z) > Limite) return false;
            for (int i = 0; i < Cajas.Count; i++)
            {
                var c = Cajas[i];
                if (Mathf.Abs(p.x - c.X) < c.Mx + RadioLibre && Mathf.Abs(p.z - c.Z) < c.Mz + RadioLibre) return false;
            }
            return true;
        }

        // El mejor puesto libre para tirarle a 'enemigo': cerca de 'desde', a no mas de 'radio' de 'ancla' y entre las distancias dadas.
        public bool Buscar(int quien, Vector3 desde, Vector3 ancla, float radio, Vector3 enemigo, float minima, float alcance, out Vector3 punto)
        {
            punto = default;
            float mejor = float.MaxValue;
            for (int i = 0; i < Cajas.Count; i++)
            {
                var c = Cajas[i];
                if (Distancia(ancla, c) > radio + DistanciaAlObstaculo) continue;
                for (int cara = 0; cara < 4; cara++)
                    for (int punta = -1; punta <= 1; punta += 2)
                        for (int k = 0; k < Salientes.Length; k++)
                        {
                            var p = Punto(c, cara, punta, Salientes[k]);
                            float alAncla = Plano(p, ancla), alEnemigo = Plano(p, enemigo);
                            if (alAncla > radio || alEnemigo < minima || alEnemigo > alcance * 0.95f) continue;
                            float puntaje = Plano(p, desde) + 0.2f * Mathf.Abs(alEnemigo - 0.75f * alcance);
                            if (puntaje >= mejor || !Libre(p) || Ocupado(p, quien) || Evaluar(p, enemigo) != EstadoDeCobertura.Cubierto) continue;
                            mejor = puntaje; punto = p;
                        }
            }
            return mejor < float.MaxValue;
        }

        static Vector3 Punto(in CajaDeCobertura c, int cara, int punta, float saliente)
        {
            float lado = cara < 2 ? -1f : 1f;
            return cara % 2 == 0
                ? new Vector3(c.X + lado * (c.Mx + SeparacionDelBorde), 0f, c.Z + punta * (c.Mz + saliente))
                : new Vector3(c.X + punta * (c.Mx + saliente), 0f, c.Z + lado * (c.Mz + SeparacionDelBorde));
        }

        static float Plano(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }
    }
}
