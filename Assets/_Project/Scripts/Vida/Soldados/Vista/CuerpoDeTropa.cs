using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;

namespace SP.Vida.Tropa
{
    // ICuerpoVida sobre el rig humano del soldado anfitrion. Los clips base salen del Animator (AC_Soldado) y encima va la
    // capa de la tropa (porte, ataque, dano, animacion propia).
    public sealed class CuerpoDeTropa : ICuerpoVida
    {
        public readonly FichaDeSoldado Ficha;
        public readonly RigHumano Rig;
        public readonly FamiliaDeVista Familia;
        public readonly Equipo Equipo;
        public Vector3 Rumbo = Vector3.forward;     // hacia donde se desplaza, en el espacio del soldado
        public float FaseViva { get; private set; } = -1f;
        public float CarreraViva { get; private set; }     // 0 = caminar, 1 = correr; cambia de a poco

        static float Carrera(float v) => Mathf.Clamp01((v - 1.8f) / 2.7f);
        static float Ciclo(float carrera) => Mathf.Lerp(0.95f, 3.3f, carrera);

        // Lo llama el controlador en cada paso de simulacion con lo que se desplazo de verdad.
        public void Avanzar(float metrosDelPaso, float velocidad, Vector3 rumboLocal, float dt)
        {
            CarreraViva = Mathf.MoveTowards(CarreraViva, Carrera(velocidad), 2f * dt);
            FaseViva = Mathf.Repeat(Mathf.Max(0f, FaseViva) + metrosDelPaso / Ciclo(CarreraViva), 1f);
            if (metrosDelPaso > 0.001f)
            {
                // Se gira en el plano: invertir la marcha no puede pasar por arriba.
                float a = Mathf.MoveTowardsAngle(Mathf.Atan2(Rumbo.x, Rumbo.z) * Mathf.Rad2Deg, Mathf.Atan2(rumboLocal.x, rumboLocal.z) * Mathf.Rad2Deg, 180f * dt) * Mathf.Deg2Rad;
                Rumbo = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            }
        }

        static readonly Dictionary<string, FamiliaDeVista> familias = new Dictionary<string, FamiliaDeVista>(StringComparer.Ordinal);
        readonly List<string> clips = new List<string>(SP.Vida.Clips.Base);

        public static FamiliaDeVista FamiliaDe(string nombre)
        {
            if (familias.Count == 0)
                foreach (var t in typeof(FamiliaDeVista).Assembly.GetTypes())
                {
                    if (t.IsAbstract || !typeof(FamiliaDeVista).IsAssignableFrom(t)) continue;
                    var a = (FamiliaVidaAttribute)Attribute.GetCustomAttribute(t, typeof(FamiliaVidaAttribute));
                    if (a != null) familias[a.Nombre] = (FamiliaDeVista)Activator.CreateInstance(t);
                }
            return familias.TryGetValue(nombre, out var f) ? f : null;
        }

        // El soldado tiene que estar parado en su sitio (pose de referencia) al armar el cuerpo.
        public CuerpoDeTropa(FichaDeSoldado ficha, Transform raiz, Animator anim)
        {
            Ficha = ficha;
            Rig = new RigHumano(raiz, anim);
            Familia = FamiliaDe(ficha.Familia);
            if (!Rig.Valido) throw new InvalidOperationException(ficha.Id + ": el anfitrion no tiene rig humano");
            if (Familia == null) throw new InvalidOperationException(ficha.Id + ": no hay vista para la familia " + ficha.Familia);
            PonerDeReferencia(anim);
            Rig.Proporcionar(ficha);
            Rig.FijarMunecas();
            Equipo = new Equipo(Rig, ficha.Id);
            Familia.Equipar(ficha, Equipo);
            Equipo.Cerrar();
            clips.Add(ficha.ClipPropio);
        }

        static void PonerDeReferencia(Animator anim)
        {
            if (anim.runtimeAnimatorController == null) return;
            anim.Rebind();
            anim.SetFloat("Velocidad", 0f);
            anim.Play("DePie", 0, 0f);
            anim.Update(0f);
        }

        public Transform Raiz => Rig.Raiz;
        public IReadOnlyList<Transform> Huesos => Rig.Huesos;
        public IReadOnlyList<Transform> Apoyos => Rig.Apoyos;
        public float Alto => Rig.Alto;
        public float Radio => 0.35f;
        public IReadOnlyList<string> Clips => clips;

        public float Duracion(string clip)
        {
            if (clip == SP.Vida.Clips.Atacar) return Familia.DuracionAtaque(Ficha);
            if (clip == SP.Vida.Clips.Dano) return 0.5f;
            if (clip == SP.Vida.Clips.Morir) return 2.4f;
            if (clip == Ficha.ClipPropio) return Familia.DuracionPropio(Ficha);
            return 0f;
        }

        // Pose pura para pruebas y desfiles (fuera de Play o con el soldado sin cerebro).
        public void Posar(string clip, float t, float metros)
        {
            var anim = Rig.Anim;
            if (anim.runtimeAnimatorController != null)
            {
                string estado = "DePie"; float fase = Mathf.Repeat(t / 3f, 1f), velocidad = 0f;
                if (clip == SP.Vida.Clips.Caminar) { velocidad = 0.45f; fase = Mathf.Repeat(metros / 1.5f, 1f); }
                else if (clip == SP.Vida.Clips.Correr) { velocidad = 1f; fase = Mathf.Repeat(metros / 3f, 1f); }
                else if (clip == SP.Vida.Clips.Morir) { estado = "Muerte_" + (Ficha.Semilla % 6); fase = Mathf.Clamp01(t / Duracion(clip)); }
                anim.SetFloat("Velocidad", velocidad);
                anim.SetFloat("Adelante", velocidad > 0f ? 1f : 0f);
                anim.SetFloat("Lateral", 0f);
                anim.Play(estado, 0, fase);
                anim.Update(0f);
            }
            Mezclar(clip, t, metros, 1f);
        }

