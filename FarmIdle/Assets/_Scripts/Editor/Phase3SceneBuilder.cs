using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace FarmIdle.EditorTools
{
    // Piezas de la Fase 3: arte provisorio (paleta, mallas low poly y prefabs de plantas), el enganche de cada
    // CropData con su planta y el campo de parcelas de MainLevel.
    // Igual que Phase1SceneBuilder, es una biblioteca: Phase2SceneBuilder.BuildAll la llama para regenerar todo.
    // Los prefabs y las mallas se rehacen en cada corrida; los CropData existentes no se pisan (solo se les
    // completa el prefab de planta si todavía no tienen uno).
    internal static class Phase3SceneBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Plots";
        private const string PlantPrefabsFolder = "Assets/Prefabs/Plants";
        private const string PalettePath = Phase1SceneBuilder.MaterialsFolder + "/T_Palette.png";
        internal const string PaletteMaterialPath = Phase1SceneBuilder.MaterialsFolder + "/M_Palette.mat";
        private const string SoilMeshPath = MeshesFolder + "/SM_PlotSoil.asset";

        // Campo de 3 x 3 parcelas. Cada fila es de un cultivo, en el orden de 'Plants' (la más cercana al jugador es
        // la que crece más rápido). Los datos de cada cultivo están en Crop_<nombre>.asset.
        internal const int FieldRows = 3;
        internal const int FieldColumns = 3;

        // La parcela mide 2 x 2; el trigger es más chico (1,4) porque el collider del jugador (radio 0,4) se suma:
        // el jugador "pisa" la parcela cuando su centro está sobre la tierra, y al caminar por el hueco entre dos
        // parcelas no activa ninguna.
        internal const float PlotPitch = 2.4f;
        private const float TriggerSize = 1.4f;
        private const float SoilTop = 0.12f;   // altura de la tierra: de ahí nace la planta

        // A unos pasos del punto de aparición del jugador (el origen), en la parte alta de la pantalla.
        private static readonly Vector3 FieldCenter = new Vector3(0f, 0f, 7f);

        // Cada planta tiene dos mallas: la verde que crece y la madura. Lleva el nombre de su archivo CropData.
        // Las tres primeras son las filas del campo inicial, en ese orden; las que siguen son de las zonas (Fase 6).
        private static readonly (string name, Func<bool, PaletteMeshBuilder> build)[] Plants =
        {
            ("Wheat", BuildWheat),
            ("Carrot", BuildCarrot),
            ("Tomato", BuildTomato),
            ("Pumpkin", BuildPumpkin),
            ("Corn", BuildCorn),
            ("Eggplant", BuildEggplant),
            ("Watermelon", BuildWatermelon),
            ("Sunflower", BuildSunflower),
        };

        // ---------- Assets ----------

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(Phase1SceneBuilder.MaterialsFolder);
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);
            Phase1SceneBuilder.EnsureFolder(PlantPrefabsFolder);

            CreatePaletteTexture();
            Phase1SceneBuilder.CreateMaterial("M_Palette", Color.white, Phase2SceneBuilder.LoadRequired<Texture2D>(PalettePath), Vector2.one);

            SaveMesh(BuildSoil().ToMesh("SM_PlotSoil"), SoilMeshPath);

            foreach ((string name, Func<bool, PaletteMeshBuilder> build) in Plants)
            {
                // Con arte de Kenney (KenneyArt.Prepare ya corrió) la planta sale de sus modelos; sin él, el provisorio.
                SaveMesh((KenneyArt.Plant(name, false) ?? build(false)).ToMesh("SM_" + name + "_Growing"), MeshPath(name, "Growing"));
                SaveMesh((KenneyArt.Plant(name, true) ?? build(true)).ToMesh("SM_" + name + "_Ready"), MeshPath(name, "Ready"));
                CreatePlantPrefab(name);
            }

            LinkCropsToPlants();
            AssetDatabase.SaveAssets();
        }

        private static string MeshPath(string plant, string form) { return MeshesFolder + "/SM_" + plant + "_" + form + ".asset"; }
        private static string PlantPrefabPath(string plant) { return PlantPrefabsFolder + "/Plant_" + plant + ".prefab"; }
        internal static string CropPath(string plant) { return Phase2SceneBuilder.CropsFolder + "/Crop_" + plant + ".asset"; }

        private static void CreatePaletteTexture()
        {
            File.WriteAllBytes(PalettePath, Palette.RenderPng());
            AssetDatabase.ImportAsset(PalettePath);

            // Filtro Point y sin mipmaps ni compresión: cada celda se ve como un color puro.
            var importer = (TextureImporter)AssetImporter.GetAtPath(PalettePath);
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        // Guarda la malla como asset sin cambiar su GUID si ya existía (así los prefabs que la usan no pierden la referencia).
        internal static void SaveMesh(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }

            EditorUtility.CopySerialized(mesh, existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
        }

        private static void CreatePlantPrefab(string plant)
        {
            var growingMesh = Phase2SceneBuilder.LoadRequired<Mesh>(MeshPath(plant, "Growing"));
            var readyMesh = Phase2SceneBuilder.LoadRequired<Mesh>(MeshPath(plant, "Ready"));
            var material = Phase2SceneBuilder.LoadRequired<Material>(PaletteMaterialPath);

            var root = new GameObject("Plant_" + plant);
            var view = root.AddComponent<PlantView>();
            GameObject growing = CreateModel("Growing", root.transform, growingMesh, material);
            GameObject ready = CreateModel("Ready", root.transform, readyMesh, material);
            ready.SetActive(false);   // arranca la forma verde
            EditorUi.Wire(view, ("growingModel", growing), ("readyModel", ready));

            PrefabUtility.SaveAsPrefabAsset(root, PlantPrefabPath(plant));
            Object.DestroyImmediate(root);
        }

        private static GameObject CreateModel(string name, Transform parent, Mesh mesh, Material material)
        {
            var model = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            model.transform.SetParent(parent, false);
            model.GetComponent<MeshFilter>().sharedMesh = mesh;
            model.GetComponent<MeshRenderer>().sharedMaterial = material;
            return model;
        }

        // Los CropData ya existen (los creó la Fase 2): solo se les engancha la planta si todavía no tienen una,
        // para respetar lo que se haya asignado a mano (por ejemplo, un modelo definitivo).
        private static void LinkCropsToPlants()
        {
            foreach (var (name, _) in Plants)
            {
                var crop = Phase2SceneBuilder.LoadRequired<CropData>(CropPath(name));
                var serialized = new SerializedObject(crop);
                SerializedProperty property = serialized.FindProperty("plantPrefab");
                if (property.objectReferenceValue != null) continue;

                property.objectReferenceValue = Phase2SceneBuilder.LoadRequired<GameObject>(PlantPrefabPath(name));
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(crop);
            }
        }

        // ---------- Mallas ----------

        // Marco de madera con tierra clara adentro. Con el borde más alto que la tierra se lee como "parcela".
        private static PaletteMeshBuilder BuildSoil()
        {
            // V-18: tierra arada (surcos redondeados claros sobre el fondo oscuro) y marco de tablas con postes redondos en las esquinas.
            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;
            Quaternion alongX = Quaternion.Euler(0f, 0f, 90f);
            mesh.AddBox(new Vector3(0f, SoilTop * 0.5f - 0.02f, 0f), new Vector3(1.76f, SoilTop - 0.04f, 1.76f), none, Palette.SoilDark);
            foreach (float z in new[] { -0.58f, 0f, 0.58f })
            {
                mesh.AddCylinder(new Vector3(0f, SoilTop - 0.07f, z), 0.17f, 1.72f, 10, alongX, Palette.SoilLight);   // surco
            }

            const float frameHeight = 0.17f;
            foreach (float side in new[] { -1f, 1f })
            {
                mesh.AddBox(new Vector3(0f, frameHeight * 0.5f, side * 0.94f), new Vector3(1.86f, frameHeight, 0.12f), none, Palette.Wood);
                mesh.AddBox(new Vector3(side * 0.94f, frameHeight * 0.5f, 0f), new Vector3(0.12f, frameHeight, 1.76f), none, Palette.Wood);
                mesh.AddBox(new Vector3(0f, frameHeight + 0.01f, side * 0.94f), new Vector3(1.8f, 0.02f, 0.14f), none, Palette.WheatStraw);   // canto claro
                mesh.AddBox(new Vector3(side * 0.94f, frameHeight + 0.01f, 0f), new Vector3(0.14f, 0.02f, 1.74f), none, Palette.WheatStraw);
                foreach (float other in new[] { -1f, 1f })
                {
                    var corner = new Vector3(side * 0.94f, 0f, other * 0.94f);
                    mesh.AddCylinder(corner + Vector3.up * 0.12f, 0.1f, 0.24f, 8, none, Palette.Wood);                  // poste
                    mesh.AddCylinder(corner + Vector3.up * 0.25f, 0.105f, 0.03f, 8, none, Palette.WheatStraw);         // tapa
                }
            }

            return mesh;
        }

        // Las plantas se modelan con el origen en la base (a nivel de la tierra) y a su tamaño completo:
        // PlantView las agranda de a poco al crecer.

        // Manojo de tallos: verdes mientras crece; al madurar, tallos de paja con espiga dorada.
        private static PaletteMeshBuilder BuildWheat(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            Vector2[] spots =
            {
                new Vector2(0f, 0.02f), new Vector2(0.30f, 0.10f), new Vector2(-0.30f, 0.08f),
                new Vector2(0.14f, -0.30f), new Vector2(-0.16f, -0.28f), new Vector2(0.02f, 0.34f)
            };

            for (int i = 0; i < spots.Length; i++)
            {
                // Un poco de variedad (alto e inclinación) que se repite igual en cada corrida del builder.
                Quaternion tilt = Quaternion.Euler(((i * 7) % 5 - 2) * 3f, i * 40f, ((i * 3) % 5 - 2) * 3f);
                float height = (ready ? 0.9f : 0.5f) + (i % 3) * 0.07f;
                var basePoint = new Vector3(spots[i].x, 0f, spots[i].y);

                int stalkColor = ready ? Palette.WheatStraw : (i % 2 == 0 ? Palette.LeafLight : Palette.LeafDark);
                mesh.AddStanding(basePoint, new Vector3(0.07f, height, 0.07f), tilt, stalkColor);

                if (!ready) continue;

                Vector3 top = basePoint + tilt * new Vector3(0f, height, 0f);
                mesh.AddStanding(top, new Vector3(0.13f, 0.3f, 0.13f), tilt, Palette.WheatGold);

                Vector3 earTop = top + tilt * new Vector3(0f, 0.3f, 0f);
                mesh.AddCone(earTop, 0.07f, earTop + tilt * new Vector3(0f, 0.12f, 0f), 4, Palette.WheatGold);
            }

            return mesh;
        }

        // Tres matas de hojas; al madurar se ve la parte de arriba de cada zanahoria, anaranjada.
        private static PaletteMeshBuilder BuildCarrot(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            Vector3[] carrots = { new Vector3(0f, 0f, 1f), new Vector3(0.38f, 0.06f, 0.75f), new Vector3(-0.36f, -0.08f, 0.85f) };   // x, z, escala

            foreach (Vector3 carrot in carrots)
            {
                float scale = carrot.z;
                var origin = new Vector3(carrot.x, 0f, carrot.y);
                float leafBase = ready ? 0.14f * scale : 0f;
                float leafHeight = (ready ? 0.62f : 0.4f) * scale;

                for (int leaf = 0; leaf < 5; leaf++)
                {
                    Quaternion rotation = Quaternion.Euler(0f, leaf * 72f + 15f, 0f) * Quaternion.Euler(26f, 0f, 0f);
                    int color = leaf % 2 == 0 ? Palette.LeafLight : Palette.LeafDark;
                    mesh.AddStanding(origin + new Vector3(0f, leafBase, 0f), new Vector3(0.1f * scale, leafHeight, 0.03f * scale), rotation, color);
                }

                if (ready)
                {
                    mesh.AddCone(origin + new Vector3(0f, 0.17f * scale, 0f), 0.17f * scale, origin + new Vector3(0f, -0.13f * scale, 0f), 6, Palette.CarrotOrange);
                }
            }

            return mesh;
        }

        // Mata de tres bloques verdes; al madurar suma tomates rojos.
        private static PaletteMeshBuilder BuildTomato(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            mesh.AddBox(new Vector3(0f, 0.2f, 0f), new Vector3(0.62f, 0.4f, 0.62f), Quaternion.identity, Palette.LeafDark);
            mesh.AddBox(new Vector3(0f, 0.54f, 0f), new Vector3(0.44f, 0.28f, 0.44f), Quaternion.Euler(0f, 30f, 0f), Palette.LeafLight);
            mesh.AddBox(new Vector3(0f, 0.78f, 0f), new Vector3(0.26f, 0.2f, 0.26f), Quaternion.Euler(0f, 60f, 0f), Palette.LeafDark);

            if (ready)
            {
                mesh.AddSphere(new Vector3(0.33f, 0.26f, 0.06f), 0.11f, Palette.TomatoRed);
                mesh.AddSphere(new Vector3(-0.32f, 0.22f, -0.10f), 0.11f, Palette.TomatoRed);
                mesh.AddSphere(new Vector3(0.06f, 0.30f, 0.34f), 0.11f, Palette.TomatoRed);
                mesh.AddSphere(new Vector3(-0.10f, 0.26f, -0.34f), 0.11f, Palette.TomatoRed);
                mesh.AddSphere(new Vector3(0.18f, 0.62f, 0.14f), 0.10f, Palette.TomatoRed);
                mesh.AddSphere(new Vector3(-0.16f, 0.64f, -0.12f), 0.10f, Palette.TomatoRed);
            }

            return mesh;
        }

        // V-16: los cinco cultivos sin arte de Kenney usan las formas de CropShapes (las mismas del producto que se cosecha).
        // Hojas en abanico: 'count' hojas planas que salen de la base, levantadas 'pitch' grados, alternando los dos verdes.
        private static void LeafFan(PaletteMeshBuilder mesh, Vector3 basePoint, int count, float startAngle, float pitch, float length, float width)
        {
            for (int leaf = 0; leaf < count; leaf++)
            {
                Quaternion rotation = Quaternion.Euler(-pitch, startAngle + leaf * 360f / count, 0f);
                CropShapes.Leaf(mesh, basePoint, rotation, length, width, leaf % 2 == 0 ? Palette.LeafLight : Palette.LeafDark);
            }
        }

        // Palito recto (tallo, rama) de 'from' a 'to'.
        private static void Stick(PaletteMeshBuilder mesh, Vector3 from, Vector3 to, float radius, int color)
        {
            Vector3 axis = to - from;
            mesh.AddCylinder((from + to) * 0.5f, radius, axis.magnitude, 6, Quaternion.FromToRotation(Vector3.up, axis.normalized), color);
        }

        // Calabaza (zona dorada): mata de hojas anchas; al madurar, tres calabazas de gajos con tallo curvo.
        private static PaletteMeshBuilder BuildPumpkin(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            LeafFan(mesh, new Vector3(0f, 0.03f, 0f), 6, 10f, ready ? 12f : 25f, ready ? 0.5f : 0.36f, ready ? 0.36f : 0.26f);

            if (!ready)
            {
                mesh.AddEllipsoid(new Vector3(0f, 0.16f, 0f), new Vector3(0.12f, 0.1f, 0.12f), Quaternion.identity, 4, 8, Palette.LeafLight);
                return mesh;
            }

            // (x, z, radio) de cada calabaza.
            Vector3[] pumpkins = { new Vector3(0f, 0.02f, 0.34f), new Vector3(0.52f, 0.36f, 0.24f), new Vector3(-0.5f, -0.32f, 0.26f) };
            for (int i = 0; i < pumpkins.Length; i++)
            {
                float radius = pumpkins[i].z;
                CropShapes.Pumpkin(mesh, new Vector3(pumpkins[i].x, radius * 0.8f, pumpkins[i].y), Quaternion.Euler(0f, i * 70f + 20f, 0f), radius);
            }

            return mesh;
        }

        // Maíz: cuatro cañas con hojas largas que se arquean; al madurar, más altas, con un choclo envuelto en chalas y la espiga arriba.
        private static PaletteMeshBuilder BuildCorn(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            Vector3[] stalks = { new Vector3(0.28f, 0.2f, 1f), new Vector3(-0.3f, 0.1f, 0.9f), new Vector3(0.1f, -0.32f, 1.05f), new Vector3(-0.14f, 0.34f, 0.85f) };   // x, z, escala

            for (int s = 0; s < stalks.Length; s++)
            {
                Vector3 stalk = stalks[s];
                float height = (ready ? 1.1f : 0.55f) * stalk.z;
                var origin = new Vector3(stalk.x, 0f, stalk.y);
                Stick(mesh, origin, origin + new Vector3(0f, height, 0f), 0.04f, Palette.LeafDark);

                for (int leaf = 0; leaf < 4; leaf++)
                {
                    Quaternion rotation = Quaternion.Euler(-30f + leaf * 7f, s * 47f + leaf * 100f, 0f);
                    CropShapes.Leaf(mesh, origin + new Vector3(0f, height * (0.18f + leaf * 0.19f), 0f), rotation, 0.5f * stalk.z, 0.14f, leaf % 2 == 0 ? Palette.LeafLight : Palette.LeafDark);
                }

                if (!ready) continue;

                float yaw = s * 47f + 60f;
                Vector3 side = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.05f, 0f, 0f);
                CropShapes.Corn(mesh, origin + side + new Vector3(0f, height * 0.4f, 0f), Quaternion.Euler(0f, yaw, -24f), 0.4f * stalk.z);

                Vector3 top = origin + new Vector3(0f, height, 0f);
                for (int tassel = 0; tassel < 3; tassel++)
                {
                    Quaternion spread = Quaternion.Euler(0f, tassel * 120f + s * 30f, 28f);
                    mesh.AddCone(top, 0.025f, top + spread * new Vector3(0f, 0.18f, 0f), 4, Palette.WheatStraw);
                }
            }

            return mesh;
        }

        // Berenjena: mata baja de hojas anchas; al madurar, cuelgan cuatro berenjenas de ramitas, por fuera de las hojas para que
        // se lean desde la cámara (playtest Q-01).
        private static PaletteMeshBuilder BuildEggplant(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            LeafFan(mesh, new Vector3(0f, 0.12f, 0f), 5, 0f, 30f, ready ? 0.42f : 0.32f, ready ? 0.3f : 0.22f);
            LeafFan(mesh, new Vector3(0f, 0.3f, 0f), 4, 45f, 50f, ready ? 0.32f : 0.24f, ready ? 0.24f : 0.18f);

            if (!ready) return mesh;

            Vector2[] fruits = { new Vector2(0.5f, 0.1f), new Vector2(-0.5f, 0.0f), new Vector2(0.18f, -0.5f), new Vector2(-0.2f, 0.48f) };
            for (int i = 0; i < fruits.Length; i++)
            {
                var stem = new Vector3(fruits[i].x, 0.86f, fruits[i].y);
                Stick(mesh, new Vector3(fruits[i].x * 0.3f, 0.36f, fruits[i].y * 0.3f), stem + new Vector3(0f, 0.1f, 0f), 0.025f, Palette.LeafDark);
                CropShapes.Eggplant(mesh, stem, Quaternion.Euler(0f, i * 90f, i % 2 == 0 ? 8f : -8f), 0.5f);
            }

            return mesh;
        }

        // Sandía: hojas anchas como la calabaza; al madurar, dos sandías rayadas.
        private static PaletteMeshBuilder BuildWatermelon(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            LeafFan(mesh, new Vector3(0f, 0.03f, 0f), 6, 25f, ready ? 22f : 25f, ready ? 0.52f : 0.34f, ready ? 0.34f : 0.26f);

            if (!ready)
            {
                CropShapes.Watermelon(mesh, new Vector3(0f, 0.11f, 0f), Quaternion.Euler(0f, 30f, 0f), 0.09f);
                return mesh;
            }

            Vector3[] melons = { new Vector3(-0.12f, -0.1f, 0.3f), new Vector3(0.5f, 0.38f, 0.22f) };   // x, z, radio
            for (int i = 0; i < melons.Length; i++)
            {
                float radius = melons[i].z;
                CropShapes.Watermelon(mesh, new Vector3(melons[i].x, radius * 0.95f, melons[i].y), Quaternion.Euler(0f, i * 75f - 20f, 0f), radius);
            }

            return mesh;
        }

        // Girasol: tallo con dos hojas grandes; al madurar, la flor de doble corona de pétalos, inclinada hacia la cámara.
        private static PaletteMeshBuilder BuildSunflower(bool ready)
        {
            var mesh = new PaletteMeshBuilder();
            float height = ready ? 1.1f : 0.5f;
            Stick(mesh, Vector3.zero, new Vector3(0f, height, 0f), 0.05f, Palette.LeafDark);
            CropShapes.Leaf(mesh, new Vector3(0f, height * 0.3f, 0f), Quaternion.Euler(-20f, 90f, 0f), ready ? 0.38f : 0.26f, ready ? 0.26f : 0.18f, Palette.LeafLight);
            CropShapes.Leaf(mesh, new Vector3(0f, height * 0.55f, 0f), Quaternion.Euler(-20f, 270f, 0f), ready ? 0.34f : 0.24f, ready ? 0.24f : 0.16f, Palette.LeafDark);

            if (!ready)
            {
                mesh.AddEllipsoid(new Vector3(0f, height + 0.05f, 0f), new Vector3(0.1f, 0.08f, 0.1f), Quaternion.identity, 4, 8, Palette.LeafLight);
                return mesh;
            }

            CropShapes.SunflowerHead(mesh, new Vector3(0f, height + 0.06f, -0.04f), Quaternion.Euler(-40f, 0f, 0f), 0.36f);
            return mesh;
        }


        // ---------- Escena ----------

        // Agrega el campo a la escena abierta. Los assets se recargan por ruta justo antes de usarlos.
        internal static void BuildField()
        {
            if (Plants.Length < FieldRows)
            {
                throw new InvalidOperationException("Hace falta un cultivo por cada fila del campo.");
            }

            var soilMesh = Phase2SceneBuilder.LoadRequired<Mesh>(SoilMeshPath);
            var material = Phase2SceneBuilder.LoadRequired<Material>(PaletteMaterialPath);

            var field = new GameObject("Field");
            field.transform.position = FieldCenter;

            var views = new List<Object>();
            for (int row = 0; row < FieldRows; row++)
            {
                var crop = Phase2SceneBuilder.LoadRequired<CropData>(CropPath(Plants[row].name));
                for (int column = 0; column < FieldColumns; column++)
                {
                    views.Add(CreatePlot(field.transform, row, column, crop, soilMesh, material));
                }
            }

            var plotField = field.AddComponent<PlotField>();
            EditorUi.WireArray(plotField, "plots", views);
            DailyCropBuilder.AddMarkers(field.transform, views);   // IN-02
        }

        internal static PlotView CreatePlot(Transform field, int row, int column, CropData crop, Mesh soilMesh, Material material)
        {
            var plot = new GameObject("Plot r" + row + "c" + column);
            plot.transform.SetParent(field, false);
            plot.transform.localPosition = new Vector3((column - (FieldColumns - 1) * 0.5f) * PlotPitch, 0f, (row - (FieldRows - 1) * 0.5f) * PlotPitch);

            // Trigger de la altura del jugador (2) para que lo toque aunque el collider quede unos centímetros más alto o bajo.
            var trigger = plot.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1f, 0f);
            trigger.size = new Vector3(TriggerSize, 2f, TriggerSize);

            var view = plot.AddComponent<PlotView>();
            plot.AddComponent<InteractionTrigger>();

            GameObject soil = CreateModel("Soil", plot.transform, soilMesh, material);
            soil.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;   // plana y a ras del suelo: no proyecta nada útil

            var anchor = new GameObject("PlantAnchor").transform;
            anchor.SetParent(plot.transform, false);
            anchor.localPosition = new Vector3(0f, SoilTop, 0f);

            EditorUi.Wire(view, ("crop", crop), ("plantAnchor", anchor));
            return view;
        }
    }
}
