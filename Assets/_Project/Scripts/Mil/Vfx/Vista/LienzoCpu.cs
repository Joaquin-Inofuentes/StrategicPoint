using System;
using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Anota lo pedido y lo muestrea en cualquier instante. Las figuras, rayos, cintas, mallas y sellos se miden siempre asi;
    // las particulas solo en el arnes (en Unity se leen de los ParticleSystem reales).
    public sealed class LienzoCpu : ILienzoFx
    {
        struct Part { public Vector3 P, V; public float T0, Tam, Vida, Alfa, G, K, Crece; }
        struct Elemento { public int Clase; public float T0, Vida; public Action<float, InstanteFx> Muestrear; }
        public const int Figura_ = 0, Rayo_ = 1, Luz_ = 2, Otro = 3;

        readonly List<Part> particulas = new List<Part>(512);
        readonly List<Elemento> elementos = new List<Elemento>(64);
        public float Ahora;
        public Vector3 Centro;           // punto de lanzamiento
        public float Escala = 1f;
        public int ParticulasPedidas => particulas.Count;
        public int Mallas, Cintas, Sellos, Luces, Figuras, Rayos;

        public void Limpiar() { particulas.Clear(); elementos.Clear(); Ahora = 0f; Mallas = Cintas = Sellos = Luces = Figuras = Rayos = 0; }

        MuestraFx M(Vector3 p, float peso)
        {
            var r = (p - Centro) / Escala;
            return new MuestraFx(r.x, r.y, r.z, peso);
        }

        public void Particula(string capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color, float gravedad, float arrastre)
        {
            if (!(tamano > 0f) || !(vida > 0f)) return;
            var c = CapasFx.De(capa);
            float a = color.a;
            if (capa == "Brillo") a = Mathf.Min(a, 0.7f);
            particulas.Add(new Part { P = pos, V = vel, T0 = Ahora, Tam = Mathf.Min(tamano, 6f), Vida = Mathf.Min(vida, 12f), Alfa = a, G = c.Gravedad + gravedad, K = arrastre * 6f, Crece = c.Crece });
        }

        void Agregar(int clase, float vida, Action<float, InstanteFx> m) => elementos.Add(new Elemento { Clase = clase, T0 = Ahora, Vida = Mathf.Max(0.01f, vida), Muestrear = m });

        public void Figura(string forma, Vector3 pos, Vector3 giro, float radioIni, float radioFin, float vida, Color color, float angulo, float largo)
        {
            Figuras++;
            var frente = new Vector3(giro.x, 0f, giro.z);
            frente = frente.sqrMagnitude > 1e-4f ? frente.normalized : new Vector3(0f, 0f, 1f);
            var lado = new Vector3(frente.z, 0f, -frente.x);
            float a = color.a;
            Agregar(Figura_, vida, (k, ins) =>
            {
                float r = Mathf.Max(0.01f, Mathf.Lerp(radioIni, radioFin, 1f - (1f - k) * (1f - k)));
                float peso = a * Mathf.Clamp01((1f - k) * 3f) * Escala * 0.08f;
                switch (forma)
                {
                    case "Anillo": for (int i = 0; i < 40; i++) { float t = i * Mathf.PI / 20f; ins.Muestras.Add(M(pos + new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t)) * r * 0.9f, peso)); } break;
                    case "Disco": for (int i = 0; i < 48; i++) { float t = i * 2.39996f, q = Mathf.Sqrt((i + 0.5f) / 48f); ins.Muestras.Add(M(pos + new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t)) * r * q, peso * 0.6f)); } break;
                    case "Sector":
                    {
                        float mitad = Mathf.Clamp(angulo, 15f, 180f) * 0.5f * Mathf.Deg2Rad;
                        for (int i = 0; i < 40; i++) { float u = ((i * 7) % 8) / 7f * 2f - 1f, q = ((i / 8) + 1) / 5f, t = u * mitad; ins.Muestras.Add(M(pos + (frente * Mathf.Cos(t) + lado * Mathf.Sin(t)) * r * q, peso * 0.7f)); }
                        break;
                    }
                    case "Linea": for (int i = 0; i < 30; i++) ins.Muestras.Add(M(pos + frente * largo * ((i / 2) / 14f) + lado * r * (i % 2 == 0 ? 0.45f : -0.45f), peso)); break;
                    case "Cupula": for (int i = 0; i < 60; i++) { float y = (i + 0.5f) / 60f, rr = Mathf.Sqrt(1f - y * y), t = i * 2.39996f; ins.Muestras.Add(M(pos + new Vector3(Mathf.Cos(t) * rr, y, Mathf.Sin(t) * rr) * r, peso * 0.6f)); } break;
                }
            });
        }

        public void Rayo(Vector3 a, Vector3 b, Color color, float ancho, float vida, float quiebre)
        {
            Rayos++;
            float alfa = color.a;
            var azar = new AzarFx(Rayos, (int)(b.x * 100f), (int)(b.z * 100f), 5);
            var desvios = new Vector3[14];
            for (int i = 1; i < desvios.Length - 1; i++) desvios[i] = azar.EnEsfera() * quiebre;
            float grosor = Mathf.Clamp(ancho, 0.005f, 0.6f);
            Agregar(Rayo_, vida, (k, ins) =>
            {
                for (int i = 0; i < 14; i++) ins.Muestras.Add(M(Vector3.Lerp(a, b, i / 13f) + desvios[i], alfa * (1f - k) * (0.03f + grosor * 0.4f) * Mathf.Max(1f, (b - a).magnitude)));
            });
        }

        public void Luz(Vector3 pos, Color color, float intensidad, float rango, float vida) { Luces++; Agregar(Luz_, vida, null); }

        public void Cinta(Vector3[] puntos, Color color, float ancho, float vida, float revelado)
        {
            Cintas++;
            puntos = (Vector3[])puntos.Clone();   // quien dibuja reusa su arreglo
            float alfa = color.a, total = Mathf.Max(0.01f, vida);
            Agregar(Otro, total, (k, ins) =>
            {
                float visto = revelado <= 0f ? 1f : Mathf.Clamp01(k * total / revelado);
                for (int i = 0; i < puntos.Length; i++)
                    if (i <= visto * (puntos.Length - 1)) ins.Muestras.Add(M(puntos[i], alfa * Mathf.Clamp01((1f - k) * 2f) * (0.04f + ancho * 0.5f)));
            });
        }

        public void Malla(string forma, Vector3 pos, float giro, float inclinacion, Vector3 escalaIni, Vector3 escalaFin, float vida, Color color, float subida)
        {
            Mallas++;
            var d = FormulasDeMalla.De(forma);
            float alfa = color.a, total = Mathf.Max(0.01f, vida);
            float cg = Mathf.Cos(giro * Mathf.Deg2Rad), sg = Mathf.Sin(giro * Mathf.Deg2Rad), ci = Mathf.Cos(inclinacion * Mathf.Deg2Rad), si = Mathf.Sin(inclinacion * Mathf.Deg2Rad);
            Agregar(Otro, total, (k, ins) =>
            {
                var e = Vector3.Lerp(escalaIni, escalaFin, 1f - (1f - k) * (1f - k));
                float peso = alfa * Mathf.Clamp01((1f - k) * 2.5f) * Mathf.Sqrt(Mathf.Max(0.01f, e.x * e.y)) / Escala * 0.05f;
                int paso = Mathf.Max(1, d.V.Count / 80);
                for (int i = 0; i < d.V.Count; i += paso)
                {
                    var v = Vector3.Scale(d.V[i], e);
                    v = new Vector3(v.x, v.y * ci - v.z * si, v.y * si + v.z * ci);
                    v = new Vector3(v.x * cg + v.z * sg, v.y, -v.x * sg + v.z * cg);
                    ins.Muestras.Add(M(pos + v + new Vector3(0f, subida * k * total, 0f), peso * d.A[i]));
                }
            });
        }

        public void Sello(string textura, Vector3 pos, Vector3 normal, float tamano, float giro, float vida, Color color)
        {
            Sellos++;
            var m = new MarcoFx(pos, normal, 1f);
            float c = Mathf.Cos(giro * Mathf.Deg2Rad), s = Mathf.Sin(giro * Mathf.Deg2Rad), alfa = color.a;
            var puntos = new List<(Vector3, float)>(80);
            for (int y = 0; y < 12; y++)
                for (int x = 0; x < 12; x++)
                {
                    float u = (x + 0.5f) / 6f - 1f, v = (y + 0.5f) / 6f - 1f, a = FormulasDeTextura.Alfa(textura, u, v);
                    if (a > 0.15f) puntos.Add((pos + m.X * ((u * c + v * s) * tamano * 0.5f) + m.Z * ((v * c - u * s) * tamano * 0.5f), a));    // mismo sentido que el giro en Unity
                }
            Agregar(Otro, vida, (k, ins) =>
            {
                float peso = alfa * Mathf.Clamp01((1f - k) * 3f) * tamano / Escala * 0.03f;
                foreach (var (p, a) in puntos) ins.Muestras.Add(M(p, peso * a));
            });
        }

        public void Sonido(string id, Vector3 pos) { }

        // Agrega a 'ins' lo vivo en el instante t (segundos desde el lanzamiento).
        public void Muestrear(float t, InstanteFx ins, bool conParticulas)
        {
            foreach (var e in elementos)
            {
                float k = (t - e.T0) / e.Vida;
                if (k < 0f || k >= 1f) continue;
                if (e.Clase == Figura_) ins.Figuras++;
                else if (e.Clase == Rayo_) ins.Rayos++;
                else if (e.Clase == Luz_) ins.Luces++;
                e.Muestrear?.Invoke(k, ins);
            }
            if (!conParticulas) return;
            foreach (var q in particulas)
            {
                float edad = t - q.T0;
                if (edad < 0f || edad >= q.Vida) continue;
                float k = edad / q.Vida, g = -9.81f * q.G;
                Vector3 p;
                if (q.K <= 0f) p = q.P + q.V * edad + new Vector3(0f, 0.5f * g * edad * edad, 0f);
                else
                {
                    float f = (1f - Mathf.Exp(-q.K * edad)) / q.K;
                    var limite = new Vector3(0f, g / q.K, 0f);
                    p = q.P + limite * edad + (q.V - limite) * f;
                }
                float alfa = q.Alfa * (k < 0.08f ? k / 0.08f : k < 0.5f ? 1f : (1f - k) * 2f);
                ins.Particulas++;
                ins.Muestras.Add(M(p, q.Tam * Mathf.Lerp(1f, q.Crece, k) / Escala * alfa));
            }
        }
    }
}
