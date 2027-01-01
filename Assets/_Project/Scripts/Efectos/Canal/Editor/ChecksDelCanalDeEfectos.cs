using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Mensajeria;
using SP.Presentation;

namespace SP.EditorTools
{
    // Pedir un efecto por el canal esta en el camino caliente (cada fogonazo, impacto y chispa).
    public static class ChecksDelCanalDeEfectos
    {
        [Coherencia("VFX-CANAL-SINMEMORIA pedir sprites, impactos, fogonazos y avisos por el canal de efectos no reserva memoria")]
        static List<string> VfxCanalSinMemoria()
        {
            var f = new List<string>();
            bool apagado = SP.Vfx.Vfx.Apagado;
            // Los efectos salen sin dibujar (Edit mode o Vfx apagado): lo que se mide es el canal.
            SP.Vfx.Vfx.Apagado = true;
            try
            {
                Medir(f, "sprite", () => Dibuja.Sprites.Lanzar("spark_01", Vector3.zero, Color.white, 0.4f, 0.1f, 0.2f, 0f, Vector3.up, 3f, 6));
                Medir(f, "impacto", () => Dibuja.Choque.Spawn(Vector3.zero, Color.white, 0.2f, 0.1f));
                Medir(f, "metralla", () => Dibuja.Choque.SpawnImpactoDeMetralla(Vector3.zero, Vector3.up));
                Medir(f, "fogonazo", () => Dibuja.Choque.SpawnMuzzleBlast(Vector3.zero, Vector3.forward, 1f, Color.red));
                Medir(f, "marca", () => Dibuja.Marca.Spawn(Vector3.zero, Color.white));
                Medir(f, "aviso", () => Dibuja.Zona.AvisoCircular(Vector3.zero, 2f, 1f, Color.red));
                Medir(f, "texto", () => Dibuja.Zona.Texto(Vector3.zero, "ALTO", Color.white));
            }
            finally
            {
                SP.Vfx.Vfx.Apagado = apagado;
                ImpactFx.RecycleAll();
            }
            return f;
        }

        static void Medir(List<string> f, string que, Action pedir)
        {
            // Calentamiento: llenar los pools reserva una sola vez.
            for (int i = 0; i < 300; i++) pedir();
            long antes = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 300; i++) pedir();
            long reservado = GC.GetAllocatedBytesForCurrentThread() - antes;
            Debug.Log($"[Efectos] 300 pedidos de {que}: {reservado} B");
            if (reservado > 0) f.Add($"300 pedidos de {que} reservaron {reservado} bytes");
            if (!Dibuja.FueAtendido) f.Add($"el pedido de {que} no llego al suscriptor");
        }
    }
}
