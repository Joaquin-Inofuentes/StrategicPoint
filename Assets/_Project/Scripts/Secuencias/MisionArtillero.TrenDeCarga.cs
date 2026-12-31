using System.Collections.Generic;
using UnityEngine;

namespace SP.Secuencias
{
    public enum FaseDeCarga { Lejos, Llega, AlLado, Frena, SeEscapa }

    // Tren de carga: cada tanto alcanza al convoy por la via, con gente tirando desde los vagones. Sin nadie arriba el maquinista clava los
    // frenos, el tren queda atras y vuelve a cargar gente para la proxima. Es siempre el mismo tren (los mismos objetos); si no se lo limpia
    // a tiempo acelera, se va adelante y tambien vuelve.
    public sealed partial class MisionArtillero
    {
        public sealed class TrenDeCarga
        {
            public Transform Loco;
            public readonly Transform[] Vagones = new Transform[3];
            public readonly List<Blanco> Gente = new List<Blanco>();
            public FaseDeCarga Fase;
            public float Z, V, Edad;        // trompa en metros del recorrido, velocidad propia y segundos en la fase
            public int Salidas, Frenadas, Escapes;
        }
        public readonly TrenDeCarga Carga = new TrenDeCarga();
        public static readonly float[] SalidasDeCarga = { 250f, 880f, 2300f };
        public const float LargoDeVagon = 10.5f, SegundosDeCarga = 26f;
        const int GentePorVagon = 2;

        // Puestos sobre cada vagon: a los costados de los cajones, a la vista desde el helicoptero.
        static readonly Vector3[] puestosDeCarga = { new Vector3(0.75f, 1.05f, 2.6f), new Vector3(0.75f, 1.05f, -2.6f) };

        void ArmarTrenDeCarga()
        {
            var gris = Piezas.Mat("carguero", 0.20f, 0.21f, 0.23f, 0.35f);
            var franja = Piezas.Mat("franja_tren", 0.92f, 0.66f, 0.08f, 0.35f);
            var l = Carga.Loco = Piezas.Nodo(raiz, "LocomotoraDeCarga");
            var verde = Piezas.Mat("loco_carga", 0.13f, 0.27f, 0.20f, 0.45f);
            Piezas.Caja(l, "Chasis", new Vector3(0f, 0.9f, 0f), new Vector3(2.6f, 0.4f, 9.4f), Piezas.Negro);
            Piezas.Caja(l, "Capo", new Vector3(0f, 2f, 1.5f), new Vector3(2.2f, 1.8f, 5.8f), verde);
            Piezas.Caja(l, "Cabina", new Vector3(0f, 2.6f, -2.8f), new Vector3(2.7f, 3f, 2.8f), verde);
            Piezas.Caja(l, "Vidrios", new Vector3(0f, 3.3f, -2.8f), new Vector3(2.74f, 0.8f, 2.2f), Piezas.Azul);
            Piezas.Caja(l, "Banda", new Vector3(0f, 1.4f, 0f), new Vector3(2.74f, 0.26f, 9f), franja);
            Piezas.Caja(l, "Quitapiedras", new Vector3(0f, 0.6f, 4.8f), new Vector3(2.7f, 0.7f, 0.5f), franja, new Vector3(-25f, 0f, 0f));
            Piezas.Cono(l, "Chimenea", new Vector3(0f, 3.3f, 2.6f), 0.3f, 0.45f, 0.9f, Piezas.Negro);
            Piezas.Bola(l, "Faro", new Vector3(0f, 2.5f, 4.5f), 0.32f, Piezas.Luz("faro", new Color(1f, 0.95f, 0.75f)));
            Ruedas(l);
            for (int i = 0; i < Carga.Vagones.Length; i++)
            {
                var v = Carga.Vagones[i] = Piezas.Nodo(raiz, "VagonDeCarga");
                Piezas.Caja(v, "Plataforma", new Vector3(0f, 0.9f, 0f), new Vector3(2.7f, 0.3f, 9.4f), gris);
                Piezas.Caja(v, "Banda", new Vector3(0f, 0.72f, 0f), new Vector3(2.76f, 0.16f, 9.42f), franja);
                Piezas.Caja(v, "Cajon", new Vector3(-0.3f, 1.85f, 0f), new Vector3(1.9f, 1.6f, 2.8f), Piezas.Madera);
                Piezas.Caja(v, "Fleje", new Vector3(-0.3f, 1.85f, 0f), new Vector3(1.96f, 1.66f, 0.2f), Piezas.Acero);
                Piezas.Caja(v, "Cajon2", new Vector3(-0.7f, 1.55f, i == 1 ? 3.6f : -3.9f), new Vector3(1.1f, 1f, 1.2f), Piezas.Oliva);
                if (i == 1) PiezasReusadas.Mil(v, "barriles-03", 1.1f, new Vector3(-0.5f, 1.05f, -3.8f), 1);
                Ruedas(v);
            }
            foreach (var v in Carga.Vagones) PiezasReusadas.Desgastable(v, false);
            VerTren(false);
        }

