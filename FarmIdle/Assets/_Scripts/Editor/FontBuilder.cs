using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace FarmIdle.EditorTools
{
    // La fuente del juego (Fredoka SemiBold, OFL): genera una sola vez el atlas SDF estático y su material con borde, y la deja como
    // fuente por defecto de TextMeshPro, de donde la toman todos los builders. Liberation Sans queda de respaldo para lo que le falte.
    // Si se agregan caracteres nuevos a la tabla de textos, borrar el asset .asset y correr BuildAll (una prueba avisa).
    internal static class FontBuilder
    {
        private const string Folder = "Assets/Fonts/Fredoka";
        private const string SourcePath = Folder + "/Fredoka-SemiBold.ttf";
        private const string AssetPath = Folder + "/Fredoka SDF.asset";
        internal const string OutlineMaterialPath = Folder + "/Fredoka SDF - Outline.mat";

        private const string FallbackPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string FallbackOutlinePath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat";
        private const string SettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string TextTablePath = "Assets/Resources/Localization.csv";

        // El relleno es ~10 % del tamaño, la misma proporción que la fuente de TextMeshPro: así el borde de los carteles se ve igual.
        private const int PointSize = 72;
        private const int Padding = 7;
        private const int AtlasSize = 1024;

        internal static void CreateAssets()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
            if (font == null) font = CreateFont();
            if (AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath) == null) CreateOutlineMaterial(font);

            var settings = new SerializedObject(Phase2SceneBuilder.LoadRequired<TMP_Settings>(SettingsPath));
            settings.FindProperty("m_defaultFontAsset").objectReferenceValue = font;
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static TMP_FontAsset CreateFont()
        {
            AssetDatabase.ImportAsset(SourcePath);
            var source = Phase2SceneBuilder.LoadRequired<Font>(SourcePath);

            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, PointSize, Padding, GlyphRenderMode.SDFAA, AtlasSize, AtlasSize,
                AtlasPopulationMode.Dynamic, false);
            font.name = Path.GetFileNameWithoutExtension(AssetPath);

            if (!font.TryAddCharacters(Characters(), out string missing, true) && !string.IsNullOrEmpty(missing))
            {
                Debug.Log("[FarmIdle] Caracteres que Fredoka no tiene (salen de la fuente de respaldo): " +
                          string.Join(" ", missing.Select(c => "U+" + ((int)c).ToString("X4"))));
            }

            font.atlasPopulationMode = AtlasPopulationMode.Static;
            font.boldStyle = 0.4f;    // la fuente ya es gruesa: la negrita simulada va suave
            font.boldSpacing = 3f;
            font.fallbackFontAssetTable = new List<TMP_FontAsset> { Phase2SceneBuilder.LoadRequired<TMP_FontAsset>(FallbackPath) };

            AssetDatabase.CreateAsset(font, AssetPath);
            Texture2D atlas = font.atlasTextures[0];
            atlas.name = font.name + " Atlas";
            AssetDatabase.AddObjectToAsset(atlas, font);
            font.material.name = font.name + " Material";
            AssetDatabase.AddObjectToAsset(font.material, font);

            var texture = new SerializedObject(atlas);   // sin copia en memoria de CPU
            texture.FindProperty("m_IsReadable").boolValue = false;
            texture.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            return font;
        }

        // ASCII, Latin-1 (español), la puntuación tipográfica usual y todo lo que aparezca en la tabla de textos.
        private static string Characters()
        {
            var set = new SortedSet<char>();
            for (char c = ' '; c <= '~'; c++) set.Add(c);
            for (char c = (char)0x00A0; c <= (char)0x00FF; c++) set.Add(c);
            foreach (char c in "–—‘’“”•…€") set.Add(c);
            foreach (char c in File.ReadAllText(TextTablePath))
            {
                if (c >= ' ' && c != (char)0xFEFF) set.Add(c);
            }

            return new string(set.ToArray());
        }

        // Parte del material con borde de TextMeshPro (mismo sombreador y opciones) y le pone el atlas y las medidas de Fredoka.
        private static void CreateOutlineMaterial(TMP_FontAsset font)
        {
            var material = new Material(Phase2SceneBuilder.LoadRequired<Material>(FallbackOutlinePath))
            {
                name = Path.GetFileNameWithoutExtension(OutlineMaterialPath)
            };

            material.SetTexture("_MainTex", font.atlasTextures[0]);
            foreach (string property in new[] { "_TextureWidth", "_TextureHeight", "_GradientScale", "_WeightNormal", "_WeightBold" })
            {
                material.SetFloat(property, font.material.GetFloat(property));
            }

            material.SetFloat("_WeightBold", font.boldStyle);
            AssetDatabase.CreateAsset(material, OutlineMaterialPath);
        }
    }
}
