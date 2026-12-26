// VFXFinal · WP-13 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Los modelos del ámbito del juego que el puente instala por código, antes que el perfil de la escena:
    /// <list type="bullet">
    /// <item>Los cinco de Fase 1 que se usan tal cual (anexo D SP, 5.2): <c>BallisticsModel</c> en modo
    /// <c>ExternalHits</c> (los impactos llegan del juego por <c>BulletHit</c> y no se aplica daño), <c>OutlineModel</c>,
    /// <c>WeatherModel</c>, <c>WindModel</c> (con su <c>WindCue</c>) y <c>SignalSmokeModel</c>; además <c>CraterModel</c>
    /// (EX-05) y <c>BombardmentModel</c> (EC-01).</item>
    /// <item>Los doce de WP-11 (<c>GameInstallers.CreateDefaults()</c>, pedido del coordinador): espejos, segmento, atribución,
    /// pickups, puntaje y logros. Los espejos marcan las claves de los simuladores de Fase 1, que ya no se instalan.</item>
    /// <item>Las pasadas de pantalla de la cursada de WP-28 (<c>CursadaGameInstallers.AddTo</c>, PED-W28-02, G2b C-28): sin
    /// el binding de <c>VFXFinal/Cursada/Instalar</c> no agregan nada y lo avisan una vez.</item>
    /// </list>
    /// Van primero en la lista: <c>ScopeBuilder</c> se queda con el primero de cada clave, así un asset del perfil con la
    /// misma clave (por ejemplo un <c>BallisticsModelInstaller</c> en modo Hitscan) no gana. Todo se crea en memoria
    /// (<c>HideFlags.DontSave</c>) y se destruye al desarmar el puente.
    /// </summary>
    public static class SpGameInstallers
    {
        /// <summary>Agrega los instaladores por código a <paramref name="into"/> y los anota en <paramref name="created"/> para destruirlos.</summary>
        public static void AddDefaults(List<InstallerAsset> into, List<Object> created)
        {
            var ballistics = Create<BallisticsModelInstaller>("VFXF_Instalador_Ballistics", into, created);
            BallisticsSettings settings = BallisticsSettings.CreateDefault();
            settings.Mode = BallisticsMode.ExternalHits;
            ballistics.Settings = settings;

            Create<OutlineModelInstaller>("VFXF_Instalador_Outline", into, created);
            Create<WeatherModelInstaller>("VFXF_Instalador_Weather", into, created);
            Create<WindModelInstaller>("VFXF_Instalador_Wind", into, created);
            Create<SignalSmokeModelInstaller>("VFXF_Instalador_SignalSmoke", into, created);
            Create<WindCueInstaller>("VFXF_Instalador_WindCue", into, created);             // SH-TR-01 y vaivén de llamas y humo
            Create<CraterModelInstaller>("VFXF_Instalador_Crater", into, created);          // EX-05
            Create<BombardmentModelInstaller>("VFXF_Instalador_Bombardment", into, created); // EC-01 (sólo presentación)

            List<IInstaller> game = GameInstallers.CreateDefaults();
            for (int i = 0; i < game.Count; i++)
            {
                SpCodeInstallerAsset wrapped = SpCodeInstallerAsset.Wrap(game[i]);
                into.Add(wrapped);
                created.Add(wrapped);
            }

            global::DaVinci.VFXFinal.Integration.SP.Cursada.CursadaGameInstallers.AddTo(into, created, new UnityLog("VFXFinal Cursada"));
            global::DaVinci.VFXFinal.Integration.SP.Campo.CampoInstallers.AddTo(into, created);       // Fase Coherencia: panel -> SP.Efectos
            global::DaVinci.VFXFinal.Integration.SP.Variantes.VariantesInstallers.AddTo(into, created); // Fase Coherencia: variantes (P2.13)
        }

        private static T Create<T>(string objectName, List<InstallerAsset> into, List<Object> created) where T : InstallerAsset
        {
            var installer = ScriptableObject.CreateInstance<T>();
            installer.hideFlags = HideFlags.DontSave;
            installer.name = objectName;
            into.Add(installer);
            created.Add(installer);
            return installer;
        }
    }
}
