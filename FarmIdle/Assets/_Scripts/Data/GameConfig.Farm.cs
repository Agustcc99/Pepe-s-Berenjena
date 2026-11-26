using System.Collections.Generic;
using UnityEngine;

namespace FarmIdle
{
    // GameConfig, parte Farm: lo que se compra para la granja: camión, decoraciones, ayudantes y skins.
    public sealed partial class GameConfig
    {
        [Header("Camión de reparto")]
        [SerializeField, Tooltip("Mejoras visuales del camión, en el orden en que se compran (el pad vende siempre la siguiente). Solo adorno.")]
        private TruckSkinRule[] truckSkins = TruckSkinRule.Defaults();

        [Header("Decoraciones (F-17)")]
        [SerializeField, Tooltip("Decoraciones cosméticas de la granja, en el orden en que se compran (el pad vende siempre la siguiente).")]
        private DecorationData[] decorations = new DecorationData[0];

        [SerializeField, Tooltip("Niveles de ayudantes automáticos, en el orden en que se compran (se reinician con cada temporada).")]
        private HelperData[] helpers = new HelperData[0];

        [SerializeField, Min(0f), Tooltip("Cada cuántos segundos de juego los ayudantes entregan, de una, las monedas que juntaron (0 = moneda a moneda).")]
        private float helperPayoutSeconds = 5f;

        [SerializeField, Tooltip("Skins (colores) del jugador, en el orden en que se compran. El color de fábrica no está en la lista.")]
        private SkinData[] skins = new SkinData[0];

        public IReadOnlyList<TruckSkinRule> TruckSkins => truckSkins;
        public IReadOnlyList<DecorationData> Decorations => decorations;
        public IReadOnlyList<HelperData> Helpers => helpers;
        public float HelperPayoutSeconds => helperPayoutSeconds;
        public IReadOnlyList<SkinData> Skins => skins;
    }
}
