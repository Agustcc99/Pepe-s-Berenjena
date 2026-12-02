using System.Collections.Generic;

namespace FarmIdle.Tests
{
    // El plan de ritmo de la economía v1.0 (B-02): en qué orden se compra cada cosa y en qué minuto de JUGADOR REAL. La tabla de
    // costos del juego sale de calibrar el bot contra este plan (EconomyCalibration) y BalanceSimulationTests verifica que el
    // bot, con los costos reales, lo cumple.
    //
    // El plan reparte las 31 compras que existen hoy (5 zonas y 26 niveles de mejora; los 2 últimos son el Almacén de B-01) en ~4 h 10 min: una compra cada 2 a 4 min al
    // principio (la primera en el primer par de minutos), cada 5 a 10 min hasta la hora 1 y cada 10 a 12 min después, sin muros de más de 25 min. Velocidad y
    // Mochila se quedan en 3 niveles (F-04): la velocidad permanente ya toca su tope x1,5 con los perks y la mochila ya llega a
    // los 30 lugares que aguanta la pila de la espalda. Lo que falta para llegar a 8 horas lo pone F-03 (prestigio).
    internal static class EconomyPlan
    {
        // El bot es perfecto: no se distrae ni se equivoca de parcela. Un jugador real tarda ~2,5 veces más: la economía original se
        // la compraba el bot en 13 min y en el Galaxy A70 se terminó en 30 a 41 min (Q-02 y ROADMAP). A VERIFICAR con las
        // mediciones de Q-01 y Q-03 y los datos del portal (N-04): si el factor cambia, se recalibra con EconomyCalibration.
        public const float PlayerSlowdown = 2.5f;

        public const float LevelTwentyMinMinutes = 150f;   // nivel 20 "cerca de la hora 3" (jugador real)
        public const float LevelTwentyMaxMinutes = 210f;
        public const float MaxGapMinutes = 25f;            // ningún muro más largo entre dos compras

        public sealed class Entry
        {
            public string ZoneId;       // la zona que se abre, o null
            public string UpgradeId;    // la mejora cuyo próximo nivel se compra, o null
            public float Minutes;       // minuto de jugador real

            public string Id { get { return ZoneId ?? UpgradeId; } }
        }

        public static readonly Entry[] Entries =
        {
            // Compras 1 a 14: los costos de siempre; los minutos son los que da hoy el bot (auditoría 2026-12).
            Up("upgrade_growth", 1.8f),
            Up("upgrade_price", 4.1f),
            Zone("zone_east", 7.1f),
            Up("upgrade_speed", 9.4f),
            Up("upgrade_growth", 12.7f),
            Up("upgrade_capacity", 15.4f),
            Up("upgrade_price", 19.1f),
            Up("upgrade_speed", 23.2f),
            Up("upgrade_capacity", 27.5f),
            Up("upgrade_growth", 32.4f),
            Zone("zone_west", 38.4f),
            Up("upgrade_speed", 45.4f),
            Up("upgrade_price", 54.1f),
            Up("upgrade_capacity", 63.6f),
            // Medio del juego (auditoría 2026-12, hallazgo 1): Crecimiento y Precio pasan de 6 a 9 niveles y las compras quedan cada
            // ~10-12 min (antes, huecos de 13 a 20 min). Ver DECISIONES.md.
            Up("upgrade_growth", 73.3f),
            Zone("zone_north", 83.9f),
            Up("upgrade_price", 94f),
            Up("upgrade_growth", 103.6f),
            Up("upgrade_price", 114f),
            Zone("zone_northwest", 125f),
            Up("upgrade_growth", 137.2f),
            Up("upgrade_price", 147f),
            Up("upgrade_growth", 158.6f),
            Up("upgrade_price", 170f),
            Zone("zone_northeast", 182.3f),
            Up("upgrade_growth", 193.7f),
            Up("upgrade_price", 204.2f),
            Up("upgrade_growth", 216.4f),
            Up("upgrade_price", 227.4f),
            Up("upgrade_offline", 239.2f),   // B-01 (tanda 2): el Almacén es una compra de fin de juego (3 h y 4 h de tope offline)
            Up("upgrade_offline", 249.7f),
        };

        private static Entry Zone(string id, float minutes) { return new Entry { ZoneId = id, Minutes = minutes }; }
        private static Entry Up(string id, float minutes) { return new Entry { UpgradeId = id, Minutes = minutes }; }

        // Segundos de BOT en los que cada compra tendría que pasar (el bot es PlayerSlowdown veces más rápido).
        public static List<BalanceBot.CalibrationStep> BotSteps()
        {
            var steps = new List<BalanceBot.CalibrationStep>(Entries.Length);
            foreach (Entry entry in Entries)
            {
                steps.Add(new BalanceBot.CalibrationStep { ZoneId = entry.ZoneId, UpgradeId = entry.UpgradeId, AtSeconds = entry.Minutes * 60f / PlayerSlowdown });
            }

            return steps;
        }
    }
}
