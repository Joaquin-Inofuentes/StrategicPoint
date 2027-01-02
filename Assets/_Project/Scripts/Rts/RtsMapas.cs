using System.Collections.Generic;
using UnityEngine;

namespace SP.Rts
{
    public struct Roca { public Vector3 Centro; public Vector3 Tam; }
    public struct Yacimiento { public Vector3 Punto; public TipoDeRecurso Tipo; public int Cantidad; }

    public sealed class RtsMapa
    {
        public string Nombre, Descripcion;
        public Color Suelo, Piedra, Cielo;
        public const float Medio = 64f;
        public readonly List<Roca> Rocas = new List<Roca>();
        public readonly List<Yacimiento> Yacimientos = new List<Yacimiento>();
        public Vector3[] Bases;

        // Simetria por giro de 180 grados: lo que hay de un lado esta del otro.
        static Vector3 Espejo(Vector3 p) => new Vector3(-p.x, p.y, -p.z);
        void Par(float x, float z, float ancho, float alto, float largo)
        {
            var c = new Vector3(x, alto * 0.5f, z);
            Rocas.Add(new Roca { Centro = c, Tam = new Vector3(ancho, alto, largo) });
            if (x != 0f || z != 0f) Rocas.Add(new Roca { Centro = Espejo(c), Tam = new Vector3(ancho, alto, largo) });
        }
        void Veta(float x, float z, TipoDeRecurso t, int cantidad)
        {
            var p = new Vector3(x, 0f, z);
            Yacimientos.Add(new Yacimiento { Punto = p, Tipo = t, Cantidad = cantidad });
            Yacimientos.Add(new Yacimiento { Punto = Espejo(p), Tipo = t, Cantidad = cantidad });
        }

        // Muros bajos (se tira por encima) en escalera a lo largo de la diagonal x + z = suma, con un paso libre en el medio.
        // Par pone los mismos del otro bando. No pisan rocas ni yacimientos.
        void Parapetos(float suma, float hasta)
        {
            int k = 0;
            for (float t = -hasta; t <= hasta; t += 3f, k++)
            {
                float x = suma * 0.5f + t, z = suma * 0.5f - t;
                bool tumbado = k % 2 == 0, pisa = Mathf.Abs(t) < PasoLibre || Bloqueado(x, z, 1.6f);
                for (int i = 0; i < Yacimientos.Count && !pisa; i++)
                    pisa = Mathf.Abs(Yacimientos[i].Punto.x - x) < 3.2f && Mathf.Abs(Yacimientos[i].Punto.z - z) < 3.2f;
                if (!pisa) Par(x, z, tumbado ? 3f : 1f, AltoDeParapeto, tumbado ? 1f : 3f);
            }
        }
        const float PasoLibre = 2.5f, AltoDeParapeto = 1f;

        public static readonly string[] Nombres = { "VALLE PARTIDO", "CANTERA ROJA" };

