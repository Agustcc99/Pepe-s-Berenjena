using System.Collections.Generic;
using UnityEngine;

namespace FarmIdle
{
    // GameConfig, parte Rewards: recompensas de anuncio, fertilizante y símbolo de oferta.
    public sealed partial class GameConfig
    {
        [Header("Anuncios y recompensas (Fase 8)")]
        [SerializeField, Tooltip("Las recompensas de anuncio (AdsManager y BuffManager las buscan por Id).")]
        private RewardData[] rewards = new RewardData[0];

        [SerializeField, Min(1f), Tooltip("Tope de la velocidad FINAL del jugador, en unidades por segundo, con mejoras, perks y buff juntos (base 5, permanente máximo x1,5 = 7,5). Nunca baja la velocidad permanente: solo recorta lo que el buff sumaría de más.")]
        private float maxFinalMoveSpeed = 11f;

        [SerializeField, Min(0), Tooltip("Monedas que cuesta un fertilizante en el pad de compra. Tiene que ser mayor que lo que rinde una cosecha, para que no sea un truco infinito.")]
        private int fertilizerPrice = 1500;

        [SerializeField, Min(1f), Tooltip("B-08: por cada zona abierta el precio del fertilizante se multiplica por este factor (1 = precio fijo). El fertilizante termina de crecer todos los campos, así que rinde más con cada granja.")]
        private float fertilizerPriceStepPerZone = 1.8f;

        [SerializeField, Min(1), Tooltip("Cuántos fertilizantes se acumulan como máximo (stock guardado, el video llena hasta acá).")]
        private int fertilizerMaxStock = 3;

        [SerializeField, Min(1), Tooltip("Con cuántos fertilizantes en stock deja de poder comprarse con monedas (el video sí sigue sumando hasta el máximo).")]
        private int fertilizerBuyMaxStock = 1;

        [SerializeField, Min(0f), Tooltip("Segundos que tienen que pasar entre una compra de fertilizante con monedas y la siguiente.")]
        private float fertilizerBuyCooldownSeconds = 180f;

        [SerializeField, Min(0f), Tooltip("Segundos (reloj real, sin escala) que tienen que pasar entre el fin de un anuncio y el siguiente. B-03: ~3 min (el SDK de CrazyGames ignora pedidos con menos).")]
        private float adMinIntervalSeconds = 180f;

        [SerializeField, Min(5f), Tooltip("Segundos (reloj sin escala, sin contar la app en segundo plano) tras los que un anuncio sin respuesta se da por cortado: el juego vuelve a Playing y no se otorga nada.")]
        private float adTimeoutSeconds = 120f;

        [SerializeField, Min(0f), Tooltip("Segundos de tiempo de juego hasta que aparece el primer símbolo de oferta (velocidad por video).")]
        private float offerFirstDelaySeconds = 60f;

        [SerializeField, Min(0f), Tooltip("Segundos de tiempo de juego, como mínimo, entre que una oferta termina y aparece la siguiente.")]
        private float offerMinIntervalSeconds = 120f;

        [SerializeField, Min(0f), Tooltip("Lo mismo, como máximo (la espera se sortea entre el mínimo y este valor).")]
        private float offerMaxIntervalSeconds = 180f;

        [SerializeField, Min(1f), Tooltip("Segundos de tiempo de juego que el símbolo de oferta queda en el mundo antes de irse.")]
        private float offerLifetimeSeconds = 25f;

        public IReadOnlyList<RewardData> Rewards => rewards;
        public float MaxFinalMoveSpeed => maxFinalMoveSpeed;
        public int FertilizerPrice => fertilizerPrice;
        public float FertilizerPriceStepPerZone => fertilizerPriceStepPerZone;

        // B-08: precio del fertilizante con 'unlockedZones' zonas abiertas. El precio base se multiplica por FertilizerPriceStepPerZone
        // con cada zona y se redondea a 50. Sin zonas abiertas, o con factor 1, es el precio base tal cual.
        public long FertilizerPriceFor(int unlockedZones)
        {
            if (unlockedZones <= 0 || fertilizerPriceStepPerZone <= 1f) return fertilizerPrice;

            double price = fertilizerPrice;
            for (int i = 0; i < unlockedZones; i++) price *= fertilizerPriceStepPerZone;
            return (long)(System.Math.Round(price / 50.0) * 50.0);
        }
        public int FertilizerMaxStock => fertilizerMaxStock;
        public int FertilizerBuyMaxStock => fertilizerBuyMaxStock;
        public float FertilizerBuyCooldownSeconds => fertilizerBuyCooldownSeconds;
        public float AdMinIntervalSeconds => adMinIntervalSeconds;
        public float AdTimeoutSeconds => adTimeoutSeconds;
        public float OfferFirstDelaySeconds => offerFirstDelaySeconds;
        public float OfferMinIntervalSeconds => offerMinIntervalSeconds;
        public float OfferMaxIntervalSeconds => Mathf.Max(offerMinIntervalSeconds, offerMaxIntervalSeconds);
        public float OfferLifetimeSeconds => offerLifetimeSeconds;

        // La recompensa con ese Id, o null (por ejemplo, una partida vieja que guardó un buff que ya no existe).
        public RewardData FindReward(string id)
        {
            if (string.IsNullOrEmpty(id) || rewards == null) return null;

            for (int i = 0; i < rewards.Length; i++)
            {
                if (rewards[i] != null && rewards[i].Id == id) return rewards[i];
            }

            return null;
        }

        // La primera recompensa de ese tipo (la que ofrece el símbolo de velocidad, la del video de fertilizante...), o null.
        public RewardData FirstRewardOfKind(RewardKind kind)
        {
            if (rewards == null) return null;

            for (int i = 0; i < rewards.Length; i++)
            {
                if (rewards[i] != null && rewards[i].Kind == kind) return rewards[i];
            }

            return null;
        }
    }
}
