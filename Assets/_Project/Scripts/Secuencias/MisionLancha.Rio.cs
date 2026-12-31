using System.Collections.Generic;
using UnityEngine;

namespace SP.Secuencias
{
    // Lo que trae el rio: curvas cerradas que tiran la lancha hacia afuera, rocas, escombros a la deriva y olas de frente o en diagonal.
    public sealed partial class MisionLancha
    {
        // ------------------------------------------------------------ curvas
        public static float Centro(float z) => 30f * Mathf.Sin(z / 160f) + 9f * Mathf.Sin(z / 66f);
        // Cuanto dobla el rio en ese punto (derivada segunda del centro); el signo dice hacia donde.
        public static float Curvatura(float z) => -30f / (160f * 160f) * Mathf.Sin(z / 160f) - 9f / (66f * 66f) * Mathf.Sin(z / 66f);
        static float RumboDelRio(float z) => Mathf.Atan((Centro(z + 3f) - Centro(z - 3f)) / 6f) * Mathf.Rad2Deg;

        public const float CurvaCerrada = 0.0024f, EmpujeDeCurva = 2.5f, AguasMansas = 220f;   // los primeros metros son para tomarle la mano
        public readonly List<float> Curvas = new List<float>();   // donde aprieta mas cada curva cerrada
        int proximaCurva;

        void BuscarCurvas()
        {
            for (float z = AguasMansas; z < Meta - 60f; z += 2f)
            {
                float k = Mathf.Abs(Curvatura(z));
                if (k >= CurvaCerrada && k >= Mathf.Abs(Curvatura(z - 2f)) && k > Mathf.Abs(Curvatura(z + 2f))) Curvas.Add(z);
            }
            // Flechas amarillas y negras en la orilla de afuera, como en una ruta.
            var amarillo = Piezas.Mat("curva", 0.95f, 0.72f, 0.08f);
            foreach (float z in Curvas)
            {
                float afuera = -Mathf.Sign(Curvatura(z));
                for (int k = -2; k <= 2; k++)
                {
                    float zz = z + k * 11f;
                    var t = Piezas.Nodo(mundo, "Flecha", Punto(zz, afuera * (MedioRio + 4f), 0.9f));
                    Piezas.Caja(t, "Poste", new Vector3(0f, 0.8f, 0f), new Vector3(0.14f, 1.8f, 0.14f), Piezas.Madera);
                    Piezas.Caja(t, "Cartel", new Vector3(0f, 2.2f, 0f), new Vector3(1.9f, 1.4f, 0.1f), Piezas.Negro);
                    for (int s = -1; s <= 1; s += 2)
                        Piezas.Caja(t, "Punta", new Vector3(0f, 2.2f + s * 0.27f, -0.08f), new Vector3(1.05f, 0.26f, 0.08f), amarillo, new Vector3(0f, 0f, s * afuera * 38f));
                }
            }
        }

        // La corriente se abre en la curva: hay que timonear para adentro.
        void Doblar(float dt)
        {
            while (proximaCurva < Curvas.Count && Avance > Curvas[proximaCurva] - 55f)
            {
                float z = Curvas[proximaCurva++];
                if (z > Avance) Hud.Cartel(Curvatura(z) > 0f ? "CURVA CERRADA A LA DERECHA" : "CURVA CERRADA A LA IZQUIERDA", 1.8f);
            }
            float k = Curvatura(Avance);
            if (Avance < AguasMansas || Mathf.Abs(k) < CurvaCerrada * 0.5f) return;
            // Bajo la tormenta manda el viento: las dos fuerzas juntas se anulaban o no dejaban salida.
            Correr(-k * velocidad * velocidad * EmpujeDeCurva * (Huracan != null ? 0.25f : 1f) * dt);
        }

        void Correr(float metros) => Lateral = Mathf.Clamp(Lateral + metros, -MedioRio + 2f, MedioRio - 2f);

        // ------------------------------------------------------------ rocas y escombros
        public sealed class Roca { public float Z, X, Radio; public bool Tocada; }
        public readonly List<Roca> Rocas = new List<Roca>();
        public const float DanoDeRoca = 22f, DanoDeEscombro = 14f;
        float frenada;                       // cuanto queda del golpe que clavo la lancha
        public int Choques { get; private set; }