        public static RtsMapa Crear(int indice)
        {
            var m = new RtsMapa { Nombre = Nombres[indice] };
            m.Bases = new[] { new Vector3(-44f, 0f, -44f), new Vector3(44f, 0f, 44f) };
            // Recursos de cada base (la misma disposicion girada).
            m.Veta(-55f, -40f, TipoDeRecurso.Chatarra, 1500);
            m.Veta(-40f, -55f, TipoDeRecurso.Chatarra, 1500);
            m.Veta(-55f, -54f, TipoDeRecurso.Combustible, 1200);
            if (indice == 0)
            {
                m.Descripcion = "Una sierra cruza el mapa en diagonal: tres pasos para atacar o defender.";
                m.Suelo = new Color(0.27f, 0.32f, 0.2f); m.Piedra = new Color(0.34f, 0.33f, 0.31f); m.Cielo = new Color(0.55f, 0.63f, 0.72f);
                // Sierra sobre x = -z, con pasos en el centro y en los flancos.
                for (float t = 10f; t <= 28f; t += 4.5f) m.Par(-t, t, 6f, 3.4f, 6f);
                for (float t = 44f; t <= 52f; t += 4f) m.Par(-t, t, 5f, 2.8f, 5f);
                m.Par(-18f, -30f, 5f, 2.4f, 9f);
                m.Par(-34f, -8f, 9f, 2.4f, 4f);
                m.Veta(-52f, 8f, TipoDeRecurso.Chatarra, 2000);
                m.Veta(-52f, 16f, TipoDeRecurso.Combustible, 1500);
                m.Veta(-8f, -8f, TipoDeRecurso.Chatarra, 2500);
                m.Parapetos(-4f, 6f);
                m.Parapetos(-9f, 12f);
                m.Parapetos(-15f, 18f);
                m.Parapetos(-21f, 18f);
            }
            else
            {
                m.Descripcion = "La veta grande esta en el centro, rodeada de bloques. Flancos abiertos.";
                m.Suelo = new Color(0.42f, 0.27f, 0.18f); m.Piedra = new Color(0.45f, 0.24f, 0.17f); m.Cielo = new Color(0.78f, 0.62f, 0.5f);
                m.Par(-16f, 0f, 4f, 3f, 14f);
                m.Par(0f, -16f, 14f, 3f, 4f);
                m.Par(-14f, -14f, 4f, 2f, 4f);
                m.Par(-14f, 14f, 6f, 3.5f, 6f);
                m.Par(-40f, -14f, 12f, 2.6f, 4f);
                m.Par(-14f, -42f, 4f, 2.6f, 12f);
                m.Par(-46f, 34f, 8f, 3f, 8f);
                m.Veta(-6f, 6f, TipoDeRecurso.Chatarra, 3000);
                m.Veta(-6f, -6f, TipoDeRecurso.Combustible, 2500);
                m.Veta(-52f, 14f, TipoDeRecurso.Chatarra, 2000);
                m.Veta(-20f, 50f, TipoDeRecurso.Combustible, 1500);
                m.Parapetos(-6f, 18f);
                m.Parapetos(-11f, 21f);
                m.Parapetos(-17f, 21f);
                m.Parapetos(-23f, 21f);
            }
            return m;
        }

        public bool Bloqueado(float x, float z, float margen)
        {
            if (Mathf.Abs(x) > Medio - margen || Mathf.Abs(z) > Medio - margen) return true;
            foreach (var r in Rocas)
                if (Mathf.Abs(x - r.Centro.x) < r.Tam.x * 0.5f + margen && Mathf.Abs(z - r.Centro.z) < r.Tam.z * 0.5f + margen) return true;
            return false;
        }

        // Camino a pie entre dos puntos en una grilla de 1 m (para las comprobaciones).
        public bool Conectados(Vector3 a, Vector3 b)
        {
            const int N = 128;
            var visto = new bool[N, N];
            var cola = new Queue<(int, int)>();
            (int, int) Celda(Vector3 p) => (Mathf.Clamp((int)(p.x + Medio), 0, N - 1), Mathf.Clamp((int)(p.z + Medio), 0, N - 1));
            var ini = Celda(a); var fin = Celda(b);
            cola.Enqueue(ini); visto[ini.Item1, ini.Item2] = true;
            var pasos = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
            while (cola.Count > 0)
            {
                var (x, z) = cola.Dequeue();
                if (x == fin.Item1 && z == fin.Item2) return true;
                foreach (var (dx, dz) in pasos)
                {
                    int nx = x + dx, nz = z + dz;
                    if (nx < 0 || nz < 0 || nx >= N || nz >= N || visto[nx, nz]) continue;
                    if (Bloqueado(nx - Medio + 0.5f, nz - Medio + 0.5f, 0.4f)) continue;
                    visto[nx, nz] = true; cola.Enqueue((nx, nz));
                }
            }
            return false;
        }
    }
}
