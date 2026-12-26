// VFXFinal · WP-28 · efectos de cursada (U-03)
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Cursada.Catalog
{
    /// <summary>
    /// Los efectos de cursada portados desde <c>DV_C4_Juego</c> (rama <c>origin/Joaco</c>, <c>Assets/E_VFX</c>). Los diez de
    /// la consigna (2 opacos, 2 transparentes, 2 interactivos, 2 postprocesos, 2 sistemas de partículas, ver el
    /// anexo A, 2.5) llevan <c>Primary = true</c>; el resto son extras portados por venir en las mismas carpetas.
    /// </summary>
    public static class CursadaCatalog
    {
        /// <summary>Raíz de los assets portados.</summary>
        public const string Root = "Assets/E_VFX/Cursada/";

        private const string Station = "Puesto nevado de cursada (CursadaWorld): inicio de Cuarteles-bosque y plaza de la Ciudad";

        private static readonly CursadaEffectInfo[] Entries =
        {
            new CursadaEffectInfo("CU-01", "Nieve compacta", CursadaEffectKind.OpaqueShader, true,
                new[] { "Shaders/Opacos/Nieve/Nieve compacta.shadergraph", "Shaders/Opacos/Nieve/VertexPosition.shadersubgraph", "Shaders/Opacos/Nieve/NIeveCompacta.mat" },
                Station + ": placa de nieve con desplazamiento de vértices"),
            new CursadaEffectInfo("CU-02", "Nieve sobre vehículos", CursadaEffectKind.OpaqueShader, true,
                new[] { "Shaders/Opacos/Nieve vehiculos/S_positionSnow.shadergraph", "Shaders/Opacos/Nieve vehiculos/Shader Graphs_S_positionSnow.mat" },
                Station + ": bloque con nieve según la orientación de la superficie"),
            new CursadaEffectInfo("CU-03", "Parabrisas con limpiaparabrisas", CursadaEffectKind.TransparentShader, true,
                new[] { "Shaders/Transparentes/Cristal/Parabrisas.shadergraph", "Shaders/Transparentes/Cristal/Shader Graphs_Parabrisas.mat" },
                Station + ": vidrio con nieve que el brazo (WiperPendulum) va despejando"),
            new CursadaEffectInfo("CU-04", "Luces del patrullero", CursadaEffectKind.TransparentShader, true,
                new[] { "Shaders/Transparentes/Bloomblur/Bloompatrullero.shadergraph", "Shaders/Transparentes/Bloomblur/Blur.shadersubgraph", "Shaders/Transparentes/Bloomblur/Bloom.mat" },
                Station + ": dos halos de luz sobre el bloque del vehículo"),
            new CursadaEffectInfo("CU-05", "Outline al apuntar", CursadaEffectKind.InteractiveShader, true,
                new[] { "Parcial 2/SI_Outline/VFX_P2_OutLine_Geometria.shadergraph", "Parcial 2/SI_Outline/VFX_PP_OutLine_Camera_PostProcesado.shadergraph", "Parcial 2/SI_Outline/VFX_OutLine_Geometria.mat", "Parcial 2/SI_Outline/VFX_OutLine_Camera_PostProcesado.mat" },
                Station + ": un cubo que se contornea cuando el jugador se acerca"),
            new CursadaEffectInfo("CU-06", "Huellas en la nieve", CursadaEffectKind.InteractiveShader, true,
                new[] { "Shaders/Opacos/Nieve/camino.vfx", "Shaders/Opacos/Nieve/Nieve compacta.shadergraph" },
                Station + ": la placa de nieve se hunde por donde camina el jugador"),
            new CursadaEffectInfo("CU-07", "Pixelado", CursadaEffectKind.PostProcess, true,
                new[] { "Postprocesos/PixelShader/PixelShader.shadergraph", "Postprocesos/PixelShader/Post_pixel.mat" },
                "Pantalla completa: al caer el jugador o perder la misión (CursadaPostDirector)"),
            new CursadaEffectInfo("CU-08", "Dither", CursadaEffectKind.PostProcess, true,
                new[] { "Postprocesos/dither/Dither.shadergraph", "Postprocesos/dither/Post_DitherEffect.mat", "Scripts/DitheMod.cs" },
                "Pantalla completa: pulso cuando el jugador recibe daño (CursadaPostDirector)"),
            new CursadaEffectInfo("CU-09", "Nevada", CursadaEffectKind.ParticleSystem, true,
                new[] { "Shaders/particulas/Nieve.shadergraph", "Shaders/particulas/Shader Graphs_Nieve.mat", "Shaders/particulas/nieve.png", "Shaders/particulas/copo de nieve.png" },
                Station + ": nevada sobre la placa de nieve"),
            new CursadaEffectInfo("CU-10", "Niebla de partículas", CursadaEffectKind.ParticleSystem, true,
                new[] { "Shaders/particulas/Neblina/P_Niebla.prefab", "Shaders/particulas/Neblina/dephfade.shadergraph", "Shaders/particulas/Neblina/shaderneblima.mat" },
                Station + ": banco de niebla con desvanecido por profundidad"),

            new CursadaEffectInfo("CX-01", "Niebla con desplazamiento (cúpula)", CursadaEffectKind.TransparentShader, false,
                new[] { "Shaders/Transparentes/Niebladesplazamiento/NIebla.shadergraph", "Shaders/Transparentes/Niebladesplazamiento/Exterior.mat", "Shaders/Transparentes/Niebladesplazamiento/Interior.mat", "Shaders/Transparentes/Niebladesplazamiento/Cupula.fbx" },
                Station + ": cúpula de niebla"),
            new CursadaEffectInfo("CX-02", "Agua", CursadaEffectKind.TransparentShader, false,
                new[] { "Shaders/shader clase 6/Water.shadergraph", "Shaders/shader clase 6/Agua.mat", "Shaders/shader clase 6/DepthFade.shadersubgraph" },
                Station + ": charco"),
            new CursadaEffectInfo("CX-03", "Tierra", CursadaEffectKind.OpaqueShader, false,
                new[] { "DhaderMaterial/Dirt.shadergraph", "DhaderMaterial/Dirt.mat" }, "Sólo importado"),
            new CursadaEffectInfo("CX-04", "Niebla de pantalla 1", CursadaEffectKind.PostProcess, false,
                new[] { "Postprocesos/MIst/Mist.shadergraph", "Postprocesos/MIst/Post_mist.mat" }, "Sólo importado (la pasada no se agrega al renderer)"),
            new CursadaEffectInfo("CX-05", "Niebla de pantalla 2", CursadaEffectKind.PostProcess, false,
                new[] { "Postprocesos/MIst2/Mist2.shadergraph", "Postprocesos/MIst2/Post_Mist2.mat" }, "Sólo importado (la pasada no se agrega al renderer)"),
            new CursadaEffectInfo("CX-06", "Sangre (VFX Graph)", CursadaEffectKind.ParticleSystem, false,
                new[] { "Parcial 2/F_Sangre/V2/VFX_Sangre.vfx", "Parcial 2/F_Sangre/V2/VFX_Sangre.shadergraph", "Parcial 2/F_Sangre/V2/VFX_Sangre.prefab" }, "Sólo importado (el juego usa PS-04)"),
            new CursadaEffectInfo("CX-07", "Fogonazo", CursadaEffectKind.ParticleSystem, false,
                new[] { "Parcial 2/F_Fogonazo/Fogonazo 1.mat", "Parcial 2/F_Fogonazo/Fogonazo.png" }, "Sólo importado"),
        };

        public static int Count => Entries.Length;

        public static int PrimaryCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Entries.Length; i++)
                {
                    if (Entries[i].Primary)
                    {
                        n++;
                    }
                }

                return n;
            }
        }

        public static CursadaEffectInfo At(int index)
        {
            return Entries[index];
        }

        public static IEnumerable<CursadaEffectInfo> All()
        {
            return Entries;
        }

        public static bool TryFind(string id, out CursadaEffectInfo info)
        {
            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i].Id == id)
                {
                    info = Entries[i];
                    return true;
                }
            }

            info = null;
            return false;
        }

        // Rutas que usa la herramienta del editor para llenar el binding.
        public const string PathSnowGround = Root + "Shaders/Opacos/Nieve/NIeveCompacta.mat";
        public const string PathSnowVehicle = Root + "Shaders/Opacos/Nieve vehiculos/Shader Graphs_S_positionSnow.mat";
        public const string PathWindshield = Root + "Shaders/Transparentes/Cristal/Shader Graphs_Parabrisas.mat";
        public const string PathPatrolLights = Root + "Shaders/Transparentes/Bloomblur/Bloom.mat";
        public const string PathFogOuter = Root + "Shaders/Transparentes/Niebladesplazamiento/Exterior.mat";
        public const string PathFogInner = Root + "Shaders/Transparentes/Niebladesplazamiento/Interior.mat";
        public const string PathFogDome = Root + "Shaders/Transparentes/Niebladesplazamiento/Cupula.fbx";
        public const string PathWater = Root + "Shaders/shader clase 6/Agua.mat";
        public const string PathOutlineGeometry = Root + "Parcial 2/SI_Outline/VFX_OutLine_Geometria.mat";
        public const string PathOutlinePost = Root + "Parcial 2/SI_Outline/VFX_OutLine_Camera_PostProcesado.mat";
        public const string PathTracksEffect = Root + "Shaders/Opacos/Nieve/camino.vfx";
        public const string PathSnowParticles = Root + "Shaders/particulas/Shader Graphs_Nieve.mat";
        public const string PathFogParticles = Root + "Shaders/particulas/Neblina/P_Niebla.prefab";
        public const string PathPixelateMaterial = Root + "Postprocesos/PixelShader/Post_pixel.mat";
        public const string PathDitherMaterial = Root + "Postprocesos/dither/Post_DitherEffect.mat";
    }
}
