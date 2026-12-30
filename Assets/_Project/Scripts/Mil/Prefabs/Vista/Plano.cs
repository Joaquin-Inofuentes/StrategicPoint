using System.Collections.Generic;
using UnityEngine;

namespace SP.Mil.Piezas.Vista
{
    // Paleta compartida (maximo 4 distintas por pieza). Acento sale de C:paleta de la ficha.
    public enum Mat
    {
        Metal, MetalOscuro, Acero, Laton, Goma, Madera, MaderaOscura, Oliva, Arena, Gris, Blanco, Negro, Rojo, Azul, Amarillo, Naranja, Verde,
        Vidrio, Hormigon, Tela, Cuero, LuzVerde, LuzRoja, LuzAmbar, LuzCian, Acento
    }

    public enum Eje { X, Y, Z }

    // Como se anima un grupo. Rueda/Giro: continuo. Desliza/Rota: pose del estado. Retroceso: al disparar.
    // Muestra: solo visible con estado>0. Oculta: desaparece con estado>0. Dano: solo visible cuando esta rota.
    public enum Mov { Ninguno, Rueda, Giro, Desliza, Rota, Retroceso, Muestra, Oculta, Dano }

    public sealed class Malla
    {
        public readonly List<Vector3> V = new List<Vector3>();
        public readonly List<int> T = new List<int>();

        // Triangulo orientado para que su normal mire hacia 'afuera'. Los degenerados se descartan.
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 afuera)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-14f) return;
            int i = V.Count; V.Add(a);
            if (Vector3.Dot(n, afuera) >= 0f) { V.Add(b); V.Add(c); } else { V.Add(c); V.Add(b); }
            T.Add(i); T.Add(i + 1); T.Add(i + 2);
        }

        // Poligono convexo, orientado hacia el lado contrario de 'dentro'.
        public void Cara(Vector3 dentro, params Vector3[] p)
        {
            var centro = Vector3.zero; for (int i = 0; i < p.Length; i++) centro += p[i]; centro /= p.Length;
            var afuera = centro - dentro;
            var n = Vector3.zero;
            for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - centro, p[(i + 1) % p.Length] - centro);
            if (n.sqrMagnitude < 1e-14f) return;
            if (Vector3.Dot(n, afuera) < 0f) n = -n;
            for (int i = 1; i < p.Length - 1; i++) Tri(p[0], p[i], p[i + 1], n);
        }
    }

    public sealed class Grupo
    {
        public string Nombre;
        public Grupo Padre;
        public Vector3 Pivote;          // en coordenadas de la pieza (reposo)
        public Mov Movimiento;
        public Vector3 Eje = Vector3.right;
        public float Cantidad;          // grados (Rota) o metros (Desliza/Retroceso); vueltas por segundo (Giro)
        public readonly SortedDictionary<int, Malla> PorMaterial = new SortedDictionary<int, Malla>();

        public Malla De(Mat m)
        {
            if (!PorMaterial.TryGetValue((int)m, out var x)) PorMaterial[(int)m] = x = new Malla();
            return x;
        }
        public bool OcultoEnReposo => Movimiento == Mov.Muestra || Movimiento == Mov.Dano;
    }

    public struct Caja3 { public Vector3 Centro, Tam; }

    // Resultado puro de una familia: grupos de mallas, puntos de enganche y colisiones. Lo convierte en GameObjects ArmadoDePieza.
    public sealed class PlanoDePieza
    {
        public readonly List<Grupo> Grupos = new List<Grupo>();
        public readonly List<Caja3> Colisiones = new List<Caja3>();
        public readonly List<Vector3> Asientos = new List<Vector3>();
        public Vector3 Boca;
        public bool TieneBoca;

        public int Triangulos { get { int n = 0; foreach (var g in Grupos) foreach (var m in g.PorMaterial.Values) n += m.T.Count / 3; return n; } }
        public List<int> Materiales()
        {
            var s = new SortedSet<int>();
            foreach (var g in Grupos) foreach (var kv in g.PorMaterial) if (kv.Value.T.Count > 0) s.Add(kv.Key);
            return new List<int>(s);
        }
        public Grupo Buscar(string nombre) { foreach (var g in Grupos) if (g.Nombre == nombre) return g; return null; }

        public void Limites(out Vector3 min, out Vector3 max, bool conOcultos = false)
        {
            min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue); max = -min;
            foreach (var g in Grupos)
            {
                if (!conOcultos && g.OcultoEnReposo) continue;
                foreach (var m in g.PorMaterial.Values)
                    foreach (var v in m.V) { min = Vector3.Min(min, v); max = Vector3.Max(max, v); }
            }
            if (min.x > max.x) { min = Vector3.zero; max = Vector3.zero; }
        }
    }
}
