using System;
using System.Collections.Generic;
using SP.Efectos;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-KIT-01..03 (P1.2). Cada metodo devuelve null si pasa o el motivo de la falla. El corredor de
    // ChecksCoherencia los encuentra por su atributo; no necesitan modo Play.
    public static class ChecksDeKit
    {
        const int Ciclos = 10000;

        // COH-KIT-01: 36 codigos unicos, con grupo, y cada fabrica crea el efecto de ese codigo.
        [Coherencia("COH-KIT-01")]
        public static string Kit01_Catalogo()
        {
            if (CatalogoDeCampo.Todas.Count != 36) return $"hay {CatalogoDeCampo.Todas.Count} fichas y deben ser 36";
            var codigos = new HashSet<string>();
            var tipos = new HashSet<Type>();
            for (int i = 0; i < CatalogoDeCampo.Todas.Count; i++)
            {
                var ficha = CatalogoDeCampo.Todas[i];
                if (ficha.Codigo != $"CB-{i + 1:00}" || !codigos.Add(ficha.Codigo)) return $"codigo repetido o fuera de orden: {ficha.Codigo}";
                if (!Enum.IsDefined(typeof(GrupoDeCampo), ficha.Grupo) || ficha.Biomas == BiomaDeCampo.Ninguno || string.IsNullOrEmpty(ficha.Nombre))
                    return $"{ficha.Codigo} sin nombre, grupo o bioma";
                var efecto = ficha.Crear();
                if (efecto.Codigo != ficha.Codigo || !tipos.Add(efecto.GetType())) return $"{ficha.Codigo} crea {efecto.GetType().Name}";
            }
            return null;
        }

        // COH-KIT-02: ni menu, ni carga, ni -vfxoff; y en una escena de juego un efecto apagado no crea nada.
        [Coherencia("COH-KIT-02")]
        public static string Kit02_Director()
        {
            var limpio = new[] { "juego" };
            var apagado = new[] { "juego", "-vfxoff" };
            if (DirectorDeEfectos.DebeExistir("SC_MainMenu", limpio) || DirectorDeEfectos.DebeExistir("SC_Loading", limpio)) return "existe en menu o carga";
            if (!DirectorDeEfectos.DebeExistir("SC_Operacion", limpio)) return "no existe en SC_Operacion";
            if (DirectorDeEfectos.DebeExistir("SC_Operacion", apagado)) return "existe con -vfxoff";
            if (DirectorDeEfectos.Actual != null) return "ya habia un director";

            DirectorDeEfectos director = null;
            try
            {
                AjustesDeCampo.LeerLinea(new[] { "-campooff", "CB-07,CB-12" });
                director = DirectorDeEfectos.Crear("SC_TestLevel");
                foreach (var efecto in director.Efectos)
                {
                    bool apagar = efecto.Codigo == "CB-07" || efecto.Codigo == "CB-12";
                    if (efecto.Activo == apagar) return $"{efecto.Codigo}: activo={efecto.Activo} con -campooff CB-07,CB-12";
                    if (apagar && efecto.Raiz != null) return $"{efecto.Codigo} apagado pero creo objetos";
                }
                AjustesDeCampo.FijarPanel(1 << (int)GrupoDeCampo.Combate, 1f);
                director.Tick(0.02f);
                if (DirectorDeEfectos.Efecto<CB19_Supresion>() != null) return "el grupo apagado en el panel sigue encendido";
                if (DirectorDeEfectos.Efecto<CB22_HumoTactico>() == null) return "el panel apago un grupo de mas";
                return null;
            }
            finally
            {
                if (director != null)
                {
                    director.Desarmar();
                    UnityEngine.Object.DestroyImmediate(director.gameObject);
                }
                AjustesDeCampo.Reiniciar();
            }
        }

        // COH-KIT-03: 10 000 ciclos en cada pool sin superar topes ni crecer la memoria administrada.
        [Coherencia("COH-KIT-03")]
        public static string Kit03_Pools()
        {
            var raiz = new GameObject("SP_PruebaDePools");
            SelloDeSuelo sellos = null;
            PoolDeEmisores emisores = null;
            try
            {
                var pool = new PoolDeCampo<object>(32, () => new object());
                var error = Ciclar("PoolDeCampo", i =>
                {
                    var x = pool.Pedir();
                    if (i % 3 == 0) pool.Devolver(x);
                }, () => pool.Creados <= 32 && pool.Activos <= 32);
                if (error != null) return error;

                sellos = new SelloDeSuelo(raiz.transform, 32);
                error = Ciclar("SelloDeSuelo", i =>
                {
                    sellos.Poner(Vector3.zero, Vector3.up, 1f, 1f, i, Color.white, 0.1f, 0.1f);
                    sellos.Tick(i % 7 == 0 ? 0.15f : 0.01f);
                }, () => sellos.Activos <= 32 && raiz.transform.childCount <= 32);
                if (error != null) return error;

                int antes = raiz.transform.childCount, abiertos = PresupuestoDeEfectos.EmisoresActivos;
                emisores = new PoolDeEmisores(raiz.transform, new RecetaDeParticulas { Maximo = 4 }, 8);
                error = Ciclar("PoolDeEmisores", i =>
                {
                    var ps = emisores.Lanzar(Vector3.zero, Quaternion.identity, 0.1f);
                    if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    emisores.Tick(0.03f);
                }, () => emisores.Activos <= 8 && raiz.transform.childCount - antes <= 8);
                if (error != null) return error;
                emisores.DevolverTodos();
                return PresupuestoDeEfectos.EmisoresActivos == abiertos ? null : "quedaron emisores contados como activos";
            }
            finally
            {
                sellos?.Dispose();
                emisores?.Dispose();
                UnityEngine.Object.DestroyImmediate(raiz);
            }
        }

        // La primera decima calienta el pool; despues la memoria no tiene que crecer.
        static string Ciclar(string nombre, Action<int> ciclo, Func<bool> dentroDelTope)
        {
            for (int i = 0; i < Ciclos / 10; i++) ciclo(i);
            long antes = GC.GetTotalMemory(true);
            for (int i = 0; i < Ciclos; i++)
            {
                ciclo(i);
                if (!dentroDelTope()) return nombre + " supero su tope en el ciclo " + i;
            }
            long crecio = GC.GetTotalMemory(true) - antes;
            return crecio <= 64 * 1024 ? null : $"{nombre} crecio {crecio} bytes";
        }
    }
}
