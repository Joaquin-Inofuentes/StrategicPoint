using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Ambiente;

namespace SP.Tropa.Tipos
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
        public ConductaDeTipo Autor;     // la conducta que la mueve: sin ella no sigue (una mina, en cambio, no lo pone y se queda)
    }

    public static class ObrasDeTropa
    {
        public const int Tope = 96;
        public static readonly List<Obra> Todas = new List<Obra>(Tope);
        

        static readonly Dictionary<int, (float factor, float hasta)> dispersion = new Dictionary<int, (float, float)>(64);
        static readonly Dictionary<Health, (float factor, float hasta)> marcas = new Dictionary<Health, (float, float)>(64);
        static readonly List<Health> buffer = new List<Health>(32);
        static float reloj;
        public static float Reloj => reloj;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Limpiar();
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }
        // Una mina del mapa anterior no puede estallar, invisible, en el siguiente.
        static void AlCargar(UnityEngine.SceneManagement.Scene _, UnityEngine.SceneManagement.LoadSceneMode modo) { if (modo == UnityEngine.SceneManagement.LoadSceneMode.Single) Limpiar(); }

        public static void Limpiar()
        {
            for (int i = Todas.Count - 1; i >= 0; i--) Guardar(Todas[i].Objeto);
            Todas.Clear(); dispersion.Clear(); marcas.Clear(); reloj = 0f;
            if (deposito != null) Destruir(deposito.gameObject);
            deposito = null; sueltos.Clear();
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
            Guardar(o.Objeto);
            Todas.Remove(o);
        }

        // Coberturas que se pueden echar abajo: las del otro bando (parapetos de sacos y de contenedor) y las marcadas como rompibles.
        public static bool SeRompe(Obra o, TeamId para) => o.Tipo == "muro_rompible" || (o.Bando != para && (o.Tipo == "parapeto_muralla" || o.Tipo == "entrega_bulto"));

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
            if (Todas.Count == 0 && SoldadoDeTipo.Activos.Count == 0) return;   // partidas sin tipos: nada
            reloj += dt;
            var vivos = SoldadoDeTipo.Activos;
            for (int i = 0; i < vivos.Count; i++) if (vivos[i] != null) vivos[i].Paso(dt);
            for (int i = Todas.Count - 1; i >= 0; i--)
            {
                if (i >= Todas.Count) continue;
                var o = Todas[i];
                if (!ReferenceEquals(o.Objeto, null) && o.Objeto == null) o.Objeto = null;   // lo destruyo la escena o una explosion
                o.Edad += dt; o.Restante -= dt;
                o.AlAvanzar?.Invoke(o, dt);
                if (o.Restante <= 0f) Retirar(o);
            }
        }

        // Dispersion del arma de un soldado (1 = normal). Lo consultan WeaponHolder y ArmaDeTropa.
        public static void PonerDispersion(Soldier s, float factor, float segundos)
        {
            if (s != null) dispersion[s.Id] = (factor, reloj + segundos);
        }
        public static float FactorDeDispersion(Soldier s) => dispersion.Count > 0 && s != null && dispersion.TryGetValue(s.Id, out var d) && d.hasta > reloj ? d.factor : 1f;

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

        // La conducta se suelta (el cuerpo se retira, cambia de tipo o lo destruye la escena) y se reusa para otro: lo que movia se cierra ahora.
        public static void Cerrar(ConductaDeTipo autor)
        {
            for (int i = Todas.Count - 1; i >= 0; i--) if (i < Todas.Count && ReferenceEquals(Todas[i].Autor, autor)) Retirar(Todas[i]);
        }

        // El cuerpo vuelve a la reserva: nada de lo que le pusieron a el lo sigue.
        public static void Olvidar(Soldier s)
        {
            if (s == null) return;
            dispersion.Remove(s.Id);
            if (s.Health != null) marcas.Remove(s.Health);
        }

        // Dano de area a todo lo que tenga vida, saltando el bando propio.
        public static int Explotar(Soldier duenio, Vector3 centro, float radio, int dano) => Explotar(duenio.Team, duenio.Id, centro, radio, dano);
        // Lo que sobrevive a quien lo puso (minas) no lo nombra: el cuerpo pudo volver a la reserva y ser de otro bando.
        public static int Explotar(Obra obra, Vector3 centro, float radio, int dano) => Explotar(obra.Bando, obra.Duenio, centro, radio, dano);

        static int Explotar(TeamId bando, int quien, Vector3 centro, float radio, int dano)
        {
            int tocados = 0;
            Afectables.EnRadio(centro, radio, buffer);
            for (int i = 0; i < buffer.Count; i++)
            {
                var h = buffer[i];
                if (h == null || !h.IsAlive) continue;
                if (h.TryGetComponent<Soldier>(out var s) ? s.Team == bando : h.TryGetComponent<SP.Vehicles.Vehicle>(out var v) && v.Bando == bando) continue;
                h.TakeDamage(dano, quien);
                tocados++;
            }
            return tocados;
        }

        // ---------------------------------------------------------------- objetos simples (sin assets), reusados
        // Un bloque es una malla compartida por medida y color. Al terminar la obra vuelve al deposito, no se destruye.
        static readonly Dictionary<(Vector3, Tinta), Mesh> mallas = new Dictionary<(Vector3, Tinta), Mesh>();
        static readonly Stack<GameObject> sueltos = new Stack<GameObject>();
        static Transform deposito;
        static Transform Deposito() { if (deposito == null) deposito = new GameObject("DepositoDeObras").transform; return deposito; }

        static Mesh MallaDe(Vector3 tam, Tinta tinta)
        {
            if (mallas.TryGetValue((tam, tinta), out var m) && m != null) return m;
            m = UnityEngine.Object.Instantiate(SP.Enemigos.MallaProcedural.Caja(tam, Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.15f));
            m.name = "Obra_" + tinta;
            var uv = new Vector2[m.vertexCount]; var u = Paleta.Uv(tinta);
            for (int i = 0; i < uv.Length; i++) uv[i] = u;
            m.uv = uv;
            return mallas[(tam, tinta)] = m;
        }

        static GameObject Sacar(string nombre, Vector3 pos)
        {
            GameObject go = null;
            while (go == null && sueltos.Count > 0) go = sueltos.Pop();
            if (go == null) { go = new GameObject(nombre, typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider)); }
            go.name = nombre;
            go.transform.SetParent(null, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = Paleta.Mate; r.enabled = true;
            go.GetComponent<MeshFilter>().sharedMesh = null;
            go.GetComponent<BoxCollider>().enabled = false;
            go.SetActive(true);
            return go;
        }

        static void Guardar(GameObject go)
        {
            if (go == null) return;
            if (!go.TryGetComponent<MeshFilter>(out _) || !go.TryGetComponent<BoxCollider>(out _)) { Destruir(go); return; }
            for (int i = go.transform.childCount - 1; i >= 0; i--) Guardar(go.transform.GetChild(i).gameObject);
            go.SetActive(false);
            go.transform.SetParent(Deposito(), false);
            sueltos.Push(go);
        }

        // Punto sin dibujo del que cuelgan bloques.
        public static GameObject Grupo(string nombre, Vector3 pos) => Sacar(nombre, pos);

        public static GameObject Bloque(string nombre, Vector3 pos, Vector3 tam, Tinta tinta, bool solido = false)
        {
            var go = Sacar(nombre, pos);
            go.GetComponent<MeshFilter>().sharedMesh = MallaDe(tam, tinta);
            if (solido) { var c = go.GetComponent<BoxCollider>(); c.center = Vector3.zero; c.size = tam; c.enabled = true; }
            return go;
        }
    }
}
