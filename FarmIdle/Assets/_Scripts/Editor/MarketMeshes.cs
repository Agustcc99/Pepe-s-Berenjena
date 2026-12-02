using UnityEngine;

namespace FarmIdle.EditorTools
{
    // Las mallas del mercado: el pad de venta (la moneda del piso) y el puesto de verduras. Salieron de Phase5SceneBuilder (tope de 500 líneas).
    // Phase5SceneBuilder las guarda como assets y arma la escena.
    internal static class MarketMeshes
    {
        private const float PadSize = 3f;          // el pad visible mide 3 x 3 (igual que en Phase5SceneBuilder)
        private const float PadTop = PadBuilder.PadTop;

        // Plataforma baja con borde de madera, piso claro y una moneda dorada grande en el medio: se lee como "acá se
        // vende" desde la cámara del juego.
        internal static PaletteMeshBuilder BuildPad()
        {
            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;
            PadBuilder.AddPadBase(mesh, PadSize, Palette.Wood, Palette.WheatGold, false);

            // La moneda del piso: borde con relieve, cara dorada, un sol de rayos estampado y un centro redondo.
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.015f, 0f), 1.0f, 0.03f, 24, none, Palette.WheatStraw);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.03f, 0f), 0.86f, 0.03f, 24, none, Palette.WheatGold);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.045f, 0f), 0.72f, 0.03f, 24, none, Palette.WheatStraw);
            mesh.AddCylinder(new Vector3(0f, PadTop + 0.06f, 0f), 0.66f, 0.03f, 24, none, Palette.WheatGold);
            for (int ray = 0; ray < 4; ray++)
            {
                mesh.AddBox(new Vector3(0f, PadTop + 0.085f, 0f), new Vector3(1.08f, 0.02f, 0.14f), Quaternion.Euler(0f, ray * 45f, 0f), Palette.WheatStraw);
            }

            mesh.AddCylinder(new Vector3(0f, PadTop + 0.1f, 0f), 0.2f, 0.05f, 16, none, Palette.WheatGold);

            // Dos faroles en las esquinas del fondo: poste, farol dorado y capuchón rojo (adorno: el pad ya es parte del mercado).
            foreach (float side in new[] { -1f, 1f })
            {
                var corner = new Vector3(side * (PadSize * 0.5f - 0.17f), 0.3f, PadSize * 0.5f - 0.17f);
                mesh.AddStanding(corner, new Vector3(0.1f, 1.15f, 0.1f), none, Palette.Wood);
                mesh.AddBox(corner + new Vector3(0f, 1.3f, 0f), new Vector3(0.26f, 0.3f, 0.26f), none, Palette.WheatGold);
                mesh.AddCone(corner + new Vector3(0f, 1.44f, 0f), 0.22f, corner + new Vector3(0f, 1.66f, 0f), 4, Palette.TomatoRed);
            }

            return mesh;
        }

        // El puesto de verduras: mostrador de madera con tres cajones de producto, techo de toldo a rayas rojas y crema que baja hacia
        // el frente, fondo de tablas y un cartel con la moneda arriba. Mide 2 de ancho (X) por 1,2 de fondo; el frente mira a +Z
        // (la escena lo gira para que mire a la cámara). Origen en el suelo, al centro.
        internal static PaletteMeshBuilder BuildStand()
        {
            var mesh = new PaletteMeshBuilder();

            foreach (float x in new[] { -0.95f, 0.95f })
            {
                mesh.AddStanding(new Vector3(x, 0f, -0.5f), new Vector3(0.1f, 2.1f, 0.1f), Quaternion.identity, Palette.Wood);
                mesh.AddStanding(new Vector3(x, 0f, 0.55f), new Vector3(0.1f, 1.8f, 0.1f), Quaternion.identity, Palette.Wood);
            }

            mesh.AddBox(new Vector3(0f, 1.3f, -0.55f), new Vector3(2f, 1.4f, 0.05f), Quaternion.identity, Palette.SoilLight);   // fondo
            mesh.AddBox(new Vector3(0f, 0.45f, 0.2f), new Vector3(1.9f, 0.9f, 0.5f), Quaternion.identity, Palette.Wood);       // mostrador
            mesh.AddBox(new Vector3(0f, 0.935f, 0.2f), new Vector3(2f, 0.07f, 0.6f), Quaternion.identity, Palette.Cream);

            // Cajones con producto en el piso, delante del mostrador (desde la cámara, que mira en picada, el toldo taparía los del mostrador):
            // tomates, zanahorias y repollos.
            const float crateTop = 0.3f;
            const float crateZ = 1.15f;
            float[] crateX = { -0.62f, 0f, 0.62f };
            foreach (float x in crateX)
            {
                mesh.AddBox(new Vector3(x, 0.15f, crateZ), new Vector3(0.55f, 0.3f, 0.46f), Quaternion.identity, Palette.SoilLight);
            }

            foreach (Vector2 t in new[] { new Vector2(-0.13f, -0.09f), new Vector2(0.13f, -0.09f), new Vector2(-0.13f, 0.1f), new Vector2(0.13f, 0.1f) })
            {
                mesh.AddSphere(new Vector3(crateX[0] + t.x, crateTop + 0.04f, crateZ + t.y), 0.1f, Palette.TomatoRed);
            }

            foreach (Vector2 c in new[] { new Vector2(-0.15f, -0.08f), new Vector2(0.02f, 0.1f), new Vector2(0.16f, -0.05f), new Vector2(-0.05f, 0.0f) })
            {
                var basePoint = new Vector3(crateX[1] + c.x, crateTop - 0.02f, crateZ + c.y);
                mesh.AddCone(basePoint, 0.055f, basePoint + new Vector3(c.x * 0.5f, 0.3f, c.y * 0.5f), 6, Palette.CarrotOrange);
                mesh.AddBox(basePoint + new Vector3(c.x * 0.5f, 0.3f, c.y * 0.5f), new Vector3(0.1f, 0.06f, 0.1f), Quaternion.identity, Palette.LeafLight);   // hojitas
            }

            mesh.AddSphere(new Vector3(crateX[2] - 0.1f, crateTop + 0.08f, crateZ), 0.15f, Palette.LeafLight);
            mesh.AddSphere(new Vector3(crateX[2] + 0.12f, crateTop + 0.07f, crateZ - 0.08f), 0.14f, Palette.LeafDark);
            mesh.AddSphere(new Vector3(crateX[2] + 0.05f, crateTop + 0.06f, crateZ + 0.1f), 0.12f, Palette.LeafLight);

            // Sobre el mostrador, una canasta de frutas a la vista (chica, para que el toldo no la tape del todo).
            mesh.AddBox(new Vector3(0.55f, 1.0f, 0.4f), new Vector3(0.5f, 0.12f, 0.3f), Quaternion.identity, Palette.SoilLight);
            mesh.AddSphere(new Vector3(0.47f, 1.12f, 0.4f), 0.1f, Palette.CarrotOrange);
            mesh.AddSphere(new Vector3(0.65f, 1.12f, 0.4f), 0.1f, Palette.CarrotOrange);

            // Toldo: seis franjas inclinadas (el frente más bajo) y el volado que cuelga adelante.
            float[] stripeX = { -0.925f, -0.555f, -0.185f, 0.185f, 0.555f, 0.925f };
            for (int i = 0; i < stripeX.Length; i++)
            {
                int color = i % 2 == 0 ? Palette.TomatoRed : Palette.Cream;
                mesh.AddBox(new Vector3(stripeX[i], 1.93f, 0.12f), new Vector3(0.37f, 0.06f, 1.35f), Quaternion.Euler(16f, 0f, 0f), color);
                mesh.AddBox(new Vector3(stripeX[i], 1.64f, 0.78f), new Vector3(0.37f, 0.2f, 0.04f), Quaternion.identity, color);

                // Festón: un rombo colgando de cada franja (borde del toldo en picos).
                mesh.AddBox(new Vector3(stripeX[i], 1.5f, 0.79f), new Vector3(0.26f, 0.26f, 0.035f), Quaternion.Euler(0f, 0f, 45f), color);
            }

            // Vivo dorado en el borde del toldo y una bolita en cada poste de adelante.
            mesh.AddBox(new Vector3(0f, 1.755f, 0.8f), new Vector3(2.04f, 0.04f, 0.05f), Quaternion.identity, Palette.WheatGold);
            foreach (float x in new[] { -0.95f, 0.95f })
            {
                mesh.AddSphere(new Vector3(x, 1.83f, 0.55f), 0.075f, Palette.WheatGold);
            }

            // Guirnalda de banderines desde el cartel hasta los postes de atrás.
            Vector3 signTop = new Vector3(0f, 2.62f, -0.5f);
            int[] flagColors = { Palette.TomatoRed, Palette.Water, Palette.WheatGold, Palette.LeafLight, Palette.Flower };
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 end = new Vector3(side * 0.95f, 2.2f, -0.5f);
                Vector3 dir = end - signTop;
                mesh.AddBox((signTop + end) * 0.5f, new Vector3(0.025f, 0.025f, dir.magnitude), Quaternion.LookRotation(dir), Palette.Wood);
                for (int f = 1; f <= 4; f++)
                {
                    Vector3 p = signTop + dir * (f / 5f) + new Vector3(0f, -0.02f, 0f);
                    mesh.AddCone(p, 0.12f, p + new Vector3(0f, -0.28f, 0f), 3, flagColors[(f + (side > 0f ? 2 : 0)) % flagColors.Length]);
                }
            }

            // Barril de manzanas del lado del pad y una maceta con flores al frente del otro lado.
            mesh.AddCylinder(new Vector3(-1.3f, 0.3f, 0.3f), 0.3f, 0.6f, 12, Quaternion.identity, Palette.SoilLight);
            mesh.AddCylinder(new Vector3(-1.3f, 0.2f, 0.3f), 0.32f, 0.06f, 12, Quaternion.identity, Palette.Wood);
            mesh.AddCylinder(new Vector3(-1.3f, 0.42f, 0.3f), 0.32f, 0.06f, 12, Quaternion.identity, Palette.Wood);
            foreach (Vector2 a in new[] { new Vector2(-0.1f, -0.06f), new Vector2(0.1f, -0.03f), new Vector2(0f, 0.1f) })
            {
                mesh.AddSphere(new Vector3(-1.3f + a.x, 0.68f, 0.3f + a.y), 0.11f, Palette.TomatoRed);
            }

            mesh.AddCylinder(new Vector3(1.3f, 0.12f, 0.75f), 0.17f, 0.24f, 10, Quaternion.identity, Palette.CarrotDark);
            mesh.AddSphere(new Vector3(1.3f, 0.34f, 0.75f), 0.15f, Palette.LeafLight);
            mesh.AddSphere(new Vector3(1.24f, 0.4f, 0.8f), 0.07f, Palette.Flower);
            mesh.AddSphere(new Vector3(1.36f, 0.38f, 0.7f), 0.07f, Palette.WheatGold);

            // Cartel con la moneda, sobre el toldo y mirando al frente.
            mesh.AddStanding(new Vector3(0f, 1.95f, -0.5f), new Vector3(0.08f, 0.3f, 0.08f), Quaternion.identity, Palette.Wood);
            Quaternion faceFront = Quaternion.Euler(90f, 0f, 0f);
            mesh.AddCylinder(new Vector3(0f, 2.4f, -0.5f), 0.34f, 0.07f, 16, faceFront, Palette.WheatStraw);
            mesh.AddCylinder(new Vector3(0f, 2.4f, -0.47f), 0.27f, 0.07f, 16, faceFront, Palette.WheatGold);
            return mesh;
        }

        private static int _glass;
        private static int _glassShine;

        // Tiene que correr antes de escribir la textura de la paleta (con CropShapes.Prepare).
        internal static void Prepare()
        {
            _glass = Palette.Register(new Color32(0x7F, 0xB8, 0xD8, 255));
            _glassShine = Palette.Register(new Color32(0xD6, 0xEE, 0xF8, 255));
        }

        // El camión de reparto (V-17, sobre el pulido del 2026-11-25): la cámara lo ve desde atrás y desde arriba, así que el detalle va en
        // la caja (piso de tablones, estacas y barandas), la compuerta (luces traseras, patente), el paragolpes a rayas y la luneta de la
        // cabina con su reflejo; adelante, capó de trompa redonda con parrilla, faros redondos y paragolpes. Ruedas de 16 lados y
        // guardabarros curvos. Mide 1,3 de ancho (X) por ~4,2 de largo; la cabina mira a +Z. Origen en el suelo, al centro.
        // Nivel 0 azul, 1 rojo con franja y faros dorados, 2 verde con toldo de lona, 3 dorado con baliza, escapes y llantas doradas.
        internal static PaletteMeshBuilder BuildTruck(int level)
        {
            if (_glass == 0) throw new System.InvalidOperationException("MarketMeshes.Prepare tiene que correr antes de armar el camión.");

            var mesh = new PaletteMeshBuilder();
            Quaternion none = Quaternion.identity;
            Quaternion axisX = Quaternion.Euler(0f, 0f, 90f);
            Quaternion facingZ = Quaternion.Euler(90f, 0f, 0f);

            int cab = level == 1 ? Palette.TomatoRed : (level == 2 ? Palette.LeafDark : (level >= 3 ? Palette.WheatGold : Palette.Water));
            int hub = level >= 3 ? Palette.WheatGold : Palette.Cream;

            mesh.AddBox(new Vector3(0f, 0.38f, 0f), new Vector3(1.1f, 0.16f, 3.9f), none, Palette.SoilDark);   // chasis

            foreach (float x in new[] { -0.6f, 0.6f })
            {
                float side = Mathf.Sign(x);
                foreach (float z in new[] { 1.15f, -1.05f })
                {
                    mesh.AddCylinder(new Vector3(x, 0.3f, z), 0.3f, 0.22f, 16, axisX, Palette.SoilDark);                       // cubierta
                    mesh.AddCylinder(new Vector3(x + side * 0.02f, 0.3f, z), 0.17f, 0.22f, 12, axisX, Palette.Stone);         // flanco
                    mesh.AddCylinder(new Vector3(x + side * 0.04f, 0.3f, z), 0.13f, 0.22f, 10, axisX, hub);                    // llanta
                    mesh.AddCylinder(new Vector3(x + side * 0.08f, 0.3f, z), 0.05f, 0.22f, 6, axisX, Palette.Stone);           // tapa

                    // Guardabarros curvo sobre la rueda: del color de la cabina adelante y de madera atrás.
                    mesh.AddEllipsoid(new Vector3(side * 0.66f, 0.52f, z), new Vector3(0.11f, 0.2f, 0.38f), none, 4, 12, z > 0f ? cab : Palette.SoilLight);
                }
            }

            // Caja: piso de tablones alternados, costados con baranda y estacas, pared contra la cabina y una compuerta atrás.
            for (int plank = 0; plank < 5; plank++)
            {
                mesh.AddBox(new Vector3(-0.52f + plank * 0.26f, 0.52f, -0.8f), new Vector3(0.26f, 0.1f, 2.2f), none, plank % 2 == 0 ? Palette.Wood : Palette.SoilLight);
            }

            mesh.AddBox(new Vector3(-0.61f, 0.77f, -0.8f), new Vector3(0.08f, 0.4f, 2.2f), none, Palette.Wood);
            mesh.AddBox(new Vector3(0.61f, 0.77f, -0.8f), new Vector3(0.08f, 0.4f, 2.2f), none, Palette.Wood);
            mesh.AddBox(new Vector3(0f, 0.77f, 0.26f), new Vector3(1.3f, 0.4f, 0.08f), none, Palette.Wood);
            mesh.AddBox(new Vector3(0f, 0.64f, -1.9f), new Vector3(1.3f, 0.16f, 0.08f), none, Palette.Wood);
            foreach (float x in new[] { -0.61f, 0.61f })
            {
                mesh.AddBox(new Vector3(x, 1.0f, -0.8f), new Vector3(0.12f, 0.05f, 2.3f), none, Palette.SoilLight);   // baranda
                foreach (float z in new[] { -1.85f, -0.8f, 0.2f })
                {
                    mesh.AddBox(new Vector3(x, 0.82f, z), new Vector3(0.12f, 0.5f, 0.1f), none, Palette.SoilLight);   // estaca
                    mesh.AddCylinder(new Vector3(x, 1.04f, z), 0.06f, 0.03f, 6, none, Palette.Stone);                 // remache
                }
            }

            // Compuerta: patente clara con franja del color de la cabina, luces traseras redondas y paragolpes a rayas.
            mesh.AddBox(new Vector3(0f, 0.66f, -1.955f), new Vector3(0.36f, 0.11f, 0.03f), none, Palette.Cream);
            mesh.AddBox(new Vector3(0f, 0.7f, -1.97f), new Vector3(0.36f, 0.03f, 0.03f), none, cab);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                mesh.AddCylinder(new Vector3(x, 0.66f, -1.96f), 0.09f, 0.04f, 10, facingZ, Palette.TomatoRed);
                mesh.AddCylinder(new Vector3(x, 0.66f, -1.98f), 0.045f, 0.02f, 8, facingZ, Palette.WheatStraw);
            }

            for (int s = 0; s < 6; s++)
            {
                int stripe = level >= 3 || s % 2 == 0 ? Palette.WheatGold : Palette.SoilDark;
                mesh.AddBox(new Vector3(-0.5f + s * 0.2f, 0.42f, -1.98f), new Vector3(0.2f, 0.13f, 0.12f), none, stripe);
            }

            // Cabina: cuerpo bajo del color, vidrios arriba con parantes, techo redondeado claro y una luneta con reflejo atrás.
            const float cabZ = 0.95f;
            mesh.AddBox(new Vector3(0f, 0.8f, cabZ), new Vector3(1.25f, 0.56f, 0.95f), none, cab);
            mesh.AddBox(new Vector3(0f, 1.09f, cabZ), new Vector3(1.27f, 0.04f, 0.97f), none, Palette.Cream);   // filete de la cintura
            mesh.AddBox(new Vector3(0f, 1.28f, cabZ), new Vector3(1.18f, 0.36f, 0.86f), none, _glass);
            foreach (float x in new[] { -0.57f, 0.57f })
            {
                foreach (float z in new[] { cabZ - 0.41f, cabZ + 0.41f })
                {
                    mesh.AddBox(new Vector3(x, 1.28f, z), new Vector3(0.08f, 0.38f, 0.08f), none, cab);   // parante
                }

                mesh.AddBox(new Vector3(x * 1.01f, 1.3f, cabZ + 0.05f), new Vector3(0.012f, 0.24f, 0.07f), Quaternion.Euler(-30f, 0f, 0f), _glassShine);   // reflejo
                mesh.AddBox(new Vector3(x * 1.11f, 0.95f, cabZ - 0.2f), new Vector3(0.03f, 0.04f, 0.14f), none, Palette.Stone);                           // manija
            }

            mesh.AddBox(new Vector3(0f, 1.28f, cabZ), new Vector3(0.08f, 0.38f, 0.88f), none, cab);   // parante del medio (luneta partida)
            foreach (float x in new[] { -0.3f, 0.26f })
            {
                mesh.AddBox(new Vector3(x, 1.3f, cabZ - 0.435f), new Vector3(0.06f, 0.26f, 0.012f), Quaternion.Euler(0f, 0f, -28f), _glassShine);
            }

            // V-18: el techo va del color de la cabina (claro, desde la cámara de arriba parecía un plato blanco) con un filete crema.
            mesh.AddBox(new Vector3(0f, 1.46f, cabZ), new Vector3(1.26f, 0.02f, 0.94f), none, Palette.Cream);
            mesh.AddBox(new Vector3(0f, 1.49f, cabZ), new Vector3(1.22f, 0.05f, 0.9f), none, cab);
            mesh.AddEllipsoid(new Vector3(0f, 1.51f, cabZ), new Vector3(0.5f, 0.05f, 0.36f), none, 4, 16, cab);

            // Capó con trompa redonda, parrilla, faros redondos y paragolpes.
            mesh.AddBox(new Vector3(0f, 0.78f, 1.72f), new Vector3(1.16f, 0.44f, 0.6f), none, cab);
            mesh.AddCylinder(new Vector3(0f, 0.78f, 2.02f), 0.22f, 1.16f, 12, axisX, cab);
            mesh.AddBox(new Vector3(0f, 1.005f, 1.72f), new Vector3(0.06f, 0.01f, 0.6f), none, Palette.Cream);   // nervio del capó
            mesh.AddBox(new Vector3(0f, 0.76f, 2.23f), new Vector3(0.56f, 0.28f, 0.04f), none, Palette.Stone);
            for (int slat = 0; slat < 3; slat++)
            {
                mesh.AddBox(new Vector3(0f, 0.68f + slat * 0.08f, 2.25f), new Vector3(0.5f, 0.03f, 0.02f), none, Palette.SoilDark);
            }

            foreach (float x in new[] { -0.42f, 0.42f })
            {
                mesh.AddCylinder(new Vector3(x, 0.84f, 2.2f), 0.12f, 0.06f, 12, facingZ, Palette.Stone);
                mesh.AddCylinder(new Vector3(x, 0.84f, 2.23f), 0.09f, 0.03f, 12, facingZ, level >= 1 ? Palette.WheatGold : Palette.Cream);
            }

            mesh.AddBox(new Vector3(0f, 0.5f, 2.2f), new Vector3(1.32f, 0.12f, 0.12f), none, level >= 3 ? Palette.WheatGold : Palette.Stone);

            foreach (float x in new[] { -0.74f, 0.74f })
            {
                mesh.AddEllipsoid(new Vector3(x, 1.28f, 1.3f), new Vector3(0.05f, 0.09f, 0.04f), none, 3, 6, Palette.Stone);   // espejo
                mesh.AddBox(new Vector3(x * 0.92f, 1.2f, 1.3f), new Vector3(0.1f, 0.03f, 0.03f), none, Palette.Stone);
            }

            if (level >= 1)
            {
                // Franja clara a lo largo de la caja.
                foreach (float x in new[] { -0.66f, 0.66f })
                {
                    mesh.AddBox(new Vector3(x, 0.8f, -0.8f), new Vector3(0.03f, 0.1f, 2.2f), none, Palette.Cream);
                }
            }

            if (level >= 2)
            {
                // Toldo de lona sobre la caja: cuatro postes y un techo apenas inclinado, con festón rojo atrás.
                foreach (float x in new[] { -0.61f, 0.61f })
                {
                    foreach (float z in new[] { -1.82f, 0.2f })
                    {
                        mesh.AddStanding(new Vector3(x, 0.97f, z), new Vector3(0.06f, 0.6f, 0.06f), none, Palette.Wood);
                    }
                }

                mesh.AddBox(new Vector3(0f, 1.6f, -0.8f), new Vector3(1.5f, 0.05f, 2.4f), Quaternion.Euler(3f, 0f, 0f), Palette.WheatStraw);
                mesh.AddBox(new Vector3(0f, 1.6f, -2.0f), new Vector3(1.5f, 0.12f, 0.06f), none, Palette.TomatoRed);
                for (int p = 0; p < 5; p++)
                {
                    mesh.AddBox(new Vector3(-0.6f + p * 0.3f, 1.5f, -2.0f), new Vector3(0.2f, 0.2f, 0.04f), Quaternion.Euler(0f, 0f, 45f), p % 2 == 0 ? Palette.TomatoRed : Palette.Cream);
                }
            }

            if (level >= 3)
            {
                // Baliza en el techo de la cabina, dos escapes cromados detrás y paragolpes dorado.
                mesh.AddCylinder(new Vector3(0f, 1.62f, 0.95f), 0.14f, 0.12f, 10, none, Palette.TomatoRed);
                mesh.AddCylinder(new Vector3(0f, 1.72f, 0.95f), 0.08f, 0.1f, 8, none, Palette.WheatStraw);
                foreach (float x in new[] { -0.5f, 0.5f })
                {
                    mesh.AddStanding(new Vector3(x, 1.0f, 0.38f), new Vector3(0.07f, 0.9f, 0.07f), none, Palette.Stone);
                    mesh.AddEllipsoid(new Vector3(x, 1.92f, 0.38f), new Vector3(0.06f, 0.06f, 0.06f), none, 3, 8, Palette.WheatGold);
                }
            }

            return mesh;
        }
    }
}
