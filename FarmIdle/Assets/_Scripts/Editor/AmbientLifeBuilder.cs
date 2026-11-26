using UnityEngine;
using UnityEngine.Rendering;

namespace FarmIdle.EditorTools
{
    // Ambiente vivo: lo que se mueve en el mundo sin ser una decoración comprable. Todo cosmético, con el material de paleta único,
    // sin Instantiate en juego y sin asignaciones por cuadro (reusa DecorationMotion, que ya no anima lo que está fuera de la vista).
    //   - Nubes: la cámara mira desde arriba y no ve el cielo, así que son mallas que NO se dibujan y solo proyectan sombra
    //     (ShadowsOnly) con la luz del sol; CloudDrift las pasea y la sombra cruza el césped.
    //   - Pasto y arbustos sueltos que se mecen (Sway), repartidos por el césped libre.
    //   - Mariposas sobre el campo y pájaros que dan vueltas alto (mallas de DecorationBuilder).
    // Las posiciones salen de una semilla fija: la escena queda igual en cada corrida del builder.
    internal static class AmbientLifeBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";
        private const int Seed = 20261124;
        private const int CloudCount = 7;
        private const int SwayCount = 22;
        private const float CloudHeight = 18f;
        private const float CloudMinX = -70f, CloudMaxX = 70f;   // el recorrido de la SOMBRA; la nube se corre para caer ahí

        private static string CloudPath => MeshesFolder + "/SM_Cloud.asset";
        private static string BushPath => MeshesFolder + "/SM_SwayBush.asset";
        private static string TuftPath => MeshesFolder + "/SM_SwayTuft.asset";

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            // Nube: bolas blancas chatas por la escala del objeto; solo se ve su sombra.
            var cloud = new PaletteMeshBuilder();
            cloud.AddSphere(new Vector3(0f, 0f, 0f), 1.6f, Palette.White);
            cloud.AddSphere(new Vector3(1.6f, -0.1f, 0.3f), 1.2f, Palette.White);
            cloud.AddSphere(new Vector3(-1.5f, -0.2f, -0.2f), 1.1f, Palette.White);
            cloud.AddSphere(new Vector3(0.5f, 0.3f, -0.9f), 1.0f, Palette.White);
            cloud.AddSphere(new Vector3(-0.5f, 0.2f, 0.9f), 1.0f, Palette.White);
            Phase3SceneBuilder.SaveMesh(cloud.ToMesh("SM_Cloud"), CloudPath);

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

            BuildClouds(root.transform, material, random);
            BuildSwayers(root.transform, material, random);
            BuildCritters(root.transform, material);
        }

        private static void BuildClouds(Transform parent, Material material, System.Random random)
        {
            Light sun = Object.FindFirstObjectByType<Light>();
            Vector3 toGround = sun != null ? sun.transform.forward : new Vector3(-0.4f, -0.74f, 0.54f);
            float travel = CloudHeight / Mathf.Max(0.2f, -toGround.y);   // cuánto avanza el rayo del sol (en su dirección) desde la nube al suelo
            Vector2 shift = new Vector2(toGround.x, toGround.z) * travel;   // la sombra cae a 'shift' de la nube

            var group = new GameObject("Clouds");
            group.transform.SetParent(parent, false);

            Mesh mesh = Phase2SceneBuilder.LoadRequired<Mesh>(CloudPath);
            for (int i = 0; i < CloudCount; i++)
            {
                // Dónde cae la sombra: repartidas a lo largo del mapa (de sur a norte), cada una con su recorrido y su ritmo.
                float shadowZ = SceneryBuilder.SouthZ + (i + 0.5f) / CloudCount * (SceneryBuilder.NorthZ - SceneryBuilder.SouthZ) + SceneryBuilder.Range(random, -3f, 3f);
                float size = SceneryBuilder.Range(random, 1.7f, 2.6f);
                float speed = SceneryBuilder.Range(random, 0.5f, 1.1f);

                Transform cloud = PadBuilder.CreateMeshChild(group.transform, "Cloud" + i, mesh, material, new Vector3(0f, CloudHeight, shadowZ - shift.y));
                cloud.localScale = new Vector3(size, size * 0.45f, size * 0.85f);
                cloud.localRotation = Quaternion.Euler(0f, SceneryBuilder.Range(random, -25f, 25f), 0f);
                var renderer = cloud.GetComponent<MeshRenderer>();
                renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                renderer.receiveShadows = false;

                var drift = cloud.gameObject.AddComponent<CloudDrift>();
                drift.Configure(speed, CloudMinX - shift.x, CloudMaxX - shift.x, SceneryBuilder.Range(random, 0f, CloudMaxX - CloudMinX));
            }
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