        // Rocas fijas, siempre con mas de la mitad del rio libre y lejos de las minas del recorrido.
        void SembrarRocas()
        {
            var piedras = new Piezas.Sembrador();
            var aro = SP.Enemigos.MallaProcedural.TroncoDeCono(1f, 0.85f, 1f, 14);
            for (float z = 260f; z < Meta - 120f; z += Azar(95f, 135f))
            {
                float zz = z;
                foreach (var m in Minas) if (Mathf.Abs(m.Z - zz) < 15f) zz = m.Z + 16f;
                var r = new Roca { Z = zz, X = Azar(2.5f, 8.5f) * (azar.Next(2) == 0 ? -1f : 1f), Radio = Azar(1.5f, 2.2f) };
                Rocas.Add(r);
                piedras.Poner(aro, Piezas.Espuma, Punto(r.Z, r.X, 0.02f), Quaternion.identity, new Vector3(r.Radio * 1.5f, 0.05f, r.Radio * 1.5f));
                piedras.Piedra(Punto(r.Z, r.X, 0.5f), r.Radio, azar);
                piedras.Piedra(Punto(r.Z + r.Radio * 0.5f, r.X - r.Radio * 0.5f, 0.9f), r.Radio * 0.75f, azar);
                // Boya rayada encima: de lejos se lee como peligro fijo, no como blanco.
                var t = Piezas.Nodo(mundo, "BoyaDeRoca", Punto(r.Z - r.Radio - 1.2f, r.X, 0.2f));
                Piezas.Cono(t, "Base", new Vector3(0f, 0.5f, 0f), 0.4f, 0.3f, 1f, Piezas.Rojo);
                Piezas.Cono(t, "Franja", new Vector3(0f, 1.3f, 0f), 0.3f, 0.12f, 0.6f, Piezas.Blanco);
            }
            piedras.Cerrar(mundo);
        }

        void ChocarRocas()
        {
            foreach (var r in Rocas)
            {
                if (r.Tocada || Avance + 2.8f < r.Z - r.Radio * 0.5f || Avance - 2f > r.Z) continue;
                if (Mathf.Abs(Lateral - r.X) >= r.Radio + 0.9f) continue;
                r.Tocada = true;
                Golpear(DanoDeRoca, Punto(r.Z - r.Radio, r.X, 0.6f), Lateral >= r.X ? 1f : -1f);
                Hud.Cartel("¡ROCA!", 0.8f);
            }
        }

        // El casco pega, frena y rebota para el lado libre.
        void Golpear(float dano, Vector3 donde, float lado)
        {
            Choques++;
            Herir(dano);
            frenada = 0.9f; empujeLateral = lado * 7f; quedaEmpuje = 0.35f;
            Salpicon(donde);
            for (int k = 0; k < 5; k++) Particula(donde, 0.25f, 0.1f, 0.7f, new Vector3(lado * 3f + k - 2f, 5f, 3f), Piezas.Madera, 16f, true);
        }

        // Troncos y restos a la deriva: se rompen a tiros o se esquivan.
        static readonly string[] restos = { "tronco_caido-03", "pila_escombros-08", "tronco_caido-11", "pila_escombros-05" };
        int restoSiguiente;

        Blanco NuevoEscombro()
        {
            var t = Piezas.Nodo(raiz, "Escombro");
            string id = restos[restoSiguiente++ % restos.Length];
            bool pila = id.StartsWith("pila");
            PiezasReusadas.Geo(t, id, pila ? 0.72f : 1.05f, new Vector3(0f, pila ? -0.35f : -0.15f, 0f));
            return new Blanco { Tipo = "escombro", SinDesgaste = true, T = t, Centro = new Vector3(0f, 0.5f, 0f), Radio = 1.6f, Vida = 5f, Mover = MoverEscombro };
        }

        // X: carril; P: deriva lateral; Z: fase.
        void Escombro(float z, float x, float deriva)
        {
            var b = Tomar("escombro");
            b.X = x; b.P = deriva; b.Z = (float)azar.NextDouble() * 6f; b.Q = z;
            b.T.SetPositionAndRotation(Punto(z, x), Quaternion.Euler(0f, (float)azar.NextDouble() * 40f - 20f, 0f));
            Sumar(b);
        }

