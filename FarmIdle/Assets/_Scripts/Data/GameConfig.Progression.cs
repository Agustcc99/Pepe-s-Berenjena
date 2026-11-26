using System.Collections.Generic;
using UnityEngine;

namespace FarmIdle
{
    // GameConfig, parte Progression: zonas, mejoras, cultivos, niveles y perks, prestigio y cosecha rara.
    public sealed partial class GameConfig
    {
        [Header("Progresión")]
        [SerializeField, Tooltip("Las zonas bloqueables del nivel (ProgressionManager las busca por Id).")]
        private ZoneData[] zones = new ZoneData[0];

        [SerializeField, Tooltip("Las mejoras comprables (ProgressionManager las busca por Id).")]
        private UpgradeData[] upgrades = new UpgradeData[0];

        [SerializeField, Min(0.2f), Tooltip("Segundos que tarda en pagarse una compra completa parado sobre su pad (las monedas \"gotean\" a ese ritmo; usa el tiempo del juego).")]
        private float purchaseSeconds = 1.2f;

        [SerializeField, Min(0f), Tooltip("Segundos que hay que estar parado en el pad antes de que empiece a gotear, para no gastar monedas solo por cruzarlo.")]
        private float purchaseStartDelaySeconds = 1f;

        [Header("Cultivos")]
        [SerializeField, Tooltip("Todos los cultivos del juego. La partida guardada los referencia por Id (la mochila): SaveManager los busca acá.")]
        private CropData[] crops = new CropData[0];

        [Header("Niveles y perks (Fase 7)")]
        [SerializeField, Tooltip("Los perks que se eligen al subir de nivel (ProgressionManager los busca por Id).")]
        private PerkData[] perks = new PerkData[0];

        [SerializeField, Min(1), Tooltip("XP que hace falta para el nivel 2. El nivel L pide base x (L-1)^2 de XP acumulada: la XP es la suma de los precios BASE de lo vendido.")]
        private int levelBaseXp = 125;

        [SerializeField, Min(2), Tooltip("Nivel máximo. Cada nivel que se sube da un punto de perk (nivel máximo - 1 puntos en total).")]
        private int maxLevel = 20;

        [SerializeField, Min(1f), Tooltip("Tope del multiplicador PERMANENTE de velocidad (mejoras de monedas x perks). Deja lugar para el buff temporal de la Fase 8 y mantiene el movimiento controlable.")]
        private float maxMoveSpeedMultiplier = 1.5f;

        [Header("Prestigio (F-03)")]
        [SerializeField, Min(0.01f), Tooltip("Cuánto suma al precio de venta CADA temporada completada: el multiplicador es 1 + paso x temporadas (0,25 = x1,25, x1,5, x1,75...).")]
        private float prestigeStep = 0.25f;

        [SerializeField, Min(0f), Tooltip("F-11: semillas doradas que da cada temporada = base + temporadas / divisor (división entera).")]
        private int seedsPerSeasonBase = 1;

        [SerializeField, Min(1), Tooltip("F-11: ver 'seedsPerSeasonBase'.")]
        private int seedsPerSeasonDivisor = 2;

        [SerializeField, Tooltip("F-11: las mejoras permanentes de la tienda de prestigio, que se pagan con semillas doradas.")]
        private PrestigeShopItem[] prestigeShop = PrestigeShopItem.Defaults();

        [Header("Cosecha rara (J-04)")]
        [SerializeField, Range(0f, 1f), Tooltip("J-04: probabilidad de que una cosecha salga rara (dorada) y dé un premio extra en monedas al instante. 0 = apagado.")]
        private float rareHarvestChance = 0.03f;

        [SerializeField, Min(0f), Tooltip("J-04: el premio de una cosecha rara, en veces el precio de venta final del cultivo (con mejoras, prestigio y buffs).")]
        private float rareHarvestMultiplier = 3f;

        public IReadOnlyList<ZoneData> Zones => zones;
        public IReadOnlyList<UpgradeData> Upgrades => upgrades;
        public float PurchaseSeconds => purchaseSeconds;
        public float PurchaseStartDelaySeconds => purchaseStartDelaySeconds;
        public IReadOnlyList<CropData> Crops => crops;
        public IReadOnlyList<PerkData> Perks => perks;
        public int LevelBaseXp => levelBaseXp;
        public int MaxLevel => maxLevel;
        public float MaxMoveSpeedMultiplier => maxMoveSpeedMultiplier;
        public float PrestigeStep => prestigeStep;
        public float RareHarvestChance => rareHarvestChance;
        public float RareHarvestMultiplier => rareHarvestMultiplier;
        public System.Collections.Generic.IReadOnlyList<PrestigeShopItem> PrestigeShop => prestigeShop;

        // Semillas doradas que da cerrar la temporada número 'seasonNumber' (1 = la primera).
        public int SeedsForSeason(int seasonNumber)
        {
            return Mathf.Max(0, seedsPerSeasonBase) + Mathf.Max(0, seasonNumber) / Mathf.Max(1, seedsPerSeasonDivisor);
        }

        // El cultivo con ese Id, o null si no existe (por ejemplo, una partida vieja que guardó un cultivo que ya no está).
        public CropData FindCrop(string id)
        {
            if (string.IsNullOrEmpty(id) || crops == null) return null;

            for (int i = 0; i < crops.Length; i++)
            {
                if (crops[i] != null && crops[i].Id == id) return crops[i];
            }

            return null;
        }
    }
}
