using System.Diagnostics;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace FarmIdle.Tests
{
    // Herramienta, no prueba: juega la economía entera con el BalanceBot y varias temporadas con el PrestigeBot sobre los DATOS
    // reales e imprime un informe para buscar qué mejorar (ritmo de compras, ingreso, tiempo muerto, sumideros, temporadas).
    // Es explícita: se corre a mano con el filtro "FarmIdle.Tests.GameAudit".
    public class GameAudit
    {
        private static GameConfig LoadConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:GameConfig");
            return AssetDatabase.LoadAssetAtPath<GameConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        private static float Real(float botSeconds) => botSeconds * EconomyPlan.PlayerSlowdown / 60f;   // minutos de jugador real

        [Test, Explicit("Auditoría de economía y ritmo: imprime un informe, no verifica nada.")]
        public void PrintTheAudit()
        {
            GameConfig config = LoadConfig();
            var text = new StringBuilder("[FarmIdle] AUDITORIA\n");
            var watch = Stopwatch.StartNew();

            // 1) Temporada 0 completa: compras, huecos y en qué se va el tiempo.
            var bot = new BalanceBot(config) { MaxSeconds = 10f * 3600f };
            bot.Run();
            text.AppendLine("== Temporada 0 (minutos de jugador real, x" + EconomyPlan.PlayerSlowdown + ")");
            float longest = 0f;
            foreach (BalanceBot.Purchase p in bot.Purchases)
            {
                float rate = p.SincePrevious > 0f ? p.Cost / Real(p.SincePrevious) : 0f;
                text.AppendLine(string.Format("  {0,6:0.0}  hueco {1,5:0.0}  {2,7}  ~{3,6:0}/min  {4}", Real(p.AtSeconds), Real(p.SincePrevious), p.Cost, rate, p.Name));
                if (p.SincePrevious > longest) longest = p.SincePrevious;
            }

            float total = bot.WalkSeconds + bot.WaitSeconds;
            text.AppendLine(string.Format("  compras {0}/{1}  todo comprado min {2:0.0}  hueco max {3:0.0}  caminar {4:P0}  esperar {5:P0}  fertilizantes {6}  ganado {7}",
                bot.Purchases.Count, bot.TotalPurchasesNeeded, Real(bot.TotalPurchaseSeconds), Real(longest), bot.WalkSeconds / bot.ElapsedSeconds, bot.WaitSeconds / bot.ElapsedSeconds, bot.FertilizersUsed, bot.CoinsEarned));
            text.Append("  niveles (min real):");
            foreach (int level in new[] { 2, 3, 5, 10, 15, 20, 25, 30 })
            {
                float s = bot.SecondsToLevel(level);
                text.Append(" N" + level + "=" + (s < 0f ? "-" : Real(s).ToString("0")));
            }

            text.AppendLine();

            // 2) Ingreso con todo comprado: una hora más de bot sin comprar.
            long before = bot.CoinsEarned;
            float walkBefore = bot.WalkSeconds, waitBefore = bot.WaitSeconds, t0 = bot.ElapsedSeconds;
            bot.PlayUntil(t0 + 3600f);
            double perRealHour = (bot.CoinsEarned - before) / EconomyPlan.PlayerSlowdown;
            text.AppendLine(string.Format("== Ingreso final: {0:0} por hora real ({1:0}/min)  caminar {2:P0} esperar {3:P0}",
                perRealHour, perRealHour / 60.0, (bot.WalkSeconds - walkBefore) / 3600f, (bot.WaitSeconds - waitBefore) / 3600f));

            // 3) Cultivos: rinde por parcela y por lugar de mochila.
            text.AppendLine("== Cultivos (precio base): monedas/s por parcela | monedas por lugar de mochila");
            foreach (CropData crop in config.Crops)
            {
                text.AppendLine(string.Format("  {0,-11} {1,4:0}s  {2,4}  {3,5:0.00}/s", crop.Id, crop.GrowSeconds, crop.SellPrice, crop.SellPrice / crop.GrowSeconds));
            }

            // 4) Sumideros y granjas de temporada frente al ingreso final.
            long deco = 0, helpers = 0, skins = 0;
            foreach (DecorationData d in config.Decorations) deco += d.Cost;
            foreach (HelperData h in config.Helpers) helpers += h.Cost;
            foreach (SkinData s in config.Skins) skins += s.Cost;
            text.AppendLine(string.Format("== Sumideros: decoraciones {0} ({1:0.0} h)  ayudantes {2} ({3:0.0} h)  skins {4} ({5:0.0} h)",
                deco, deco / perRealHour, helpers, helpers / perRealHour, skins, skins / perRealHour));
            foreach (ZoneData zone in config.Zones)
            {
                if (zone.RequiredSeason > 0) text.AppendLine(string.Format("  granja de temporada {0}: {1} ({2:0} min de ingreso final, sin x prestigio)", zone.Id, zone.UnlockCost, zone.UnlockCost / perRealHour * 60.0));
            }

            text.AppendLine(string.Format("  fertilizante con 5 zonas {0} ({1:0.0} min)", config.FertilizerPriceFor(5), config.FertilizerPriceFor(5) / perRealHour * 60.0));

            // Hallazgo 5: el tope offline por hora crece con las zonas de la temporada 0. Sin tope, el offline es la producción ideal
            // (parcelas cosechadas sin parar, sin encanto ni perks) x la eficiencia; limita el menor de los dos.
            double uncapped = bot.IdealCoinsPerSecond * 3600.0 * config.OfflineEfficiency;
            text.Append("  offline: tope por hora segun zonas (x" + config.OfflineCapStepPerZone + "), % del ingreso activo final:");
            for (int zones = 0; zones <= 5; zones++)
            {
                float cap = config.OfflineMaxCoinsPerHourFor(zones);
                text.Append(string.Format("  {0}z={1:0} ({2:P0})", zones, cap, cap / perRealHour));
            }

            float finalCap = config.OfflineMaxCoinsPerHourFor(bot.OpenBaseZones);
            text.AppendLine();
            text.AppendLine(string.Format("  offline al final ({0} zonas): sin tope {1:0}/h ({2:P0} del activo) vs tope {3:0}/h -> limita {4}; 2 h = {5:0}, 4 h = {6:0}",
                bot.OpenBaseZones, uncapped, uncapped / perRealHour, finalCap, uncapped > finalCap ? "el TOPE" : "la EFICIENCIA",
                System.Math.Min(uncapped, finalCap) * 2.0, System.Math.Min(uncapped, finalCap) * 4.0));

            // 5) Temporadas: las dos políticas de tienda, con y sin semillas de pedidos.
            foreach (PrestigeBot.ShopPolicy policy in new[] { PrestigeBot.ShopPolicy.IncomeFirst, PrestigeBot.ShopPolicy.CheapestFirst })
            {
                var prestige = new PrestigeBot(config) { Policy = policy, OrderSeedsPerSeason = 1 };
                prestige.Run(12);   // 12 y no 10: con la tienda de 5 niveles (hallazgo 4) se completa en la ~11.ª
                text.AppendLine("== Prestigio " + policy + " (1 semilla de pedidos por temporada)");
                text.AppendLine(prestige.Report(EconomyPlan.PlayerSlowdown));
            }

            // 6) Sensibilidad: cuánto cambia la temporada 0 si crecen o pagan más las plantas (¿el cuello de botella es caminar?).
            text.AppendLine("== Sensibilidad (temporada 0): todo comprado min | ingreso final por hora real");
            foreach (float[] m in new[] { new[] { 1f, 1f }, new[] { 1.5f, 1f }, new[] { 2f, 1f }, new[] { 1f, 1.5f } })
            {
                var probe = new BalanceBot(config, null, new BalanceBot.SeasonStart { GrowthMultiplier = m[0], PriceMultiplier = m[1] }) { MaxSeconds = 10f * 3600f };
                probe.Run();
                long earned = probe.CoinsEarned;
                probe.PlayUntil(probe.ElapsedSeconds + 3600f);
                text.AppendLine(string.Format("  crec x{0} precio x{1}: min {2:0.0} | {3:0}/h", m[0], m[1], Real(probe.TotalPurchaseSeconds), (probe.CoinsEarned - earned) / EconomyPlan.PlayerSlowdown));
            }

            text.AppendLine("(simulado en " + watch.ElapsedMilliseconds + " ms)");
            Debug.Log(text.ToString());
        }
    }
}