        void Escombros(float carril)
        {
            Hud.Cartel("RESTOS A LA DERIVA: ESQUIVÁ O ROMPELOS", 2f);
            for (int k = 0; k < 4; k++) Escombro(Avance + 95f + k * 15f, Mathf.Clamp(carril + (k % 2 == 0 ? 0f : -Mathf.Sign(carril) * 7f), -9f, 9f), Mathf.Sign(carril) * (k % 2 == 0 ? -0.5f : 0.5f));
        }

        void MoverEscombro(Blanco yo, float dt)
        {
            yo.Q -= 1.5f * dt;
            yo.X = Mathf.Clamp(yo.X + yo.P * dt, -MedioRio + 2.5f, MedioRio - 2.5f);
            yo.T.SetPositionAndRotation(Punto(yo.Q, yo.X, Mathf.Sin(yo.Edad * 1.7f + yo.Z) * 0.12f), Quaternion.Euler(Mathf.Sin(yo.Edad * 1.3f + yo.Z) * 5f, yo.Z * 20f + yo.Edad * 6f, Mathf.Cos(yo.Edad * 1.1f + yo.Z) * 5f));
            if (Avance + 2.8f < yo.Q || Avance - 2.5f > yo.Q || Mathf.Abs(Lateral - yo.X) >= 2.2f) return;
            Golpear(DanoDeEscombro, yo.Posicion, Lateral >= yo.X ? 1f : -1f);
            Retirar(yo);
        }

        // ------------------------------------------------------------ olas
        // Una cresta blanca que viene de frente (te clava) o cruzada (te arrastra de costado). Tapa algo mas de medio rio: el resto es paso.
        public sealed class Ola { public Transform T; public float Z, X, Lado, Edad; public bool Activa, Pego; }
        public readonly List<Ola> Olas = new List<Ola>();
        public const float MedioAnchoDeOla = 7f, GiroDeOla = 32f;
        public int OlasSufridas { get; private set; }
        float empujeLateral, quedaEmpuje, cabeceo;

        void ArmarOlas()
        {
            var agua = Piezas.Mat("ola", 0.10f, 0.36f, 0.44f, 0.8f);
            var cuerpo = MallaDeOla(false); var cresta = MallaDeOla(true);
            for (int i = 0; i < 4; i++)
            {
                var t = Piezas.Nodo(raiz, "Ola");
                SP.Enemigos.KitDeEnemigo.Pieza(t, "Lomo", cuerpo, agua, Vector3.zero);
                SP.Enemigos.KitDeEnemigo.Pieza(t, "Cresta", cresta, Piezas.Espuma, Vector3.zero);
                t.gameObject.SetActive(false);
                Olas.Add(new Ola { T = t });
            }
        }

