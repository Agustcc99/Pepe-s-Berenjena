using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace FarmIdle.EditorTools
{
    // La plaza de pads: dónde va cada sector y cada pad (las medidas que leen también los builders de perks, fertilizante, Turbo y la
    // guía), el recinto con su avenida, sus vallas con colisión, sus puertas y sus carteles, y los pads de mejora con su dibujo.
    // Viene de la Fase 6 (AR-05). Los datos de las mejoras son de ProgressionData; lo que comparten todos los pads, de PadBuilder.
    // Es una biblioteca: Phase2SceneBuilder.BuildAll llama a CreateAssets (las mallas se rehacen en cada corrida) y la escena, a Build.
    internal static class PlazaBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";

        // La plaza de pads, en cinco sectores con su valla, su puerta y su cartel, unidos por una avenida central (x = 0) que arranca en
        // la entrada, al sur del pad de venta (z = -3,5):
        //   oeste: Videos (z -10,2 a -16,4) y Atributos (-16,4 a -27)
        //   este:  Fertilizante (-10,2 a -16,4), Puntos (-16,4 a -22) y Almacén (-22 a -27)
        // Cada sector deja un pasillo libre al norte (la puerta da a él) y los pads al fondo: entrar no obliga a pisar un pad (playtest Q-01).
        // Las vallas tienen colisión, así que se llega a cada sector solo por su puerta.
        internal const float PlazaNorthZ = -10.2f;   // la valla norte, con la entrada
        internal const float PlazaSouthZ = -30.8f;   // IN-04: -3,8 más al sur por la segunda fila de perks (antes -27)
        internal const float PlazaHalfWidth = 11.9f;   // F-17: una tercera columna (x ±10,3, pads de 2,6) a cada lado, con la valla pasando el borde del pad
        internal const float AvenueHalfWidth = 1.2f;   // la entrada tiene el mismo ancho que la avenida
        // El cartel de la entrada: inclinado hacia la cámara (que mira a 55°) y algo adelantado para que el travesaño no lo tape.
        private static Vector3 EntranceSignCenter => new Vector3(0f, 1.46f, PlazaNorthZ - 0.16f);
        private static Quaternion EntranceSignTilt => Quaternion.Euler(35f, 0f, 0f);
        internal const float DoorWidth = 1.8f;
        internal const float DividerZ = -16.4f;        // el divisor entre las dos bandas (oeste y este)
        internal const float EastDividerZ = -25.8f;    // el divisor entre Puntos y Almacén (antes -22; Puntos tiene dos filas desde IN-04)

        // Dónde va cada pad. Dos columnas por sector (a 3,6 de paso, con pads de 2,6) y el Almacén, con un solo pad, en el medio.
        internal const float WestFarX = -6.7f;
        internal const float WestNearX = -3.1f;
        internal const float EastNearX = 3.1f;
        internal const float EastFarX = 6.7f;
        internal const float StoreX = EastNearX;       // Almacén (columna de la avenida) y, a su lado, el pad de decoraciones (F-17)
        internal const float DecorX = EastFarX;
        internal const float SkinX = -10.3f;           // tercera columna del sector Atributos (oeste): skins del jugador (F-17 tanda 3)
        internal const float HelperX = 10.3f;         // tercera columna del sector Almacén: ayudantes
        // Cada fila deja ~0,8 hasta el divisor de más al sur: la barra de pago de un pad cuelga 1,65 hacia la cámara.
        internal const float VideoRowZ = -13.9f;       // Videos y Fertilizante
        internal const float AttributeRow1Z = -20.6f;  // Atributos: Crecimiento y Precio
        internal const float AttributeRow2Z = -24.4f;  // Atributos: Velocidad y Mochila
        internal const float PointsRowZ = -19.8f;      // Puntos (perks)
        internal const float PointsRow2Z = -23.6f;     // Puntos, segunda fila (IN-04: Regateo y Mano verde)
        internal const float StoreRowZ = -28.8f;       // Almacén
        private const string PlazaMeshPath = MeshesFolder + "/SM_PlazaDecor.asset";

        private sealed class SectorSpec
        {
            public string Key;                 // clave de la tabla de textos del cartel
            public bool West;
            public float NorthZ, SouthZ, DoorZ;
            public float FarX;                 // la columna de pads más lejana de la avenida: hasta ahí llega el camino
            public int Accent;
        }

        private static readonly SectorSpec[] Sectors =
        {
            new SectorSpec { Key = "plaza.videos", West = true, NorthZ = PlazaNorthZ, SouthZ = DividerZ, DoorZ = -11.4f, FarX = WestFarX, Accent = Palette.Water },
            new SectorSpec { Key = "plaza.attributes", West = true, NorthZ = DividerZ, SouthZ = PlazaSouthZ, DoorZ = -17.8f, FarX = SkinX, Accent = Palette.WheatGold },
            new SectorSpec { Key = "plaza.fertilizer", West = false, NorthZ = PlazaNorthZ, SouthZ = DividerZ, DoorZ = -11.4f, FarX = EastFarX, Accent = Palette.LeafLight },
            new SectorSpec { Key = "plaza.points", West = false, NorthZ = DividerZ, SouthZ = EastDividerZ, DoorZ = -17.45f, FarX = HelperX, Accent = Palette.TomatoRed },   // F-24: tercera columna (Suerte)
            new SectorSpec { Key = "plaza.storage", West = false, NorthZ = EastDividerZ, SouthZ = PlazaSouthZ, DoorZ = -26.85f, FarX = HelperX, Accent = Palette.CarrotOrange },
        };

        private static string PadMeshPath(ProgressionData.UpgradeSpec upgrade) { return MeshesFolder + "/SM_UpgradePad_" + upgrade.Kind + ".asset"; }

        // ---------- Assets ----------

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            foreach (ProgressionData.UpgradeSpec upgrade in ProgressionData.Upgrades)
            {
                Phase3SceneBuilder.SaveMesh(BuildUpgradePad(upgrade).ToMesh("SM_UpgradePad_" + upgrade.Kind), PadMeshPath(upgrade));
            }

            Phase3SceneBuilder.SaveMesh(BuildPlazaDecor().ToMesh("SM_PlazaDecor"), PlazaMeshPath);
        }

        // ---------- Mallas ----------

        // Plataforma baja como la del pad de venta, con un aro del color de la mejora y un dibujo en el medio que dice qué es.
        private static PaletteMeshBuilder BuildUpgradePad(ProgressionData.UpgradeSpec upgrade)
        {
            var mesh = new PaletteMeshBuilder();
            const float frame = 0.12f;
            const float padSize = PadBuilder.PadSize;
            const float padTop = PadBuilder.PadTop;

            PadBuilder.AddPadBase(mesh, padSize, Palette.Wood, upgrade.Accent);

            float y = padTop + 0.03f;
            switch (upgrade.Kind)
            {
                case UpgradeKind.GrowthSpeed:
                    // V-17: un brote con tierrita, tallo curvo y dos hojas de verdad (las de los cultivos) y una yema.
                    mesh.AddEllipsoid(new Vector3(0f, y, 0f), new Vector3(0.32f, 0.08f, 0.32f), Quaternion.identity, 3, 10, Palette.SoilLight);
                    mesh.AddCylinder(new Vector3(0f, y + 0.26f, 0f), 0.045f, 0.5f, 6, Quaternion.Euler(0f, 0f, 6f), Palette.LeafDark);
                    CropShapes.Leaf(mesh, new Vector3(0.02f, y + 0.46f, 0f), Quaternion.Euler(-30f, 90f, 0f), 0.5f, 0.3f, Palette.LeafLight);
                    CropShapes.Leaf(mesh, new Vector3(-0.02f, y + 0.38f, 0f), Quaternion.Euler(-24f, 270f, 0f), 0.44f, 0.27f, Palette.LeafLight);
                    mesh.AddEllipsoid(new Vector3(-0.02f, y + 0.54f, 0f), new Vector3(0.07f, 0.09f, 0.07f), Quaternion.identity, 3, 6, Palette.LeafLight);
                    break;

                case UpgradeKind.BackpackCapacity:
                    // V-17: un saco redondo de arpillera con la boca abierta hacia arriba, atado con una soga.
                    mesh.AddEllipsoid(new Vector3(0f, y + 0.34f, 0f), new Vector3(0.42f, 0.36f, 0.34f), Quaternion.identity, 6, 12, Palette.WheatStraw);
                    mesh.AddCylinder(new Vector3(0f, y + 0.68f, 0f), 0.12f, 0.18f, 10, Quaternion.identity, Palette.WheatStraw);
                    mesh.AddCylinder(new Vector3(0f, y + 0.62f, 0f), 0.19f, 0.06f, 10, Quaternion.identity, Palette.Wood);
                    mesh.AddEllipsoid(new Vector3(0f, y + 0.8f, 0f), new Vector3(0.26f, 0.1f, 0.24f), Quaternion.identity, 3, 10, Palette.WheatStraw);
                    mesh.AddEllipsoid(new Vector3(0f, y + 0.3f, 0.33f), new Vector3(0.14f, 0.12f, 0.03f), Quaternion.identity, 3, 8, Palette.Wood);   // remiendo
                    break;

                case UpgradeKind.MoveSpeed:
                    // Dos flechas hacia adelante.
                    for (int i = 0; i < 2; i++)
                    {
                        float z = -0.3f + i * 0.5f;
                        mesh.AddBox(new Vector3(0.22f, y + 0.05f, z), new Vector3(0.62f, 0.1f, 0.16f), Quaternion.Euler(0f, 45f, 0f), Palette.Water);
                        mesh.AddBox(new Vector3(-0.22f, y + 0.05f, z), new Vector3(0.62f, 0.1f, 0.16f), Quaternion.Euler(0f, -45f, 0f), Palette.Water);
                    }
                    break;

                case UpgradeKind.SellPrice:
                    // V-17: una pila de monedas algo corridas, con el canto oscuro y la cara clara, y una suelta apoyada al lado.
                    for (int coin = 0; coin < 4; coin++)
                    {
                        var center = new Vector3((coin % 2) * 0.05f - 0.06f, y + 0.07f + coin * 0.13f, (coin % 3) * 0.03f);
                        mesh.AddCylinder(center, 0.4f, 0.12f, 20, Quaternion.identity, Palette.WheatStraw);
                        mesh.AddCylinder(center + new Vector3(0f, 0.065f, 0f), 0.33f, 0.012f, 20, Quaternion.identity, Palette.WheatGold);
                    }

                    mesh.AddCylinder(new Vector3(0.5f, y + 0.24f, 0.05f), 0.24f, 0.07f, 16, Quaternion.Euler(0f, 0f, 70f), Palette.WheatGold);
                    break;

                case UpgradeKind.OfflineCap:
                    // Un granero: cuerpo rojo, techo a dos aguas de madera y una puerta clara.
                    mesh.AddBox(new Vector3(0f, y + 0.3f, 0f), new Vector3(0.9f, 0.6f, 0.7f), Quaternion.identity, Palette.TomatoRed);
                    mesh.AddBox(new Vector3(0.27f, y + 0.74f, 0f), new Vector3(0.62f, 0.06f, 0.82f), Quaternion.Euler(0f, 0f, -32f), Palette.Wood);
                    mesh.AddBox(new Vector3(-0.27f, y + 0.74f, 0f), new Vector3(0.62f, 0.06f, 0.82f), Quaternion.Euler(0f, 0f, 32f), Palette.Wood);
                    mesh.AddBox(new Vector3(0f, y + 0.22f, 0.36f), new Vector3(0.34f, 0.44f, 0.04f), Quaternion.identity, Palette.Cream);
                    break;
            }

            return mesh;
        }

        // El recinto de la plaza, en coordenadas del mundo: piso de piedra, un caminito de tierra desde el pad de venta hasta la entrada,
        // la valla (con el hueco de la entrada al norte, flanqueado por dos postes altos con un travesaño y un cartel) y nada más:
        // los pads son objetos aparte.
        private static PaletteMeshBuilder BuildPlazaDecor()
        {
            var mesh = new PaletteMeshBuilder();
            float centerZ = (PlazaNorthZ + PlazaSouthZ) * 0.5f;
            float depth = PlazaNorthZ - PlazaSouthZ;

            // V-07: piso adoquinado. Una base clara (las juntas) y encima baldosas de 2 x 2 más oscuras, en damero y un poco más chicas.
            mesh.AddBox(new Vector3(0f, 0.025f, centerZ), new Vector3(PlazaHalfWidth * 2f, 0.05f, depth), Quaternion.identity, SceneryBuilder.PaverLight);
            const float tile = 2f, inset = 0.07f;
            int tilesX = Mathf.CeilToInt(PlazaHalfWidth * 2f / tile), tilesZ = Mathf.CeilToInt(depth / tile);
            for (int i = 0; i < tilesX; i++)
            {
                for (int j = 0; j < tilesZ; j++)
                {
                    if ((i + j) % 2 != 0) continue;
                    float x0 = -PlazaHalfWidth + i * tile, x1 = Mathf.Min(x0 + tile, PlazaHalfWidth);
                    float z0 = PlazaSouthZ + j * tile, z1 = Mathf.Min(z0 + tile, PlazaNorthZ);
                    mesh.AddBox(new Vector3((x0 + x1) * 0.5f, 0.0255f, (z0 + z1) * 0.5f), new Vector3(x1 - x0 - inset * 2f, 0.051f, z1 - z0 - inset * 2f), Quaternion.identity, SceneryBuilder.PaverDark);
                }
            }

            // La avenida: del borde sur del pad de venta (z = -5) hasta el fondo de la plaza. Arena clara con un borde más oscuro a cada lado.
            const float pathNorthZ = -5.2f;
            float pathCenterZ = (pathNorthZ + PlazaSouthZ) * 0.5f, pathLength = pathNorthZ - PlazaSouthZ;
            // (Por encima del piso de piedra, que llega a 0,05: si no, la arena queda tapada.)
            mesh.AddBox(new Vector3(0f, 0.055f, pathCenterZ), new Vector3(AvenueHalfWidth * 2f, 0.02f, pathLength), Quaternion.identity, SceneryBuilder.RoadSand);
            const float edge = 0.16f;
            foreach (float side in new[] { -1f, 1f })
            {
                mesh.AddBox(new Vector3(side * (AvenueHalfWidth - edge * 0.5f), 0.056f, pathCenterZ), new Vector3(edge, 0.022f, pathLength), Quaternion.identity, SceneryBuilder.RoadEdge);
            }

            // Piedritas sueltas (siempre las mismas: semilla fija) sobre la avenida.
            var random = new System.Random(4242);
            for (int p = 0; p < 46; p++)
            {
                float px = ((float)random.NextDouble() * 2f - 1f) * (AvenueHalfWidth - 0.4f);
                float pz = PlazaSouthZ + 0.6f + (float)random.NextDouble() * (pathLength - 1.2f);
                float size = 0.11f + (float)random.NextDouble() * 0.12f;
                mesh.AddBox(new Vector3(px, 0.07f, pz), new Vector3(size, 0.05f, size * 0.75f), Quaternion.Euler(0f, (float)random.NextDouble() * 180f, 0f), SceneryBuilder.PaverDark);
            }

            // Una ruta de arena desde la avenida hasta el fondo de cada sector, por su puerta.
            foreach (SectorSpec sector in Sectors)
            {
                float side = sector.West ? -1f : 1f;
                float from = side * AvenueHalfWidth;
                mesh.AddBox(new Vector3((from + sector.FarX) * 0.5f, 0.055f, sector.DoorZ), new Vector3(Mathf.Abs(sector.FarX - from), 0.02f, 1.6f), Quaternion.identity, SceneryBuilder.RoadSand);
            }

            // Valla: postes cada ~2 y dos travesaños.
            foreach ((Vector3 from, Vector3 to) wall in PlazaWalls()) AddFenceRun(mesh, wall.from, wall.to);

            // El cartel de cada sector: dos postes bajos y un tablón oscuro con una franja del color del sector (el texto lo pone
            // PlazaSignLabel). Va en el pasillo del norte del sector, detrás de sus pads, y bajo, para no tapar los del sector de al lado.
            foreach (SectorSpec sector in Sectors)
            {
                float centerX = SignCenterX(sector);
                float z = SignZ(sector);
                AddSectorSign(mesh, centerX, z, sector.Accent);
            }

            // La entrada: dos postes altos con remate dorado, un travesaño que sobresale, un farol colgando de cada punta (por fuera: en el
            // medio tapaban el texto) y un cartel de madera enmarcado, inclinado hacia la cámara.
            foreach (float x in new[] { -AvenueHalfWidth, AvenueHalfWidth })
            {
                mesh.AddStanding(new Vector3(x, 0f, PlazaNorthZ), new Vector3(0.22f, 2.2f, 0.22f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(x, 2.3f, PlazaNorthZ), new Vector3(0.3f, 0.1f, 0.3f), Quaternion.identity, Palette.SoilLight);
                mesh.AddSphere(new Vector3(x, 2.48f, PlazaNorthZ), 0.14f, Palette.WheatGold);

                // Farol colgando de la punta del travesaño, por fuera del poste.
                float lampX = x + Mathf.Sign(x) * 0.4f;
                mesh.AddBox(new Vector3(lampX, 1.9f, PlazaNorthZ), new Vector3(0.03f, 0.22f, 0.03f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(lampX, 1.68f, PlazaNorthZ), new Vector3(0.24f, 0.3f, 0.24f), Quaternion.identity, Palette.WheatGold);
                mesh.AddCone(new Vector3(lampX, 1.83f, PlazaNorthZ), 0.2f, new Vector3(lampX, 2.0f, PlazaNorthZ), 4, Palette.TomatoRed);
            }

            mesh.AddBox(new Vector3(0f, 2.1f, PlazaNorthZ), new Vector3(AvenueHalfWidth * 2f + 1.1f, 0.2f, 0.2f), Quaternion.identity, Palette.Wood);
            mesh.AddBox(new Vector3(0f, 2.21f, PlazaNorthZ), new Vector3(AvenueHalfWidth * 2f + 1.1f, 0.03f, 0.12f), Quaternion.identity, Palette.WheatStraw);
            foreach (float x in new[] { -0.65f, 0.65f })   // las dos tiras de las que cuelga el cartel
            {
                mesh.AddBox(new Vector3(x, 1.9f, PlazaNorthZ + 0.04f), new Vector3(0.05f, 0.24f, 0.05f), Quaternion.identity, Palette.SoilDark);
            }

            Vector3 signCenter = EntranceSignCenter;
            Quaternion signTilt = EntranceSignTilt;
            mesh.AddBox(signCenter + signTilt * new Vector3(0f, 0f, 0.03f), new Vector3(2.04f, 0.92f, 0.06f), signTilt, Palette.Wood);
            mesh.AddBox(signCenter, new Vector3(1.88f, 0.76f, 0.08f), signTilt, Palette.Cream);
            // IN-02: el tablón de la entrada anuncia el cultivo del día (DailyCropSign pone el texto; antes llevaba una moneda dorada).
            return mesh;
        }

        // Cartel de un sector (pulido 2026-11-25): dos postes con remate, tablón enmarcado en madera con el fondo oscuro hundido, cartela del color
        // del sector arriba, tachuelas doradas en las esquinas y tres banderines colgando. Sigue bajo (no tapa a los sectores vecinos) y el texto
        // (PlazaSignLabel) se ubica igual que antes: centro del tablón, 0,1 delante.
        private static void AddSectorSign(PaletteMeshBuilder mesh, float centerX, float z, int accent)
        {
            Quaternion none = Quaternion.identity;
            foreach (float x in new[] { centerX - 1.8f, centerX + 1.8f })
            {
                mesh.AddStanding(new Vector3(x, 0f, z), new Vector3(0.2f, 1.35f, 0.2f), none, Palette.Wood);
                mesh.AddBox(new Vector3(x, 1.4f, z), new Vector3(0.3f, 0.07f, 0.3f), none, accent);
                mesh.AddSphere(new Vector3(x, 1.52f, z), 0.1f, Palette.WheatGold);
            }

            mesh.AddBox(new Vector3(centerX, 0.95f, z + 0.01f), new Vector3(3.8f, 0.84f, 0.12f), none, Palette.Wood);
            mesh.AddBox(new Vector3(centerX, 0.95f, z), new Vector3(3.5f, 0.6f, 0.14f), none, Palette.SoilDark);
            mesh.AddBox(new Vector3(centerX, 1.43f, z), new Vector3(3.8f, 0.14f, 0.14f), none, accent);
            mesh.AddBox(new Vector3(centerX, 1.355f, z), new Vector3(3.8f, 0.03f, 0.14f), none, Palette.WheatStraw);

            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sy in new[] { -1f, 1f })
                {
                    mesh.AddSphere(new Vector3(centerX + sx * 1.72f, 0.95f + sy * 0.25f, z - 0.075f), 0.05f, Palette.WheatGold);
                }
            }

            for (int f = -1; f <= 1; f++)
            {
                mesh.AddCone(new Vector3(centerX + f * 1.1f, 0.53f, z), 0.13f, new Vector3(centerX + f * 1.1f, 0.25f, z), 3, f == 0 ? Palette.WheatGold : accent);
            }
        }

        // Los tramos de valla (de un punto a otro, en el mundo): sirven para dibujarla y para ponerle colisión. El perímetro, los
        // divisores entre sectores y las dos vallas de la avenida, que dejan una puerta por sector.
        private static List<(Vector3 from, Vector3 to)> PlazaWalls()
        {
            var walls = new List<(Vector3 from, Vector3 to)>();
            float w = PlazaHalfWidth;
            float a = AvenueHalfWidth;

            walls.Add((new Vector3(-w, 0f, PlazaNorthZ), new Vector3(-a, 0f, PlazaNorthZ)));   // norte, con la entrada en la avenida
            walls.Add((new Vector3(a, 0f, PlazaNorthZ), new Vector3(w, 0f, PlazaNorthZ)));
            walls.Add((new Vector3(-w, 0f, PlazaNorthZ), new Vector3(-w, 0f, PlazaSouthZ)));
            walls.Add((new Vector3(w, 0f, PlazaNorthZ), new Vector3(w, 0f, PlazaSouthZ)));
            walls.Add((new Vector3(-w, 0f, PlazaSouthZ), new Vector3(w, 0f, PlazaSouthZ)));

            walls.Add((new Vector3(-w, 0f, DividerZ), new Vector3(-a, 0f, DividerZ)));
            walls.Add((new Vector3(a, 0f, DividerZ), new Vector3(w, 0f, DividerZ)));
            walls.Add((new Vector3(a, 0f, EastDividerZ), new Vector3(w, 0f, EastDividerZ)));

            AddAvenueWall(walls, -a, true);
            AddAvenueWall(walls, a, false);
            return walls;
        }

        // Una valla de la avenida (x = +-AvenueHalfWidth) de norte a sur, con un hueco por cada puerta de ese lado.
        private static void AddAvenueWall(List<(Vector3 from, Vector3 to)> walls, float x, bool west)
        {
            var doors = new List<float>();
            foreach (SectorSpec sector in Sectors)
            {
                if (sector.West == west) doors.Add(sector.DoorZ);
            }

            doors.Sort();
            doors.Reverse();   // de norte (z mayor) a sur

            float cursor = PlazaNorthZ;
            foreach (float door in doors)
            {
                float top = door + DoorWidth * 0.5f;
                if (cursor - top > 0.01f) walls.Add((new Vector3(x, 0f, cursor), new Vector3(x, 0f, top)));
                cursor = door - DoorWidth * 0.5f;
            }

            walls.Add((new Vector3(x, 0f, cursor), new Vector3(x, 0f, PlazaSouthZ)));
        }

        private static void AddFenceRun(PaletteMeshBuilder mesh, Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            int segments = Mathf.Max(1, Mathf.RoundToInt(length / 2f));
            Quaternion along = Quaternion.LookRotation(delta.normalized, Vector3.up);

            for (int i = 0; i <= segments; i++)
            {
                mesh.AddStanding(Vector3.Lerp(from, to, i / (float)segments), new Vector3(0.14f, 0.95f, 0.14f), Quaternion.identity, Palette.Wood);
            }

            Vector3 middle = (from + to) * 0.5f;
            mesh.AddBox(middle + Vector3.up * 0.4f, new Vector3(0.07f, 0.07f, length), along, Palette.Wood);
            mesh.AddBox(middle + Vector3.up * 0.75f, new Vector3(0.07f, 0.07f, length), along, Palette.Wood);
        }

        private static float SignCenterX(SectorSpec sector)
        {
            return (sector.West ? -1f : 1f) * (AvenueHalfWidth + PlazaHalfWidth) * 0.5f;
        }

        private static float SignZ(SectorSpec sector)
        {
            return sector.NorthZ - 0.35f;
        }

        // ---------- Escena ----------

        // Agrega a la escena abierta la plaza de mejoras: sus pads, el recinto, la colisión de las vallas y los carteles.
        // Los assets se recargan por ruta justo antes de usarlos.
        internal static void Build(Transform parent)
        {
            var plaza = new GameObject("UpgradePlaza");
            plaza.transform.SetParent(parent, false);
            foreach (ProgressionData.UpgradeSpec upgrade in ProgressionData.Upgrades) BuildUpgradePadObject(plaza.transform, upgrade);

            var decor = PadBuilder.CreateMeshChild(plaza.transform, "PlazaDecor", Phase2SceneBuilder.LoadRequired<Mesh>(PlazaMeshPath),
                Phase2SceneBuilder.LoadRequired<Material>(Phase3SceneBuilder.PaletteMaterialPath), Vector3.zero);
            decor.position = Vector3.zero;   // la malla ya viene en coordenadas del mundo

            BuildPlazaWallColliders(plaza.transform);
            BuildPlazaSignLabels(plaza.transform);
            DailyCropBuilder.BuildSign(plaza.transform, EntranceSignCenter + EntranceSignTilt * new Vector3(0f, 0f, -0.07f), EntranceSignTilt);   // IN-02: el cartel de la entrada
        }

        private static void BuildUpgradePadObject(Transform parent, ProgressionData.UpgradeSpec spec)
        {
            var upgradeData = Phase2SceneBuilder.LoadRequired<UpgradeData>(ProgressionData.UpgradePath(spec));
            var mesh = Phase2SceneBuilder.LoadRequired<Mesh>(PadMeshPath(spec));

            var pad = PadBuilder.BuildPadObject<UpgradePad>(parent, spec.File.Replace("Upgrade_", "UpgradePad_"), new Vector3(spec.X, 0f, spec.Z), mesh, PadBuilder.PadSize, out Transform visual);
            EditorUi.Wire(pad, ("upgrade", upgradeData));
            PadBuilder.WirePadCommon(pad, visual);
        }

        // La colisión de la valla: una caja fina por tramo, de la altura de la valla. Sin esto se cruzaría la valla de un paso.
        private static void BuildPlazaWallColliders(Transform parent)
        {
            var root = new GameObject("PlazaWalls");
            root.transform.SetParent(parent, false);

            foreach ((Vector3 from, Vector3 to) wall in PlazaWalls())
            {
                Vector3 delta = wall.to - wall.from;
                var segment = new GameObject("Wall");
                segment.transform.SetParent(root.transform, false);
                segment.transform.position = (wall.from + wall.to) * 0.5f + Vector3.up * 0.6f;

                var box = segment.AddComponent<BoxCollider>();
                box.size = Mathf.Abs(delta.x) > Mathf.Abs(delta.z) ? new Vector3(Mathf.Abs(delta.x) + 0.2f, 1.2f, 0.2f) : new Vector3(0.2f, 1.2f, Mathf.Abs(delta.z) + 0.2f);
            }
        }

        // Los textos de los carteles de los sectores (claves plaza.* de la tabla). Cuelgan del tablón que dibuja BuildPlazaDecor.
        private static void BuildPlazaSignLabels(Transform parent)
        {
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            if (font == null)
            {
                throw new InvalidOperationException("No hay fuente por defecto de TextMeshPro. Ejecutá FarmIdle > Fase 2 > Importar recursos de TextMeshPro.");
            }

            foreach (SectorSpec sector in Sectors)
            {
                var go = new GameObject("SignLabel_" + sector.Key.Substring("plaza.".Length), typeof(TextMeshPro));
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3(SignCenterX(sector), 0.95f, SignZ(sector) - 0.1f);

                var label = go.GetComponent<TextMeshPro>();
                label.font = font;
                label.text = Loc.Get(sector.Key, GameLanguage.Spanish);
                label.fontSize = 5.5f;
                label.fontStyle = FontStyles.Bold;
                label.alignment = TextAlignmentOptions.Center;
                PadBuilder.ApplyWorldLabelStyle(label);   // U-12: borde negro y amarillo claro
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Overflow;
                label.rectTransform.sizeDelta = new Vector2(3.4f, 0.7f);
                label.enableAutoSizing = true;   // textos largos ("ALMACÉN Y EXTRAS") se achican para caber en el tablón
                label.fontSizeMin = 3.2f;
                label.fontSizeMax = 5.5f;

                var sign = go.AddComponent<PlazaSignLabel>();
                var serialized = new SerializedObject(sign);
                serialized.FindProperty("key").stringValue = sector.Key;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
