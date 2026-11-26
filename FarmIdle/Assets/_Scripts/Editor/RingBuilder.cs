using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace FarmIdle.EditorTools
{
    // La onda dorada del suelo (V-08): el anillo y el objeto de escena que lo abre. Va aparte de Phase5SceneBuilder (tope de líneas).
    internal static class RingBuilder
    {
        private const string MeshPath = "Assets/Meshes/VFX/SM_RingGold.asset";
        private const string PrefabPath = "Assets/Prefabs/VFX/Ring_Gold.prefab";

        // Un anillo de radio 1 armado con cajitas doradas, mismo material de la paleta, sin colliders ni sombra.
        // Las carpetas de VFX las crea Phase5SceneBuilder.CreateAssets antes de llamar acá.
        internal static void CreateAssets()
        {
            const int segments = 20;
            const float radius = 1f;
            float arc = 2f * Mathf.PI * radius / segments;

            var builder = new PaletteMeshBuilder();
            for (int i = 0; i < segments; i++)
            {
                float angle = i * 360f / segments;
                Quaternion rotation = Quaternion.Euler(0f, -angle, 0f);
                Vector3 center = rotation * new Vector3(radius, 0f, 0f);
                builder.AddBox(center, new Vector3(0.12f, 0.05f, arc * 1.05f), rotation, Palette.WheatGold);
            }

            Phase3SceneBuilder.SaveMesh(builder.ToMesh("SM_RingGold"), MeshPath);

            var root = new GameObject("Ring_Gold", typeof(MeshFilter), typeof(MeshRenderer));
            root.GetComponent<MeshFilter>().sharedMesh = Phase2SceneBuilder.LoadRequired<Mesh>(MeshPath);
            var renderer = root.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = Phase2SceneBuilder.LoadRequired<Material>(Phase3SceneBuilder.PaletteMaterialPath);
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
        }

        // El objeto de la escena que escucha compras, decoraciones y cosechas raras para abrir la onda del suelo.
        internal static void BuildRingFeedback()
        {
            var go = new GameObject("RingFeedback");
            var feedback = go.AddComponent<RingFeedback>();
            EditorUi.Wire(feedback, ("ringPrefab", Phase2SceneBuilder.LoadRequired<GameObject>(PrefabPath)));
        }
    }
}
