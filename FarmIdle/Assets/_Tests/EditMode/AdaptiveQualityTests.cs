using NUnit.Framework;

namespace FarmIdle.Tests
{
    // La bajada automática de calidad en celulares lentos: cuándo baja, cuándo no, y que nunca sube ni se pasa del último escalón.
    public class AdaptiveQualityTests
    {
        // Corre `seconds` de juego con cuadros de `frameSeconds`; devuelve cuántas veces bajó.
        private static int Run(AdaptiveQualityLogic logic, float seconds, float frameSeconds)
        {
            int steps = 0;
            for (float t = 0f; t < seconds; t += frameSeconds)
            {
                if (logic.Tick(frameSeconds)) steps++;
            }
            return steps;
        }

        [Test]
        public void SmoothSixtyFps_NeverStepsDown()
        {
            var logic = new AdaptiveQualityLogic();
            Assert.AreEqual(0, Run(logic, 120f, 1f / 60f));
            Assert.AreEqual(QualityStep.Full, logic.Step);
        }

        [Test]
        public void SlowDevice_StepsDownOneAtATime_AndStopsAtHalfRate()
        {
            var logic = new AdaptiveQualityLogic();

            // 30 FPS sostenidos (33 ms por cuadro): baja a la resolución menor y, si sigue lento, a 30 FPS. Nada más.
            int steps = Run(logic, 120f, 1f / 30f);

            Assert.AreEqual(2, steps);
            Assert.AreEqual(QualityStep.HalfRate, logic.Step);
            Assert.AreEqual(0, Run(logic, 60f, 1f / 15f), "Después del último escalón no hay más cambios.");
        }

        [Test]
        public void ASingleSlowWindow_IsIgnored()
        {
            var logic = new AdaptiveQualityLogic();
            Run(logic, AdaptiveQualityLogic.WarmupSeconds + 0.1f, 1f / 60f);

            // Una ventana lenta (un pico de 3 s) y vuelve a la normalidad: no baja.
            Run(logic, AdaptiveQualityLogic.WindowSeconds + 0.1f, 1f / 30f);
            int steps = Run(logic, 60f, 1f / 60f);

            Assert.AreEqual(0, steps);
            Assert.AreEqual(QualityStep.Full, logic.Step);
        }

        [Test]
        public void TheWarmup_IsNotMeasured()
        {
            var logic = new AdaptiveQualityLogic();

            // Los primeros segundos (carga de escenas, pools, shaders) pueden ser lentos sin que cuenten.
            Assert.AreEqual(0, Run(logic, AdaptiveQualityLogic.WarmupSeconds - 0.5f, 1f / 10f));
            Assert.AreEqual(QualityStep.Full, logic.Step);
        }

        [Test]
        public void Hitches_AreIgnored()
        {
            var logic = new AdaptiveQualityLogic();
            Run(logic, AdaptiveQualityLogic.WarmupSeconds + 0.1f, 1f / 60f);

            // Un anuncio o una pestaña oculta dejan cuadros de segundos: no hacen pasar a un celular bueno por lento.
            for (int i = 0; i < 100; i++) Assert.IsFalse(logic.Tick(2f));
            Assert.IsFalse(logic.Tick(0f));
            Assert.IsFalse(logic.Tick(-1f));

            Assert.AreEqual(0, Run(logic, 60f, 1f / 60f));
            Assert.AreEqual(QualityStep.Full, logic.Step);
        }
    }
}