        static void Ruedas(Transform t)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 4; k++)
                    Piezas.Cono(t, "Rueda", new Vector3(s * 0.85f, 0.5f, k < 2 ? 2.4f + k * 1.2f : -1.2f - k * 0.6f - (k - 2) * 0.6f), 0.46f, 0.46f, 0.18f, Piezas.Acero, new Vector3(0f, 0f, 90f), 12);
        }

        void VerTren(bool si)
        {
            Carga.Loco.gameObject.SetActive(si);
            foreach (var v in Carga.Vagones) v.gameObject.SetActive(si);
        }

        Blanco NuevoCarguero()
        {
            var t = Piezas.Persona(raiz, Piezas.Rojo, false, Vector3.zero);
            t.name = "Carguero";
            return new Blanco { Tipo = "carguero", SinDesgaste = true, T = t, Centro = new Vector3(0f, 1.1f, 0f), Radio = 1.15f, Vida = 4f, Cadencia = 4.6f, Dano = 6f, Alcance = 125f, Persistente = true };
        }

        void SacarTrenDeCarga()
        {
            // Si todavia no termino de irse, espera a la proxima: nunca hay dos trenes en la via.
            if (Carga.Fase != FaseDeCarga.Lejos || Locomotora != null && Locomotora.Vivo) return;
            Carga.Fase = FaseDeCarga.Llega; Carga.Edad = 0f; Carga.Salidas++;
            Carga.Z = Avance - 125f; Carga.V = Velocidad + 14f;
            VerTren(true);
            Carga.Gente.Clear();
            for (int i = 0; i < Carga.Vagones.Length; i++)
                for (int k = 0; k < GentePorVagon; k++)
                {
                    var b = Tomar("carguero");
                    b.P = i; b.Q = k;
                    b.AlEscoltado = (i + k) % 2 == 0;
                    Carga.Gente.Add(Sumar(b));
                    b.Reloj += 4f;   // llega, se lo ve, y recien despues tira
                }
            PonerTrenDeCarga();
            Hud.Cartel("¡TREN DE CARGA! BAJÁ A LOS DE LOS VAGONES", 3.5f);
            SP.Ambiente.KitDeAmbiente.SonarEn("bocina", Carga.Loco.position, 0.9f);
        }

        // Cada vagon se ve mas golpeado cuanta menos gente le queda: sano, manchado, y con humo y chispas cuando quedo vacio.
        void GastarVagones()
        {
            for (int i = 0; i < Carga.Vagones.Length; i++)
            {
                int vivos = 0;
                foreach (var b in Carga.Gente) if (b.Vivo && (int)b.P == i) vivos++;
                SP.Vehicles.DesgasteVisual.De(Carga.Vagones[i]).Poner(vivos == GentePorVagon ? 1f : vivos > 0 ? 0.65f : 0.3f);
            }
        }

        public int GenteEnElTren { get { int n = 0; foreach (var b in Carga.Gente) if (b.Vivo) n++; return n; } }

        void MoverTrenDeCarga(float dt)
        {
            var c = Carga;
            if (c.Fase == FaseDeCarga.Lejos) return;
            c.Edad += dt;
            if (c.Fase == FaseDeCarga.Llega || c.Fase == FaseDeCarga.AlLado)
            {
                float quiere = Velocidad + Mathf.Clamp((Avance + 22f + Mathf.Sin(c.Edad * 0.4f) * 5f - c.Z) * 0.35f, -4f, 14f);
                c.V = Mathf.MoveTowards(c.V, quiere, 5f * dt);
                if (c.Fase == FaseDeCarga.Llega && c.Z > Avance - 5f) { c.Fase = FaseDeCarga.AlLado; c.Edad = 0f; }
                if (GenteEnElTren == 0)
                {
                    c.Fase = FaseDeCarga.Frena; c.Edad = 0f; c.Frenadas++;
                    Hud.Cartel("VAGONES LIMPIOS: EL TREN FRENA Y QUEDA ATRAS", 2.8f);
                }
                else if (c.Fase == FaseDeCarga.AlLado && c.Edad > SegundosDeCarga)
                {
                    c.Fase = FaseDeCarga.SeEscapa; c.Edad = 0f; c.Escapes++;
                    Hud.Cartel("EL TREN SE ESCAPA", 2f);
                }
            }
            else if (c.Fase == FaseDeCarga.Frena)
            {
                c.V = Mathf.MoveTowards(c.V, 0f, 5f * dt);
                if (c.V > 0.5f && (int)(c.Edad * 24f) % 2 == 0)   // chispas de las ruedas trabadas
                    for (int i = 0; i < 4; i++)
                    {
                        var t = i == 0 ? c.Loco : c.Vagones[i - 1];
                        Particula(t.position + new Vector3(1.1f, 0.3f, -2.5f), 0.22f, 0.05f, 0.35f, new Vector3(2f, 2.5f, c.V + 3f), Piezas.Luz("chispa", new Color(1f, 0.9f, 0.5f), 4f), 9f, true);
                    }
            }
            else c.V = Mathf.MoveTowards(c.V, Velocidad + 26f, 7f * dt);

            c.Z += c.V * dt;
            if (c.Fase == FaseDeCarga.Frena ? c.Z < Avance - 170f : c.Fase == FaseDeCarga.SeEscapa && c.Z > Avance + 260f)
            {
                foreach (var b in c.Gente) if (b.Vivo) Retirar(b);
                GuardarTrenDeCarga();
                return;
            }
            GastarVagones();
            PonerTrenDeCarga();
            if (c.Fase != FaseDeCarga.Frena && (int)(c.Edad * 10f) % 3 == 0) Particula(c.Loco.position + Vector3.up * 4f, 0.7f, 2.8f, 1.1f, new Vector3(0f, 2.5f, -4f), Piezas.Mat("humo", 0.16f, 0.15f, 0.14f));
        }

        void GuardarTrenDeCarga()
        {
            Carga.Gente.Clear();
            Carga.Fase = FaseDeCarga.Lejos; Carga.V = 0f;
            foreach (var v in Carga.Vagones) SP.Vehicles.DesgasteVisual.De(v).Poner(1f);
            VerTren(false);
        }

        void PonerTrenDeCarga()
        {
            PonerEnLaVia(Carga.Loco, Carga.Z);
            for (int i = 0; i < Carga.Vagones.Length; i++) PonerEnLaVia(Carga.Vagones[i], Carga.Z - (i + 1) * LargoDeVagon);
            foreach (var b in Carga.Gente)
            {
                if (!b.Vivo) continue;
                var v = Carga.Vagones[(int)b.P];
                b.T.SetPositionAndRotation(v.TransformPoint(puestosDeCarga[(int)b.Q]), Quaternion.Euler(0f, 90f, 0f));
            }
        }

        void PonerEnLaVia(Transform t, float z) =>
            t.SetPositionAndRotation(Punto(z, Via), Quaternion.LookRotation(Punto(z + 2f, Via) - Punto(z - 2f, Via)));
    }
}
