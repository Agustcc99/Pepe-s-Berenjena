using UnityEngine;

namespace FarmIdle.EditorTools
{
    // Ambiente vivo: lo que se mueve en el mundo sin ser una decoración comprable. Todo cosmético, con el material de paleta único,
    // sin Instantiate en juego y sin asignaciones por cuadro (reusa DecorationMotion, que ya no anima lo que está fuera de la vista).
    //   - Pasto y arbustos sueltos que se mecen (Sway), repartidos por el césped libre.
    //   - Mariposas sobre el campo y pájaros que dan vueltas alto (mallas de DecorationBuilder).
    // Las posiciones salen de una semilla fija: la escena queda igual en cada corrida del builder.
    internal static class AmbientLifeBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";
        private const int Seed = 20261124;
        private const int SwayCount = 22;

        private static string BushPath => MeshesFolder + "/SM_SwayBush.asset";
        private static string TuftPath => MeshesFolder + "/SM_SwayTuft.asset";

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            // Arbusto: dos bolas de hoja (el origen está en el suelo, así el mecido pivota en la base) y a veces una flor.
            var bush = new PaletteMeshBuilder();
            bush.AddSphere(new Vector3(0f, 0.4f, 0f), 0.55f, Palette.LeafLight);
            bush.AddSphere(new Vector3(0.42f, 0.3f, 0.18f), 0.4f, Palette.LeafLight);
            bush.AddSphere(new Vector3(-0.15f, 0.75f, -0.08f), 0.11f, Palette.Flower);
            Phase3SceneBuilder.SaveMesh(bush.ToMesh("SM_SwayBush"), BushPath);

            // Mata de pasto alto: seis briznas en abanico, más grandes que las del prado fijo.
            var tuft = new PaletteMeshBuilder();
            for (int blade = 0; blade < 6; blade++)
            {
                Quaternion turn = Quaternion.Euler(0f, blade * 60f, 0f);
                Vector3 foot = turn * new Vector3(0.1f, 0f, 0f);
                tuft.AddCone(foot, 0.08f, foot + turn * new Vector3(0.2f, 0.75f + (blade % 2) * 0.2f, 0f), 3, blade % 2 == 0 ? Palette.LeafLight : Palette.LeafDark);
            }

            Phase3SceneBuilder.SaveMesh(tuft.ToMesh("SM_SwayTuft"), TuftPath);
        }

        internal static void Build(Material material)
        {
            var root = new GameObject("AmbientLife");
            var random = new System.Random(Seed);

            // Las sombras de nubes se sacaron (V-13: en celular salían con borde duro, como manchas). Se gastan los números que
            // usaban para que el pasto y los arbustos sigan en el mismo lugar.
            for (int i = 0; i < 35; i++) random.NextDouble();

            BuildSwayers(root.transform, material, random);
            BuildCritters(root.transform, material);
        }

        // Pasto alto y arbustos en el césped libre (fuera de lo que ya ocupa algo), a buena distancia entre sí.
        private static void BuildSwayers(Transform parent, Material material, System.Random random)
        {
            var group = new GameObject("Swayers");
            group.transform.SetParent(parent, false);

            Mesh bush = Phase2SceneBuilder.LoadRequired<Mesh>(BushPath);
            Mesh tuft = Phase2SceneBuilder.LoadRequired<Mesh>(TuftPath);
            var placed = new System.Collections.Generic.List<Vector2>();

            for (int attempt = 0; attempt < 600 && placed.Count < SwayCount; attempt++)
            {
                float x = SceneryBuilder.Range(random, SceneryBuilder.WestX + 1.5f, SceneryBuilder.EastX - 1.5f);
                float z = SceneryBuilder.Range(random, SceneryBuilder.SouthZ + 1.5f, SceneryBuilder.NorthZ - 1.5f);
                if (SceneryBuilder.IsBusy(x, z)) continue;
                if (Mathf.Abs(x) < 7.5f && z > -7f && z < 14f) continue;   // alrededor del campo inicial y el puesto no tapan nada

                bool tooClose = false;
                foreach (Vector2 other in placed)
                {
                    if ((other - new Vector2(x, z)).sqrMagnitude < 9f) { tooClose = true; break; }
                }

                if (tooClose) continue;

                bool isBush = placed.Count % 3 == 0;
                placed.Add(new Vector2(x, z));

                Transform piece = PadBuilder.CreateMeshChild(group.transform, (isBush ? "SwayBush" : "SwayTuft") + placed.Count, isBush ? bush : tuft, material, new Vector3(x, 0f, z));
                piece.localRotation = Quaternion.Euler(0f, SceneryBuilder.Range(random, 0f, 360f), 0f);
                float scale = SceneryBuilder.Range(random, 0.9f, 1.4f);
                piece.localScale = Vector3.one * scale;

                // Eje horizontal (hacia adelante de la pieza, que ya va girada al azar): se inclina de lado a lado.
                DecorationBuilder.Motion(piece.gameObject, DecorationMotionKind.Sway, Vector3.forward,
                    isBush ? 2.5f : 6f, SceneryBuilder.Range(random, isBush ? 0.18f : 0.35f, isBush ? 0.3f : 0.6f), 0f, SceneryBuilder.Range(random, 0f, 6.28f));
            }
        }

        // Mariposas bajas sobre el campo y los costados, y pájaros que dan vueltas alto (más grandes para que se vean desde la cámara).
        private static void BuildCritters(Transform parent, Material material)
        {
            var group = new GameObject("Critters");
            group.transform.SetParent(parent, false);

            //                      nombre         malla              centro                      radio  vueltas/s bob   fase  aleteo/s
            Critter(group.transform, material, "Butterfly_A", "part_butterfly", new Vector3(-6.5f, 1.2f, 2.5f), 1.6f, 0.15f, 0.25f, 0.0f, 3.6f, 1f);
            Critter(group.transform, material, "Butterfly_B", "part_butterfly", new Vector3(6.8f, 1.5f, -1.5f), 1.3f, 0.12f, 0.30f, 2.0f, 4.1f, 1f);
            Critter(group.transform, material, "Butterfly_C", "part_butterfly", new Vector3(0.5f, 1.6f, 9.5f), 2.1f, 0.10f, 0.30f, 4.0f, 3.8f, 1f);
            Critter(group.transform, material, "Butterfly_D", "part_butterfly", new Vector3(-10.5f, 1.3f, -12.5f), 1.8f, 0.11f, 0.25f, 1.0f, 4.3f, 1f);
            Critter(group.transform, material, "Bird_A", "part_bird", new Vector3(-3f, 5.5f, 3f), 8f, 0.025f, 0.6f, 0.0f, 2.2f, 2.6f);
            Critter(group.transform, material, "Bird_B", "part_bird", new Vector3(5f, 6f, 10f), 6.5f, 0.03f, 0.5f, 3.0f, 2.6f, 2.6f);
        }

        private static void Critter(Transform parent, Material material, string name, string partId, Vector3 center, float radius, float turnsPerSecond,
            float bob, float phase, float flapSpeed, float scale)
        {
            DecorationBuilder.Orbiter(parent, name, partId, material, center, radius, turnsPerSecond, bob, phase, flapSpeed, 0.5f);
            parent.Find(name).localScale = Vector3.one * scale;
        }
    }
}
