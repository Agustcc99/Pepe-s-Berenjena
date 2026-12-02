using UnityEngine;

namespace FarmIdle.EditorTools
{
    // V-16: formas de los cultivos que no tienen arte de Kenney (calabaza, choclo, berenjena, sandía, girasol) y del atado de trigo.
    // Las usan el producto que se apila (Phase4SceneBuilder) y la planta madura (Phase3SceneBuilder), así la cosecha se ve igual
    // en la parcela y en la mochila. Todo es una sola malla de paleta por pieza (sin materiales nuevos); los detalles (rayas,
    // granos, surcos) salen de pintar los gajos del elipsoide, no de piezas de más.
    // Cada forma se arma en su espacio local y se coloca con 'position' + 'rotation'; 'size' escala todo.
    internal static class CropShapes
    {
        internal static int MelonLight { get; private set; }
        internal static int PumpkinLight { get; private set; }
        internal static int Husk { get; private set; }
        internal static int Kernel { get; private set; }
        internal static int EggplantShine { get; private set; }
        internal static int Petal { get; private set; }
        internal static int Seed { get; private set; }

        // Tiene que correr después de KenneyArt.Prepare y SceneryBuilder.Prepare y antes de escribir la textura de la paleta.
        internal static void Prepare()
        {
            MelonLight = Palette.Register(new Color32(0x9C, 0xD0, 0x5A, 255));
            PumpkinLight = Palette.Register(new Color32(0xFF, 0xA8, 0x3D, 255));
            Husk = Palette.Register(new Color32(0xC8, 0xE3, 0x8E, 255));
            Kernel = Palette.Register(new Color32(0xFF, 0xE0, 0x6E, 255));
            EggplantShine = Palette.Register(new Color32(0x93, 0x52, 0xBF, 255));
            Petal = Palette.Register(new Color32(0xFF, 0xD8, 0x4D, 255));
            Seed = Palette.Register(new Color32(0x4E, 0x34, 0x2B, 255));
        }

        private static void Check()
        {
            if (Seed == 0) throw new System.InvalidOperationException("CropShapes.Prepare tiene que correr antes de armar las mallas.");
        }

        // Hoja: rombo chato y facetado que sale de 'basePoint' hacia +Z local.
        internal static void Leaf(PaletteMeshBuilder mesh, Vector3 basePoint, Quaternion rotation, float length, float width, int color)
        {
            mesh.AddEllipsoid(basePoint + rotation * new Vector3(0f, 0f, length * 0.5f), new Vector3(width * 0.5f, 0.014f, length * 0.5f), rotation, 3, 6, color);
        }

        // Calabaza: ocho gajos abultados alrededor de un centro, alternando dos naranjas, con tallo curvo y una hojita.
        // El eje de la calabaza es el Y local; 'size' es el radio.
        internal static void Pumpkin(PaletteMeshBuilder mesh, Vector3 position, Quaternion rotation, float size)
        {
            Check();
            float height = size * 0.82f;
            mesh.AddEllipsoid(position, new Vector3(size * 0.8f, height, size * 0.8f), rotation, 5, 10, Palette.CarrotDark);

            const int lobes = 8;
            for (int i = 0; i < lobes; i++)
            {
                Quaternion around = rotation * Quaternion.Euler(0f, i * 360f / lobes, 0f);
                mesh.AddEllipsoid(position + around * new Vector3(size * 0.5f, 0f, 0f), new Vector3(size * 0.5f, height, size * 0.42f), around, 5, 8,
                    i % 2 == 0 ? Palette.CarrotOrange : PumpkinLight);
            }

            Vector3 top = position + rotation * new Vector3(0f, height * 0.92f, 0f);
            Quaternion bend = rotation * Quaternion.Euler(0f, 0f, -18f);
            mesh.AddCylinder(top + bend * new Vector3(0f, size * 0.14f, 0f), size * 0.09f, size * 0.3f, 6, bend, Palette.LeafDark);
            Vector3 tip = top + bend * new Vector3(0f, size * 0.29f, 0f);
            Quaternion hook = rotation * Quaternion.Euler(0f, 0f, -70f);
            mesh.AddCylinder(tip + hook * new Vector3(0f, size * 0.06f, 0f), size * 0.075f, size * 0.14f, 6, hook, Palette.Wood);
            Leaf(mesh, top, rotation * Quaternion.Euler(-25f, 140f, 0f), size * 0.7f, size * 0.45f, Palette.LeafLight);
        }

