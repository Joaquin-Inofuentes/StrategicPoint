// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>SurfaceClassifier: por prefab, ObstacleMarker y nombre de raíz; nunca por material.</summary>
    [Category("Bridge")]
    public sealed class SurfaceClassifierTests
    {
        private static SurfaceClassifier NewClassifier() => SurfaceClassifier.CreateStrategicPoint();

        private static SurfaceResult Prefab(SurfaceClassifier c, string name) => c.Classify(SurfaceQuery.ForPrefab(name));

        [Test]
        public void Tokenizer_SplitsUnderscoresCamelCaseCapsRunsAndNumbers()
        {
            var tokens = new List<string>();
            NameTokenizer.Tokenize("P_Op_ArbustoSeco_2 (Clone)", tokens);
            Assert.That(tokens, Is.EqualTo(new[] { "p", "op", "arbusto", "seco", "clone" }));

            tokens.Clear();
            NameTokenizer.Tokenize("P_Esc_Rotulo_AYUNTAMIENTO", tokens);
            Assert.That(tokens, Is.EqualTo(new[] { "p", "esc", "rotulo", "ayuntamiento" }));

            tokens.Clear();
            NameTokenizer.Tokenize("HTTPServidorDeDatos", tokens);
            Assert.That(tokens, Is.EqualTo(new[] { "http", "servidor", "de", "datos" }));

            tokens.Clear();
            Assert.That(NameTokenizer.Tokenize("Señal_Camión", tokens), Is.EqualTo(2));
            Assert.That(tokens, Is.EqualTo(new[] { "senal", "camion" }));

            tokens.Clear();
            Assert.That(NameTokenizer.Tokenize(null, tokens), Is.EqualTo(0));
            Assert.That(NameTokenizer.Tokenize("12 (3)", tokens), Is.EqualTo(0));
        }

        [Test]
        public void SharedTrimsheet_TreesAndWallsGetDifferentSurfaces()
        {
            // S01, N-3: P_Env_ArbolA/B y P_Mod_Muro_* comparten MAT_Trimsheet. La consulta no tiene material a propósito.
            var c = NewClassifier();
            Assert.That(Prefab(c, "P_Env_ArbolA").Kind, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(Prefab(c, "P_Env_ArbolB").Kind, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(Prefab(c, "P_Mod_Muro_Recto").Kind, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(Prefab(c, "P_Mod_Losa").Kind, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(Prefab(c, "P_Env_Arbusto_Medio").Kind, Is.EqualTo(SurfaceKind.Grass));
        }

        [TestCase("P_Mod_Muro_Recto (12)", SurfaceKind.Concrete)]
        [TestCase("P_Env_Barril(Clone)", SurfaceKind.Metal)]
        [TestCase("P_Esc_Contenedor_w2", SurfaceKind.Metal)]
        [TestCase("P_Env_Caja_Madera", SurfaceKind.Wood)]
        [TestCase("P_Env_Barricada_Sacos", SurfaceKind.Dirt)]
        [TestCase("P_Env_Barricada_Concreto", SurfaceKind.Concrete)]
        [TestCase("P_Esc_Barrera_Jersey_2", SurfaceKind.Concrete)]
        [TestCase("P_Esc_Poste_Autopista_O", SurfaceKind.Metal)]
        [TestCase("P_Op_2_MurallaDeContencion_Auto_Quemado_1_Cabina", SurfaceKind.Metal)]
        [TestCase("P_Op_9_Servidores_Gabinetes", SurfaceKind.Metal)]
        [TestCase("P_Op_9_Servidores_ParedesDeVideo", SurfaceKind.Glass)]
        [TestCase("P_Op_Suelo_3_3", SurfaceKind.Dirt)]
        [TestCase("P_Op_Mata_4", SurfaceKind.Grass)]
        [TestCase("P_Op_Cactus_2", SurfaceKind.Grass)]
        [TestCase("P_Op_Ciudad_Edificio_14", SurfaceKind.Concrete)]
        [TestCase("P_Esc_Trinchera_Piso_O", SurfaceKind.Dirt)]
        [TestCase("P_Op_Casita_Puerta", SurfaceKind.Wood)]
        [TestCase("Fus_Cuarteles", SurfaceKind.Concrete)]
        public void Prefabs_OfTheThreeSectors(string prefab, SurfaceKind expected)
        {
            SurfaceResult result = Prefab(NewClassifier(), prefab);
            Assert.That(result.Source, Is.EqualTo(SurfaceSource.Rule), prefab);
            Assert.That(result.Kind, Is.EqualTo(expected), prefab + " (palabra: " + result.MatchedToken + ")");
        }

        [Test]
        public void HigherTierWins_TiesGoToTheLastWord()
        {
            var c = NewClassifier();
            SurfaceResult post = Prefab(c, "P_Esc_Poste_Autopista_O");   // objeto > lugar
            Assert.That(post.MatchedToken, Is.EqualTo("poste"));
            Assert.That(post.Tier, Is.EqualTo(SurfaceRuleTier.Object));

            SurfaceResult roof = Prefab(c, "P_Op_Casita_Techo");          // dos construcciones: la última
            Assert.That(roof.MatchedToken, Is.EqualTo("techo"));

            SurfaceResult sandbags = Prefab(c, "P_Esc_Saco_Radio_E");    // material dicho > objeto
            Assert.That(sandbags.Kind, Is.EqualTo(SurfaceKind.Dirt));
        }

        [Test]
        public void ColliderName_WinsOverRoot_WhenItIsAtLeastAsSpecific()
        {
            var c = NewClassifier();
            var glass = new SurfaceQuery("Vidrio_Norte", "P_Op_8_Mansion", true, false, EnvironmentHitClass.Obstacle, LevelTheme.City, true);
            Assert.That(c.Classify(glass).Kind, Is.EqualTo(SurfaceKind.Glass));

            var cube = new SurfaceQuery("Cube", "P_Mod_Losa (4)", true, false, EnvironmentHitClass.Obstacle, LevelTheme.City, true);
            SurfaceResult slab = c.Classify(cube);
            Assert.That(slab.Kind, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(slab.MatchedToken, Is.EqualTo("losa"));

            // La pieza hija es un lugar ("Calle") y la raíz un objeto ("Farola"): gana la raíz, de nivel más alto.
            var lamp = new SurfaceQuery("Calle", "P_Esc_Farola_Poste", false, false, EnvironmentHitClass.Ground, LevelTheme.City, true);
            Assert.That(c.Classify(lamp).Kind, Is.EqualTo(SurfaceKind.Metal));
        }

        [Test]
        public void ExplosiveMarker_IsMetal_EvenWithAnotherName()
        {
            var q = new SurfaceQuery("Cuerpo", "P_Mod_Muro_Recto", true, true, EnvironmentHitClass.Obstacle, LevelTheme.Forest, true);
            SurfaceResult r = NewClassifier().Classify(q);
            Assert.That(r.Kind, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(r.Source, Is.EqualTo(SurfaceSource.Marker));
        }

        [Test]
        public void Fallbacks_VehicleThenMarkerThenThemeThenDefault()
        {
            var c = NewClassifier();
            var vehicle = new SurfaceQuery(null, "Blk", false, false, EnvironmentHitClass.Vehicle, LevelTheme.Road, true);
            Assert.That(c.Classify(vehicle).Kind, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(c.Classify(vehicle).Source, Is.EqualTo(SurfaceSource.HitClass));

            var cover = new SurfaceQuery("Cube", "Xyz", true, false, EnvironmentHitClass.Obstacle, LevelTheme.Forest, true);
            Assert.That(c.Classify(cover).Kind, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(c.Classify(cover).Source, Is.EqualTo(SurfaceSource.Marker));

            var cityGround = new SurfaceQuery(null, null, false, false, EnvironmentHitClass.Ground, LevelTheme.City, true);
            Assert.That(c.Classify(cityGround).Kind, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(c.Classify(cityGround).Source, Is.EqualTo(SurfaceSource.Theme));

            var roadGround = new SurfaceQuery(null, null, false, false, EnvironmentHitClass.Ground, LevelTheme.Road, true);
            Assert.That(c.Classify(roadGround).Kind, Is.EqualTo(SurfaceKind.Dirt));

            var nothing = new SurfaceQuery(null, "", false, false, EnvironmentHitClass.Unknown, LevelTheme.City, false);
            Assert.That(c.Classify(nothing).Source, Is.EqualTo(SurfaceSource.Default));
            Assert.That(c.Classify(nothing).Kind, Is.EqualTo(SurfaceKind.Dirt));
        }

        [Test]
        public void Cache_RemembersEachNameOnce_AndClearsWhenFull()
        {
            var settings = new SurfaceClassifierSettings(SurfaceKind.Dirt, SurfaceKind.Dirt, SurfaceKind.Dirt, SurfaceKind.Concrete, SurfaceKind.Concrete, 16);
            var c = new SurfaceClassifier(SurfaceRuleTable.CreateStrategicPoint(), settings);
            c.ClassifyName("P_Mod_Losa");
            c.ClassifyName("P_Mod_Losa");
            Assert.That(c.CachedNames, Is.EqualTo(1));

            for (int i = 0; i < 40; i++)
            {
                c.ClassifyName("P_Mod_Losa (" + i + ")");
            }

            Assert.That(c.CachedNames, Is.LessThanOrEqualTo(16));
            Assert.That(c.ClassifyName("P_Mod_Losa (3)").Kind, Is.EqualTo(SurfaceKind.Concrete));
        }

        [Test]
        public void CustomTable_NormalizesAccents_AndAcceptsPlurals()
        {
            var table = new SurfaceRuleTable().Add("Señal", SurfaceKind.Metal, SurfaceRuleTier.Object).Add("Charco", SurfaceKind.Water, SurfaceRuleTier.Place);
            var c = new SurfaceClassifier(table, SurfaceClassifierSettings.Standard());
            Assert.That(table.Count, Is.EqualTo(2));
            Assert.That(c.ClassifyName("P_Senales_Ruta").Kind, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(c.ClassifyName("Charcos_Grandes").Kind, Is.EqualTo(SurfaceKind.Water));
            Assert.That(c.ClassifyName("P_Mod_Muro").Source, Is.EqualTo(SurfaceSource.Default));
            Assert.That(() => table.Add("", SurfaceKind.Dirt, SurfaceRuleTier.Place), Throws.ArgumentException);
        }
    }
}
