using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FarmIdle.Tests
{
    // Niveles y perks con servicios reales: la XP sale de las ventas (precio BASE), el nivel se deduce de ella, cada nivel da un punto y
    // cada punto se gasta en un perk con efecto real en la mochila y en la velocidad.
    // Curva de prueba = la del juego: nivel 2 a los 125 de XP, el 3 a los 500, el 4 a los 1.125; tope en 20.
    public class LevelProgressionTests
    {
        private FieldTestWorld _world;
        private SaveRig _rig;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _world = FieldTestWorld.Create(1, 5f);
            _rig = SaveRig.Create(_world);
            _rig.Start();
            yield return null;
        }

        private GameObject _fertilizerHolder;

        [TearDown]
        public void TearDown()
        {
            if (_fertilizerHolder != null) Object.DestroyImmediate(_fertilizerHolder);
            _fertilizerHolder = null;
            _rig.Destroy();
            _world.Destroy();
            Time.timeScale = 1f;
        }

        // Da XP vendiendo tomates ($10 de XP base cada uno).
        private void GainXp(int xp)
        {
            for (int i = 0; i < xp / 10; i++) _rig.Economy.SellProduct(_rig.Tomato);
        }

        [UnityTest]
        public IEnumerator EverySale_GivesTheBasePriceAsXp_NotTheUpgradedOne()
        {
            Assert.AreEqual(1, _rig.Progression.Level);
            Assert.AreEqual(0L, _rig.Progression.Xp);

            _rig.Economy.SellProduct(_rig.Carrot);
            Assert.AreEqual(6L, _rig.Progression.Xp);

            _rig.Economy.AddCoins(1000);
            _rig.Progression.TryPay(_rig.Price, 150);   // el precio de venta pasa a x1,5
            long coins = _rig.Economy.SellProduct(_rig.Tomato);
            Assert.AreEqual(15L, coins, "Pagó $15 con la mejora de precio...");
            Assert.AreEqual(16L, _rig.Progression.Xp, "...pero la XP fue la del precio base ($10): comprar Precio no acelera los niveles.");
            yield break;
        }

        [UnityTest]
        public IEnumerator LevelUp_FiresOnce_AtTheThreshold_WithTheNewLevel()
        {
            var levels = new List<int>();
            _rig.Progression.LevelChanged += levels.Add;

            GainXp(120);
            Assert.AreEqual(1, _rig.Progression.Level);
            Assert.AreEqual(0, levels.Count);
            Assert.AreEqual(0, _rig.Progression.PerkPoints);

            _rig.Economy.SellProduct(_rig.Tomato);   // 130 de XP
            Assert.AreEqual(2, _rig.Progression.Level);
            CollectionAssert.AreEqual(new[] { 2 }, levels);
            Assert.AreEqual(1, _rig.Progression.PerkPoints, "Un punto por nivel que se sube.");

            _rig.Economy.SellProduct(_rig.Tomato);
            Assert.AreEqual(1, levels.Count, "Dentro del mismo nivel no vuelve a avisar.");

            _rig.Progression.GetLevelProgress(out long into, out long needed);
            Assert.AreEqual(140L - 125L, into);
            Assert.AreEqual(375L, needed);
            yield break;
        }

        [UnityTest]
        public IEnumerator ABigSale_CanSkipSeveralLevels_WithASingleNotice_AndAllThePoints()
        {
            var levels = new List<int>();
            _rig.Progression.LevelChanged += levels.Add;

            GainXp(1130);   // pasa del nivel 1 al 4 (1.125)

            Assert.AreEqual(4, _rig.Progression.Level);
            Assert.AreEqual(3, _rig.Progression.PerkPoints);
            Assert.AreEqual(4, levels[levels.Count - 1]);
            yield break;
        }

        [UnityTest]
        public IEnumerator TheMaxLevel_IsACap_AndGivesNineteenPointsInTotal()
        {
            _rig.Progression.Restore(new ProgressData { xp = 9_999_999 });

            Assert.AreEqual(20, _rig.Progression.Level);
            Assert.IsTrue(_rig.Progression.IsMaxLevel);
            Assert.AreEqual(19, _rig.Progression.PerkPointsEarned);
            _rig.Progression.GetLevelProgress(out long into, out long needed);
            Assert.AreEqual(0L, needed, "En el tope ya no hay un nivel siguiente.");

            int levelUps = 0;
            _rig.Progression.LevelChanged += _ => levelUps++;
            GainXp(500);
            Assert.AreEqual(20, _rig.Progression.Level);
            Assert.AreEqual(0, levelUps);
            yield break;
        }

        // Playtest 2026-11: en el nivel 20 había 19 puntos para 50 casilleros. Pasado el tope, cada paso de XP (el del último nivel: 4.625
        // con esta curva) da un punto extra hasta poder llenar todos los perks. Con perks de 10 casilleros cada uno (4 = 40 en total).
        [UnityTest]
        public IEnumerator PastTheMaxLevel_EveryStepOfXp_GivesAnExtraPoint_UntilAllPerksCanBeFilled()
        {
            PerkData[] big =
            {
                TestReflection.CreatePerk("big-a", PerkKind.BackpackCapacity, 1f, 10),
                TestReflection.CreatePerk("big-b", PerkKind.MoveSpeed, 0.01f, 10),
                TestReflection.CreatePerk("big-c", PerkKind.BackpackCapacity, 1f, 10),
                TestReflection.CreatePerk("big-d", PerkKind.MoveSpeed, 0.01f, 10),
            };
            TestReflection.Set(_rig.Config, "perks", big);
            Assert.AreEqual(40, _rig.Progression.PerkPointsCapacity);

            const long step = 4625L;   // 125 x (19^2 - 18^2)
            _rig.Progression.Restore(new ProgressData { xp = 45125L + step - 10L });   // a 10 de XP del primer punto extra
            Assert.AreEqual(20, _rig.Progression.Level);
            Assert.AreEqual(0, _rig.Progression.BonusPointsEarned);
            Assert.AreEqual(19, _rig.Progression.PerkPointsEarned);

            var bonuses = new List<int>();
            _rig.Progression.BonusPointEarned += bonuses.Add;
            GainXp(10);
            Assert.AreEqual(1, _rig.Progression.BonusPointsEarned);
            Assert.AreEqual(20, _rig.Progression.PerkPointsEarned, "El nivel sigue en 20 pero hay un punto más.");
            CollectionAssert.AreEqual(new[] { 1 }, bonuses, "Avisa una vez, con el total de extras.");
            Assert.AreEqual(20, _rig.Progression.Level);

            _rig.Progression.GetBonusProgress(out long into, out long needed);
            Assert.AreEqual(0L, into);
            Assert.AreEqual(step, needed);

            _rig.Progression.Restore(new ProgressData { xp = 9_999_999L });
            Assert.AreEqual(21, _rig.Progression.BonusPointsEarned, "Se frena en los puntos que faltan para llenar los perks (40 - 19).");
            Assert.AreEqual(40, _rig.Progression.PerkPointsEarned);
            _rig.Progression.GetBonusProgress(out into, out needed);
            Assert.AreEqual(step, needed, "Con todo lleno la barra sigue: muestra el avance a la próxima recompensa (hallazgo 2 de la auditoría).");

            foreach (PerkData perk in big) Object.DestroyImmediate(perk);
            TestReflection.Set(_rig.Config, "perks", _rig.Perks);
            yield break;
        }

        // Auditoría 2026-12 (hallazgo 2): con todos los puntos de perk ganados, cada paso más de XP da un fertilizante; con el stock lleno,
        // las monedas que vale. Los perks del rig (2 x 5 = 10) ya se llenan con los 19 niveles: cada paso pasado el tope es recompensa.
        [UnityTest]
        public IEnumerator WithThePerksFull_EveryStepOfXp_GivesAFertilizer_OrItsPriceInCoinsWhenTheStockIsFull()
        {
            _fertilizerHolder = new GameObject("FertilizerManager");
            FertilizerManager fertilizer = _fertilizerHolder.AddComponent<FertilizerManager>();
            fertilizer.Initialize(_rig.Config);

            const long cap = 45125L, step = 4625L;
            _rig.Progression.Restore(new ProgressData { xp = cap + step - 10L });
            Assert.AreEqual(0, _rig.Progression.XpRewardsEarned);
            Assert.AreEqual(0, fertilizer.Stock);

            var rewards = new List<string>();
            _rig.Progression.XpRewardEarned += (f, c) => rewards.Add(f + "/" + c);

            long coins = _rig.Economy.Balance;
            GainXp(10);
            Assert.AreEqual(1, fertilizer.Stock, "Un paso de XP con los perks llenos = un fertilizante.");
            Assert.AreEqual(coins + 10L, _rig.Economy.Balance, "Solo la venta: el fertilizante entró al stock, no hay monedas.");
            CollectionAssert.AreEqual(new[] { "1/0" }, rewards);
            Assert.AreEqual(0, _rig.Progression.BonusPointsEarned, "No es un punto de perk.");
            _rig.Progression.GetBonusProgress(out long into, out long needed);
            Assert.AreEqual(0L, into);
            Assert.AreEqual(step, needed, "La barra muestra el avance a la próxima recompensa.");

            // Stock lleno: paga lo que vale el fertilizante.
            fertilizer.DebugGive(fertilizer.MaxStock);
            _rig.Progression.Restore(new ProgressData { xp = cap + 2 * step - 10L });
            Assert.AreEqual(1, rewards.Count, "Restaurar una partida no entrega nada.");
            coins = _rig.Economy.Balance;
            long price = fertilizer.Price;
            Assert.Greater(price, 0L);

            GainXp(10);
            Assert.AreEqual(fertilizer.MaxStock, fertilizer.Stock);
            Assert.AreEqual(coins + 10L + price, _rig.Economy.Balance, "La venta más el precio del fertilizante.");
            CollectionAssert.AreEqual(new[] { "1/0", "0/" + price }, rewards);

            // Dentro del mismo paso no vuelve a dar nada.
            GainXp(100);
            Assert.AreEqual(2, rewards.Count);
            yield break;
        }

        // ---------- Elegir un perk ----------

        [UnityTest]
        public IEnumerator ChoosingAPerk_NeedsAPoint_SpendsIt_AndRecordsTheChoice()
        {
            Assert.IsFalse(_rig.Progression.CanChoose(_rig.Strength), "Sin puntos no se elige.");
            Assert.IsFalse(_rig.Progression.TryChoosePerk(_rig.Strength));
            Assert.AreEqual(0, _rig.Progression.PicksOf(_rig.Strength));

            GainXp(500);   // nivel 3: dos puntos
            Assert.AreEqual(2, _rig.Progression.PerkPoints);

            var kinds = new List<ProgressChangeKind>();
            _rig.Progression.Changed += change => kinds.Add(change.Kind);
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));

            Assert.AreEqual(1, _rig.Progression.PicksOf(_rig.Strength));
            Assert.AreEqual(1, _rig.Progression.PerkPoints);
            Assert.AreEqual(1, _rig.Progression.PerkPointsSpent);
            CollectionAssert.Contains(kinds, ProgressChangeKind.PerkChosen);

            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Quickness));
            Assert.AreEqual(0, _rig.Progression.PerkPoints);
            Assert.IsFalse(_rig.Progression.TryChoosePerk(_rig.Strength), "Se acabaron los puntos.");
            Assert.Throws<System.ArgumentNullException>(() => _rig.Progression.TryChoosePerk(null));
            yield break;
        }

        [UnityTest]
        public IEnumerator Strength_AddsOneBackpackSlotPerPick_KeepingWhatTheBackpackCarries()
        {
            GainXp(2000);   // nivel 5: cuatro puntos
            for (int i = 0; i < 6; i++) Assert.IsTrue(_rig.Backpack.TryAdd(_rig.Wheat));
            Assert.IsTrue(_rig.Backpack.Backpack.IsFull);
            Assert.AreEqual(6, _rig.Backpack.Backpack.Capacity);

            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));
            Assert.AreEqual(7, _rig.Backpack.Backpack.Capacity, "Carga UN objeto más.");
            Assert.AreEqual(6, _rig.Backpack.Backpack.Count, "Lo que llevaba se conserva.");
            Assert.IsFalse(_rig.Backpack.Backpack.IsFull);

            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));
            Assert.AreEqual(9, _rig.Backpack.Backpack.Capacity);
            Assert.AreEqual(3, _rig.Progression.Modifiers.BackpackBonus);
            yield break;
        }

        [UnityTest]
        public IEnumerator Strength_AddsToTheCoinUpgrade_AndRaisesTheMaximumTheStackIsSizedFor()
        {
            Assert.AreEqual(6 + 8 + 5, _rig.Backpack.MaxCapacity, "El máximo cuenta la base, la mejora de monedas al tope y los 5 usos de Fuerza.");

            _rig.Economy.AddCoins(1000);
            _rig.Progression.TryPay(_rig.Capacity, 100);   // +4
            GainXp(1130);
            _rig.Progression.TryChoosePerk(_rig.Strength);
            _rig.Progression.TryChoosePerk(_rig.Strength);

            Assert.AreEqual(6 + 4 + 2, _rig.Backpack.Backpack.Capacity);
            yield break;
        }

        [UnityTest]
        public IEnumerator Quickness_AddsAPercentagePerPick_OnTopOfTheCoinUpgrade_AndAnnouncesIt()
        {
            GainXp(2000);
            int changes = 0;
            _rig.Progression.ModifiersChanged += () => changes++;

            Assert.AreEqual(1f, _rig.Progression.Modifiers.MoveSpeed);
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Quickness));
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Quickness));
            Assert.AreEqual(1.10f, _rig.Progression.Modifiers.MoveSpeed, 1e-5f, "Dos elecciones de +5 %.");
            Assert.AreEqual(2, changes);

            _rig.Economy.AddCoins(500);
            _rig.Progression.TryPay(_rig.Speed, 80);   // x1,2
            Assert.AreEqual(1.2f * 1.10f, _rig.Progression.Modifiers.MoveSpeed, 1e-5f, "La mejora de monedas y el perk se multiplican.");
            yield break;
        }

        [UnityTest]
        public IEnumerator ThePermanentSpeed_IsCapped_SoTheTemporaryBoostStillMatters()
        {
            TestReflection.Set(_rig.Config, "maxMoveSpeedMultiplier", 1.25f);
            GainXp(2000);
            _rig.Economy.AddCoins(500);
            _rig.Progression.TryPay(_rig.Speed, 80);                    // x1,2
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Quickness));   // x1,2 x 1,05 = 1,26 > 1,25
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Quickness));

            Assert.AreEqual(1.25f, _rig.Progression.Modifiers.MoveSpeed, 1e-5f, "El tope del GameConfig manda.");
            yield break;
        }

        [UnityTest]
        public IEnumerator APerk_SoldOutAtItsMaxPicks_StopsTakingPoints()
        {
            _rig.Progression.Restore(new ProgressData { xp = 45125 });   // nivel 20: 19 puntos
            for (int i = 0; i < 5; i++) Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));

            Assert.IsTrue(_rig.Progression.IsMaxed(_rig.Strength));
            Assert.IsFalse(_rig.Progression.CanChoose(_rig.Strength));
            Assert.IsFalse(_rig.Progression.TryChoosePerk(_rig.Strength), "Un perk agotado no gasta puntos.");
            Assert.AreEqual(14, _rig.Progression.PerkPoints, "19 puntos menos los 5 gastados.");
            Assert.AreEqual(5, _rig.Progression.PicksOf(_rig.Strength));
            yield break;
        }

        [UnityTest]
        public IEnumerator ChoosingAPerk_OnlyWorksWhilePlaying()
        {
            GainXp(500);
            _world.Game.Pause();
            Assert.IsFalse(_rig.Progression.TryChoosePerk(_rig.Strength), "En pausa no se elige.");
            _world.Game.Resume();

            Assert.IsTrue(_world.Game.BeginAd());
            Assert.IsFalse(_rig.Progression.TryChoosePerk(_rig.Strength), "Con un anuncio en pantalla tampoco.");
            Assert.IsTrue(_world.Game.EndAd());

            Assert.AreEqual(2, _rig.Progression.PerkPoints, "Ningún punto se gastó.");
            Assert.IsTrue(_rig.Progression.TryChoosePerk(_rig.Strength));
            yield break;
        }

        [UnityTest]
        public IEnumerator APerkRemovedFromTheGame_DoesNotEatThePlayersPoints()
        {
            GainXp(500);   // dos puntos
            var data = _rig.Progression.CreateSnapshot();
            data.perkPicks = new[] { new PerkPickEntry { id = "perk-that-was-removed", picks = 2 } };
            _rig.Progression.Restore(data);

            Assert.AreEqual(2, _rig.Progression.PerkPoints, "Los puntos gastados en un perk que ya no existe se devuelven (no cuentan como gastados).");
            yield break;
        }

        // ---------- El perk usado por el pad ----------

        [UnityTest]
        public IEnumerator PerksSurviveCloseAndReopen_AndTheirEffectsComeBack()
        {
            GainXp(2000);
            _rig.Progression.TryChoosePerk(_rig.Strength);
            _rig.Progression.TryChoosePerk(_rig.Strength);
            _rig.Progression.TryChoosePerk(_rig.Quickness);
            string before = _rig.Describe();

            _rig.Restart();

            Assert.AreEqual(before, _rig.Describe());
            Assert.AreEqual(8, _rig.Backpack.Backpack.Capacity);
            Assert.AreEqual(1.05f, _rig.Progression.Modifiers.MoveSpeed, 1e-5f);
            Assert.AreEqual(1, _rig.Progression.PerkPoints, "Un punto sin gastar también se guarda.");
            yield break;
        }
    }
}
