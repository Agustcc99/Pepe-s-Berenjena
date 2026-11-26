using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FarmIdle
{
    // Cuida la fluidez en celulares de gama media: si el juego rinde menos de ~48 FPS de forma sostenida, baja primero la resolución de
    // render y, si no alcanza, pasa a 30 FPS parejos. Nunca sube. No hace nada en el Editor (los tiempos del Editor no valen) ni cuando la
    // página ya limita los FPS (iPhone/iPad en la web: ahí el tiempo de cuadro de ~33 ms es a propósito, no un celular lento).
    public sealed class AdaptiveQuality : MonoBehaviour
    {
        private const float ResolutionFactor = 0.8f;
        private const float MinimumRenderScale = 0.6f;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int FI_FpsCap();
#endif

        private readonly AdaptiveQualityLogic logic = new AdaptiveQualityLogic();

        public QualityStep Step => logic.Step;

        private void Awake()
        {
#if UNITY_EDITOR
            enabled = false;
#elif UNITY_WEBGL
            int pageCap = FI_FpsCap();
            if (pageCap > 0 && pageCap < 58) enabled = false;
#endif
        }

        private void Update()
        {
            if (logic.Tick(Time.unscaledDeltaTime)) Apply(logic.Step);
        }

        private static void Apply(QualityStep step)
        {
            if (step == QualityStep.LowerResolution)
            {
                var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (pipeline != null) pipeline.renderScale = Mathf.Max(MinimumRenderScale, pipeline.renderScale * ResolutionFactor);
            }
            else if (step == QualityStep.HalfRate)
            {
                Application.targetFrameRate = 30;
            }

            Debug.Log("[FarmIdle] Calidad adaptativa: el dispositivo no sostiene la fluidez, escalón " + step + ".");
        }
    }
}