        // Lomo de agua que se afina en las puntas; la cara que mira a la lancha es la empinada. La cresta es la franja de espuma de arriba.
        static Mesh MallaDeOla(bool espuma)
        {
            const int columnas = 28;
            var perfil = espuma
                ? new[] { new Vector2(-1.15f, 0.62f), new Vector2(-0.75f, 1.02f), new Vector2(-0.2f, 1.06f), new Vector2(0.5f, 0.93f) }
                : new[] { new Vector2(-1.7f, -0.3f), new Vector2(-1.35f, 0.3f), new Vector2(-0.9f, 0.85f), new Vector2(-0.3f, 1f), new Vector2(0.8f, 0.82f), new Vector2(2.6f, 0.35f), new Vector2(4.5f, -0.3f) };
            var v = new List<Vector3>(); var tri = new List<int>();
            for (int i = 0; i <= columnas; i++)
            {
                float x = -1f + 2f * i / columnas, punta = Mathf.Pow(Mathf.Clamp01(1f - x * x), 0.45f);
                float rizo = 1f + 0.09f * Mathf.Sin(i * 1.9f) + 0.05f * Mathf.Sin(i * 3.7f);
                foreach (var p in perfil) v.Add(new Vector3(x * MedioAnchoDeOla, p.y > 0f ? p.y * 2f * punta * rizo : p.y, p.x * (0.5f + 0.5f * punta) + (espuma ? 0.12f * Mathf.Sin(i * 2.3f) : 0f)));
                if (i == 0) continue;
                int n = perfil.Length, a = (i - 1) * n, b = i * n;
                for (int k = 0; k + 1 < n; k++) tri.AddRange(new[] { a + k, a + k + 1, b + k, b + k, a + k + 1, b + k + 1 });
            }
            var m = new Mesh { name = espuma ? "CrestaDeOla" : "LomoDeOla", hideFlags = HideFlags.DontSave };
            m.SetVertices(v); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        // lado 0: de frente. -1 / +1: cruzada, empuja hacia ese lado.
        void LanzarOla(float x, float lado, float lejos = 105f)
        {
            foreach (var o in Olas)
            {
                if (o.Activa) continue;
                o.Activa = true; o.Pego = false; o.Edad = 0f; o.Z = Avance + lejos; o.X = x; o.Lado = lado;
                o.T.gameObject.SetActive(true);
                PonerOla(o);
                Hud.Cartel(lado == 0f ? "¡OLA DE FRENTE! BUSCÁ EL PASO" : lado > 0f ? "¡OLA CRUZADA! TE TIRA A LA DERECHA" : "¡OLA CRUZADA! TE TIRA A LA IZQUIERDA", 2.4f);
                return;
            }
        }

        void PonerOla(Ola o)
        {
            float sube = Mathf.Clamp01(o.Edad * 1.2f);
            o.T.SetPositionAndRotation(Punto(o.Z, o.X, -1.6f + sube * 1.6f + Mathf.Sin(o.Edad * 3f) * 0.12f), Quaternion.Euler(0f, RumboDelRio(o.Z) + o.Lado * GiroDeOla, 0f));
        }

        // Donde esta la cresta en esa linea: la cruzada llega antes de un lado que del otro.
        static float CrestaEn(Ola o, float lateral) => o.Z - (lateral - o.X) * Mathf.Tan(o.Lado * GiroDeOla * Mathf.Deg2Rad);

        void MoverOlas(float dt)
        {
            foreach (var o in Olas)
            {
                if (!o.Activa) continue;
                o.Edad += dt; o.Z -= 9f * dt;
                PonerOla(o);
                float cresta = CrestaEn(o, Lateral);
                if (!o.Pego && Avance + 2.5f >= cresta)
                {
                    o.Pego = true;
                    if (Mathf.Abs(Lateral - o.X) < MedioAnchoDeOla * (o.Lado == 0f ? 1f : Mathf.Cos(GiroDeOla * Mathf.Deg2Rad)))
                    {
                        OlasSufridas++;
                        frenada = Mathf.Max(frenada, o.Lado == 0f ? 1.4f : 0.6f);
                        if (o.Lado != 0f) { empujeLateral = o.Lado * 7.5f; quedaEmpuje = 1f; }
                        cabeceo = 1f; sacudida = 0.8f;
                        Herir(o.Lado == 0f ? 7f : 4f);
                        Salpicon(Punto(Avance + 3f, Lateral, 0.4f));
                    }
                }
                if (o.Z < Avance - 14f) { o.Activa = false; o.T.gameObject.SetActive(false); }
            }
            cabeceo = Mathf.MoveTowards(cabeceo, 0f, dt * 0.9f);
            frenada = Mathf.MoveTowards(frenada, 0f, dt);
            if (quedaEmpuje <= 0f) return;
            quedaEmpuje -= dt;
            Correr(empujeLateral * dt);
        }

        // La base solo suelta las mallas del terreno: las de las olas, que cuelgan de la mision, se sueltan aca.
        void SoltarOlas()
        {
            if (Olas.Count == 0 || Olas[0].T == null) return;
            foreach (var f in Olas[0].T.GetComponentsInChildren<MeshFilter>(true)) Piezas.Borrar(f.sharedMesh);
        }

        void LimpiarRio()
        {
            foreach (var o in Olas) { o.Activa = false; o.T.gameObject.SetActive(false); }
            foreach (var r in Rocas) if (r.Z >= Avance) r.Tocada = false;
            frenada = quedaEmpuje = empujeLateral = cabeceo = 0f;
            proximaCurva = 0;
            while (proximaCurva < Curvas.Count && Curvas[proximaCurva] <= Avance) proximaCurva++;
        }
    }
}
