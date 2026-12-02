using UnityEngine;

namespace FarmIdle.EditorTools
{
    // V-16: la cara del muñeco y los sombreros de las skins como mallas de paleta (antes eran primitivas sueltas y no había cara).
    // Medidas en el espacio del cuerpo ("Visual": cápsula de radio 0,5 y alto 2, el frente es +Z).
    // Los sombreros se pintan en blanco (y en gris para las sombras): PlayerSkinView les pone el color de la skin con un
    // MaterialPropertyBlock, que multiplica la textura de la paleta, así el gris sale como el mismo color más oscuro.
    // Cada sombrero son dos piezas: la principal (color del sombrero) y "...Acc" (color de detalle), como espera PlayerSkinView.
    internal static class CharacterMeshes
    {
        internal const string Folder = "Assets/Meshes/Characters";

        private static int _ink;
        private static int _cheek;
        private static int _shade;

        // Tiene que correr antes de escribir la textura de la paleta (junto a CropShapes.Prepare).
        internal static void Prepare()
        {
            _ink = Palette.Register(new Color32(0x2A, 0x24, 0x2E, 255));
            _cheek = Palette.Register(new Color32(0xFF, 0x9C, 0xA8, 255));
            _shade = Palette.Register(new Color32(0xB4, 0xB4, 0xB4, 255));
        }

        // Ojos negros con un brillo blanco y cachetes rosados, apoyados sobre el frente de la cápsula. No se pinta con la skin.
        internal static PaletteMeshBuilder Face()
        {
            Check();
            var mesh = new PaletteMeshBuilder();
            for (int side = -1; side <= 1; side += 2)
            {
                Quaternion facing = Quaternion.Euler(0f, side * 19f, 0f);
                var eye = new Vector3(side * 0.16f, 0.42f, 0.462f);
                mesh.AddEllipsoid(eye, new Vector3(0.055f, 0.08f, 0.035f), facing, 5, 10, _ink, null, true);
                mesh.AddEllipsoid(eye + facing * new Vector3(0.018f, 0.032f, 0.03f), new Vector3(0.02f, 0.022f, 0.01f), facing, 3, 6, Palette.White, null, true);

                Quaternion cheekFacing = Quaternion.Euler(0f, side * 36f, 0f);
                mesh.AddEllipsoid(new Vector3(side * 0.29f, 0.27f, 0.398f), new Vector3(0.075f, 0.045f, 0.02f), cheekFacing, 3, 10, _cheek, null, true);
            }

            return mesh;
        }

        // Gorra: copa redonda con botón arriba y visera (la visera y el botón van con el color de detalle).
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) Cap()
        {
            Check();
            var main = new PaletteMeshBuilder();
            main.AddEllipsoid(new Vector3(0f, 0.8f, 0f), new Vector3(0.5f, 0.31f, 0.5f), Quaternion.identity, 8, 20, Palette.White, null, true);
            main.AddEllipsoid(new Vector3(0f, 0.62f, 0f), new Vector3(0.51f, 0.06f, 0.51f), Quaternion.identity, 3, 20, _shade, null, true);

            var accent = new PaletteMeshBuilder();
            accent.AddEllipsoid(new Vector3(0f, 0.7f, 0.44f), new Vector3(0.33f, 0.03f, 0.27f), Quaternion.Euler(12f, 0f, 0f), 4, 16, Palette.White, null, true);
            accent.AddEllipsoid(new Vector3(0f, 1.1f, 0f), new Vector3(0.07f, 0.04f, 0.07f), Quaternion.identity, 3, 8, Palette.White, null, true);
            return (main, accent);
        }

