using System;
using System.Collections.Generic;
using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Como se ve el golpe en el clip 'atacar': anticipacion (dura el aviso), golpe y recuperacion.
    public enum EstiloDeGolpe { Zarpazo, Escupir, Lanzar, Pisoton, Canalizar, Rugir, Embestir, Saltar, Estallar, Barrido }

    // Base de los cuerpos: huesos, reposo, clips y senales de aviso. Origen en los apoyos, frente +Z. Posar es funcion pura de (clip, t, metros).
    public abstract class CuerpoPlaga : ICuerpoVida
    {
        public const float SegundosDeGolpe = 0.22f, SegundosDeRecuperacion = 0.45f, SegundosDeMuerte = 0.9f, SegundosDeDano = 0.45f;

        public FichaZombi Ficha { get; private set; }
        public Transform Raiz { get; private set; }
        public float Alto { get; protected set; }
        public float Radio { get; protected set; }
        public float Zancada { get; protected set; }
        public float AltoDePie { get; protected set; }   // del tobillo (o panza) a la suela
        public EstiloDeGolpe Estilo = EstiloDeGolpe.Zarpazo;
        public float Aviso = 0.8f;
        public Action<CuerpoPlaga, float> ClipPropioFn;                       // animacion caracteristica (se suma sobre 'quieto')
        public float DuracionPropia = 0f;                                     // 0 = ciclico
        public readonly List<Action<CuerpoPlaga, string, float, float>> Extras = new List<Action<CuerpoPlaga, string, float, float>>();   // piezas vivas de la familia
        public readonly List<Renderer> Senales = new List<Renderer>();
        public Color ColorDeSenal = Color.white;
        public Material Piel, Ropa, Oscuro, Hueso_;

        public Transform Cadera, Columna, Pecho, Cuello, Cabeza;
        protected readonly List<Transform> huesos = new List<Transform>();
        protected readonly List<Transform> apoyos = new List<Transform>();
        public IReadOnlyList<Transform> Huesos => huesos;
        public IReadOnlyList<Transform> Apoyos => apoyos;

        static readonly string[] clips = { Vida.Clips.Quieto, Vida.Clips.Caminar, Vida.Clips.Correr, Vida.Clips.Atacar, Vida.Clips.Dano, Vida.Clips.Morir };
        string[] todos;
        public IReadOnlyList<string> Clips => todos ??= new List<string>(clips) { Ficha.ClipPropio }.ToArray();

        Vector3[] reposoP, reposoS, mezclaP;
        Quaternion[] reposoR, mezclaR;
        readonly List<Transform> todo = new List<Transform>();

        protected void Iniciar(FichaZombi ficha, Transform padre)
        {
            Ficha = ficha; Alto = ficha.Alto;
            Raiz = KitDeEnemigo.Nodo(padre, "Cuerpo", Vector3.zero);
        }

        // Hueso: lo posa la animacion y se cuenta al medirla.
        public Transform Hueso(Transform padre, string nombre, Vector3 pos, Vector3? rot = null)
        {
            var t = KitDeEnemigo.Nodo(padre, nombre, pos, rot);
            huesos.Add(t);
            return t;
        }

        public Material Color_(string clave, Color c, float suavidad = 0.25f) => KitDeEnemigo.Material("plaga_" + clave, c, suavidad);
        public Material Brillo(Color c) => KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(c), c * 0.55f, 0.7f, 0f, c * 1.4f);

        public MeshRenderer Pieza(Transform hueso, Mesh malla, Material mat, Vector3 pos, Vector3? rot = null, Vector3? escala = null) =>
            KitDeEnemigo.Pieza(hueso, "p", malla, mat, pos, rot, escala);

        // Pieza que se enciende durante el aviso del ataque.
        public MeshRenderer Senal(Transform hueso, Mesh malla, Color color, Vector3 pos, Vector3? rot = null, Vector3? escala = null)
        {
            var r = Pieza(hueso, malla, Brillo(color), pos, rot, escala);
            Senales.Add(r); ColorDeSenal = color;
            return r;
        }

        public static Mesh Esfera(float r) => MallaProcedural.Capsula(r, r * 2f, 8, 2);
        public static Mesh Cono(float rBase, float rTope, float alto, int lados = 6) => MallaProcedural.TroncoDeCono(rBase, rTope, alto, lados);
        public static Mesh Caja(float x, float y, float z) => MallaProcedural.Caja(new Vector3(x, y, z), Mathf.Min(x, Mathf.Min(y, z)) * 0.18f);
        public static Mesh Aro(float radio, float grosor) => MallaProcedural.Anillo(radio, grosor, 12);

        // La fabrica la llama cuando la familia termino de colgar sus piezas.
        public void Cerrar()
        {
            todo.Clear();
            todo.AddRange(Raiz.GetComponentsInChildren<Transform>(true));
            int n = todo.Count;
            reposoP = new Vector3[n]; reposoS = new Vector3[n]; reposoR = new Quaternion[n]; mezclaP = new Vector3[n]; mezclaR = new Quaternion[n];
            for (int i = 0; i < n; i++) { reposoP[i] = todo[i].localPosition; reposoR[i] = todo[i].localRotation; reposoS[i] = todo[i].localScale; }
            Posar(Vida.Clips.Quieto, 0f, 0f);
        }

        void Reponer()
        {
            for (int i = 0; i < todo.Count; i++) { var t = todo[i]; t.localPosition = reposoP[i]; t.localRotation = reposoR[i]; t.localScale = reposoS[i]; }
        }

        public float Duracion(string clip) =>
            clip == Vida.Clips.Atacar ? Aviso + SegundosDeGolpe + SegundosDeRecuperacion : clip == Vida.Clips.Morir ? SegundosDeMuerte :
            clip == Vida.Clips.Dano ? SegundosDeDano : clip == Ficha.ClipPropio ? DuracionPropia : 0f;

        public void Posar(string clip, float t, float metros)
        {
            Reponer();
            float brillo = 0.5f;
            if (clip == Vida.Clips.Caminar) Marcha(metros, t, 0f);
            else if (clip == Vida.Clips.Correr) Marcha(metros, t, 1f);
            else if (clip == Vida.Clips.Atacar)
            {
                Parado(t);
                float carga = Suave(Mathf.Clamp01(t / Mathf.Max(0.05f, Aviso)));
                float golpe = Mathf.Clamp01((t - Aviso) / SegundosDeGolpe);
                float vuelta = Mathf.Clamp01((t - Aviso - SegundosDeGolpe) / SegundosDeRecuperacion);
                Golpe(carga * (1f - golpe), golpe * (1f - Suave(vuelta)), t);
                brillo = t <= Aviso + SegundosDeGolpe ? 0.6f + 3f * carga * (0.7f + 0.3f * Mathf.Sin(t * 22f)) : 0.5f;
            }
            else if (clip == Vida.Clips.Dano) { Parado(t); Sacudon(Mathf.Exp(-6f * t) * Mathf.Sin(20f * t) + Mathf.Exp(-10f * t) * 0.4f); }
            else if (clip == Vida.Clips.Morir) { Parado(0f); float k = Mathf.Clamp01(t / SegundosDeMuerte); Caida(k * k); brillo = 0.5f * (1f - k); }
            else { Parado(t); if (clip == Ficha.ClipPropio) ClipPropioFn?.Invoke(this, t); }
            for (int i = 0; i < Extras.Count; i++) Extras[i](this, clip, t, metros);
            for (int i = 0; i < Senales.Count; i++) KitDeEnemigo.Iluminar(Senales[i], ColorDeSenal, brillo);
        }

        public void Mezclar(string clip, float t, float metros, float peso)
        {
            if (peso >= 1f) { Posar(clip, t, metros); return; }
            for (int i = 0; i < todo.Count; i++) { mezclaP[i] = todo[i].localPosition; mezclaR[i] = todo[i].localRotation; }
            Posar(clip, t, metros);
            for (int i = 0; i < todo.Count; i++)
            {
                todo[i].localPosition = Vector3.Lerp(mezclaP[i], todo[i].localPosition, peso);
                todo[i].localRotation = Quaternion.Slerp(mezclaR[i], todo[i].localRotation, peso);
            }
        }

        public static float Suave(float k) => k * k * (3f - 2f * k);
        public static void Girar(Transform t, float x, float y = 0f, float z = 0f) { if (t != null) t.localRotation *= Quaternion.Euler(x, y, z); }

        protected abstract void Parado(float t);
        protected abstract void Marcha(float metros, float t, float carrera);
        protected abstract void Golpe(float carga, float golpe, float t);
        protected abstract void Sacudon(float s);
        protected abstract void Caida(float k);
    }
}
