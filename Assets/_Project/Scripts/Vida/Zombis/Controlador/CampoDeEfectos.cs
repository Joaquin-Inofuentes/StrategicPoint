using System;
using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    public enum Forma { Circulo, Cono, Linea, Anillo }
    public enum Aspecto { Nada, Charco, Nube, Fuego, Onda, Bloques, Hilos }

    // Un area que la plaga deja en el mundo. Empieza a actuar tras 'Demora' (aviso) y dura 'Vida' segundos (0 = un instante).
    public sealed class Zona
    {
        public Forma Forma = Forma.Circulo;
        public Aspecto Aspecto = Aspecto.Charco;
        public Vector3 Pos, Dir = Vector3.forward, Velocidad;
        public float Radio = 3f, Ancho = 1f, Angulo = 60f;    // Linea: Radio = largo, Ancho; Cono: Angulo total; Anillo: Ancho = grosor
        public float Demora, Vida, DanoPorSegundo, EstadoSegundos = 1f, EstadoMag = 1f;
        public int Dano;                                       // una sola vez por victima
        public EstadoV? Estado, Estado2;
        public float Empuje;                                   // m/s: > 0 aparta del centro, < 0 atrae
        public bool AEnemigos;                                 // tambien lastima a la horda
        public bool TapaVision, SoloAgachado;
        public float ApagaAlSalir;                             // si > 0 el estado dura esto al salir (si no, EstadoSegundos)
        public Color Color = Color.green;
        public int Autor;
        public Transform Sigue;                                // se mueve con el zombi
        public Action<Zona, float, IReadOnlyList<SupervivienteZombi>> AlPasar;
        public Action<Zona, SupervivienteZombi> AlAlcanzar;    // primera vez que toca a cada victima
        public Action<Zona> AlTerminar;

        public float Reloj { get; internal set; }
        public int Id;                                          // para copiarla al cliente en red
        public bool Activa => Reloj >= Demora;
        internal float Tic, Resto;
        internal readonly HashSet<SupervivienteZombi> Alcanzados = new HashSet<SupervivienteZombi>();
        internal readonly HashSet<Infectado> Infectados = new HashSet<Infectado>();
        public GameObject Dibujo;
        public bool Terminada;

        // Radio interior/exterior actual del anillo que se abre.
        public float RadioDeOnda => Vida <= 0f ? Radio : Radio * Mathf.Clamp01((Reloj - Demora) / Vida);

        public bool Contiene(Vector3 p)
        {
            Vector3 d = p - Pos; d.y = 0f;
            float m = d.magnitude;
            switch (Forma)
            {
                case Forma.Circulo: return m <= Radio;
                case Forma.Cono: return m <= Radio && (m < 0.3f || Vector3.Angle(Dir, d) <= Angulo * 0.5f);
                case Forma.Linea: { float a = Vector3.Dot(d, Dir), l = Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, Dir))); return a >= -0.3f && a <= Radio && l <= Ancho * 0.5f; }
                default: return Mathf.Abs(m - RadioDeOnda) <= Ancho * 0.5f;
            }
        }
    }

    // Proyectil propio: recto o en arco, con rebotes y guia opcional.
    public sealed class Tiro
    {
        public Vector3 Pos, Vel;
        public float Gravedad, Radio = 0.6f, Vida = 4f, Reloj, Guia;
        public int Rebotes, Autor;
        public GameObject Dibujo;
        public Action<Tiro, SupervivienteZombi> AlChocar;      // victima null = dio contra el piso o se le acabo el tiempo
        public Action<Tiro, float> AlPasar;
        public bool Terminado;
    }

    public static class CampoDeEfectos
    {
        public const int Tope = 48;
        static int ultimoId;
        public static readonly List<Zona> Zonas = new List<Zona>();
        public static readonly List<Tiro> Tiros = new List<Tiro>();
        public static float Piso = 0f;   // altura del piso de referencia para los tiros en arco

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Limpiar()
        {
            foreach (var z in Zonas) Destruir(z.Dibujo);
            foreach (var t in Tiros) Destruir(t.Dibujo);
            Zonas.Clear(); Tiros.Clear();
            ultimoId = 0;   // misma semilla, mismos bytes en red
            ObjetoPlaga.LimpiarTodos();
        }

        public static void Destruir(GameObject go)
        {
            if (go == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(go); else UnityEngine.Object.DestroyImmediate(go);
        }

        public static Zona Agregar(Zona z)
        {
            if (Zonas.Count >= Tope) { Destruir(Zonas[0].Dibujo); Zonas.RemoveAt(0); }
            z.Dir.y = 0f; z.Dir = z.Dir.sqrMagnitude > 0.001f ? z.Dir.normalized : Vector3.forward;
            z.Dibujo = DibujoDeZona.Armar(z);
            z.Id = ++ultimoId;
            Zonas.Add(z);
            return z;
        }

        public static Tiro Lanzar(Tiro t, Mesh malla, Color color, float escala = 1f)
        {
            var go = t.Dibujo = new GameObject("TiroPlaga");
            go.transform.position = t.Pos; go.transform.localScale = Vector3.one * escala;
            if (malla != null) KitDeEnemigo.Pieza(go.transform, "p", malla, KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(color), color * 0.55f, 0.7f, 0f, color * 1.4f), Vector3.zero);
            Tiros.Add(t);
            return t;
        }

        // Velocidad inicial para llegar de 'desde' a 'hasta' en 'segundos' con 'gravedad'.
        public static Vector3 Arco(Vector3 desde, Vector3 hasta, float segundos, float gravedad) =>
            (hasta - desde) / segundos + Vector3.up * (0.5f * gravedad * segundos);

        // Hay humo (o algo que tapa) entre los dos puntos?
        public static bool Despejado(Vector3 a, Vector3 b)
        {
            for (int i = 0; i < Zonas.Count; i++)
            {
                var z = Zonas[i];
                if (!z.TapaVision || !z.Activa) continue;
                Vector3 ab = b - a; ab.y = 0f;
                Vector3 ac = z.Pos - a; ac.y = 0f;
                float m2 = ab.sqrMagnitude;
                float k = m2 > 0.0001f ? Mathf.Clamp01(Vector3.Dot(ac, ab) / m2) : 0f;
                if ((ac - ab * k).magnitude <= z.Radio * 0.8f) return false;
            }
            return true;
        }

        public static void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            EstadosDeVictima.Paso(dt);
            ObjetoPlaga.PasoTodos(dt, objetivos);
            for (int i = Tiros.Count - 1; i >= 0; i--)
            {
                if (i >= Tiros.Count) continue;
                PasoTiro(Tiros[i], dt, objetivos);
                if (i < Tiros.Count && Tiros[i].Terminado) { Destruir(Tiros[i].Dibujo); Tiros.RemoveAt(i); }
            }
            for (int i = Zonas.Count - 1; i >= 0; i--)
            {
                if (i >= Zonas.Count) continue;
                var z = Zonas[i];
                PasoZona(z, dt, objetivos);
                bool fin = z.Terminada || z.Reloj >= z.Demora + z.Vida;
                if (!fin) continue;
                z.Terminada = true;
                z.AlTerminar?.Invoke(z);
                Destruir(z.Dibujo);
                Zonas.Remove(z);
            }
        }

        static void PasoTiro(Tiro t, float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            t.Reloj += dt;
            t.AlPasar?.Invoke(t, dt);
            if (t.Guia > 0f)
            {
                SupervivienteZombi cerca = null; float md = float.MaxValue;
                for (int i = 0; i < objetivos.Count; i++) { var o = objetivos[i]; if (o == null || !o.EnPie) continue; float d = (o.transform.position - t.Pos).sqrMagnitude; if (d < md) { md = d; cerca = o; } }
                if (cerca != null) t.Vel = Vector3.RotateTowards(t.Vel, (cerca.transform.position - t.Pos).normalized * t.Vel.magnitude, t.Guia * dt, 0f);
            }
            t.Vel.y -= t.Gravedad * dt;
            var sig = t.Pos + t.Vel * dt;
            if (t.Gravedad == 0f && !Vision.Libre(t.Pos, sig)) { t.Terminado = true; t.AlChocar?.Invoke(t, null); return; }
            t.Pos = sig;
            for (int i = 0; i < objetivos.Count; i++)
            {
                var o = objetivos[i];
                if (o == null || !o.EnPie || Vector3.Distance(sig, o.transform.position) > t.Radio) continue;
                t.Terminado = true; t.AlChocar?.Invoke(t, o); return;
            }
            if (sig.y <= Piso + 0.1f && t.Vel.y < 0f)
            {
                if (t.Rebotes > 0) { t.Rebotes--; t.Pos.y = Piso + 0.11f; t.Vel = new Vector3(t.Vel.x * 0.7f, -t.Vel.y * 0.55f, t.Vel.z * 0.7f); }
                else { t.Pos.y = Piso; t.Terminado = true; t.AlChocar?.Invoke(t, null); return; }
            }
            if (t.Reloj >= t.Vida) { t.Terminado = true; t.AlChocar?.Invoke(t, null); return; }
            if (t.Dibujo != null) { t.Dibujo.transform.position = t.Pos; t.Dibujo.transform.rotation = Quaternion.LookRotation(t.Vel.sqrMagnitude > 0.01f ? t.Vel : Vector3.forward); }
        }

        static void PasoZona(Zona z, float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            z.Reloj += dt;
            if (z.Sigue != null) { z.Pos = z.Sigue.position; if (z.Forma != Forma.Circulo && z.Forma != Forma.Anillo) { var f = z.Sigue.forward; f.y = 0f; z.Dir = f.normalized; } }
            z.Pos += z.Velocidad * dt;
            DibujoDeZona.Animar(z);
            if (!z.Activa) return;
            z.AlPasar?.Invoke(z, dt, objetivos);
            z.Tic += dt;
            bool tic = z.Tic >= 0.25f;
            int porTic = 0;
            if (tic)
            {
                z.Resto += z.DanoPorSegundo * z.Tic; z.Tic = 0f;
                porTic = (int)z.Resto; z.Resto -= porTic;
            }
            for (int i = 0; i < objetivos.Count; i++)
            {
                var o = objetivos[i];
                if (o == null || !o.Salud.IsAlive || !z.Contiene(o.transform.position)) continue;
                bool primera = z.Alcanzados.Add(o);
                if (primera)
                {
                    if (z.Dano > 0) EstadosDeVictima.Danar(o, z.Dano, z.Autor);
                    z.AlAlcanzar?.Invoke(z, o);
                }
                if (porTic > 0) EstadosDeVictima.Danar(o, porTic, z.Autor);
                if (z.Estado.HasValue && (primera || tic)) EstadosDeVictima.Aplicar(o, z.Estado.Value, z.ApagaAlSalir > 0f ? z.ApagaAlSalir : z.EstadoSegundos, z.EstadoMag, z.Autor, z.Pos);
                if (z.Estado2.HasValue && primera) EstadosDeVictima.Aplicar(o, z.Estado2.Value, z.EstadoSegundos, z.EstadoMag, z.Autor, z.Pos);
                if (z.Empuje != 0f)
                {
                    Vector3 d = o.transform.position - z.Pos; d.y = 0f;
                    if (d.sqrMagnitude > 0.04f) o.Arrastrar(d.normalized * (z.Empuje * dt));
                }
            }
            if (!z.AEnemigos) return;
            var vivos = Infectado.Vivos;
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                if (i >= vivos.Count) continue;
                var v = vivos[i];
                if (v.Id == z.Autor || !v.Salud.IsAlive || !z.Contiene(v.transform.position)) continue;
                if (z.Dano > 0 && z.Infectados.Add(v)) v.Salud.TakeDamage(z.Dano * 2, z.Autor);
                if (porTic > 0) v.Salud.TakeDamage(porTic * 2, z.Autor);
            }
        }
    }
}
