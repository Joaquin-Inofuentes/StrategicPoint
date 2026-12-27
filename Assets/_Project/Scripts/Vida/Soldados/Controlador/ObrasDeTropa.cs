using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Ambiente;

namespace SP.Vida.Tropa
{
    // Lo que la tropa deja en el mundo (bolsas de arena, humo, minas, torretas, botiquines, marcas...) y los efectos que
    // pone sobre otros. Lo avanza WorldSimulationDriver (un enganche de una linea).
    public sealed class Obra
    {
        public string Tipo;              // "bolsas", "humo", "mina"... lo que miran las pruebas
        public Vector3 Pos;
        public float Radio;
        public float Restante;           // s de vida
        public float Edad;
        public int Duenio;
        public TeamId Bando;
        public GameObject Objeto;
        public Action<Obra, float> AlAvanzar;
        public Action<Obra> AlTerminar;
        public int Usos;                 // contador libre (detonaciones, cargas usadas...)
        public bool Terminada;
    }

    public static class ObrasDeTropa
    {
        public static readonly List<Obra> Todas = new List<Obra>(64);
        public const int Tope = 64;

        static readonly Dictionary<int, (float factor, float hasta)> dispersion = new Dictionary<int, (float, float)>();
        static readonly Dictionary<Health, (float factor, float hasta)> marcas = new Dictionary<Health, (float, float)>();
        static readonly List<Health> buffer = new List<Health>(32);
        static float reloj;
        public static float Reloj => reloj;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Limpiar()
        {
            for (int i = Todas.Count - 1; i >= 0; i--) Destruir(Todas[i].Objeto);
            Todas.Clear(); dispersion.Clear(); marcas.Clear(); reloj = 0f;
        }

        static void Destruir(GameObject g) { if (g == null) return; if (Application.isPlaying) UnityEngine.Object.Destroy(g); else UnityEngine.Object.DestroyImmediate(g); }

        public static Obra Crear(string tipo, Soldier duenio, Vector3 pos, float radio, float segundos, GameObject objeto = null)
        {
            if (Todas.Count >= Tope) Retirar(Todas[0]);
            var o = new Obra { Tipo = tipo, Pos = pos, Radio = radio, Restante = segundos, Duenio = duenio != null ? duenio.Id : -1, Bando = duenio != null ? duenio.Team : TeamId.Player, Objeto = objeto };
            Todas.Add(o);
            return o;
        }

        public static void Retirar(Obra o)
        {
            if (o == null || o.Terminada) return;
            o.Terminada = true;
            o.AlTerminar?.Invoke(o);
            Destruir(o.Objeto);
            Todas.Remove(o);
        }

        public static int Contar(string tipo, int duenio = -1)
        {
            int n = 0;
            for (int i = 0; i < Todas.Count; i++) if (Todas[i].Tipo == tipo && (duenio < 0 || Todas[i].Duenio == duenio)) n++;
            return n;
        }

        public static Obra Buscar(string tipo, int duenio = -1)
        {
            for (int i = 0; i < Todas.Count; i++) if (Todas[i].Tipo == tipo && (duenio < 0 || Todas[i].Duenio == duenio)) return Todas[i];
            return null;
        }

        public static void Tick(float dt)
        {
            reloj += dt;
            var vivos = SoldadoVivo.Activos;
            for (int i = 0; i < vivos.Count; i++) if (vivos[i] != null) vivos[i].Paso(dt);
            for (int i = Todas.Count - 1; i >= 0; i--)
            {
                if (i >= Todas.Count) continue;
                var o = Todas[i];
                o.Edad += dt; o.Restante -= dt;
                o.AlAvanzar?.Invoke(o, dt);
                if (o.Restante <= 0f) Retirar(o);
            }
        }

        // Dispersion del arma de un soldado (1 = normal). Lo consulta WeaponHolder (un enganche de una linea) y ArmaDeTropa.
        public static void PonerDispersion(Soldier s, float factor, float segundos)
        {
            if (s != null) dispersion[s.Id] = (factor, reloj + segundos);
        }
        public static float FactorDeDispersion(Soldier s) => s != null && dispersion.TryGetValue(s.Id, out var d) && d.hasta > reloj ? d.factor : 1f;

        // Marca: el objetivo recibe el dano multiplicado mientras dura.
        public static void Marcar(Soldier s, float factor, float segundos)
        {
            if (s == null || s.Health == null) return;
            var h = s.Health;
            marcas[h] = (factor, reloj + segundos);
            if (h.FiltroDeDano == null) h.FiltroDeDano = (cantidad, atacante, cabeza) =>
                marcas.TryGetValue(h, out var m) && m.hasta > reloj ? Mathf.RoundToInt(cantidad * m.factor) : cantidad;
        }
        public static bool Marcado(Soldier s) => s != null && s.Health != null && marcas.TryGetValue(s.Health, out var m) && m.hasta > reloj;

        // Dano de area a todo lo que tenga vida (sin paredes en el medio), saltando el bando indicado.
        public static int Explotar(Soldier duenio, Vector3 centro, float radio, int dano, bool perdonarPropios = true)
        {
            int tocados = 0;
            Afectables.EnRadio(centro, radio, buffer);
            for (int i = 0; i < buffer.Count; i++)
            {
                var h = buffer[i];
                if (h == null || !h.IsAlive) continue;
                if (perdonarPropios && duenio != null && h.TryGetComponent<Soldier>(out var s) && s.Team == duenio.Team) continue;
                h.TakeDamage(dano, duenio != null ? duenio.Id : -1);
                tocados++;
            }
            return tocados;
        }

        // ---------------------------------------------------------------- objetos simples (sin assets)
        public static GameObject Bloque(string nombre, Vector3 pos, Vector3 tam, Tinta tinta, bool solido = false)
        {
            var go = new GameObject(nombre);
            go.transform.position = pos;
            var m = SP.Enemigos.MallaProcedural.Caja(tam, Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.15f);
            var copia = UnityEngine.Object.Instantiate(m);
            var uv = new Vector2[copia.vertexCount]; var u = Paleta.Uv(tinta);
            for (int i = 0; i < uv.Length; i++) uv[i] = u;
            copia.uv = uv;
            go.AddComponent<MeshFilter>().sharedMesh = copia;
            go.AddComponent<MeshRenderer>().sharedMaterial = Paleta.Mate;
            if (solido) go.AddComponent<BoxCollider>().size = tam;
            return go;
        }
    }
}
