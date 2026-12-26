// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>
    /// <c>Seeds/Shared/uso_en_juego.json</c> y <c>Data/Game/Coexistence/coexistencia_sp.json</c> salen de
    /// <c>LevelEffectTable</c>: si alguien toca uno sin el otro, falla. Fuera de Unity, la raíz se da con
    /// <c>VFXFINAL_ARCH_ROOT</c> (igual que <c>ArchitectureTests</c>).
    /// </summary>
    [Category("WP25")]
    public sealed class UsoEnJuegoTableTests
    {
        [Test]
        public void UsoEnJuego_IsTheTable()
        {
            List<object> effects = Effects("Seeds/Shared/uso_en_juego.json");
            Assert.That(effects.Count, Is.EqualTo(39));
            for (int i = 0; i < effects.Count; i++)
            {
                var effect = (Dictionary<string, object>)effects[i];
                string code = (string)effect["code"];
                Assert.That(LevelEffectTable.TryFind(code, out LevelEffectRow row), Is.True, code);
                Assert.That(Convert.ToInt32(effect["number"]), Is.EqualTo(row.Number), code);
                Assert.That((string)effect["priority"], Is.EqualTo(row.Priority.ToString()), code);
                Assert.That(LevelsTestFiles.Strings(effect["segments"]), Is.EqualTo(SegmentMasks.Names(row.Segments)), code + " segments");
                Assert.That(LevelsTestFiles.Strings(effect["requiredIn"]), Is.EqualTo(SegmentMasks.Names(row.RequiredIn)), code + " requiredIn");
                Assert.That(Convert.ToInt32(effect["minFires"]), Is.EqualTo(row.MinFires), code);
            }
        }

        [Test]
        public void Coexistence_IsTheTable()
        {
            List<object> effects = Effects("Data/Game/Coexistence/coexistencia_sp.json");
            Assert.That(effects.Count, Is.EqualTo(39));
            for (int i = 0; i < effects.Count; i++)
            {
                var effect = (Dictionary<string, object>)effects[i];
                string code = (string)effect["code"];
                Assert.That(LevelEffectTable.TryFind(code, out LevelEffectRow row), Is.True, code);
                Assert.That((string)effect["mode"], Is.EqualTo(row.Mode.ToString()), code);
                Assert.That((bool)effect["onInGame"], Is.EqualTo(row.OnInGame), code);
                Assert.That((string)effect["mobile"], Is.EqualTo(row.Mobile.ToString()), code);
                Assert.That(Convert.ToSingle(effect["gameIntensity"]), Is.EqualTo(row.GameIntensity01).Within(1e-5f), code);
                Assert.That(Convert.ToSingle(effect["mobileFactor"]), Is.EqualTo(row.MobileFactor01).Within(1e-5f), code);
            }
        }

        private static List<object> Effects(string relative)
        {
            Dictionary<string, object> root = LevelsTestFiles.ReadObject(relative);
            Assert.That(root.ContainsKey("effects"), Is.True, relative);
            return (List<object>)root["effects"];
        }
    }
}
