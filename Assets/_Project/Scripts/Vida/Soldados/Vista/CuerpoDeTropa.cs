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
                if (clip == SP.Vida.Clips.Dano)
                {
                    // Resorte amortiguado: sacudon del torso y la cabeza que vuelve solo.
                    float r = Mathf.Exp(-7f * t) * Mathf.Sin(t * 22f);
                    p.torsoX -= 28f * r; p.torsoZ += 14f * r; p.cabezaX -= 16f * r;
                }
            }
        }

        public void Destruir() => Equipo.Destruir();
    }
}
