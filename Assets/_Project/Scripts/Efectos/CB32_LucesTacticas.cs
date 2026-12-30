using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-32: linternas de patrulla (se ve hacia donde mira el enemigo), laser de francotirador (avisa) y faros de los
    // vehiculos tripulados. Solo mallas aditivas, sin luces reales. Rojo = enemigo, cian = aliado (D2).
    public sealed class CB32_LucesTacticas : EfectoDeCampo
    {
        public const float AlcanceDeLaser = 40f;
        const float IntervaloDeBusqueda = 0.5f;

        enum Clase { Linterna, Laser, Faro }

        struct Haz
        {
            public Transform Portador, Malla;
            public Clase Clase;
            public float Lado;
        }

        static readonly List<(Transform portador, bool francotirador)> anotados = new List<(Transform, bool)>(8);
        static readonly int ColorBase = Shader.PropertyToID("_BaseColor"), ColorViejo = Shader.PropertyToID("_Color");
        static Mesh cono, cinta;

        readonly List<Haz> haces = new List<Haz>(24);
        readonly Stack<Transform> libres = new Stack<Transform>(24);
        MaterialPropertyBlock bloque;
        float hastaBuscar;

        public override string Codigo => "CB-32";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(100, 24, 90f);
        public override int Instancias => haces.Count;
        public int Linternas => Contar(Clase.Linterna);
        public int Laseres => Contar(Clase.Laser);
        public int Faros => Contar(Clase.Faro);

        int Contar(Clase c) { int n = 0; foreach (var h in haces) if (h.Clase == c) n++; return n; }

        // Portadores de guion (y de las comprobaciones) que no son soldados del registro.
        public static void RegistrarPortador(Transform t, bool francotirador)
        {
            if (t != null) anotados.Add((t, francotirador));
        }

        public static void QuitarAnotados() => anotados.Clear();

        protected override void AlIniciar()
        {
            bloque = new MaterialPropertyBlock();
            hastaBuscar = 0f;
        }

        protected override void AlTick(float dt)
        {
            hastaBuscar -= dt;
            if (hastaBuscar <= 0f)
            {
                hastaBuscar = IntervaloDeBusqueda;
                Buscar();
            }
            for (int i = haces.Count - 1; i >= 0; i--)
            {
                var h = haces[i];
                if (h.Portador == null || !h.Portador.gameObject.activeInHierarchy) { Cerrar(i); continue; }
                Mover(h);
            }
        }

        void Buscar()
        {
            for (int i = haces.Count - 1; i >= 0; i--) Cerrar(i);
            for (int i = anotados.Count - 1; i >= 0; i--)
            {
                if (anotados[i].portador == null) { anotados.RemoveAt(i); continue; }
                Sumar(anotados[i].portador, anotados[i].francotirador ? Clase.Laser : Clase.Linterna, 0f, PaletaDeCampo.Enemigo);
            }
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Enemy || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive || s.TryGetComponent<SP.Horda.EnemigoInfectado>(out _)) continue;   // los infectados no llevan linterna
                if (s.Weapon != null && s.Weapon.CurrentWeaponKind == WeaponKind.Sniper) Sumar(s.transform, Clase.Laser, 0f, PaletaDeCampo.Enemigo);
                else if (s.Id % 3 == 0) Sumar(s.transform, Clase.Linterna, 0f, PaletaDeCampo.Enemigo);
            }
            var vehiculos = Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v == null || v.IsDestroyed || v.OccupantCount == 0 || !v.gameObject.activeInHierarchy) continue;
                var color = v.Bando == TeamId.Enemy ? PaletaDeCampo.Enemigo : PaletaDeCampo.Aliado;
                Sumar(v.transform, Clase.Faro, -0.8f, color);
                Sumar(v.transform, Clase.Faro, 0.8f, color);
            }
        }

        void Sumar(Transform portador, Clase clase, float lado, Color color)
        {
            if (haces.Count >= Tope.Instancias || !EnRango(portador.position)) return;
            var t = libres.Count > 0 ? libres.Pop() : Crear();
            bool laser = clase == Clase.Laser;
            t.GetComponent<MeshFilter>().sharedMesh = laser ? Cinta() : Cono();
            // Faros calidos con un toque del bando; linterna fria y tenue; laser rojo vivo.
            var tinte = laser ? new Color(1f, 0.12f, 0.1f, 0.85f)
                : clase == Clase.Faro ? Color.Lerp(new Color(1f, 0.88f, 0.6f, 0.16f), new Color(color.r, color.g, color.b, 0.16f), 0.25f)
                : Color.Lerp(new Color(0.8f, 0.85f, 0.8f, 0.11f), new Color(color.r, color.g, color.b, 0.11f), 0.35f);
            tinte.a *= Intensidad;
            bloque.SetColor(ColorBase, tinte);
            bloque.SetColor(ColorViejo, tinte);
            t.GetComponent<MeshRenderer>().SetPropertyBlock(bloque);
            t.gameObject.SetActive(true);
            var h = new Haz { Portador = portador, Malla = t, Clase = clase, Lado = lado };
            Mover(h);
            haces.Add(h);
            ContarDisparo();
        }

        void Mover(Haz h)
        {
            var p = h.Portador;
            var frente = Vector3.ProjectOnPlane(p.forward, Vector3.up).normalized;
            if (frente.sqrMagnitude < 0.01f) frente = Vector3.forward;
            if (h.Clase == Clase.Laser)
            {
                var desde = p.position + Vector3.up * 0.55f + frente * 0.6f;
                float largo = Physics.Raycast(desde, frente, out var golpe, AlcanceDeLaser, ~0, QueryTriggerInteraction.Ignore) ? golpe.distance : AlcanceDeLaser;
                h.Malla.SetPositionAndRotation(desde, Quaternion.LookRotation(frente));
                h.Malla.localScale = new Vector3(0.035f, 0.035f, largo);
                return;
            }
            bool faro = h.Clase == Clase.Faro;
            var origen = p.position + Vector3.up * (faro ? 0.9f : 0.45f) + frente * (faro ? 2.2f : 0.45f) + p.right * h.Lado;
            h.Malla.SetPositionAndRotation(origen, Quaternion.LookRotation(frente) * Quaternion.Euler(faro ? 5f : 8f, 0f, 0f));
            h.Malla.localScale = faro ? new Vector3(2.2f, 1.2f, 11f) : new Vector3(1.6f, 1.2f, 7f);
        }

        Transform Crear()
        {
            var go = new GameObject("SP_HazTactico");
            go.transform.SetParent(Raiz, false);
            go.AddComponent<MeshFilter>();
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = FabricaDeParticulas.Material(true);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        void Cerrar(int i)
        {
            var t = haces[i].Malla;
            if (t != null)
            {
                t.gameObject.SetActive(false);
                libres.Push(t);
            }
            haces.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            haces.Clear();
            libres.Clear();
        }

        // Cono de base 1 y largo 1 sobre +Z, abierto, visto desde ambos lados; se apaga hacia la punta lejana por color de vertice.
        static Mesh Cono()
        {
            if (cono != null) return cono;
            const int N = 12;
            var v = new Vector3[N + 1];
            var c = new Color[N + 1];
            v[0] = Vector3.zero;
            c[0] = Color.white;
            var tris = new List<int>(N * 6);
            for (int i = 0; i < N; i++)
            {
                float a = i * Mathf.PI * 2f / N;
                v[i + 1] = new Vector3(Mathf.Cos(a) * 0.5f, Mathf.Sin(a) * 0.5f, 1f);
                c[i + 1] = new Color(1f, 1f, 1f, 0f);
                int b = (i + 1) % N + 1;
                tris.Add(0); tris.Add(i + 1); tris.Add(b);
                tris.Add(0); tris.Add(b); tris.Add(i + 1);
            }
            cono = new Mesh { name = "SP_ConoTactico", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c };
            cono.SetTriangles(tris, 0);
            cono.RecalculateBounds();
            return cono;
        }

        // Dos cintas cruzadas de ancho 1 y largo 1.
        static Mesh Cinta()
        {
            if (cinta != null) return cinta;
            var v = new[]
            {
                new Vector3(-0.5f, 0f, 0f), new Vector3(0.5f, 0f, 0f), new Vector3(-0.5f, 0f, 1f), new Vector3(0.5f, 0f, 1f),
                new Vector3(0f, -0.5f, 0f), new Vector3(0f, 0.5f, 0f), new Vector3(0f, -0.5f, 1f), new Vector3(0f, 0.5f, 1f)
            };
            var c = new Color[8];
            for (int i = 0; i < c.Length; i++) c[i] = Color.white;
            var tris = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2, 4, 6, 5, 5, 6, 7, 4, 5, 6, 5, 7, 6 };
            cinta = new Mesh { name = "SP_CintaDeLaser", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = tris };
            cinta.RecalculateBounds();
            return cinta;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => anotados.Clear();
    }
}
