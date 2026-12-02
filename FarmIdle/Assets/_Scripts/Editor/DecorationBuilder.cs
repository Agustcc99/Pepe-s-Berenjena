using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FarmIdle.EditorTools
{
    // F-17 (tanda 1): las 8 decoraciones cosméticas de la granja. Genera los datos (DecorationData), las mallas (todas con el material
    // de paleta único) y las coloca APAGADAS en el terreno libre alrededor de las granjas (F-23); DecorationSet las prende según lo comprado.
    // El pad de compra lo arma Phase8SceneBuilder (comparte el molde de los pads de espera).
    internal static class DecorationBuilder
    {
        private const string DataFolder = "Assets/ScriptableObjects/Decorations";
        private const string MeshesFolder = "Assets/Meshes/Environment";

        // F-20: las decoraciones se veían chicas al lado de la plaza. Se agrandan en la escena (la malla no cambia).
        private const float WorldScale = 1.6f;

        private sealed class DecorationSpec
        {
            public string Id, Name;
            public int Cost;
            public Vector3 Position;
            public float Yaw;
        }

        // En el orden de compra, de la más barata a la más cara: 500.000 monedas en total (~1,4 h de juego con el ingreso del final,
        // ECONOMIA_V1.md). Lugares (F-23): alrededor de las granjas, no de la plaza. Los campos son de 8 x 8 (centros x -11, 0, 11 en
        // z 7 y z 19, y desde F-24 una tercera fila en z 31), así que quedan libres la franja de afuera (x ±17 a ±20) y los pasillos
        // entre filas (z 13 y z 25).
        // Las dos primeras flanquean la entrada de la granja inicial, que es donde el jugador pasa más; el resto da la vuelta por
        // los costados y el fondo, y cada una queda junto a una granja que le hace sentido (molino junto a la quinta, fardo junto a
        // la chacra, estanque y banco junto a las huertas de al lado).
        private static readonly DecorationSpec[] Specs =
        {
            new DecorationSpec { Id = "deco_lamp", Name = "Farol", Cost = 25000, Position = new Vector3(-4.6f, 0f, 1.5f) },
            new DecorationSpec { Id = "deco_scarecrow", Name = "Espantapájaros", Cost = 35000, Position = new Vector3(4.6f, 0f, 1.5f), Yaw = 15f },
            new DecorationSpec { Id = "deco_bench", Name = "Banco", Cost = 45000, Position = new Vector3(17.5f, 0f, 7f), Yaw = 20f },   // casi de frente: de costado no se leía
            new DecorationSpec { Id = "deco_flowers", Name = "Parterre de flores", Cost = 55000, Position = new Vector3(-11f, 0f, 13f) },
            new DecorationSpec { Id = "deco_pond", Name = "Estanque", Cost = 70000, Position = new Vector3(-18.4f, 0f, 7f) },
            new DecorationSpec { Id = "deco_windmill", Name = "Molino", Cost = 80000, Position = new Vector3(18.3f, 0f, 19.5f) },
            new DecorationSpec { Id = "deco_well", Name = "Pozo de agua", Cost = 90000, Position = new Vector3(-11f, 0f, 25f) },
            new DecorationSpec { Id = "deco_haystack", Name = "Fardo de heno", Cost = 100000, Position = new Vector3(-19.2f, 0f, 19.5f), Yaw = 30f },
        };

        // Ayudantes (tanda 2): tres niveles, 850.000 en total (~2,4 h con el ingreso del final). Share = fracción de la producción de
        // las parcelas que suman solos. PROVISORIOS: se ajustan con datos reales (B-05).
        private static readonly (string id, string name, int cost, float share)[] Helpers =
        {
            ("helper_1", "Peón", 100000, 0.10f),
            ("helper_2", "Capataz", 250000, 0.20f),
            ("helper_3", "Cosechadora", 500000, 0.35f),
        };

        // Skins del jugador (tanda 3): seis colores, 700.000 en total (~2 h). El naranja de fábrica no es un asset.
        private static readonly (string id, string name, int cost, Color body, Color nose)[] Skins =
        {
            ("skin_tomato", "Tomate", 60000, new Color(0.85f, 0.20f, 0.18f), new Color(1f, 0.9f, 0.5f)),
            ("skin_sky", "Cielo", 80000, new Color(0.25f, 0.60f, 0.95f), Color.white),
            ("skin_leaf", "Hoja", 100000, new Color(0.35f, 0.75f, 0.25f), new Color(1f, 0.95f, 0.6f)),
            ("skin_grape", "Uva", 120000, new Color(0.55f, 0.30f, 0.80f), new Color(1f, 0.85f, 0.95f)),
            ("skin_rose", "Rosa", 150000, new Color(0.95f, 0.50f, 0.70f), Color.white),
            ("skin_gold", "Oro", 190000, new Color(0.95f, 0.78f, 0.20f), new Color(0.6f, 0.3f, 0.1f)),
        };

        // Piezas sueltas que se mueven (F-21): aspas, balde, flores, bichitos. Cuelgan de la decoración y se apagan con ella.
        private static readonly string[] PartIds =
        {
            "part_windmill_blades", "part_well_bucket", "part_flowers", "part_butterfly", "part_firefly", "part_duck", "part_bird", "part_crow", "part_chicken",
        };

        internal static string PartMeshPath(string id) { return MeshesFolder + "/SM_" + id + ".asset"; }

        private static string SkinPath(string id) { return DataFolder + "/" + id + ".asset"; }

        private static string HelperPath(string id) { return DataFolder + "/" + id + ".asset"; }

        private static string DataPath(DecorationSpec spec) { return DataFolder + "/" + spec.Id + ".asset"; }
        private static string MeshPath(DecorationSpec spec) { return MeshesFolder + "/SM_" + spec.Id + ".asset"; }

        // ---------- Assets ----------

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(DataFolder);
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            foreach (DecorationSpec spec in Specs)
            {
                if (AssetDatabase.LoadAssetAtPath<DecorationData>(DataPath(spec)) == null)   // respeta lo que se haya ajustado a mano
                {
                    var data = ScriptableObject.CreateInstance<DecorationData>();
                    var serialized = new SerializedObject(data);
                    serialized.FindProperty("id").stringValue = spec.Id;
                    serialized.FindProperty("displayName").stringValue = spec.Name;
                    serialized.FindProperty("cost").intValue = spec.Cost;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    AssetDatabase.CreateAsset(data, DataPath(spec));
                }

                Phase3SceneBuilder.SaveMesh(DecorationMeshes.Build(spec.Id).ToMesh("SM_" + spec.Id), MeshPath(spec));
            }

            foreach (string partId in PartIds) Phase3SceneBuilder.SaveMesh(DecorationMeshes.Build(partId).ToMesh("SM_" + partId), PartMeshPath(partId));

            foreach ((string id, string name, int cost, float share) helper in Helpers)
            {
                if (AssetDatabase.LoadAssetAtPath<HelperData>(HelperPath(helper.id)) != null) continue;

                var data = ScriptableObject.CreateInstance<HelperData>();
                var serialized = new SerializedObject(data);
                serialized.FindProperty("id").stringValue = helper.id;
                serialized.FindProperty("displayName").stringValue = helper.name;
                serialized.FindProperty("cost").intValue = helper.cost;
                serialized.FindProperty("share").floatValue = helper.share;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(data, HelperPath(helper.id));
            }

            foreach ((string id, string name, int cost, Color body, Color nose) skin in Skins)
            {
                if (AssetDatabase.LoadAssetAtPath<SkinData>(SkinPath(skin.id)) != null) continue;

                var data = ScriptableObject.CreateInstance<SkinData>();
                var serialized = new SerializedObject(data);
                serialized.FindProperty("id").stringValue = skin.id;
                serialized.FindProperty("displayName").stringValue = skin.name;
                serialized.FindProperty("cost").intValue = skin.cost;
                serialized.FindProperty("bodyColor").colorValue = skin.body;
                serialized.FindProperty("noseColor").colorValue = skin.nose;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(data, SkinPath(skin.id));
            }

            SkinLooks.Apply(DataFolder);   // IN-04: sombrero y diseño de cada skin (también en las que ya existían)

            AssetDatabase.SaveAssets();
            LinkConfig();
            AssetDatabase.SaveAssets();
        }

        // Las decoraciones nuevas entran al final de la lista del GameConfig (el orden es el de compra).
        private static void LinkConfig()
        {
            var config = Phase2SceneBuilder.LoadRequired<GameConfig>(Phase2SceneBuilder.ConfigPath);
            var serialized = new SerializedObject(config);

            if (serialized.FindProperty("decorations") == null) throw new InvalidOperationException("GameConfig no tiene la lista 'decorations'.");

            var assets = new List<Object>();
            foreach (DecorationSpec spec in Specs) assets.Add(Phase2SceneBuilder.LoadRequired<DecorationData>(DataPath(spec)));
            Phase7SceneBuilder.AppendMissing(serialized, "decorations", assets);

            if (serialized.FindProperty("helpers") == null) throw new InvalidOperationException("GameConfig no tiene la lista 'helpers'.");

            var helperAssets = new List<Object>();
            foreach ((string id, string name, int cost, float share) helper in Helpers) helperAssets.Add(Phase2SceneBuilder.LoadRequired<HelperData>(HelperPath(helper.id)));
            Phase7SceneBuilder.AppendMissing(serialized, "helpers", helperAssets);

            if (serialized.FindProperty("skins") == null) throw new InvalidOperationException("GameConfig no tiene la lista 'skins'.");

            var skinAssets = new List<Object>();
            foreach ((string id, string name, int cost, Color body, Color nose) skin in Skins) skinAssets.Add(Phase2SceneBuilder.LoadRequired<SkinData>(SkinPath(skin.id)));
            Phase7SceneBuilder.AppendMissing(serialized, "skins", skinAssets);

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
        }

        // ---------- Escena ----------

        internal static void BuildWorldPieces(Transform parent)
        {
            // Los dos pads del sector Almacén (junto al de la mejora de almacén): decoraciones y ayudantes.
            Phase8SceneBuilder.BuildDwellPad<DecorationBuyPad>(parent, "DecorationPad_Buy", new Vector3(PlazaBuilder.DecorX, 0f, PlazaBuilder.StoreRowZ), Phase8SceneBuilder.PadIcon.Decor);
            Phase8SceneBuilder.BuildDwellPad<SkinBuyPad>(parent, "SkinPad_Buy", new Vector3(PlazaBuilder.SkinX, 0f, PlazaBuilder.AttributeRow2Z), Phase8SceneBuilder.PadIcon.Skin);
            Phase8SceneBuilder.BuildDwellPad<TruckBuyPad>(parent, "TruckPad_Buy", new Vector3(PlazaBuilder.SkinX, 0f, PlazaBuilder.AttributeRow1Z), Phase8SceneBuilder.PadIcon.Truck);   // sector Atributos, junto a las skins
            Phase8SceneBuilder.BuildDwellPad<HelperBuyPad>(parent, "HelperPad_Buy", new Vector3(PlazaBuilder.HelperX, 0f, PlazaBuilder.StoreRowZ), Phase8SceneBuilder.PadIcon.Helper);

            var material = Phase2SceneBuilder.LoadRequired<Material>(Phase3SceneBuilder.PaletteMaterialPath);

            var root = new GameObject("Decorations");
            root.transform.SetParent(parent, false);
            var set = root.AddComponent<DecorationSet>();

            var items = new List<Object>();
            foreach (DecorationSpec spec in Specs)
            {
                var mesh = Phase2SceneBuilder.LoadRequired<Mesh>(MeshPath(spec));
                Transform item = PadBuilder.CreateMeshChild(root.transform, spec.Id, mesh, material, spec.Position);
                item.rotation = Quaternion.Euler(0f, spec.Yaw, 0f);
                item.localScale = Vector3.one * WorldScale;
                AddLife(item, spec.Id, material);
                item.gameObject.SetActive(false);   // DecorationSet la prende al comprarla
                items.Add(item.gameObject);
            }

            EditorUi.WireArray(set, "items", items);
        }

        // ---------- Vida (F-21) ----------

        // Lo que se mueve en cada decoración. Posiciones en el espacio de la malla (el ×1,6 de la escena las acompaña).
        private static void AddLife(Transform item, string id, Material material)
        {
            switch (id)
            {
                case "deco_lamp":   // luciérnagas que dan vueltas al farol
                    Orbiter(item, "Firefly_A", "part_firefly", material, new Vector3(0.78f, 2.4f, 0f), 0.55f, 0.35f, 0.25f, 0f, 1.2f);
                    Orbiter(item, "Firefly_B", "part_firefly", material, new Vector3(0.78f, 2.2f, 0f), 0.7f, 0.25f, 0.3f, 2.1f, 0.9f);
                    Orbiter(item, "Firefly_C", "part_firefly", material, new Vector3(0.78f, 2.65f, 0f), 0.5f, 0.45f, 0.2f, 4.2f, 1.5f);
                    break;

                case "deco_scarecrow":   // se mece, con un cuervo en el brazo
                    Motion(item.gameObject, DecorationMotionKind.Sway, Vector3.forward, 3f, 0.25f, 0f, 0f);
                    Hopper(item, "Crow", "part_crow", material, new Vector3(-0.65f, 1.68f, 0f), 0.08f, 0.4f);
                    break;

                case "deco_bench":   // un pajarito en el respaldo
                    Hopper(item, "Bird", "part_bird", material, new Vector3(0.5f, 1.27f, 0.34f), 0.1f, 0.5f);
                    break;

                case "deco_flowers":   // flores al viento y mariposas (el cantero queda quieto)
                    Transform flowers = Part(item, "Flowers", "part_flowers", material, new Vector3(0f, 0.2f, 0f));
                    Motion(flowers.gameObject, DecorationMotionKind.Sway, Vector3.forward, 4f, 0.35f, 0f, 0f);
                    Orbiter(item, "Butterfly_A", "part_butterfly", material, new Vector3(0f, 1.1f, 0f), 1.0f, 0.18f, 0.2f, 0f, 3.5f, 0.8f);
                    Orbiter(item, "Butterfly_B", "part_butterfly", material, new Vector3(0f, 1.4f, 0f), 0.7f, 0.13f, 0.25f, 3f, 4.2f, 0.8f);
                    break;

                case "deco_pond":   // dos patos nadando despacio
                    Orbiter(item, "Duck_A", "part_duck", material, new Vector3(0f, 0.15f, 0f), 0.9f, 0.1f, 0.015f, 0f, 0f, 0f);
                    Orbiter(item, "Duck_B", "part_duck", material, new Vector3(0f, 0.15f, 0f), 0.5f, 0.07f, 0.015f, 3.4f, 0f, 0f);
                    break;

                case "deco_windmill":
                    Spinner(item, "Blades", "part_windmill_blades", material, new Vector3(0f, 3f, -1f), 35f);
                    break;

                case "deco_well":   // el balde se hamaca colgado del eje
                    Transform bucket = Part(item, "Bucket", "part_well_bucket", material, new Vector3(0f, 1.95f, 0f));
                    Motion(bucket.gameObject, DecorationMotionKind.Sway, Vector3.forward, 12f, 0.4f, 0f, 0f);
                    break;

                case "deco_haystack":   // una gallina picoteando
                    Hopper(item, "Chicken", "part_chicken", material, new Vector3(0.5f, 0f, -1.3f), 0.08f, 0.9f);
                    break;
            }
        }

        private static Transform Part(Transform parent, string name, string partId, Material material, Vector3 localPosition)
        {
            return PadBuilder.CreateMeshChild(parent, name, Phase2SceneBuilder.LoadRequired<Mesh>(PartMeshPath(partId)), material, localPosition);
        }

        private static void Spinner(Transform item, string name, string partId, Material material, Vector3 position, float degreesPerSecond)
        {
            Transform part = Part(item, name, partId, material, position);
            Motion(part.gameObject, DecorationMotionKind.Spin, Vector3.forward, degreesPerSecond, 0f, 0f, 0f);
        }

        private static void Hopper(Transform item, string name, string partId, Material material, Vector3 position, float height, float speed)
        {
            Transform part = Part(item, name, partId, material, position);
            Motion(part.gameObject, DecorationMotionKind.Hop, Vector3.up, height, speed, 0f, position.x * 3f);
        }

        // Un bicho que da vueltas: un pivote que orbita (mira hacia donde va) con la malla adentro. Con 'pulseSpeed' > 0 la malla
        // además aletea (mariposa: achica el ancho) o brilla (luciérnaga: achica todo) según 'pulseAmount'.
        internal static void Orbiter(Transform item, string name, string partId, Material material, Vector3 center, float radius, float turnsPerSecond,
            float bob, float phase, float pulseSpeed, float pulseAmount = 0.5f)
        {
            var pivot = new GameObject(name);
            pivot.transform.SetParent(item, false);
            pivot.transform.localPosition = center;
            Motion(pivot, DecorationMotionKind.Orbit, Vector3.up, radius, turnsPerSecond, bob, phase);

            Transform part = Part(pivot.transform, "Mesh", partId, material, Vector3.zero);
            // La malla del pájaro mira a -z (así posa en el banco, de cara a la cámara); volando se da vuelta para ir con el pico adelante.
            if (partId == "part_bird") part.localRotation = Quaternion.Euler(0f, 180f, 0f);
            if (pulseSpeed > 0f)
            {
                Vector3 axes = partId == "part_butterfly" ? Vector3.right : partId == "part_bird" ? Vector3.up : Vector3.one;   // el pájaro aletea achicando el alto
                Motion(part.gameObject, DecorationMotionKind.Pulse, axes, pulseAmount, pulseSpeed, 0f, phase);
            }
        }

        internal static void Motion(GameObject target, DecorationMotionKind kind, Vector3 axis, float amount, float speed, float bob, float phase)
        {
            var motion = target.AddComponent<DecorationMotion>();
            var serialized = new SerializedObject(motion);
            serialized.FindProperty("kind").enumValueIndex = (int)kind;
            serialized.FindProperty("axis").vector3Value = axis;
            serialized.FindProperty("amount").floatValue = amount;
            serialized.FindProperty("speed").floatValue = speed;
            serialized.FindProperty("bob").floatValue = bob;
            serialized.FindProperty("phase").floatValue = phase;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // El dibujo del pad de compra (sobre la plataforma común de Phase8SceneBuilder): un mástil con una banderola roja y, al pie,
        // una maceta con una flor. 'y' es la altura de la superficie de la plataforma.
        internal static void AddPadIcon(PaletteMeshBuilder mesh, float y, Phase8SceneBuilder.PadIcon icon)
        {
            if (icon == Phase8SceneBuilder.PadIcon.Skin)
            {
                // V-17: un muñequito como el jugador (cuerpo redondo con su cara, mirando a la cámara) con corona dorada, y una
                // estrella a un lado: "cambiar de aspecto".
                Quaternion toCamera = Quaternion.Euler(0f, 180f, 0f);
                var body = new Vector3(0f, y + 0.66f, 0f);
                mesh.AddEllipsoid(body, new Vector3(0.42f, 0.64f, 0.42f), Quaternion.identity, 8, 16, Palette.CarrotOrange, null, true);
                mesh.AddTransformed(CharacterMeshes.Face(), body + new Vector3(0f, -0.1f, 0f), toCamera, 0.84f);
                mesh.AddEllipsoid(body + new Vector3(0f, 0.14f, -0.41f), new Vector3(0.07f, 0.06f, 0.05f), Quaternion.identity, 3, 8, Palette.White, null, true);
                mesh.AddCylinder(body + new Vector3(0f, 0.62f, 0f), 0.26f, 0.14f, 16, Quaternion.identity, Palette.WheatGold);
                for (int spike = 0; spike < 5; spike++)
                {
                    Vector3 around = Quaternion.Euler(0f, spike * 72f, 0f) * new Vector3(0f, 0f, 0.21f);
                    mesh.AddCone(body + new Vector3(0f, 0.68f, 0f) + around, 0.07f, body + new Vector3(0f, 0.88f, 0f) + around * 1.1f, 5, Palette.WheatGold);
                }

                mesh.AddBox(new Vector3(0.78f, y + 0.9f, 0f), new Vector3(0.34f, 0.34f, 0.08f), Quaternion.Euler(0f, 0f, 45f), Palette.Flower);
                mesh.AddBox(new Vector3(0.78f, y + 0.9f, 0f), new Vector3(0.34f, 0.34f, 0.08f), Quaternion.identity, Palette.Purple);
                return;
            }

            if (icon == Phase8SceneBuilder.PadIcon.Truck)
            {
                // V-17: el camión rojo de la primera mejora en miniatura, de costado (la cabina hacia +X), y una estrella dorada arriba ("mejorar").
                mesh.AddTransformed(MarketMeshes.BuildTruck(1), new Vector3(0f, y, 0f), Quaternion.Euler(0f, 90f, 0f), 0.42f);

                mesh.AddBox(new Vector3(0f, y + 1.3f, 0f), new Vector3(0.3f, 0.3f, 0.08f), Quaternion.Euler(0f, 0f, 45f), Palette.WheatGold);
                mesh.AddBox(new Vector3(0f, y + 1.3f, 0f), new Vector3(0.3f, 0.3f, 0.08f), Quaternion.identity, Palette.WheatGold);
                return;
            }

            if (icon == Phase8SceneBuilder.PadIcon.Helper)
            {
                // Un peón de frente: overol azul, cabeza, sombrero de paja y una horquilla al lado.
                mesh.AddBox(new Vector3(0f, y + 0.5f, 0f), new Vector3(0.6f, 0.8f, 0.34f), Quaternion.identity, Palette.Water);
                mesh.AddSphere(new Vector3(0f, y + 1.1f, 0f), 0.24f, Palette.CarrotOrange);
                mesh.AddCylinder(new Vector3(0f, y + 1.28f, 0f), 0.44f, 0.05f, 12, Quaternion.identity, Palette.WheatStraw);
                mesh.AddCone(new Vector3(0f, y + 1.3f, 0f), 0.26f, new Vector3(0f, y + 1.55f, 0f), 8, Palette.WheatStraw);
                mesh.AddStanding(new Vector3(0.62f, y, 0f), new Vector3(0.06f, 1.4f, 0.06f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(0.62f, y + 1.38f, 0f), new Vector3(0.34f, 0.06f, 0.06f), Quaternion.identity, Palette.Stone);
                return;
            }

            mesh.AddStanding(new Vector3(-0.35f, y, 0f), new Vector3(0.1f, 1.45f, 0.1f), Quaternion.identity, Palette.Wood);
            mesh.AddBox(new Vector3(0.03f, y + 1.2f, 0f), new Vector3(0.7f, 0.4f, 0.04f), Quaternion.identity, Palette.TomatoRed);
            mesh.AddCylinder(new Vector3(0.5f, y + 0.17f, 0f), 0.3f, 0.34f, 10, Quaternion.identity, Palette.CarrotDark);
            mesh.AddStanding(new Vector3(0.5f, y + 0.34f, 0f), new Vector3(0.05f, 0.4f, 0.05f), Quaternion.identity, Palette.LeafDark);
            mesh.AddSphere(new Vector3(0.5f, y + 0.82f, 0f), 0.16f, Palette.Flower);
        }
    }
}