        // Gorro de lana: copa con puño acanalado (gajos claros y oscuros) y pompón facetado.
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) Beanie()
        {
            Check();
            var main = new PaletteMeshBuilder();
            main.AddEllipsoid(new Vector3(0f, 0.8f, 0f), new Vector3(0.51f, 0.4f, 0.51f), Quaternion.identity, 8, 20, Palette.White, null, true);
            var ribs = new int[24];
            for (int i = 0; i < ribs.Length; i++) ribs[i] = i % 2 == 0 ? Palette.White : _shade;
            main.AddEllipsoid(new Vector3(0f, 0.62f, 0f), new Vector3(0.535f, 0.1f, 0.535f), Quaternion.identity, 4, ribs.Length, Palette.White, ribs);

            var accent = new PaletteMeshBuilder();
            accent.AddEllipsoid(new Vector3(0f, 1.2f, 0f), new Vector3(0.14f, 0.13f, 0.14f), Quaternion.identity, 5, 8, Palette.White);
            return (main, accent);
        }

        // Brote: tallito (detalle) con dos hojas redondeadas y una yema en el medio.
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) Sprout()
        {
            Check();
            var main = new PaletteMeshBuilder();
            for (int side = -1; side <= 1; side += 2)
            {
                Quaternion tilt = Quaternion.Euler(0f, 0f, -side * 28f);
                main.AddEllipsoid(new Vector3(side * 0.18f, 1.22f, 0f), new Vector3(0.19f, 0.035f, 0.11f), tilt, 4, 12, Palette.White, null, true);
                main.AddEllipsoid(new Vector3(side * 0.2f, 1.235f, 0f), new Vector3(0.13f, 0.02f, 0.015f), tilt, 2, 4, _shade);   // nervadura
            }

            main.AddEllipsoid(new Vector3(0f, 1.2f, 0f), new Vector3(0.05f, 0.06f, 0.05f), Quaternion.identity, 4, 8, Palette.White, null, true);

            var accent = new PaletteMeshBuilder();
            accent.AddCylinder(new Vector3(0f, 1.07f, 0f), 0.035f, 0.24f, 6, Quaternion.identity, Palette.White);
            return (main, accent);
        }

        // Galera: ala ancha y tubo alto con la cinta de detalle.
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) TopHat()
        {
            Check();
            var main = new PaletteMeshBuilder();
            main.AddEllipsoid(new Vector3(0f, 0.86f, 0f), new Vector3(0.52f, 0.035f, 0.52f), Quaternion.identity, 3, 24, Palette.White, null, true);
            main.AddCylinder(new Vector3(0f, 1.17f, 0f), 0.31f, 0.6f, 24, Quaternion.identity, Palette.White);
            main.AddCylinder(new Vector3(0f, 1.47f, 0f), 0.315f, 0.02f, 24, Quaternion.identity, _shade);

            var accent = new PaletteMeshBuilder();
            accent.AddCylinder(new Vector3(0f, 0.95f, 0f), 0.318f, 0.12f, 24, Quaternion.identity, Palette.White);
            return (main, accent);
        }

        // Flor sobre el sombrero de paja: seis pétalos y el centro de detalle.
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) Flower()
        {
            Check();
            var center = new Vector3(0.26f, 1.04f, 0.12f);
            Quaternion tilt = Quaternion.Euler(0f, 0f, -12f);

            var main = new PaletteMeshBuilder();
            for (int i = 0; i < 6; i++)
            {
                Quaternion petal = tilt * Quaternion.Euler(0f, i * 60f, 0f);
                main.AddEllipsoid(center + petal * new Vector3(0f, 0f, 0.14f), new Vector3(0.09f, 0.025f, 0.13f), petal, 3, 8, Palette.White, null, true);
            }

            var accent = new PaletteMeshBuilder();
            accent.AddEllipsoid(center + tilt * new Vector3(0f, 0.025f, 0f), new Vector3(0.085f, 0.05f, 0.085f), tilt, 4, 10, Palette.White, null, true);
            return (main, accent);
        }

        // Corona: aro con bordes oscuros, cinco puntas con una bolita de detalle cada una y una gema adelante.
        internal static (PaletteMeshBuilder main, PaletteMeshBuilder accent) Crown()
        {
            Check();
            var main = new PaletteMeshBuilder();
            main.AddCylinder(new Vector3(0f, 0.98f, 0f), 0.36f, 0.2f, 20, Quaternion.identity, Palette.White);
            main.AddCylinder(new Vector3(0f, 0.885f, 0f), 0.375f, 0.05f, 20, Quaternion.identity, _shade);
            main.AddCylinder(new Vector3(0f, 1.075f, 0f), 0.372f, 0.035f, 20, Quaternion.identity, _shade);

            var accent = new PaletteMeshBuilder();
            for (int i = 0; i < 5; i++)
            {
                Quaternion around = Quaternion.Euler(0f, i * 72f, 0f);
                Vector3 basePoint = new Vector3(0f, 1.08f, 0f) + around * new Vector3(0f, 0f, 0.3f);
                Vector3 apex = new Vector3(0f, 1.34f, 0f) + around * new Vector3(0f, 0f, 0.33f);
                main.AddCone(basePoint, 0.1f, apex, 5, Palette.White);
                accent.AddEllipsoid(apex, new Vector3(0.045f, 0.045f, 0.045f), Quaternion.identity, 3, 6, Palette.White, null, true);
            }

            accent.AddEllipsoid(new Vector3(0f, 0.98f, 0.37f), new Vector3(0.07f, 0.075f, 0.035f), Quaternion.identity, 3, 6, Palette.White);
            return (main, accent);
        }

        private static void Check()
        {
            if (_shade == 0) throw new System.InvalidOperationException("CharacterMeshes.Prepare tiene que correr antes de armar las mallas.");
        }
    }
}