        // Choclo: mazorca a lo largo del Y local (desde la base), con hileras de granos de dos amarillos y tres chalas abiertas.
        internal static void Corn(PaletteMeshBuilder mesh, Vector3 basePoint, Quaternion rotation, float length)
        {
            Check();
            float radius = length * 0.24f;
            var rows = new int[10];
            for (int i = 0; i < rows.Length; i++) rows[i] = i % 2 == 0 ? Palette.WheatGold : Kernel;
            mesh.AddEllipsoid(basePoint + rotation * new Vector3(0f, length * 0.5f, 0f), new Vector3(radius, length * 0.5f, radius), rotation, 7, rows.Length, Palette.WheatGold, rows);

            for (int i = 0; i < 3; i++)
            {
                // Chala pelada: sale de la base hacia afuera y para atrás (lejos de la punta), como el dibujo clásico del choclo.
                Quaternion husk = rotation * Quaternion.Euler(0f, i * 120f + 30f, 0f) * Quaternion.Euler(0f, 0f, -140f);
                Vector3 offset = rotation * Quaternion.Euler(0f, i * 120f + 30f, 0f) * new Vector3(radius * 0.5f, length * 0.06f, 0f);
                mesh.AddEllipsoid(basePoint + offset + husk * new Vector3(0f, length * 0.24f, 0f), new Vector3(radius * 0.14f, length * 0.27f, radius * 0.7f),
                    husk, 4, 6, i == 1 ? Palette.LeafLight : Husk);
            }

            Vector3 top = basePoint + rotation * new Vector3(0f, length, 0f);
            mesh.AddCone(top - rotation * new Vector3(0f, length * 0.04f, 0f), radius * 0.45f, top + rotation * new Vector3(0f, length * 0.14f, 0f), 5, Palette.WheatStraw);
            mesh.AddCylinder(basePoint - rotation * new Vector3(0f, length * 0.04f, 0f), radius * 0.45f, length * 0.12f, 6, rotation, Palette.LeafDark);
        }

        // Berenjena: cuelga del cabo hacia -Y local. Cuerpo de dos elipsoides (fino arriba, panzón abajo) con un brillo, y el
        // cáliz verde de cinco puntas con el cabo.
        internal static void Eggplant(PaletteMeshBuilder mesh, Vector3 stemPoint, Quaternion rotation, float size)
        {
            Check();
            var shine = new int[8];
            for (int i = 0; i < shine.Length; i++) shine[i] = i == 1 ? EggplantShine : Palette.Purple;

            // Gota: panza redonda abajo y un cono que se afina hasta el cabo (con dos elipsoides quedaba cintura y parecía un maní).
            mesh.AddEllipsoid(stemPoint + rotation * new Vector3(0f, -size * 0.74f, 0f), new Vector3(size * 0.34f, size * 0.4f, size * 0.34f), rotation, 6, 8, Palette.Purple, shine);
            mesh.AddCone(stemPoint + rotation * new Vector3(0f, -size * 0.72f, 0f), size * 0.31f, stemPoint + rotation * new Vector3(0f, size * 0.02f, 0f), 8, Palette.Purple);
            mesh.AddEllipsoid(stemPoint + rotation * new Vector3(0f, -size * 0.2f, 0f), new Vector3(size * 0.15f, size * 0.18f, size * 0.15f), rotation, 4, 8, Palette.Purple);

            mesh.AddEllipsoid(stemPoint + rotation * new Vector3(0f, -size * 0.06f, 0f), new Vector3(size * 0.2f, size * 0.1f, size * 0.2f), rotation, 3, 6, Palette.LeafDark);
            for (int i = 0; i < 5; i++)
            {
                Quaternion sepal = rotation * Quaternion.Euler(0f, i * 72f, 0f) * Quaternion.Euler(120f, 0f, 0f);
                Vector3 root = stemPoint + rotation * Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, -size * 0.04f, size * 0.12f);
                mesh.AddCone(root, size * 0.07f, root + sepal * new Vector3(0f, size * 0.3f, 0f), 4, Palette.LeafDark);
            }

            mesh.AddCylinder(stemPoint + rotation * new Vector3(0f, size * 0.1f, 0f), size * 0.05f, size * 0.24f, 6, rotation, Palette.LeafLight);
        }

