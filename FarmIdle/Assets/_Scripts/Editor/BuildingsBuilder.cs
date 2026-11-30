using UnityEngine;
using UnityEngine.Rendering;

namespace FarmIdle.EditorTools
{
    // V-14: las construcciones de la granja: la casa (al oeste del puesto) y el galpón rojo con su silo (al este). Estáticas, con el
    // material de paleta único, una malla por lado (la cámara descarta la que no ve) y cajas de colisión para que no se atraviesen.
    // Miran al sur, hacia la cámara. Es una biblioteca de SceneryBuilder, que además deja libre su terreno en Busy.
    internal static class BuildingsBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";
        private const string HouseMeshPath = MeshesFolder + "/SM_Farmhouse.asset";
        private const string BarnMeshPath = MeshesFolder + "/SM_Barn.asset";

        internal static readonly Vector3 HousePosition = new Vector3(-13.6f, 0f, -1.2f);
        internal static readonly Vector3 BarnPosition = new Vector3(13.6f, 0f, -2f);
        private static readonly Vector3 SiloOffset = new Vector3(4.3f, 0f, 0.6f);   // desde el galpón

        private const float HouseWidth = 4.2f, HouseDepth = 3f, HouseWall = 2.3f;
        private const float BarnWidth = 4.6f, BarnDepth = 3.8f;
        private const float SiloRadius = 1.1f, SiloHeight = 4f;
        private const float HiddenStrip = 1.3f;   // la colisión sigue esto hacia el norte: ahí el edificio taparía al jugador

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);
            Phase3SceneBuilder.SaveMesh(BuildHouse().ToMesh("SM_Farmhouse"), HouseMeshPath);
            Phase3SceneBuilder.SaveMesh(BuildBarn().ToMesh("SM_Barn"), BarnMeshPath);
        }

        internal static void Build(Transform parent, Material material)
        {
            Transform house = Place(parent, "Farmhouse", HouseMeshPath, material, HousePosition);
            AddCollider(house, Vector3.zero, HouseWidth, HouseDepth);

            Transform barn = Place(parent, "Barn", BarnMeshPath, material, BarnPosition);
            AddCollider(barn, Vector3.zero, BarnWidth, BarnDepth);
            AddCollider(barn, SiloOffset, SiloRadius * 2f, SiloRadius * 2f);
        }

        private static Transform Place(Transform parent, string name, string meshPath, Material material, Vector3 position)
        {
            Transform building = PadBuilder.CreateMeshChild(parent, name, Phase2SceneBuilder.LoadRequired<Mesh>(meshPath), material, position);
            building.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;
            building.gameObject.isStatic = true;
            return building;
        }

        private static void AddCollider(Transform building, Vector3 at, float width, float depth)
        {
            var box = building.gameObject.AddComponent<BoxCollider>();
            box.center = at + new Vector3(0f, 1f, HiddenStrip * 0.5f);
            box.size = new Vector3(width + 0.2f, 2f, depth + 0.2f + HiddenStrip);
        }

        // ---------- Casa ----------

        // Paredes crema, techo de tejas a dos aguas (la cumbrera de este a oeste, así se ve la caída de adelante), chimenea, puerta y
        // ventanas con maceteros.
        private static PaletteMeshBuilder BuildHouse()
        {
            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;
            float halfWidth = HouseWidth * 0.5f, halfDepth = HouseDepth * 0.5f, front = -halfDepth;

            mesh.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(HouseWidth + 0.2f, 0.24f, HouseDepth + 0.2f), none, Palette.Stone);   // zócalo
            mesh.AddBox(new Vector3(0f, HouseWall * 0.5f, 0f), new Vector3(HouseWidth, HouseWall, HouseDepth), none, Palette.Cream);
            foreach (float x in new[] { -halfWidth, halfWidth })
            {
                foreach (float z in new[] { -halfDepth, halfDepth })
                {
                    mesh.AddBox(new Vector3(x, HouseWall * 0.5f, z), new Vector3(0.16f, HouseWall, 0.16f), none, Palette.Wood);   // esquineros
                }
            }

            // Los hastiales (triángulos de pared) y las dos caídas del techo, con una teja marcada a media altura.
            const float rise = 1.15f, eave = 0.2f, overhang = 0.25f;
            var gable = new[] { new Vector3(-halfWidth, HouseWall, -halfDepth), new Vector3(-halfWidth, HouseWall + rise, 0f), new Vector3(-halfWidth, HouseWall, halfDepth) };
            mesh.AddPrism(gable, new Vector3(HouseWidth, 0f, 0f), Palette.Cream);

            float run = halfDepth + eave;
            float slopeRise = rise * run / halfDepth;
            float slopeLength = Mathf.Sqrt(run * run + slopeRise * slopeRise);
            float angle = Mathf.Atan2(slopeRise, run) * Mathf.Rad2Deg;
            float ridgeY = HouseWall + rise;
            foreach (float side in new[] { -1f, 1f })
            {
                Quaternion tilt = Quaternion.Euler(side * angle, 0f, 0f);
                var middle = new Vector3(0f, ridgeY - slopeRise * 0.5f + 0.08f, side * run * 0.5f);
                mesh.AddBox(middle, new Vector3(HouseWidth + overhang * 2f, 0.14f, slopeLength), tilt, Palette.CarrotDark);
                foreach (float along in new[] { -0.25f, 0f, 0.25f })   // hileras de tejas
                {
                    mesh.AddBox(middle + tilt * new Vector3(0f, 0.085f, along * slopeLength), new Vector3(HouseWidth + overhang * 2f, 0.04f, 0.07f), tilt, Palette.CarrotOrange);
                }
            }

            mesh.AddBox(new Vector3(0f, ridgeY + 0.14f, 0f), new Vector3(HouseWidth + overhang * 2f + 0.1f, 0.16f, 0.24f), none, Palette.Wood);   // cumbrera

            // Chimenea.
            mesh.AddBox(new Vector3(1.25f, ridgeY - 0.05f, 0.45f), new Vector3(0.5f, 1.3f, 0.5f), none, Palette.Stone);
            mesh.AddBox(new Vector3(1.25f, ridgeY + 0.66f, 0.45f), new Vector3(0.64f, 0.14f, 0.64f), none, Palette.SoilDark);

            // Puerta con marco, picaporte y escalón.
            mesh.AddBox(new Vector3(0f, 0.78f, front - 0.02f), new Vector3(0.96f, 1.5f, 0.08f), none, Palette.White);
            mesh.AddBox(new Vector3(0f, 0.74f, front - 0.06f), new Vector3(0.76f, 1.36f, 0.08f), none, Palette.Wood);
            mesh.AddSphere(new Vector3(0.24f, 0.72f, front - 0.12f), 0.06f, Palette.WheatGold);
            mesh.AddBox(new Vector3(0f, 0.08f, front - 0.35f), new Vector3(1.3f, 0.16f, 0.5f), none, Palette.Stone);

            foreach (float x in new[] { -1.35f, 1.35f })
            {
                AddWindow(mesh, new Vector3(x, 1.1f, front), none);
                mesh.AddBox(new Vector3(x, 0.62f, front - 0.14f), new Vector3(0.86f, 0.18f, 0.22f), none, Palette.Wood);   // macetero
                for (int f = -1; f <= 1; f++)
                {
                    mesh.AddSphere(new Vector3(x + f * 0.27f, 0.76f, front - 0.16f), 0.11f, f == 0 ? Palette.WheatGold : Palette.Flower);
                }
            }

            foreach (float side in new[] { -1f, 1f }) AddWindow(mesh, new Vector3(side * halfWidth, 1.1f, 0f), Quaternion.Euler(0f, -side * 90f, 0f));

            // Al costado: dos barriles y el buzón.
            AddBarrel(mesh, new Vector3(-halfWidth - 0.55f, 0f, front + 0.4f));
            AddBarrel(mesh, new Vector3(-halfWidth - 0.45f, 0f, front + 1.25f));
            mesh.AddBox(new Vector3(halfWidth + 0.5f, 0.4f, front - 0.1f), new Vector3(0.12f, 0.8f, 0.12f), none, Palette.Wood);
            mesh.AddBox(new Vector3(halfWidth + 0.5f, 0.92f, front - 0.1f), new Vector3(0.34f, 0.3f, 0.5f), none, Palette.TomatoRed);
            return mesh;
        }

        // Una ventana sobre una pared: 'facing' gira la que mira al sur hacia la pared que sea.
        private static void AddWindow(PaletteMeshBuilder mesh, Vector3 onWall, Quaternion facing)
        {
            mesh.AddBox(onWall + facing * new Vector3(0f, 0f, -0.02f), new Vector3(0.78f, 0.72f, 0.08f), facing, Palette.Wood);
            mesh.AddBox(onWall + facing * new Vector3(0f, 0f, -0.05f), new Vector3(0.62f, 0.56f, 0.08f), facing, Palette.Water);
            mesh.AddBox(onWall + facing * new Vector3(0f, 0f, -0.1f), new Vector3(0.06f, 0.56f, 0.04f), facing, Palette.White);
            mesh.AddBox(onWall + facing * new Vector3(0f, 0f, -0.1f), new Vector3(0.62f, 0.06f, 0.04f), facing, Palette.White);
        }

        private static void AddBarrel(PaletteMeshBuilder mesh, Vector3 at)
        {
            mesh.AddCylinder(at + Vector3.up * 0.4f, 0.34f, 0.8f, 8, Quaternion.identity, Palette.Wood);
            foreach (float y in new[] { 0.22f, 0.6f }) mesh.AddCylinder(at + Vector3.up * y, 0.36f, 0.08f, 8, Quaternion.identity, Palette.Stone);
            mesh.AddCylinder(at + Vector3.up * 0.81f, 0.26f, 0.03f, 8, Quaternion.identity, Palette.SoilLight);
        }

        // ---------- Galpón y silo ----------

        // El galpón clásico: frente rojo con techo quebrado, portón con cruces blancas y ventana del altillo; al lado el silo y fardos.
        private static PaletteMeshBuilder BuildBarn()
        {
            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;
            float halfWidth = BarnWidth * 0.5f, halfDepth = BarnDepth * 0.5f, front = -halfDepth;

            // El contorno del frente, de abajo a la izquierda y en sentido antihorario.
            var outline = new[]
            {
                new Vector2(-halfWidth, 0f), new Vector2(halfWidth, 0f), new Vector2(halfWidth, 2.1f),
                new Vector2(halfWidth * 0.72f, 3.15f), new Vector2(0f, 3.8f), new Vector2(-halfWidth * 0.72f, 3.15f), new Vector2(-halfWidth, 2.1f)
            };

            var face = new Vector3[outline.Length];
            for (int i = 0; i < outline.Length; i++) face[i] = new Vector3(outline[i].x, outline[i].y, front);
            mesh.AddPrism(face, new Vector3(0f, 0f, BarnDepth), Palette.TomatoRed);

            // Techo: una losa por cada tramo inclinado, que sobresale adelante y atrás, con el canto blanco al frente.
            for (int i = 2; i < outline.Length - 1; i++)
            {
                Vector2 a = outline[i], b = outline[i + 1];
                Vector2 delta = b - a;
                Vector2 middle = (a + b) * 0.5f;
                Quaternion tilt = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
                Vector3 lift = tilt * new Vector3(0f, -0.08f, 0f);   // hacia afuera del galpón (el contorno gira al revés que la losa)
                mesh.AddBox(new Vector3(middle.x, middle.y, 0f) + lift, new Vector3(delta.magnitude + 0.22f, 0.16f, BarnDepth + 0.4f), tilt, Palette.Stone);
                mesh.AddBox(new Vector3(middle.x, middle.y, front - 0.2f) + lift, new Vector3(delta.magnitude + 0.22f, 0.18f, 0.08f), tilt, Palette.White);
            }

            mesh.AddBox(new Vector3(0f, 3.98f, 0f), new Vector3(0.2f, 0.14f, BarnDepth + 0.46f), none, Palette.White);   // cumbrera

            foreach (float x in new[] { -halfWidth, halfWidth })
            {
                mesh.AddBox(new Vector3(x, 1.05f, front), new Vector3(0.18f, 2.1f, 0.18f), none, Palette.White);   // esquineros
            }

            // Portón de dos hojas con marco y cruces.
            mesh.AddBox(new Vector3(0f, 0.86f, front - 0.03f), new Vector3(2.16f, 1.72f, 0.08f), none, Palette.White);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                mesh.AddBox(new Vector3(x, 0.8f, front - 0.07f), new Vector3(0.88f, 1.48f, 0.08f), none, Palette.TomatoDark);
                foreach (float lean in new[] { -31f, 31f })
                {
                    mesh.AddBox(new Vector3(x, 0.8f, front - 0.12f), new Vector3(0.1f, 1.66f, 0.04f), Quaternion.Euler(0f, 0f, lean), Palette.White);
                }
            }

            // Ventana del altillo con heno asomando.
            mesh.AddBox(new Vector3(0f, 2.55f, front - 0.03f), new Vector3(1.02f, 0.82f, 0.08f), none, Palette.White);
            mesh.AddBox(new Vector3(0f, 2.55f, front - 0.07f), new Vector3(0.82f, 0.62f, 0.08f), none, Palette.SoilDark);
            mesh.AddBox(new Vector3(0f, 2.34f, front - 0.14f), new Vector3(0.7f, 0.22f, 0.14f), none, Palette.WheatGold);

            AddSilo(mesh, SiloOffset);
            AddBale(mesh, new Vector3(-halfWidth - 0.65f, 0f, front + 0.55f), 15f);
            AddBale(mesh, new Vector3(-halfWidth - 0.75f, 0f, front + 1.55f), -10f);
            AddBale(mesh, new Vector3(-halfWidth - 0.7f, 0.62f, front + 1.05f), 5f);
            return mesh;
        }

        private static void AddSilo(PaletteMeshBuilder mesh, Vector3 at)
        {
            Quaternion none = Quaternion.identity;
            mesh.AddCylinder(at + Vector3.up * 0.15f, SiloRadius + 0.12f, 0.3f, 12, none, Palette.Stone);
            mesh.AddCylinder(at + Vector3.up * (SiloHeight * 0.5f), SiloRadius, SiloHeight, 12, none, Palette.Cream);
            foreach (float y in new[] { 1.2f, 2.5f, 3.8f }) mesh.AddCylinder(at + Vector3.up * y, SiloRadius + 0.05f, 0.16f, 12, none, Palette.TomatoRed);
            mesh.AddCone(at + Vector3.up * SiloHeight, SiloRadius + 0.14f, at + Vector3.up * (SiloHeight + 1.1f), 12, Palette.TomatoRed);
            mesh.AddSphere(at + Vector3.up * (SiloHeight + 1.14f), 0.16f, Palette.WheatGold);

            // Escalera al frente.
            float z = -SiloRadius - 0.1f;
            foreach (float x in new[] { -0.22f, 0.22f }) mesh.AddBox(at + new Vector3(x, 2f, z), new Vector3(0.06f, 3.7f, 0.06f), none, Palette.Wood);
            for (float y = 0.5f; y < 3.8f; y += 0.4f) mesh.AddBox(at + new Vector3(0f, y, z), new Vector3(0.44f, 0.05f, 0.05f), none, Palette.Wood);
        }

        // Un fardo cuadrado atado con dos sogas.
        private static void AddBale(PaletteMeshBuilder mesh, Vector3 at, float yaw)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 center = at + Vector3.up * 0.31f;
            mesh.AddBox(center, new Vector3(0.95f, 0.62f, 0.7f), turn, Palette.WheatGold);
            foreach (float x in new[] { -0.24f, 0.24f }) mesh.AddBox(center + turn * new Vector3(x, 0f, 0f), new Vector3(0.07f, 0.65f, 0.73f), turn, Palette.WheatStraw);
        }
    }
}
