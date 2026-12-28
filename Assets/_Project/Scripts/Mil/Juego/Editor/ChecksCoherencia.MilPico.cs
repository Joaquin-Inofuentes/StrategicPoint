using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using SP.Mil.Fx.Controlador;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Mil.Juego;
using SP.Vfx;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // El primer efecto del catalogo no puede trabar el juego: con la precarga hecha, el peor cuadro de la primera vez de cada
    // efecto enganchado no supera en mas de 80 ms al mismo efecto sin catalogo (sin precarga eran unos 260 ms de mas).
    public static partial class ChecksCoherencia
    {
        const double PicoDeMasMaximo = 80.0;

        static double PeorPrimerEfecto(bool conCatalogo, out string cual)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnganchesMil.Activar(conCatalogo);
            var unidad = new GameObject("unidad").transform;
            var reloj = new Stopwatch();
            double peor = 0; cual = "";
            _ = VfxNucleo.Actual;
            foreach (var clave in EnganchesMil.Tabla.Keys)
            {
                var partes = clave.Split(':');
                reloj.Restart();
                if (partes[0] == "impacto") SP.Vfx.Vfx.Impacto((SuperficieVfx)Enum.Parse(typeof(SuperficieVfx), partes[1]), Vector3.zero, Vector3.up);
                else if (partes[0] == "explosion") SP.Vfx.Vfx.Explosion((ExplosionVfx)Enum.Parse(typeof(ExplosionVfx), partes[1]), Vector3.zero);
                else if (partes[0] == "habilidad") SP.Vfx.Vfx.Habilidad((HabilidadVfx)Enum.Parse(typeof(HabilidadVfx), partes[1]), Vector3.zero);
                else SP.Vfx.Vfx.Estado(unidad, (EstadoVfx)Enum.Parse(typeof(EstadoVfx), partes[1]), 1f);
                FxMil.Tick(1f / 60f);
                double ms = reloj.Elapsed.TotalMilliseconds;
                if (ms > peor) { peor = ms; cual = clave; }
            }
            FxMil.QuitarTodos();
            if (NucleoMil.Existe) UnityEngine.Object.DestroyImmediate(NucleoMil.Actual.gameObject);
            UnityEngine.Object.DestroyImmediate(VfxNucleo.Actual.gameObject);
            return peor;
        }

        [Coherencia("TOT-MILJ-PICO")]
        public static List<string> TotMilj_Pico() => ConPreferenciasMil(() =>
        {
            var f = new List<string>();
            var gancho = typeof(PrecargaMil).GetMethod("Arrancar", BindingFlags.NonPublic | BindingFlags.Static);
            if (gancho == null || gancho.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>() == null) f.Add("la precarga ya no corre al arrancar el juego");
            double sin = PeorPrimerEfecto(false, out _);
            // Como al arrancar el juego: catalogo sin leer, efectos encendidos y la precarga.
            CatalogoFx.Olvidar();
            FxMil.Reiniciar();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnganchesMil.Activar(true);
            var carga = Stopwatch.StartNew();
            PrecargaMil.Precargar();
            double msDeCarga = carga.Elapsed.TotalMilliseconds;
            if (typeof(CatalogoFx).GetField("actual", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null) == null)
                f.Add("la precarga no deja leido el catalogo de efectos");
            double con = PeorPrimerEfecto(true, out var cual);
            if (con - sin > PicoDeMasMaximo) f.Add($"el primer efecto del catalogo traba: {con:0} ms ({cual}) contra {sin:0} ms sin catalogo");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Debug.Log($"[Coherencia] TOT-MILJ-PICO peor primer efecto {con:0} ms ({cual}) contra {sin:0} ms sin catalogo; precarga {msDeCarga:0} ms");
            return f;
        });
    }
}