        // Sandía: elipsoide largo a lo largo del X local, con rayas oscuras y claras pintadas en los gajos y el cabito en una punta.
        internal static void Watermelon(PaletteMeshBuilder mesh, Vector3 center, Quaternion rotation, float size)
        {
            Check();
            var stripes = new int[16];
            for (int i = 0; i < stripes.Length; i++) stripes[i] = i % 4 < 2 ? Palette.LeafDark : MelonLight;

            Quaternion along = rotation * Quaternion.Euler(0f, 0f, 90f);
            mesh.AddEllipsoid(center, new Vector3(size, size * 1.22f, size), along, 8, stripes.Length, Palette.LeafDark, stripes);
            Vector3 end = center + rotation * new Vector3(size * 1.2f, 0f, 0f);
            mesh.AddCylinder(end, size * 0.07f, size * 0.18f, 5, along, Palette.Wood);
        }

        // Cabeza de girasol: la cara mira hacia +Y local. Disco de semillas en dos marrones, dos coronas de pétalos y el dorso verde.
        internal static void SunflowerHead(PaletteMeshBuilder mesh, Vector3 center, Quaternion rotation, float radius)
        {
            Check();
            var seeds = new int[12];
            for (int i = 0; i < seeds.Length; i++) seeds[i] = i % 2 == 0 ? Seed : Palette.Wood;
            mesh.AddEllipsoid(center + rotation * new Vector3(0f, radius * 0.06f, 0f), new Vector3(radius * 0.48f, radius * 0.12f, radius * 0.48f), rotation, 4, seeds.Length, Seed, seeds);

            for (int layer = 0; layer < 2; layer++)
            {
                const int petals = 12;
                for (int i = 0; i < petals; i++)
                {
                    float angle = i * 360f / petals + layer * 15f;
                    Quaternion petal = rotation * Quaternion.Euler(0f, angle, 0f) * Quaternion.Euler(layer == 0 ? -8f : 6f, 0f, 0f);
                    Vector3 offset = petal * new Vector3(0f, 0f, radius * 0.68f);
                    mesh.AddEllipsoid(center + offset + rotation * new Vector3(0f, layer == 0 ? 0.0f : -radius * 0.04f, 0f),
                        new Vector3(radius * 0.17f, radius * 0.04f, radius * 0.34f), petal, 3, 6, layer == 0 ? Petal : Palette.WheatGold);
                }
            }

            mesh.AddEllipsoid(center + rotation * new Vector3(0f, -radius * 0.1f, 0f), new Vector3(radius * 0.5f, radius * 0.14f, radius * 0.5f), rotation, 3, 10, Palette.LeafDark);
        }

        // Atado de trigo acostado a lo largo del X local: tallos de paja con espigas facetadas en una punta y un lazo rojo.
        internal static void WheatBundle(PaletteMeshBuilder mesh, Vector3 center, Quaternion rotation, float size)
        {
            Check();
            Vector2[] stalks =
            {
                new Vector2(0f, 0f), new Vector2(0.06f, 0.05f), new Vector2(0.06f, -0.05f), new Vector2(-0.06f, 0.05f),
                new Vector2(-0.06f, -0.05f), new Vector2(0.0f, 0.075f), new Vector2(0.0f, -0.075f)
            };

            for (int i = 0; i < stalks.Length; i++)
            {
                // Abanico: los tallos se abren un poco hacia la punta de las espigas.
                Quaternion fan = rotation * Quaternion.Euler(0f, -stalks[i].y * 45f, stalks[i].x * 45f);
                Vector3 root = center + rotation * new Vector3(0f, stalks[i].x * size, stalks[i].y * size);
                mesh.AddCylinder(root + fan * new Vector3(-0.08f * size, 0f, 0f), 0.022f * size, 0.5f * size, 5, fan * Quaternion.Euler(0f, 0f, 90f), Palette.WheatStraw);
                Vector3 ear = root + fan * new Vector3(0.26f * size, 0f, 0f);
                mesh.AddEllipsoid(ear, new Vector3(0.11f * size, 0.04f * size, 0.04f * size), fan, 4, 6, i % 2 == 0 ? Palette.WheatGold : Petal);
                mesh.AddCone(ear + fan * new Vector3(0.09f * size, 0f, 0f), 0.018f * size, ear + fan * new Vector3(0.15f * size, 0f, 0f), 4, Palette.WheatGold);
            }

            mesh.AddCylinder(center + rotation * new Vector3(-0.02f * size, 0f, 0f), 0.095f * size, 0.05f * size, 10, rotation * Quaternion.Euler(0f, 0f, 90f), Palette.TomatoRed);
        }
    }
}
