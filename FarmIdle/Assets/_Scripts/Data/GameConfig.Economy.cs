using System.Collections.Generic;
using UnityEngine;

namespace FarmIdle
{
    // GameConfig, parte Economy: monedas, venta, pedidos del pueblo y cultivo del día.
    public sealed partial class GameConfig
    {
        [Header("Economía")]
        [SerializeField, Min(0), Tooltip("Monedas con las que empieza una partida nueva.")]
        private int startingCoins;

        [Header("Venta")]
        [SerializeField, Min(0.02f), Tooltip("Segundos entre una venta y la siguiente mientras el jugador está en la zona de venta (usa el tiempo del juego: en pausa y con un anuncio no corre).")]
        private float sellIntervalSeconds = 0.12f;

        [SerializeField, Min(0.05f), Tooltip("Segundos que tarda un producto en volar de la espalda del jugador a la zona de venta (solo la animación; la moneda y el \"+N\" aparecen al llegar).")]
        private float sellFlightSeconds = 0.3f;

        [Header("Pedidos del pueblo (F-18)")]
        [SerializeField, Min(0), Tooltip("F-18: zonas compradas que hacen falta para que aparezca el cartel de pedidos (0 = desde el principio).")]
        private int ordersMinZones = 2;

        [SerializeField, Min(0), Tooltip("F-17 (auditoría 2026-12, hallazgo 1a): zonas compradas que hacen falta para que se desbloqueen las decoraciones (0 = desde el principio). Antes eran todas las zonas.")]
        private int decorationsMinZones = 3;

        [SerializeField, Range(0.1f, 3f), Tooltip("F-18: cantidad de un pedido normal, en fracción de la capacidad de la mochila.")]
        private float orderQuantityShare = 0.8f;

        [SerializeField, Min(1), Tooltip("F-18: cantidad mínima de un pedido normal.")]
        private int orderMinQuantity = 4;

        [SerializeField, Min(1), Tooltip("F-18: cantidad máxima de un pedido normal.")]
        private int orderMaxQuantity = 24;

        [SerializeField, Min(1f), Tooltip("F-18: el pedido grande pide esta cantidad de veces la de uno normal.")]
        private float orderBigFactor = 2f;

        [SerializeField, Min(1), Tooltip("F-18: cantidad máxima de un pedido grande.")]
        private int orderBigMaxQuantity = 40;

        [SerializeField, Min(0f), Tooltip("F-18: premio de un pedido normal, en fracción extra sobre lo que valdrían esas unidades vendidas (0,25 = +25 %).")]
        private float orderBonus = 0.25f;

        [SerializeField, Min(0f), Tooltip("F-18: lo mismo para el pedido grande.")]
        private float orderBigBonus = 0.4f;

        [SerializeField, Min(0f), Tooltip("F-18: segundos de juego hasta que sale un pedido nuevo en el lugar de uno normal cumplido.")]
        private float orderRefillSeconds = 60f;

        [SerializeField, Min(0f), Tooltip("F-18: lo mismo para el lugar del pedido grande.")]
        private float orderBigRefillSeconds = 600f;

        [SerializeField, Min(0), Tooltip("F-18: semillas doradas que pueden dar los pedidos grandes en una temporada (de a 1 por pedido grande).")]
        private int orderSeedsPerSeasonCap = 2;

        [SerializeField, Tooltip("F-18: los cultivos que pueden salir en un pedido, con su zona y su peso.")]
        private OrderCropRule[] orderCrops = OrderCropRule.Defaults();

        [Header("Cultivo del día (IN-02)")]
        [SerializeField, Range(0f, 2f), Tooltip("IN-02: cuánto más paga el cultivo del día (0,25 = +25 %). Se elige por fecha entre los cultivos de las zonas abiertas. 0 = apagado. PROVISORIO (B-05).")]
        private float dailyCropBonus = 0.25f;

        public long StartingCoins => startingCoins;
        public float SellIntervalSeconds => sellIntervalSeconds;
        public float SellFlightSeconds => sellFlightSeconds;
        public int OrdersMinZones => ordersMinZones;
        public int DecorationsMinZones => decorationsMinZones;
        public float OrderQuantityShare => orderQuantityShare;
        public int OrderMinQuantity => orderMinQuantity;
        public int OrderMaxQuantity => Mathf.Max(orderMinQuantity, orderMaxQuantity);
        public float OrderBigFactor => orderBigFactor;
        public int OrderBigMaxQuantity => Mathf.Max(OrderMaxQuantity, orderBigMaxQuantity);
        public float OrderBonus => orderBonus;
        public float OrderBigBonus => orderBigBonus;
        public float OrderRefillSeconds => orderRefillSeconds;
        public float OrderBigRefillSeconds => orderBigRefillSeconds;
        public int OrderSeedsPerSeasonCap => orderSeedsPerSeasonCap;
        public IReadOnlyList<OrderCropRule> OrderCrops => orderCrops;
        public float DailyCropBonus => dailyCropBonus;
    }
}
