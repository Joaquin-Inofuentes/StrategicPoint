using SP.Mensajeria;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // A2 (auditoria): los sonidos que son lazos (lanzallamas, dron, mula) se relanzaban enteros cada medio segundo y un solo
    // enemigo ocupaba 8 voces. Ahora cada enemigo tiene UNA fuente en lazo que suena mientras la pidan, con fundido de 0,1 s,
    // y como mucho suenan TopePorTipo a la vez. Vive en el objeto del enemigo: se apaga o muere con el.
    public sealed class LazoDeSonido : MonoBehaviour
    {
        public const int TopePorTipo = 3;
        public const float Fundido = 0.1f, Gracia = 0.15f;

        static readonly Dictionary<Transform, LazoDeSonido> porDueno = new Dictionary<Transform, LazoDeSonido>();
        static readonly Dictionary<SfxKind, int> sonando = new Dictionary<SfxKind, int>();

        AudioSource fuente;
        SfxKind tipo;
        float volumen, hasta, peso;
        bool cuenta;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { porDueno.Clear(); sonando.Clear(); }

        public static int Sonando(SfxKind tipo) => sonando.TryGetValue(tipo, out var n) ? n : 0;

        // Llamar cada cuadro mientras deba oirse.
        public static void Mantener(Transform dueno, SfxKind tipo, float volumen)
        {
            if (!Application.isPlaying || dueno == null) return;
            if (!porDueno.TryGetValue(dueno, out var l) || l == null)
            {
                l = dueno.gameObject.AddComponent<LazoDeSonido>();
                porDueno[dueno] = l;
                l.tipo = tipo;
                l.fuente = dueno.gameObject.AddComponent<AudioSource>();
                l.fuente.playOnAwake = false;
                l.fuente.loop = true;
                l.fuente.spatialBlend = 1f;
                l.fuente.rolloffMode = AudioRolloffMode.Linear;
                l.fuente.minDistance = AudioDirector.MinDistance;
                l.fuente.maxDistance = AudioDirector.MaxDistance;
                l.fuente.dopplerLevel = 0f;
                l.fuente.priority = 96;
                l.fuente.clip = GenericSfx.Get(tipo);
            }
            l.volumen = volumen;
            l.hasta = Time.time + Gracia;
        }

        void Contar(bool si)
        {
            if (cuenta == si) return;
            cuenta = si;
            sonando[tipo] = Mathf.Max(0, Sonando(tipo) + (si ? 1 : -1));
        }

        void Update()
        {
            if (fuente == null) return;
            bool pedido = Time.time < hasta;
            if (pedido && !cuenta && Sonando(tipo) < TopePorTipo)
            {
                Contar(true);
                Suena.Arrancar(fuente);
            }
            peso = Mathf.MoveTowards(peso, pedido && cuenta ? 1f : 0f, Time.deltaTime / Fundido);
            fuente.volume = peso * volumen * AudioDirector.MargenDeSfx * AudioDirector.GainFor(SfxChannel.Sfx) * AudioDirector.RecorteDe(fuente.clip);
            if (!pedido && peso <= 0f && cuenta) { fuente.Stop(); Contar(false); }
        }

        void OnDisable()
        {
            if (fuente != null) fuente.Stop();
            peso = 0f;
            Contar(false);
        }
    }
}
