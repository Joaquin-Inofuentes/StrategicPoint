using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using SP.Combat;
using SP.Mensajeria;
using SP.Presentation;

namespace SP.EditorTools
{
    // Pedir un sonido por el canal esta en el camino mas caliente del juego (cada tiro, paso e impacto).
    public static class ChecksDelCanalDeAudio
    {
        [Coherencia("SON-CANAL-SINMEMORIA pedir disparo, paso e impacto por el canal de audio no reserva memoria")]
        static List<string> SonCanalSinMemoria()
        {
            var f = new List<string>();
            var previo = AudioDirector.Instance;
            var go = new GameObject("DirectorDePrueba");
            var director = go.AddComponent<AudioDirector>();
            try
            {
                // En Edit mode OnEnable no corre: sin esto no hay director y el pedido no llega al clip.
                Llamar(director, "OnEnable");
                if (AudioDirector.Instance != director) { f.Add("no se pudo poner el director de prueba"); return f; }
                Medir(f, "disparo", () => Suena.En(SfxKind.Shoot, Vector3.zero, 0.8f));
                Medir(f, "disparo de arma", () => Suena.ClipEn(GenericSfx.GetWeaponShot(WeaponKind.Rifle), Vector3.zero, 0.8f, 0.6f, PerfilEspacial.Disparo));
                Medir(f, "paso", () => Suena.En(SfxKind.FootstepConcrete, Vector3.zero, 0.5f));
                Medir(f, "impacto", () => Suena.En(SfxKind.ImpactMetal, Vector3.zero, 0.5f, 0.5f));
            }
            finally
            {
                Llamar(director, "OnDisable");
                UnityEngine.Object.DestroyImmediate(go);
                if (previo != null) Llamar(previo, "OnEnable");
            }
            return f;
        }

        static void Llamar(AudioDirector d, string metodo)
            => typeof(AudioDirector).GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(d, null);

        static void Medir(List<string> f, string que, Action pedir)
        {
            // Calentamiento: cargar y hornear todas las variantes reserva una sola vez.
            for (int i = 0; i < 300; i++) pedir();
            long antes = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 300; i++) pedir();
            long reservado = GC.GetAllocatedBytesForCurrentThread() - antes;
            Debug.Log($"[Sonido] 300 pedidos de {que}: {reservado} B");
            if (reservado > 0) f.Add($"300 pedidos de {que} reservaron {reservado} bytes");
        }
    }
}
