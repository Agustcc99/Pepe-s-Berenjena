using System;
using UnityEngine;

namespace FarmIdle.EditorTools
{
    // Las mallas de las decoraciones y de sus piezas sueltas, todas con la paleta única. Las usa DecorationBuilder.
    internal static class DecorationMeshes
    {
        // ---------- Mallas (origen al pie, de cara a la cámara hacia -z) ----------

        internal static PaletteMeshBuilder Build(string id)
        {
            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;

            switch (id)
            {
                case "deco_lamp":   // poste con brazo y farol colgante (marco oscuro, vidrio amarillo)
                    mesh.AddCylinder(new Vector3(0f, 0.1f, 0f), 0.34f, 0.2f, 10, none, Palette.Stone);
                    mesh.AddStanding(new Vector3(0f, 0.2f, 0f), new Vector3(0.18f, 2.95f, 0.18f), none, Palette.Wood);
                    mesh.AddSphere(new Vector3(0f, 3.22f, 0f), 0.13f, Palette.WheatGold);
                    mesh.AddBox(new Vector3(0.42f, 3.02f, 0f), new Vector3(0.84f, 0.1f, 0.1f), none, Palette.Wood);   // el brazo
                    mesh.AddBox(new Vector3(0.24f, 2.82f, 0f), new Vector3(0.58f, 0.08f, 0.08f), Quaternion.Euler(0f, 0f, 40f), Palette.Wood);   // el tirante
                    mesh.AddBox(new Vector3(0.78f, 2.88f, 0f), new Vector3(0.05f, 0.2f, 0.05f), none, Palette.SoilDark);
                    mesh.AddCone(new Vector3(0.78f, 2.66f, 0f), 0.46f, new Vector3(0.78f, 2.98f, 0f), 8, Palette.SoilDark);   // el sombrerete
                    mesh.AddBox(new Vector3(0.78f, 2.4f, 0f), new Vector3(0.42f, 0.5f, 0.42f), none, Palette.WheatGold);
                    for (int cornerX = -1; cornerX <= 1; cornerX += 2)
                    {
                        for (int cornerZ = -1; cornerZ <= 1; cornerZ += 2)
                        {
                            mesh.AddBox(new Vector3(0.78f + cornerX * 0.22f, 2.4f, cornerZ * 0.22f), new Vector3(0.07f, 0.54f, 0.07f), none, Palette.SoilDark);
                        }
                    }

                    mesh.AddBox(new Vector3(0.78f, 2.12f, 0f), new Vector3(0.55f, 0.09f, 0.55f), none, Palette.SoilDark);
                    mesh.AddSphere(new Vector3(0.78f, 2.04f, 0f), 0.08f, Palette.SoilDark);
                    break;

                case "deco_scarecrow":
                {
                    mesh.AddStanding(Vector3.zero, new Vector3(0.14f, 1.6f, 0.14f), none, Palette.Wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        mesh.AddBox(new Vector3(side * 0.16f, 0.74f, 0f), new Vector3(0.22f, 0.46f, 0.24f), none, Palette.Water);   // las piernas
                        mesh.AddCone(new Vector3(side * 0.16f, 0.28f, 0f), 0.15f, new Vector3(side * 0.16f, 0.56f, 0f), 6, Palette.WheatGold);
                        mesh.AddBox(new Vector3(side * 0.55f, 1.55f, 0f), new Vector3(0.52f, 0.27f, 0.27f), none, Palette.TomatoRed);   // las mangas
                        mesh.AddCone(new Vector3(side * 1.08f, 1.52f, 0f), 0.18f, new Vector3(side * 0.76f, 1.55f, 0f), 6, Palette.WheatGold);   // paja
                    }

                    mesh.AddBox(new Vector3(0f, 1.34f, 0f), new Vector3(0.62f, 0.72f, 0.34f), none, Palette.TomatoRed);
                    mesh.AddBox(new Vector3(0f, 0.99f, 0f), new Vector3(0.66f, 0.1f, 0.38f), none, Palette.Wood);   // el cinto
                    mesh.AddBox(new Vector3(0.15f, 1.22f, -0.18f), new Vector3(0.2f, 0.2f, 0.03f), Quaternion.Euler(0f, 0f, 10f), Palette.Water);   // parches
                    mesh.AddBox(new Vector3(-0.14f, 1.48f, -0.18f), new Vector3(0.15f, 0.15f, 0.03f), Quaternion.Euler(0f, 0f, -14f), Palette.WheatGold);
                    mesh.AddCone(new Vector3(0f, 1.7f, 0f), 0.3f, new Vector3(0f, 1.52f, 0f), 8, Palette.WheatGold);   // el cuello de paja

                    mesh.AddSphere(new Vector3(0f, 1.98f, 0f), 0.32f, Palette.Cream);
                    mesh.AddBox(new Vector3(-0.11f, 2.03f, -0.3f), new Vector3(0.08f, 0.09f, 0.05f), none, Palette.SoilDark);
                    mesh.AddBox(new Vector3(0.11f, 2.03f, -0.3f), new Vector3(0.08f, 0.09f, 0.05f), none, Palette.SoilDark);
                    mesh.AddCone(new Vector3(0f, 1.94f, -0.28f), 0.06f, new Vector3(0f, 1.92f, -0.48f), 6, Palette.CarrotOrange);
                    mesh.AddBox(new Vector3(0f, 1.83f, -0.27f), new Vector3(0.22f, 0.035f, 0.05f), none, Palette.SoilDark);

                    Quaternion tilt = Quaternion.Euler(18f, 0f, 0f);   // el sombrero echado para atrás, para que se vea la cara
                    var brim = new Vector3(0f, 2.28f, 0.07f);
                    mesh.AddCylinder(brim, 0.46f, 0.06f, 10, tilt, Palette.WheatStraw);
                    mesh.AddCylinder(brim + tilt * new Vector3(0f, 0.16f, 0f), 0.24f, 0.3f, 10, tilt, Palette.WheatStraw);
                    mesh.AddCylinder(brim + tilt * new Vector3(0f, 0.08f, 0f), 0.26f, 0.09f, 10, tilt, Palette.TomatoDark);
                    break;
                }

                case "deco_bench":   // listones separados, apoyabrazos y una maceta al lado
                    for (int slat = -1; slat <= 1; slat++) mesh.AddBox(new Vector3(0f, 0.58f, slat * 0.22f), new Vector3(1.9f, 0.1f, 0.18f), none, Palette.Wood);
                    mesh.AddBox(new Vector3(0f, 0.9f, 0.34f), new Vector3(1.9f, 0.18f, 0.09f), none, Palette.Wood);
                    mesh.AddBox(new Vector3(0f, 1.17f, 0.34f), new Vector3(1.9f, 0.2f, 0.09f), none, Palette.Wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        mesh.AddStanding(new Vector3(side * 0.9f, 0f, -0.25f), new Vector3(0.13f, 0.85f, 0.13f), none, Palette.SoilDark);
                        mesh.AddStanding(new Vector3(side * 0.9f, 0f, 0.4f), new Vector3(0.13f, 1.32f, 0.13f), none, Palette.SoilDark);
                        mesh.AddBox(new Vector3(side * 0.92f, 0.88f, 0.05f), new Vector3(0.18f, 0.09f, 0.78f), none, Palette.SoilLight);   // apoyabrazos
                    }

                    mesh.AddCylinder(new Vector3(1.33f, 0.19f, 0f), 0.23f, 0.38f, 10, none, Palette.CarrotDark);
                    mesh.AddCylinder(new Vector3(1.33f, 0.39f, 0f), 0.27f, 0.07f, 10, none, Palette.CarrotOrange);
                    mesh.AddSphere(new Vector3(1.33f, 0.56f, 0f), 0.23f, Palette.LeafDark);
                    mesh.AddSphere(new Vector3(1.22f, 0.75f, -0.08f), 0.1f, Palette.Flower);
                    mesh.AddSphere(new Vector3(1.45f, 0.72f, -0.1f), 0.1f, Palette.White);
                    mesh.AddSphere(new Vector3(1.34f, 0.82f, 0.08f), 0.1f, Palette.Flower);
                    break;

                case "deco_flowers":   // el cantero con borde de madera; las flores son una pieza aparte que se mece
                    mesh.AddBox(new Vector3(0f, 0.12f, 0f), new Vector3(2.5f, 0.22f, 1.3f), none, Palette.SoilDark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        mesh.AddBox(new Vector3(0f, 0.17f, side * 0.7f), new Vector3(2.65f, 0.34f, 0.14f), none, Palette.Wood);
                        mesh.AddBox(new Vector3(side * 1.31f, 0.17f, 0f), new Vector3(0.14f, 0.34f, 1.4f), none, Palette.Wood);
                        for (int end = -1; end <= 1; end += 2) mesh.AddStanding(new Vector3(side * 1.32f, 0f, end * 0.7f), new Vector3(0.2f, 0.45f, 0.2f), none, Palette.SoilLight);
                    }

                    break;

                case "part_flowers":   // origen sobre la tierra del cantero: matas con flores de distinta altura
                {
                    int[] petals = { Palette.Flower, Palette.White, Palette.TomatoRed, Palette.Purple, Palette.WheatGold };
                    Quaternion face = Quaternion.Euler(-30f, 0f, 0f);   // las corolas miran un poco a la cámara
                    for (int i = 0; i < 11; i++)
                    {
                        bool front = i < 6;
                        float x = front ? -1.02f + i * 0.408f : -0.82f + (i - 6) * 0.41f;
                        float z = (front ? -0.3f : 0.26f) + (i % 2 == 0 ? 0.05f : -0.05f);
                        float height = (front ? 0.3f : 0.55f) + (i % 3) * 0.08f;
                        int color = petals[(i * 2) % petals.Length];
                        mesh.AddSphere(new Vector3(x, 0.1f, z), 0.2f, i % 2 == 0 ? Palette.LeafDark : Palette.LeafLight);
                        mesh.AddStanding(new Vector3(x, 0.1f, z), new Vector3(0.05f, height, 0.05f), none, Palette.LeafLight);
                        var head = new Vector3(x, 0.1f + height, z);
                        mesh.AddCylinder(head, 0.19f, 0.07f, 7, face, color);
                        mesh.AddSphere(head + face * new Vector3(0f, 0.05f, 0f), 0.075f, color == Palette.WheatGold ? Palette.CarrotDark : Palette.WheatGold);
                    }

                    break;
                }

                case "deco_pond":   // contorno irregular (tres charcos superpuestos), piedras sueltas, juncos y nenúfares
                {
                    mesh.AddCylinder(new Vector3(0f, 0.05f, 0f), 1.5f, 0.1f, 13, none, Palette.Stone);
                    mesh.AddCylinder(new Vector3(0.6f, 0.048f, 0.35f), 1.05f, 0.1f, 11, none, Palette.Stone);
                    mesh.AddCylinder(new Vector3(-0.65f, 0.046f, -0.35f), 0.98f, 0.1f, 9, none, Palette.Stone);
                    mesh.AddCylinder(new Vector3(0f, 0.08f, 0f), 1.3f, 0.1f, 13, none, Palette.Water);
                    mesh.AddCylinder(new Vector3(0.6f, 0.078f, 0.35f), 0.86f, 0.1f, 11, none, Palette.Water);
                    mesh.AddCylinder(new Vector3(-0.65f, 0.076f, -0.35f), 0.79f, 0.1f, 9, none, Palette.Water);
                    Vector4[] rocks =   // x, z, radio
                    {
                        new Vector4(-1.42f, 0.42f, 0.27f), new Vector4(-1.15f, 0.7f, 0.17f), new Vector4(-0.35f, 1.38f, 0.2f), new Vector4(1.35f, -0.5f, 0.25f),
                        new Vector4(1.1f, -0.75f, 0.14f), new Vector4(1.45f, 0.85f, 0.18f), new Vector4(0.2f, -1.42f, 0.16f), new Vector4(-1.45f, -0.8f, 0.2f),
                    };
                    foreach (Vector4 rock in rocks) mesh.AddSphere(new Vector3(rock.x, rock.z * 0.45f, rock.y), rock.z, Palette.Stone);

                    mesh.AddCylinder(new Vector3(0.85f, 0.145f, 0.6f), 0.3f, 0.03f, 10, none, Palette.LeafLight);
                    mesh.AddSphere(new Vector3(0.85f, 0.2f, 0.6f), 0.1f, Palette.Flower);
                    mesh.AddCylinder(new Vector3(-0.45f, 0.145f, -0.3f), 0.2f, 0.03f, 10, none, Palette.LeafDark);
                    mesh.AddCylinder(new Vector3(-0.95f, 0.145f, -0.65f), 0.15f, 0.03f, 8, none, Palette.LeafLight);
                    for (int reed = 0; reed < 5; reed++)
                    {
                        var foot = new Vector3(-1.2f + reed * 0.17f, 0.1f, 0.82f + (reed % 2) * 0.2f);
                        float height = 0.75f + (reed % 3) * 0.22f;
                        Quaternion lean = Quaternion.Euler(0f, 0f, (reed - 2) * -5f);
                        mesh.AddStanding(foot, new Vector3(0.06f, height, 0.06f), lean, reed % 2 == 0 ? Palette.LeafDark : Palette.LeafLight);
                        if (reed % 2 == 0) mesh.AddCylinder(foot + lean * new Vector3(0f, height, 0f), 0.075f, 0.26f, 6, lean, Palette.SoilLight);
                    }

                    break;
                }

                case "deco_windmill":
                    mesh.AddCylinder(new Vector3(0f, 1.5f, 0f), 0.95f, 3f, 8, none, Palette.Cream);
                    mesh.AddCone(new Vector3(0f, 3f, 0f), 1.1f, new Vector3(0f, 4.1f, 0f), 8, Palette.TomatoRed);
                    mesh.AddBox(new Vector3(0f, 0.55f, -0.93f), new Vector3(0.6f, 1.1f, 0.06f), none, Palette.Wood);
                    mesh.AddBox(new Vector3(-0.55f, 1.7f, -0.8f), new Vector3(0.34f, 0.4f, 0.06f), none, Palette.Water);   // ventanitas
                    mesh.AddBox(new Vector3(0.55f, 1.7f, -0.8f), new Vector3(0.34f, 0.4f, 0.06f), none, Palette.Water);
                    mesh.AddCylinder(new Vector3(0f, 0.08f, 0f), 1.15f, 0.16f, 8, none, Palette.Stone);   // base de piedra
                    mesh.AddSphere(new Vector3(0f, 3.0f, -1.0f), 0.2f, Palette.Wood);   // el eje; las aspas son una pieza aparte que gira
                    break;

                case "part_windmill_blades":   // origen en el eje
                    for (int blade = 0; blade < 4; blade++)
                    {
                        Quaternion spin = Quaternion.Euler(0f, 0f, blade * 90f + 20f);
                        mesh.AddBox(spin * new Vector3(0f, 0.95f, -0.04f), new Vector3(0.3f, 1.8f, 0.06f), spin, Palette.White);
                        mesh.AddBox(spin * new Vector3(0f, 1.45f, -0.04f), new Vector3(0.34f, 0.7f, 0.07f), spin, Palette.TomatoRed);   // la punta, de color
                    }

                    break;

                case "part_butterfly":   // alas a los lados (x), mira hacia +z
                    mesh.AddBox(new Vector3(0f, 0f, 0f), new Vector3(0.05f, 0.05f, 0.22f), none, Palette.Wood);
                    mesh.AddBox(new Vector3(-0.15f, 0f, 0f), new Vector3(0.28f, 0.02f, 0.22f), Quaternion.Euler(0f, 0f, 8f), Palette.Flower);
                    mesh.AddBox(new Vector3(0.15f, 0f, 0f), new Vector3(0.28f, 0.02f, 0.22f), Quaternion.Euler(0f, 0f, -8f), Palette.Flower);
                    break;

                case "part_firefly":
                    mesh.AddSphere(Vector3.zero, 0.07f, Palette.WheatGold);
                    break;

                case "part_duck":   // mira hacia +z
                    mesh.AddSphere(new Vector3(0f, 0.12f, 0f), 0.2f, Palette.WheatStraw);
                    mesh.AddSphere(new Vector3(0f, 0.34f, 0.14f), 0.12f, Palette.WheatStraw);
                    mesh.AddCone(new Vector3(0f, 0.33f, 0.24f), 0.05f, new Vector3(0f, 0.32f, 0.38f), 6, Palette.CarrotOrange);
                    mesh.AddBox(new Vector3(0f, 0.2f, -0.17f), new Vector3(0.12f, 0.1f, 0.16f), none, Palette.WheatGold);   // la colita
                    break;

                case "part_bird":   // mira hacia -z (a la cámara)
                    mesh.AddSphere(new Vector3(0f, 0.12f, 0f), 0.13f, Palette.Water);
                    mesh.AddSphere(new Vector3(0f, 0.24f, -0.07f), 0.08f, Palette.Water);
                    mesh.AddCone(new Vector3(0f, 0.24f, -0.13f), 0.03f, new Vector3(0f, 0.23f, -0.25f), 5, Palette.CarrotOrange);
                    mesh.AddBox(new Vector3(0f, 0.14f, 0.15f), new Vector3(0.07f, 0.04f, 0.2f), none, Palette.Purple);
                    break;

                case "part_chicken":   // mira hacia -z
                    mesh.AddSphere(new Vector3(0f, 0.25f, 0f), 0.24f, Palette.White);
                    mesh.AddSphere(new Vector3(0f, 0.52f, -0.12f), 0.13f, Palette.White);
                    mesh.AddBox(new Vector3(0f, 0.66f, -0.12f), new Vector3(0.04f, 0.1f, 0.12f), none, Palette.TomatoRed);   // la cresta
                    mesh.AddCone(new Vector3(0f, 0.5f, -0.23f), 0.04f, new Vector3(0f, 0.48f, -0.37f), 5, Palette.CarrotOrange);
                    mesh.AddBox(new Vector3(0f, 0.3f, 0.22f), new Vector3(0.08f, 0.22f, 0.1f), Quaternion.Euler(-25f, 0f, 0f), Palette.Cream);   // la cola
                    break;

                case "deco_well":   // brocal de piedra, dos postes, eje con manija y techito rojo a dos aguas
                {
                    mesh.AddCylinder(new Vector3(0f, 0.38f, 0f), 0.76f, 0.76f, 10, none, Palette.Stone);
                    mesh.AddCylinder(new Vector3(0f, 0.775f, 0f), 0.68f, 0.04f, 10, none, Palette.SoilDark);   // la boca, en sombra
                    mesh.AddCylinder(new Vector3(0f, 0.785f, 0f), 0.42f, 0.04f, 10, none, Palette.Water);
                    for (int row = 0; row < 3; row++)
                    {
                        for (int i = 0; i < 10; i++)
                        {
                            float degrees = i * 36f + (row % 2) * 18f;
                            Quaternion turn = Quaternion.Euler(0f, degrees, 0f);
                            bool top = row == 2;
                            float height = top ? 0.18f : 0.32f;
                            float y = top ? 0.82f : 0.18f + row * 0.35f;
                            int color = !top && (i + row * 2) % 4 == 0 ? Palette.SoilLight : Palette.Stone;
                            mesh.AddBox(turn * new Vector3(0f, y, -0.78f), new Vector3(top ? 0.54f : 0.46f, height, top ? 0.3f : 0.14f), turn, color);
                        }
                    }

                    for (int side = -1; side <= 1; side += 2)
                    {
                        mesh.AddStanding(new Vector3(side * 0.8f, 0f, 0f), new Vector3(0.16f, 2.5f, 0.16f), none, Palette.Wood);
                    }

                    Quaternion alongX = Quaternion.Euler(0f, 0f, 90f);
                    mesh.AddCylinder(new Vector3(0f, 1.95f, 0f), 0.08f, 1.9f, 8, alongX, Palette.SoilLight);   // el eje
                    mesh.AddCylinder(new Vector3(0f, 1.95f, 0f), 0.13f, 0.34f, 8, alongX, Palette.WheatStraw);   // la soga enrollada
                    mesh.AddBox(new Vector3(0.97f, 1.83f, 0f), new Vector3(0.07f, 0.32f, 0.07f), none, Palette.SoilDark);   // la manija
                    mesh.AddBox(new Vector3(1.07f, 1.69f, 0f), new Vector3(0.24f, 0.07f, 0.07f), none, Palette.SoilDark);

                    mesh.AddBox(new Vector3(0f, 2.45f, 0f), new Vector3(1.75f, 0.12f, 0.12f), none, Palette.Wood);   // la viga
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Quaternion slope = Quaternion.Euler(side * 35f, 0f, 0f);
                        var center = new Vector3(0f, 2.52f, side * 0.33f);
                        for (int row = -1; row <= 1; row++)   // tres hileras de tejas, la de arriba montada sobre la de abajo
                        {
                            float along = side * row * 0.28f;
                            float lift = -row * 0.025f;
                            mesh.AddBox(center + slope * new Vector3(0f, lift, along), new Vector3(1.95f, 0.08f, 0.3f), slope, Palette.TomatoRed);
                            mesh.AddBox(center + slope * new Vector3(0f, lift + 0.015f, along + side * 0.13f), new Vector3(1.98f, 0.08f, 0.06f), slope, Palette.TomatoDark);
                        }
                    }

                    mesh.AddBox(new Vector3(0f, 2.8f, 0f), new Vector3(2.08f, 0.12f, 0.16f), none, Palette.Wood);   // la cumbrera
                    break;
                }

                case "part_well_bucket":   // origen en el eje: la soga cuelga hacia abajo
                    mesh.AddBox(new Vector3(0f, -0.27f, 0f), new Vector3(0.04f, 0.54f, 0.04f), none, Palette.WheatStraw);
                    mesh.AddBox(new Vector3(0f, -0.55f, 0f), new Vector3(0.42f, 0.04f, 0.04f), none, Palette.SoilDark);   // la manija
                    mesh.AddCylinder(new Vector3(0f, -0.74f, 0f), 0.22f, 0.36f, 10, none, Palette.Wood);
                    mesh.AddCylinder(new Vector3(0f, -0.62f, 0f), 0.235f, 0.06f, 10, none, Palette.SoilDark);
                    mesh.AddCylinder(new Vector3(0f, -0.86f, 0f), 0.235f, 0.06f, 10, none, Palette.SoilDark);
                    mesh.AddCylinder(new Vector3(0f, -0.555f, 0f), 0.18f, 0.02f, 10, none, Palette.Water);
                    break;

                case "part_crow":   // mira hacia -z
                    mesh.AddSphere(new Vector3(0f, 0.15f, 0f), 0.16f, Palette.SoilDark);
                    mesh.AddSphere(new Vector3(0f, 0.32f, -0.09f), 0.11f, Palette.SoilDark);
                    mesh.AddCone(new Vector3(0f, 0.32f, -0.17f), 0.045f, new Vector3(0f, 0.29f, -0.34f), 5, Palette.CarrotOrange);
                    mesh.AddSphere(new Vector3(-0.06f, 0.36f, -0.17f), 0.028f, Palette.White);
                    mesh.AddSphere(new Vector3(0.06f, 0.36f, -0.17f), 0.028f, Palette.White);
                    mesh.AddBox(new Vector3(0f, 0.17f, 0.2f), new Vector3(0.1f, 0.05f, 0.24f), Quaternion.Euler(-18f, 0f, 0f), Palette.SoilDark);
                    break;

                case "deco_haystack":   // un rollo acostado (con la espiral a la vista) y fardos rectangulares atados
                {
                    Quaternion alongZ = Quaternion.Euler(90f, 0f, 0f);
                    mesh.AddCylinder(new Vector3(-0.3f, 0.75f, 0.2f), 0.76f, 1.05f, 14, alongZ, Palette.WheatStraw);
                    mesh.AddCylinder(new Vector3(-0.3f, 0.75f, -0.06f), 0.78f, 0.09f, 14, alongZ, Palette.SoilLight);   // los hilos
                    mesh.AddCylinder(new Vector3(-0.3f, 0.75f, 0.46f), 0.78f, 0.09f, 14, alongZ, Palette.SoilLight);
                    float[] rings = { 0.62f, 0.47f, 0.32f, 0.17f };
                    for (int i = 0; i < rings.Length; i++)
                    {
                        mesh.AddCylinder(new Vector3(-0.3f, 0.75f, -0.335f - i * 0.015f), rings[i], 0.03f, 14, alongZ, i % 2 == 0 ? Palette.WheatGold : Palette.WheatStraw);
                    }

                    var bales = new[] { (new Vector3(1.12f, 0.28f, 0.05f), -12f), (new Vector3(1.08f, 0.82f, 0.1f), 9f) };
                    foreach ((Vector3 center, float yaw) in bales)
                    {
                        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                        mesh.AddBox(center, new Vector3(0.98f, 0.54f, 0.66f), turn, Palette.WheatGold);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            mesh.AddBox(center + turn * new Vector3(side * 0.24f, 0f, 0f), new Vector3(0.07f, 0.57f, 0.69f), turn, Palette.SoilLight);
                        }
                    }

                    for (int i = 0; i < 9; i++)   // paja suelta por el piso
                    {
                        var spot = new Vector3(-1.1f + i * 0.31f, 0.03f, -0.55f - (i % 3) * 0.17f);
                        mesh.AddBox(spot, new Vector3(0.3f, 0.03f, 0.05f), Quaternion.Euler(0f, i * 47f, 0f), Palette.WheatGold);
                    }

                    break;
                }

                default:
                    throw new InvalidOperationException("Decoración sin malla: " + id);
            }

            return mesh;
        }
    }
}
