// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Qué efectos se instalan en cada escena principal de StrategicPoint (anexo B SP, 7) y con qué nombres de asset
    /// (instalador y prefab de vista) los busca la herramienta del editor que arma los perfiles de escena.
    /// <list type="bullet">
    /// <item><c>SC_Operacion</c>: todo lo encendido en el juego (<see cref="LevelEffectRow.OnInGame"/>).</item>
    /// <item><c>SC_Gameplay</c> (Nivel 1, "Aldea", prioridad 1): la capa genérica, sin lo que es sólo del bosque
    /// (SH-TR-01, EX-02).</item>
    /// <item><c>SC_Tutorial</c>: impactos, explosiones y outline de Fase 1, y los logros cuyas semillas nombran
    /// <c>SC_Tutorial</c> en <c>game.levels</c> (LG-01..LG-05 y LG-07; los de objetivo, misión, medalla y victoria no:
    /// el tutorial no tiene fases de operación).</item>
    /// <item>Menús, carga y pruebas: nada.</item>
    /// </list>
    /// Para los logros, la fuente es la semilla de cada uno (<c>game.levels</c>, dueños WP-20..WP-24); una prueba compara.
    /// </summary>
    public static class ScenePlan
    {
        public const string OperacionScene = "SC_Operacion";
        public const string GameplayScene = "SC_Gameplay";
        public const string TutorialScene = "SC_Tutorial";

        private static readonly HashSet<string> TutorialCodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "EX-03", "PS-04", "PS-01", "PP-01", "SH-EL-01", "LG-01", "LG-02", "LG-03", "LG-04", "LG-05", "LG-07",
        };

        private static readonly HashSet<string> NotInGameplay = new HashSet<string>(StringComparer.Ordinal)
        {
            "SH-TR-01", "EX-02",
        };

        /// <summary>
        /// Efectos que necesitan objetivos del nivel (vista dirigida instanciada por sector con sus objetivos). SH-EL-02 no
        /// tiene regla propia: comparte los objetivos de SH-OP-01 (<see cref="CompanionOf"/>).
        /// </summary>
        private static readonly HashSet<string> TargetedCodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "SH-OP-01", "SH-OP-03", "SH-TR-01", "SH-EL-02",
            // Sus objetivos los crea SpLevelDressing (parche de piso, paneles, paños y copia del caído).
            "SH-OP-02", "SH-OP-04", "SH-TR-02", "SH-EL-03",
        };

        /// <summary>
        /// Vista que se monta sobre los mismos objetivos que otra: las brasas (SH-EL-02, propiedad <c>_Calor</c>) van sobre
        /// lo que se degrada (SH-OP-01). Los barriles no: SH-OP-03 ya escribe su propio <c>_Calor</c> y dos vistas pisarían
        /// la misma propiedad del mismo renderer. null si no hay.
        /// </summary>
        public static string CompanionOf(string code)
        {
            return code == "SH-OP-01" ? "SH-EL-02" : null;
        }

        private static readonly Dictionary<string, string> Slugs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "SH-OP-01", "ShOp01_Degradacion" }, { "SH-OP-02", "ShOp02_TerrenoBosque" }, { "SH-OP-03", "ShOp03_Carbonizacion" },
            { "SH-OP-04", "ShOp04_SangreEscurrida" }, { "SH-TR-01", "ShTr01_VegetacionViento" }, { "SH-TR-02", "ShTr02_VidrioRoto" },
            { "SH-TR-03", "ShTr03_Llamas" }, { "SH-TR-04", "ShTr04_CharcoSangre" }, { "SH-EL-01", "ShEl01_Outline" },
            { "SH-EL-02", "ShEl02_Brasas" }, { "SH-EL-03", "ShEl03_Disolucion" }, { "SH-EL-04", "ShEl04_DistorsionCalor" },
            { "PP-01", "Pp01_ShockExplosion" }, { "PP-02", "Pp02_AtmosferaGuerra" }, { "PP-03", "Pp03_VinetaDano" },
            { "PS-01", "Ps01_ExplosionBombardeo" }, { "PS-02", "Ps02_Escombros" }, { "PS-03", "Ps03_FuegoChispas" },
            { "PS-04", "Ps04_SalpicaduraSangre" }, { "EC-01", "Ec01_BombardeoAereo" }, { "EC-02", "Ec02_GranadaIncendiaria" },
            { "EC-03", "Ec03_DestruccionEtapas" }, { "EC-04", "Ec04_MuerteSoldado" }, { "EX-01", "Ex01_HumoBengala" },
            { "EX-02", "Ex02_PropagacionFuego" }, { "EX-03", "Ex03_ImpactosBala" }, { "EX-04", "Ex04_Trazadoras" },
            { "EX-05", "Ex05_Crateres" }, { "EX-06", "Ex06_Clima" }, { "LG-01", "Lg01_MarcadorImpacto" },
            { "LG-02", "Lg02_DestelloCabeza" }, { "LG-03", "Lg03_BajaConfirmada" }, { "LG-04", "Lg04_RachaBajas" },
            { "LG-05", "Lg05_Multibaja" }, { "LG-06", "Lg06_ObjetivoCumplido" }, { "LG-07", "Lg07_RecogerItem" },
            { "LG-08", "Lg08_MisionCumplida" }, { "LG-09", "Lg09_MedallaLogro" }, { "LG-10", "Lg10_Victoria" },
        };

        /// <summary>Clase de una escena principal por su nombre (<see cref="SceneKind.None"/> si no se integra).</summary>
        public static SceneKind KindOf(string sceneName)
        {
            switch (sceneName)
            {
                case OperacionScene: return SceneKind.Operacion;
                case GameplayScene: return SceneKind.Gameplay;
                case TutorialScene: return SceneKind.Tutorial;
                default: return SceneKind.None;
            }
        }

        /// <summary>true si el efecto de la fila se instala en esa clase de escena.</summary>
        public static bool Installs(SceneKind scene, in LevelEffectRow row)
        {
            if (!row.OnInGame)
            {
                return false;
            }

            switch (scene)
            {
                case SceneKind.Operacion: return true;
                case SceneKind.Gameplay: return !NotInGameplay.Contains(row.Code);
                case SceneKind.Tutorial: return TutorialCodes.Contains(row.Code);
                default: return false;
            }
        }

        /// <summary>Códigos que se instalan en esa clase de escena, en orden de número.</summary>
        public static List<string> CodesFor(SceneKind scene)
        {
            var codes = new List<string>(40);
            IReadOnlyList<LevelEffectRow> rows = LevelEffectTable.All;
            for (int i = 0; i < rows.Count; i++)
            {
                LevelEffectRow row = rows[i];
                if (Installs(scene, in row))
                {
                    codes.Add(row.Code);
                }
            }

            return codes;
        }

        /// <summary>true si el efecto necesita objetivos del nivel (se instancia una vista por sector con sus objetivos).</summary>
        public static bool IsTargeted(string code)
        {
            return code != null && TargetedCodes.Contains(code);
        }

        /// <summary>Nombre corto del efecto ("Ex03_ImpactosBala"); false si el código no existe.</summary>
        public static bool TrySlug(string code, out string slug)
        {
            if (code != null && Slugs.TryGetValue(code, out slug))
            {
                return true;
            }

            slug = null;
            return false;
        }

        /// <summary>Nombre del asset del instalador ("Ex03_ImpactosBalaInstaller"), o null.</summary>
        public static string InstallerAssetName(string code)
        {
            return TrySlug(code, out string slug) ? slug + "Installer" : null;
        }

        /// <summary>
        /// Nombres posibles del prefab de vista, en orden de preferencia ("VFXF_Lg01_MarcadorImpactoView" y después
        /// "Lg01_MarcadorImpactoView"; los de Fase 1 no llevan prefijo).
        /// </summary>
        public static string[] ViewPrefabNames(string code)
        {
            if (!TrySlug(code, out string slug))
            {
                return Array.Empty<string>();
            }

            return new[] { "VFXF_" + slug + "View", slug + "View" };
        }
    }
}
