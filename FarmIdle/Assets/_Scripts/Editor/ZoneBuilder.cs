using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace FarmIdle.EditorTools
{
    // Las zonas del mundo: cada terreno cerrado (un baldío vallado, con yuyos, piedras y troncos alrededor de un candado), el campo de 3 x 3 parcelas que queda apagado hasta
    // desbloquearlo y el portón entre el campo inicial y la zona. Viene de la Fase 6 (AR-05). Dónde está cada zona y qué cultivo
    // tiene son las tablas de ProgressionData; lo que comparten todos los pads, de PadBuilder.
    // Es una biblioteca: Phase2SceneBuilder.BuildAll llama a CreateAssets (las mallas se rehacen en cada corrida) y la escena, a Build.
    internal static class ZoneBuilder
    {
        private const string MeshesFolder = "Assets/Meshes/Environment";

        private const string GateMeshPath = MeshesFolder + "/SM_ZoneGate.asset";
        // Tres variantes del baldío (semillas fijas), repartidas entre las zonas para que no se vean calcadas.
        private static readonly string[] LockedMeshNames = { "SM_ZoneLocked", "SM_ZoneLocked_B", "SM_ZoneLocked_C" };
        private const int LockedSeed = 5150;
        private const float LockClearRadius = 1.9f;   // sin nada alrededor del candado del medio

        private const float GateSize = 3f;         // el portón de una zona, 3 x 3
        private const float ZoneSlab = 8f;         // el terreno cerrado: el campo (3 x 3 a paso 2,4) más sus marcos

        // ---------- Assets ----------

        internal static void CreateAssets()
        {
            Phase1SceneBuilder.EnsureFolder(MeshesFolder);

            Phase3SceneBuilder.SaveMesh(BuildGate().ToMesh("SM_ZoneGate"), GateMeshPath);
            for (int i = 0; i < LockedMeshNames.Length; i++)
            {
                Phase3SceneBuilder.SaveMesh(BuildLockedZone(new System.Random(LockedSeed + i)).ToMesh(LockedMeshNames[i]), LockedMeshPath(i));
            }
        }

        private static string LockedMeshPath(int variant) => MeshesFolder + "/" + LockedMeshNames[variant] + ".asset";

        // El portón de una zona: pad de piedra con dos postes y un travesaño, como una entrada.
        private static PaletteMeshBuilder BuildGate()
        {
            var mesh = new PaletteMeshBuilder();
            const float frame = 0.12f;
            const float padTop = PadBuilder.PadTop;

            PadBuilder.AddPadBase(mesh, GateSize, Palette.Stone, Palette.WheatGold, true, 1.05f);

            // Un candado en el piso, adelantado para que el travesaño no lo tape.
            AddPadlock(mesh, new Vector3(0f, padTop, -0.45f), 0.58f);

            // Los postes a los costados (no tapan el cartel: este va más arriba).
            mesh.AddBox(new Vector3(-1.4f, 0.7f, 0f), new Vector3(0.2f, 1.4f, 0.2f), Quaternion.identity, Palette.Wood);
            mesh.AddBox(new Vector3(1.4f, 0.7f, 0f), new Vector3(0.2f, 1.4f, 0.2f), Quaternion.identity, Palette.Wood);
            mesh.AddBox(new Vector3(0f, 1.45f, 0f), new Vector3(3.1f, 0.16f, 0.2f), Quaternion.identity, Palette.Wood);
            return mesh;
        }

        // El terreno cerrado: pasto con manchones de tierra, yuyos, matas, piedras, tocones y troncos, una valla de madera alrededor y
        // un candado en el medio. Ocupa el lugar del campo. Todo bajo (no tapa lo de atrás) y sin colisión.
        private static PaletteMeshBuilder BuildLockedZone(System.Random random)
        {
            var mesh = new PaletteMeshBuilder();
            float half = ZoneSlab * 0.5f;

            AddDirtPatches(mesh, random);
            Scatter(random, 2, 2.6f, at => AddLog(mesh, at, random));
            Scatter(random, 3, 2.8f, at => AddStump(mesh, at, random));
            Scatter(random, 6, 3.2f, at => AddRocks(mesh, at, random));
            Scatter(random, 4, 3.0f, at => AddBush(mesh, at, random));
            Scatter(random, 20, 3.3f, at => AddWeed(mesh, at, random));

            // Valla: postas cada 1,33 y dos varas por lado.
            for (int i = -3; i <= 3; i++)
            {
                float a = i * (ZoneSlab - 0.4f) / 6f;
                mesh.AddBox(new Vector3(a, 0.45f, half - 0.1f), new Vector3(0.16f, 0.9f, 0.16f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(a, 0.45f, -half + 0.1f), new Vector3(0.16f, 0.9f, 0.16f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(half - 0.1f, 0.45f, a), new Vector3(0.16f, 0.9f, 0.16f), Quaternion.identity, Palette.Wood);
                mesh.AddBox(new Vector3(-half + 0.1f, 0.45f, a), new Vector3(0.16f, 0.9f, 0.16f), Quaternion.identity, Palette.Wood);
            }

            foreach (float rail in new[] { 0.35f, 0.7f })
            {
                mesh.AddBox(new Vector3(0f, rail, half - 0.1f), new Vector3(ZoneSlab - 0.2f, 0.09f, 0.08f), Quaternion.identity, Palette.WheatStraw);
                mesh.AddBox(new Vector3(0f, rail, -half + 0.1f), new Vector3(ZoneSlab - 0.2f, 0.09f, 0.08f), Quaternion.identity, Palette.WheatStraw);
                mesh.AddBox(new Vector3(half - 0.1f, rail, 0f), new Vector3(0.08f, 0.09f, ZoneSlab - 0.2f), Quaternion.identity, Palette.WheatStraw);
                mesh.AddBox(new Vector3(-half + 0.1f, rail, 0f), new Vector3(0.08f, 0.09f, ZoneSlab - 0.2f), Quaternion.identity, Palette.WheatStraw);
            }

            // Candado grande en el medio.
            AddPadlock(mesh, new Vector3(0f, 0.08f, -0.2f), 1.2f);
            return mesh;
        }

        // Un candado que se lee desde la cámara: cuerpo dorado con marco, ojo de la cerradura y un arco redondo, inclinado hacia atrás.
        // 'basePoint' es el centro de su borde de abajo; con escala 1 mide 1,5 de ancho y unos 1,9 de alto.
        private static void AddPadlock(PaletteMeshBuilder mesh, Vector3 basePoint, float scale)
        {
            Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
            Vector3 At(float x, float y, float z) => basePoint + tilt * (new Vector3(x, y, z) * scale);

            mesh.AddBox(At(0f, 0.55f, 0.04f), new Vector3(1.52f, 1.1f, 0.4f) * scale, tilt, Palette.WheatStraw);
            mesh.AddBox(At(0f, 0.55f, -0.04f), new Vector3(1.3f, 0.9f, 0.46f) * scale, tilt, Palette.WheatGold);

            Quaternion facing = tilt * Quaternion.Euler(90f, 0f, 0f);   // el disco, de cara hacia adelante
            mesh.AddCylinder(At(0f, 0.65f, -0.27f), 0.17f * scale, 0.05f * scale, 10, facing, Palette.SoilDark);
            mesh.AddBox(At(0f, 0.42f, -0.27f), new Vector3(0.13f, 0.34f, 0.05f) * scale, tilt, Palette.SoilDark);

            // El arco: dos patas y media vuelta de tramos cortos.
            const float radius = 0.46f, legBottom = 1.05f, legTop = 1.38f, thickness = 0.12f;
            const int segments = 6;
            var points = new List<Vector3> { At(-radius, legBottom, 0f) };
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.PI * (1f - i / (float)segments);
                points.Add(At(Mathf.Cos(angle) * radius, legTop + Mathf.Sin(angle) * radius, 0f));
            }

            points.Add(At(radius, legBottom, 0f));
            for (int i = 0; i + 1 < points.Count; i++)
            {
                Vector3 delta = points[i + 1] - points[i];
                mesh.AddCylinder((points[i] + points[i + 1]) * 0.5f, thickness * scale, delta.magnitude + thickness * scale * 0.6f, 6,
                    Quaternion.FromToRotation(Vector3.up, delta.normalized), Palette.Stone);
            }
        }

        // 'count' cosas en puntos al azar dentro de la valla, dejando libre el centro del candado.
        private static void Scatter(System.Random random, int count, float reach, System.Action<Vector3> add)
        {
            for (int placed = 0; placed < count;)
            {
                var at = new Vector3(SceneryBuilder.Range(random, -reach, reach), 0f, SceneryBuilder.Range(random, -reach, reach));
                if (at.sqrMagnitude < LockClearRadius * LockClearRadius) continue;

                add(at);
                placed++;
            }
        }

        // Manchones chatos de tierra, cada uno a una altura apenas distinta (así no titilan donde se pisan).
        private static void AddDirtPatches(PaletteMeshBuilder mesh, System.Random random)
        {
            const int count = 11;
            for (int i = 0; i < count; i++)
            {
                float radius = i == 0 ? 1.6f : SceneryBuilder.Range(random, 0.45f, 1.15f);
                float reach = 3.6f - radius;
                Vector3 at = i == 0 ? Vector3.zero : new Vector3(SceneryBuilder.Range(random, -reach, reach), 0f, SceneryBuilder.Range(random, -reach, reach));
                at.y = 0.012f + i * 0.003f;
                mesh.AddCylinder(at, radius, 0.012f, 7, Quaternion.Euler(0f, SceneryBuilder.Range(random, 0f, 360f), 0f), Palette.SoilLight);
            }
        }

        private static void AddWeed(PaletteMeshBuilder mesh, Vector3 at, System.Random random)
        {
            bool dry = random.Next(4) == 0;
            float turn = SceneryBuilder.Range(random, 0f, 360f);
            float height = SceneryBuilder.Range(random, 0.35f, 0.65f);
            for (int blade = 0; blade < 5; blade++)
            {
                Quaternion around = Quaternion.Euler(0f, turn + blade * 72f, 0f);
                Vector3 foot = at + around * new Vector3(0.07f, 0f, 0f);
                int color = dry ? Palette.WheatStraw : blade % 2 == 0 ? Palette.LeafLight : Palette.LeafDark;
                mesh.AddCone(foot, 0.08f, foot + around * new Vector3(0.22f, height * (blade % 2 == 0 ? 1f : 0.75f), 0f), 3, color);
            }

            if (!dry && random.Next(3) == 0) mesh.AddSphere(at + Vector3.up * (height + 0.02f), 0.09f, random.Next(2) == 0 ? Palette.White : Palette.Flower);
        }

        private static void AddBush(PaletteMeshBuilder mesh, Vector3 at, System.Random random)
        {
            float size = SceneryBuilder.Range(random, 0.3f, 0.45f);
            mesh.AddSphere(at + Vector3.up * size * 0.6f, size, Palette.LeafDark);
            mesh.AddSphere(at + new Vector3(size * 0.8f, size * 0.4f, -size * 0.3f), size * 0.7f, Palette.LeafLight);
            mesh.AddSphere(at + new Vector3(-size * 0.7f, size * 0.35f, size * 0.2f), size * 0.62f, Palette.LeafDark);
        }

        // Una piedra medio enterrada con una o dos piedritas al lado.
        private static void AddRocks(PaletteMeshBuilder mesh, Vector3 at, System.Random random)
        {
            float size = SceneryBuilder.Range(random, 0.2f, 0.4f);
            mesh.AddSphere(at + Vector3.up * size * 0.35f, size, Palette.Stone);

            int pebbles = 1 + random.Next(2);
            for (int i = 0; i < pebbles; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, SceneryBuilder.Range(random, 0f, 360f), 0f) * new Vector3(size * 1.3f, 0f, 0f);
                mesh.AddSphere(at + offset + Vector3.up * 0.05f, size * 0.4f, Palette.Stone);
            }
        }

        private static void AddStump(PaletteMeshBuilder mesh, Vector3 at, System.Random random)
        {
            float radius = SceneryBuilder.Range(random, 0.28f, 0.4f);
            float height = SceneryBuilder.Range(random, 0.3f, 0.45f);
            mesh.AddCylinder(at + Vector3.up * height * 0.5f, radius, height, 8, Quaternion.identity, Palette.Wood);
            mesh.AddCylinder(at + Vector3.up * (height + 0.015f), radius * 0.82f, 0.03f, 8, Quaternion.identity, Palette.WheatStraw);   // el corte
            mesh.AddCylinder(at + Vector3.up * (height + 0.035f), radius * 0.35f, 0.02f, 8, Quaternion.identity, Palette.SoilLight);    // el anillo
        }

        private static void AddLog(PaletteMeshBuilder mesh, Vector3 at, System.Random random)
        {
            const float radius = 0.24f;
            float length = SceneryBuilder.Range(random, 1.1f, 1.5f);
            Quaternion lying = Quaternion.Euler(0f, SceneryBuilder.Range(random, 0f, 180f), 0f) * Quaternion.Euler(0f, 0f, 90f);
            Vector3 center = at + Vector3.up * radius;
            mesh.AddCylinder(center, radius, length, 8, lying, Palette.Wood);
            mesh.AddCylinder(center, radius * 0.75f, length + 0.04f, 8, lying, Palette.WheatStraw);   // asoma en las dos puntas
        }

        // ---------- Escena ----------

        // Agrega a la escena abierta las zonas bloqueadas, cada una con su portón y su campo apagado. Los assets se recargan por ruta
        // justo antes de usarlos.
        internal static void Build(Transform parent)
        {
            int index = 0;
            foreach (ProgressionData.ZoneSpec zone in ProgressionData.Zones) BuildZone(parent, zone, index++ % LockedMeshNames.Length);
        }

        private static void BuildZone(Transform parent, ProgressionData.ZoneSpec spec, int lockedVariant)
        {
            var zoneData = Phase2SceneBuilder.LoadRequired<ZoneData>(ProgressionData.ZonePath(spec));
            var lockedMesh = Phase2SceneBuilder.LoadRequired<Mesh>(LockedMeshPath(lockedVariant));
            var soilMesh = Phase2SceneBuilder.LoadRequired<Mesh>("Assets/Meshes/Plots/SM_PlotSoil.asset");
            var material = Phase2SceneBuilder.LoadRequired<Material>(Phase3SceneBuilder.PaletteMaterialPath);

            var zoneObject = new GameObject(spec.File);
            zoneObject.transform.SetParent(parent, false);

            // La mitad cerrada: baldío vallado con candado.
            var locked = new GameObject("Locked", typeof(MeshFilter), typeof(MeshRenderer));
            locked.transform.SetParent(zoneObject.transform, false);
            locked.transform.position = spec.Center;
            locked.GetComponent<MeshFilter>().sharedMesh = lockedMesh;
            var lockedRenderer = locked.GetComponent<MeshRenderer>();
            lockedRenderer.sharedMaterial = material;
            lockedRenderer.shadowCastingMode = ShadowCastingMode.Off;

            // La mitad abierta: el campo de 3 x 3 parcelas, apagado hasta desbloquear. Sus plantas salen del pool.
            var field = new GameObject("Field");
            field.transform.SetParent(zoneObject.transform, false);
            field.transform.position = spec.Center;

            var plots = new List<Object>();
            for (int row = 0; row < Phase3SceneBuilder.FieldRows; row++)
            {
                var crop = Phase2SceneBuilder.LoadRequired<CropData>(Phase3SceneBuilder.CropPath(spec.Rows[row]));
                for (int column = 0; column < Phase3SceneBuilder.FieldColumns; column++)
                {
                    plots.Add(Phase3SceneBuilder.CreatePlot(field.transform, row, column, crop, soilMesh, material));
                }
            }

            var plotField = field.AddComponent<PlotField>();
            EditorUi.WireArray(plotField, "plots", plots);
            DailyCropBuilder.AddMarkers(field.transform, plots);   // IN-02
            field.SetActive(false);

            var controller = zoneObject.AddComponent<ZoneController>();
            EditorUi.Wire(controller, ("zone", zoneData), ("lockedRoot", locked), ("unlockedRoot", field));

            // El portón entre el campo inicial y la zona.
            var gate = PadBuilder.BuildPadObject<ZoneUnlockPad>(zoneObject.transform, "Gate", spec.Gate, Phase2SceneBuilder.LoadRequired<Mesh>(GateMeshPath), GateSize, out Transform visual);
            EditorUi.Wire(gate, ("zone", zoneData));
            PadBuilder.WirePadCommon(gate, visual);
        }
    }
}