        // La capa de la tropa sobre la pose actual del Animator.
        public void Mezclar(string clip, float t, float metros, float peso)
        {
            var p = default(PoseSoldado);
            Componer(clip, t, metros, ref p);
            Equipo.Mostrar(peso > 0.5f ? p.mostrar : 0u);
            Rig.Aplicar(p, peso);
        }

        public void Componer(string clip, float t, float metros, ref PoseSoldado p)
        {
            float encorvado = (Ficha.P(Prop.Encorvado) - CuerpoBase.Valor(Prop.Encorvado)) * 250f;
            if (clip == SP.Vida.Clips.Morir) return;
            p.torsoX += encorvado;
            if (clip == SP.Vida.Clips.Atacar) Familia.Atacar(Ficha, t, ref p);
            else if (clip == Ficha.ClipPropio) Familia.Propio(Ficha, t, ref p);
            else
            {
                Familia.Porte(Ficha, t, metros, ref p);
                if (clip == SP.Vida.Clips.Caminar || clip == SP.Vida.Clips.Correr)
                {
                    // En juego la zancada cambia con la velocidad y la fase se acumula: pasar de caminar a correr no pega un salto.
                    bool vivo = FaseViva >= 0f;
                    float k = vivo ? CarreraViva : clip == SP.Vida.Clips.Correr ? 1f : 0f;
                    float ciclo = Ciclo(k);
                    Pisar(ref p, vivo ? FaseViva : Mathf.Repeat(metros / ciclo, 1f), ciclo, Mathf.Lerp(0.6f, 0.22f, k), Mathf.Lerp(0.07f, 0.11f, k));
                }
                if (clip == SP.Vida.Clips.Dano)
                {
                    // Resorte amortiguado: sacudon del torso y la cabeza que vuelve solo.
                    float r = Mathf.Exp(-7f * t) * Mathf.Sin(t * 22f);
                    p.torsoX -= 28f * r; p.torsoZ += 14f * r; p.cabezaX -= 16f * r;
                }
            }
        }

        // Marcha por metros recorridos: el pie apoyado retrocede exactamente lo que avanza el cuerpo (no patina) y el otro
        // vuela hacia adelante. ciclo = metros por dos pasos; apoyo = fraccion del ciclo en el suelo.
        void Pisar(ref PoseSoldado p, float fase, float ciclo, float apoyo, float alzada)
        {
            float h = Rig.Alto;
            var rumbo = Rumbo.sqrMagnitude > 0.01f ? Rumbo.normalized : Vector3.forward;
            p.caida += 0.045f;
            Pie(ref p.pieD, fase, 0.065f, rumbo, ciclo, apoyo, alzada, h);
            Pie(ref p.pieI, Mathf.Repeat(fase + 0.5f, 1f), -0.065f, rumbo, ciclo, apoyo, alzada, h);
        }

        static void Pie(ref PoseSoldado.Pie pie, float f, float x, Vector3 rumbo, float ciclo, float apoyo, float alzada, float h)
        {
            float medio = ciclo * apoyo * 0.5f, z, y = 0f;
            if (f < apoyo) z = medio - f * ciclo;
            else
            {
                float s = (f - apoyo) / (1f - apoyo);
                // Hermite: al despegar y al apoyar el pie queda quieto respecto del mundo (pendiente = -avance del cuerpo).
                float m = -ciclo * (1f - apoyo), s2 = s * s, s3 = s2 * s;
                z = (2f * s3 - 3f * s2 + 1f) * -medio + (s3 - 2f * s2 + s) * m + (-2f * s3 + 3f * s2) * medio + (s3 - s2) * m;
                // Despega y apoya rapido: con exponente alto el pie en vuelo iba casi a ras mientras todavia avanzaba (parecia patinar).
                y = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(s * Mathf.PI)), 0.5f) * alzada;
            }
            var p = new Vector3(x * h, y, 0f) + rumbo * z;
            pie.Poner(p.x / h, p.y / h, p.z / h);
        }

        // El modelo del arma del juego cuelga de "WeaponVisual" (con hijos): si el tipo lleva la suya, se apaga entero.
        readonly List<Renderer> armaDelJuego = new List<Renderer>(8);
        public void OcultarArmaDelJuego()
        {
            if (!Equipo.OcultaArmaDelJuego) return;
            if (armaDelJuego.Count == 0 || armaDelJuego[0] == null)
            {
                armaDelJuego.Clear();
                foreach (var t in Raiz.GetComponentsInChildren<Transform>(true))
                    if (t.name == "WeaponVisual") armaDelJuego.AddRange(t.GetComponentsInChildren<Renderer>(true));
            }
            for (int i = 0; i < armaDelJuego.Count; i++) if (armaDelJuego[i] != null) armaDelJuego[i].enabled = false;
        }

        public void Destruir() => Equipo.Destruir();
    }
}
