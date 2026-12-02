using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FarmIdle.EditorTools
{
    // Lo que comparten todos los pads del mundo (mejoras, portones, perks, fertilizante, Turbo): medidas, la barra de progreso del pago
    // (sus dos mallas), el objeto del pad con su trigger, su modelo y su cartel, y el cableado común. Viene de la Fase 6 (AR-05).
    // Es una biblioteca: Phase2SceneBuilder.BuildAll llama a CreateAssets; las mallas se rehacen en cada corrida.
    internal static class PadBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";

        private const string FillBackMeshPath = MeshesFolder + "/SM_PadFillBack.asset";
        private const string FillMeshPath = MeshesFolder + "/SM_PadFill.asset";

        internal const float PadSize = 2.6f;        // el pad de una mejora mide 2,6 x 2,6
        internal const float PadTop = 0.14f;
        internal const float TriggerSize = 2.2f;    // un poco más chico que el pad: se "pisa" con el centro del jugador
        private const float LabelHeight = 3f;
        private const float LabelDepth = 0.7f;      // un poco hacia el fondo: así el cartel no tapa el dibujo del pad desde la cámara
        private const float FillWidth = 2.2f;
        private const float FillFront = 0.35f;     // la barra va delante del pad (hacia la cámara)

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            Phase3SceneBuilder.SaveMesh(BuildFillBar(true).ToMesh("SM_PadFillBack"), FillBackMeshPath);
            Phase3SceneBuilder.SaveMesh(BuildFillBar(false).ToMesh("SM_PadFill"), FillMeshPath);
        }

        // La barra de progreso del pago: un fondo oscuro, y la barra que se llena con el origen en su borde izquierdo (así
        // al escalar en X crece de izquierda a derecha).
        private static PaletteMeshBuilder BuildFillBar(bool background)
        {
            var mesh = new PaletteMeshBuilder();

            if (background)
            {
                // Bandeja de madera con el fondo oscuro hundido (la barra dorada se ve "dentro").
                // V-17: puntas redondeadas (medio cilindro a cada lado) y un borde claro arriba.
                mesh.AddBox(new Vector3(0f, 0.05f, 0f), new Vector3(FillWidth + 0.06f, 0.1f, 0.4f), Quaternion.identity, Palette.Wood);
                foreach (float side in new[] { -1f, 1f })
                {
                    mesh.AddCylinder(new Vector3(side * (FillWidth * 0.5f + 0.03f), 0.05f, 0f), 0.2f, 0.1f, 12, Quaternion.identity, Palette.Wood);
                    mesh.AddCylinder(new Vector3(side * (FillWidth * 0.5f + 0.03f), 0.105f, 0f), 0.16f, 0.012f, 12, Quaternion.identity, Palette.WheatStraw);
                }

                mesh.AddBox(new Vector3(0f, 0.105f, 0f), new Vector3(FillWidth + 0.06f, 0.012f, 0.32f), Quaternion.identity, Palette.WheatStraw);
                mesh.AddBox(new Vector3(0f, 0.11f, 0f), new Vector3(FillWidth + 0.02f, 0.02f, 0.24f), Quaternion.identity, Palette.SoilDark);
            }
            else
            {
                // La barra dorada con una franja de brillo arriba (se estira en X junto con la barra).
                mesh.AddBox(new Vector3(FillWidth * 0.5f, 0.1f, 0f), new Vector3(FillWidth, 0.1f, 0.2f), Quaternion.identity, Palette.WheatGold);
                mesh.AddBox(new Vector3(FillWidth * 0.5f, 0.152f, 0.035f), new Vector3(FillWidth, 0.006f, 0.06f), Quaternion.identity, CropShapes.Kernel);
            }

            return mesh;
        }

        // Base común de todos los pads (pulido 2026-11-25): bandeja con zócalo oscuro, marco de madera alto con tapa clara en el borde,
        // postes en las esquinas con una tapita del color del pad, tablero crema hundido, rombos de color en las esquinas y el aro central.
        // Mismo tamaño exterior que antes (el trigger y la separación entre pads no cambian) y solo cajas/cilindros de la paleta.
        // ring = false deja el centro libre (el pad de venta pone su moneda).
        internal static void AddPadBase(PaletteMeshBuilder mesh, float size, int frameColor, int accent, bool ring = true, float ringRadius = 0.98f)
        {
            const float rail = 0.26f;
            const float railHeight = 0.24f;
            Quaternion none = Quaternion.identity;
            float half = size * 0.5f;
            float mid = half - rail * 0.5f;

            mesh.AddBox(new Vector3(0f, 0.04f, 0f), new Vector3(size - 0.04f, 0.08f, size - 0.04f), none, Palette.SoilDark);   // zócalo
            mesh.AddBox(new Vector3(0f, PadTop * 0.5f, 0f), new Vector3(size - rail * 2f, PadTop, size - rail * 2f), none, Palette.Cream);

            // Marco: dos largueros completos (±Z) y dos cortos (±X), con una tapa más clara que da volumen.
            float shortLength = size - rail * 2f;
            foreach (float s in new[] { -1f, 1f })
            {
                mesh.AddBox(new Vector3(0f, railHeight * 0.5f, s * mid), new Vector3(size, railHeight, rail), none, frameColor);
                mesh.AddBox(new Vector3(s * mid, railHeight * 0.5f, 0f), new Vector3(rail, railHeight, shortLength), none, frameColor);
                mesh.AddBox(new Vector3(0f, railHeight + 0.01f, s * mid), new Vector3(size - 0.1f, 0.02f, rail * 0.45f), none, Palette.WheatStraw);
                mesh.AddBox(new Vector3(s * mid, railHeight + 0.01f, 0f), new Vector3(rail * 0.45f, 0.02f, shortLength - 0.1f), none, Palette.WheatStraw);
            }

            // Postes de esquina con tapita de color.
            float corner = half - 0.17f;
            float diamond = half - rail - 0.22f;
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    // V-17: poste redondo (octógono) con un aro claro y una tapa en cúpula del color del pad, en vez de un taco cúbico.
                    mesh.AddCylinder(new Vector3(sx * corner, 0.15f, sz * corner), 0.18f, 0.3f, 8, none, frameColor);
                    mesh.AddCylinder(new Vector3(sx * corner, 0.31f, sz * corner), 0.19f, 0.04f, 8, none, Palette.WheatStraw);
                    mesh.AddEllipsoid(new Vector3(sx * corner, 0.33f, sz * corner), new Vector3(0.14f, 0.1f, 0.14f), none, 4, 8, accent);

                    // Rombo de color en cada esquina del tablero (afuera del aro).
                    mesh.AddBox(new Vector3(sx * diamond, PadTop + 0.006f, sz * diamond), new Vector3(0.26f, 0.012f, 0.26f), Quaternion.Euler(0f, 45f, 0f), accent);
                    mesh.AddBox(new Vector3(sx * diamond, PadTop + 0.012f, sz * diamond), new Vector3(0.13f, 0.012f, 0.13f), Quaternion.Euler(0f, 45f, 0f), Palette.Cream);
                }
            }

            if (!ring) return;
            // V-17: aro de 32 lados (antes 20, se veía poligonal de cerca) con un filete claro adentro.
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.01f, 0f), ringRadius, 0.02f, 32, none, accent);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.02f, 0f), ringRadius - 0.14f, 0.02f, 32, none, Palette.Cream);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.025f, 0f), ringRadius - 0.2f, 0.02f, 32, none, accent);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.03f, 0f), ringRadius - 0.23f, 0.02f, 32, none, Palette.Cream);
        }

        // El pad en sí: objeto con su trigger, su modelo, la barra de progreso y el cartel. Todavía sin cablear (eso es WirePadCommon).
        internal static T BuildPadObject<T>(Transform parent, string name, Vector3 position, Mesh mesh, float size, out Transform visual) where T : PurchasePad
        {
            var material = Phase2SceneBuilder.LoadRequired<Material>(Phase3SceneBuilder.PaletteMaterialPath);

            var pad = new GameObject(name);
            pad.transform.SetParent(parent, false);
            pad.transform.position = position;

            // Trigger de la altura del jugador (2), como los demás pads.
            var trigger = pad.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1f, 0f);
            trigger.size = new Vector3(Mathf.Min(TriggerSize, size - 0.4f), 2f, Mathf.Min(TriggerSize, size - 0.4f));

            var component = pad.AddComponent<T>();
            pad.AddComponent<InteractionTrigger>();

            visual = CreateMeshChild(pad.transform, "Visual", mesh, material, Vector3.zero);

            float front = -(size * 0.5f + FillFront);
            CreateMeshChild(pad.transform, "FillBack", Phase2SceneBuilder.LoadRequired<Mesh>(FillBackMeshPath), material, new Vector3(0f, 0f, front));
            CreateMeshChild(pad.transform, "Fill", Phase2SceneBuilder.LoadRequired<Mesh>(FillMeshPath), material, new Vector3(-FillWidth * 0.5f, 0f, front));

            CreateLabel(pad.transform);
            return component;
        }

        internal static void WirePadCommon(PurchasePad pad, Transform visual)
        {
            EditorUi.Wire(pad,
                ("config", Phase2SceneBuilder.LoadRequired<GameConfig>(Phase2SceneBuilder.ConfigPath)),
                ("label", pad.transform.Find("Label").GetComponent<TextMeshPro>()),
                ("fillBar", pad.transform.Find("Fill")),
                ("padVisual", visual));
        }

        internal static Transform CreateMeshChild(Transform parent, string name, Mesh mesh, Material material, Vector3 localPosition)
        {
            var child = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            child.GetComponent<MeshFilter>().sharedMesh = mesh;

            var renderer = child.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;   // planos y a ras del suelo
            return child.transform;
        }

        // El cartel en el mundo (no en el Canvas): PurchasePad escribe el texto y lo hace mirar a la cámara.
        internal static void CreateLabel(Transform parent)
        {
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            if (font == null)
            {
                throw new InvalidOperationException("No hay fuente por defecto de TextMeshPro. Ejecutá FarmIdle > Fase 2 > Importar recursos de TextMeshPro.");
            }

            var go = new GameObject("Label", typeof(TextMeshPro));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, LabelHeight, LabelDepth);

            var label = go.GetComponent<TextMeshPro>();
            label.font = font;
            label.text = "-";
            label.fontSize = 5.5f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            label.rectTransform.sizeDelta = new Vector2(5f, 2f);
            ApplyWorldLabelStyle(label);
        }

        // El material con borde de la fuente del juego (FontBuilder): uno solo para todos los carteles del mundo.
        internal const string OutlineMaterialPath = FontBuilder.OutlineMaterialPath;

        // U-12 (contraste): los carteles del mundo flotan sobre pasto, arena de la plaza y madera. El amarillo clarito se perdía sobre
        // la arena (playtest 2026-11): ahora van en blanco puro con un borde grueso marrón casi negro, que se lee sobre cualquier fondo.
        // El borde vive en el material compartido (un solo material para todos los carteles: no suma draw calls).
        internal static readonly Color WorldLabelFace = Color.white;
        internal static readonly Color WorldLabelOutline = new Color(0.12f, 0.07f, 0.03f, 1f);
        internal const float WorldLabelOutlineWidth = 0.45f;   // 2026-11-24: 0,32 se perdía sobre los carteles claros de los pads; con la sombra de abajo se lee en cualquier fondo

        internal static void ApplyWorldLabelStyle(TextMeshPro label)
        {
            var material = Phase2SceneBuilder.LoadRequired<Material>(OutlineMaterialPath);
            material.SetColor("_OutlineColor", WorldLabelOutline);
            material.SetFloat("_OutlineWidth", WorldLabelOutlineWidth);
            material.EnableKeyword("UNDERLAY_ON");   // sombra oscura detrás de las letras: parte del mismo material, no suma draw calls
            material.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.9f));
            material.SetFloat("_UnderlayOffsetX", 0.6f);
            material.SetFloat("_UnderlayOffsetY", -0.6f);
            material.SetFloat("_UnderlayDilate", 0.5f);
            material.SetFloat("_UnderlaySoftness", 0.25f);
            ShaderUtilities.UpdateShaderRatios(material);
            EditorUtility.SetDirty(material);

            label.fontSharedMaterial = material;
            label.color = WorldLabelFace;
        }

        // Pulido (2026-11-25): los textos grandes de la pantalla de inicio comparten el mismo material con borde (cero materiales nuevos).
        internal static void ApplyUiOutlineStyle(TextMeshProUGUI label, Color face)
        {
            var material = Phase2SceneBuilder.LoadRequired<Material>(OutlineMaterialPath);
            label.fontSharedMaterial = material;
            label.color = face;
        }
    }
}
