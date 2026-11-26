namespace FarmIdle
{
    // Los escalones por los que baja la calidad cuando un celular no sostiene la fluidez. Se baja de a uno y nunca se sube
    // (subir y bajar según el momento produce tirones, y una partida dura minutos).
    public enum QualityStep
    {
        Full = 0,            // lo que pide el juego: 60 FPS a la resolución del nivel de calidad
        LowerResolution = 1, // menos píxeles por cuadro (escala de render más baja): lo primero que alivia a la GPU
        HalfRate = 2         // 30 FPS parejos: mejor un ritmo estable que un 40 que salta entre 30 y 60
    }

    // Decide cuándo bajar un escalón a partir de lo que tarda cada cuadro. Es lógica pura (sin Unity) para poder probarla:
    // AdaptiveQuality le pasa el tiempo de cada cuadro y aplica el cambio. Sin asignaciones de memoria.
    public sealed class AdaptiveQualityLogic
    {
        public const float WarmupSeconds = 4f;      // al empezar y después de cada cambio no se mide (carga de escenas, pools, shaders)
        public const float WindowSeconds = 3f;      // cada cuánto se saca el promedio
        public const float SlowFrameMs = 21f;       // por encima de esto el celular rinde menos de ~48 FPS: se considera lento
        public const float HitchSeconds = 0.25f;    // un cuadro más largo (anuncio, pestaña oculta, carga) no cuenta
        public const int SlowWindowsToStep = 2;     // ventanas lentas seguidas para bajar (una sola puede ser un pico)
        private const float WarmupAfterStep = 2f;

        private float warmup;
        private float windowTime;
        private int windowFrames;
        private int slowWindows;

        public QualityStep Step { get; private set; }

        // Devuelve true si con este cuadro hay que bajar un escalón (Step ya trae el nuevo).
        public bool Tick(float frameSeconds)
        {
            if (Step == QualityStep.HalfRate) return false;
            if (frameSeconds <= 0f || frameSeconds > HitchSeconds) return false;

            if (warmup < WarmupSeconds)
            {
                warmup += frameSeconds;
                return false;
            }

            windowTime += frameSeconds;
            windowFrames++;
            if (windowTime < WindowSeconds) return false;

            float averageMs = windowTime / windowFrames * 1000f;
            windowTime = 0f;
            windowFrames = 0;

            slowWindows = averageMs > SlowFrameMs ? slowWindows + 1 : 0;
            if (slowWindows < SlowWindowsToStep) return false;

            slowWindows = 0;
            warmup = WarmupSeconds - WarmupAfterStep;
            Step = Step + 1;
            return true;
        }
    }
}
