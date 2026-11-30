using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace FarmIdle.Tests
{
    // La fuente del juego (FontBuilder): el atlas es estático, así que un carácter nuevo en la tabla de textos puede faltarle.
    public class FontTests
    {
        private const string OutlinePath = "Assets/Fonts/Fredoka/Fredoka SDF - Outline.mat";

        [Test]
        public void TheDefaultFont_IsTheGameFont_AndHasTheSpanishCharactersItself()
        {
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;

            StringAssert.StartsWith("Fredoka", font.name);
            foreach (char c in "abcxyzABCXYZ0123456789áéíóúüñÁÉÍÓÚÜÑ¿¡%+-×.,:")
            {
                Assert.IsTrue(font.HasCharacter(c), "A la fuente le falta U+" + ((int)c).ToString("X4"));
            }
        }

        [Test]
        public void EveryCharacterOfTheTextTable_CanBeDrawn()
        {
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            string table = File.ReadAllText(Path.Combine(Application.dataPath, "Resources/Localization.csv"));

            string missing = string.Join(" ", table.Where(c => c >= ' ' && c != (char)0xFEFF).Distinct()
                .Where(c => !font.HasCharacter(c, true)).Select(c => "U+" + ((int)c).ToString("X4")));

            Assert.IsEmpty(missing, "Borrar Fredoka SDF.asset y correr BuildAll.");
        }

        [Test]
        public void TheWorldLabelMaterial_UsesTheGameFontAtlas()
        {
            var outline = AssetDatabase.LoadAssetAtPath<Material>(OutlinePath);

            Assert.IsNotNull(outline);
            Assert.AreSame(TMP_Settings.defaultFontAsset.atlasTexture, outline.GetTexture("_MainTex"));
        }
    }
}
