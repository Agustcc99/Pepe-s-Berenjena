using System.Collections.Generic;
using UnityEngine;

namespace FarmIdle
{
    // GameConfig, parte Goals: progreso offline, misiones diarias, logros y premio diario.
    public sealed partial class GameConfig
    {
        [Header("Progreso offline (B-01)")]
        [SerializeField, Range(0f, 1f), Tooltip("Qué fracción de lo que rendirían las parcelas cosechadas sin parar se acredita por el tiempo fuera (nadie cosecha ni vende).")]
        private float offlineEfficiency = 0.15f;

        [SerializeField, Min(0f), Tooltip("Tope base, en segundos, del tiempo fuera que se acredita (7200 = 2 h). Una mejora lo amplía a 4 h.")]
        private float offlineBaseCapSeconds = 7200f;

        [SerializeField, Min(0f), Tooltip("Tope de monedas por cada hora fuera que se acredita, antes de Duplicar (con 2 h de tope de tiempo, 25.000 por hora = 50.000). Crece con el Almacén porque cuenta el tiempo acreditado. 0 = sin límite en monedas.")]
        private float offlineMaxCoinsPerHour = 15000f;

        [SerializeField, Min(1f), Tooltip("Auditoría 2026-12, hallazgo 5: por cada zona de la temporada 0 comprada el tope de monedas por hora fuera se multiplica por este factor (1 = tope fijo). Con las 5 zonas queda en el 10-15 % del ingreso activo final; las granjas de temporada no cuentan.")]
        private float offlineCapStepPerZone = 1.32f;

        [SerializeField, Min(0f), Tooltip("Segundos fuera mínimos para que aparezca la tarjeta de bienvenida (evita avisos por cambiar de app un momento).")]
        private float offlineMinSeconds = 120f;

        [SerializeField, Min(60f), Tooltip("B-11: segundos fuera a partir de los cuales lo sembrado se pudre y las parcelas vuelven vacías (86400 = 24 h). Antes de eso, lo sembrado vuelve crecido.")]
        private float offlineRotSeconds = 86400f;

        [Header("Misiones diarias (F-05)")]
        [SerializeField, Tooltip("Las plantillas de misión de las que se sortean las de cada día (MissionManager las busca por Id).")]
        private MissionData[] missions = new MissionData[0];

        [SerializeField, Range(1, 3), Tooltip("Cuántas misiones tiene cada día (la tarjeta del HUD tiene lugar para 3).")]
        private int missionsPerDay = 3;

        [SerializeField, Min(0), Tooltip("Monedas mínimas de un premio en monedas (para que al principio, con poca producción, igual valga la pena).")]
        private int missionMinCoins = 25;

        [SerializeField, Range(0.05f, 1f), Tooltip("Qué parte de los minutos de producción de la misión se paga de verdad. Los minutos se calculan con la producción ideal (todas las parcelas siempre a punto); jugando se llega a mucho menos, y sin esto dos misiones pagaban varias huertas (playtest Q-01).")]
        private float missionRewardScale = 0.3f;

        [Header("Logros (F-06)")]
        [SerializeField, Tooltip("Los logros, en el orden en que se muestran en la tarjeta (AchievementManager los busca por Id). Su premio usa la escala y el mínimo de las misiones.")]
        private AchievementData[] achievements = new AchievementData[0];

        [Header("Premio diario (F-07)")]
        [SerializeField, Tooltip("Premio en monedas de cada día de la racha de 7: minutos de producción actual (con la escala de las misiones). Crece de a poco; el día 7 es el grande.")]
        private float[] dailyRewardMinutes = { 4f, 5f, 6f, 8f, 10f, 12f, 20f };

        [SerializeField, Tooltip("Fertilizante que da cada día de la racha, además o en vez de las monedas (0 = solo monedas). Con el stock lleno cae a las monedas.")]
        private int[] dailyRewardFertilizer = { 0, 0, 0, 1, 0, 0, 2 };

        [SerializeField, Range(0, 3), Tooltip("Cuántos días salteados perdona la racha (1: saltear un día no la corta; saltear dos, sí).")]
        private int dailyGraceDays = 1;

        public IReadOnlyList<MissionData> Missions => missions;
        public IReadOnlyList<AchievementData> Achievements => achievements;
        public int DailyGraceDays => dailyGraceDays;

        // Los minutos de producción del premio del día 'day' de la racha (1 a 7); fuera de la tabla vale el último.
        public float DailyRewardMinutes(int day)
        {
            if (dailyRewardMinutes == null || dailyRewardMinutes.Length == 0) return 5f;
            return dailyRewardMinutes[Mathf.Clamp(day - 1, 0, dailyRewardMinutes.Length - 1)];
        }

        // El fertilizante del premio del día 'day' (0 = solo monedas).
        public int DailyRewardFertilizer(int day)
        {
            if (dailyRewardFertilizer == null || day < 1 || day > dailyRewardFertilizer.Length) return 0;
            return dailyRewardFertilizer[day - 1];
        }
        public int MissionsPerDay => missionsPerDay;
        public int MissionMinCoins => missionMinCoins;
        public float MissionRewardScale => missionRewardScale;
        public float OfflineEfficiency => offlineEfficiency;
        public float OfflineBaseCapSeconds => offlineBaseCapSeconds;
        public float OfflineMaxCoinsPerHour => offlineMaxCoinsPerHour;
        public float OfflineCapStepPerZone => offlineCapStepPerZone;

        // Hallazgo 5: tope de monedas por hora fuera con 'unlockedZones' zonas de la temporada 0 compradas. El base se multiplica por
        // OfflineCapStepPerZone con cada zona y se redondea a 500. Sin zonas, con factor 1 o con tope 0 (sin límite) es el base tal cual.
        public float OfflineMaxCoinsPerHourFor(int unlockedZones)
        {
            if (unlockedZones <= 0 || offlineCapStepPerZone <= 1f || offlineMaxCoinsPerHour <= 0f) return offlineMaxCoinsPerHour;

            double cap = offlineMaxCoinsPerHour;
            for (int i = 0; i < unlockedZones; i++) cap *= offlineCapStepPerZone;
            return (float)(System.Math.Round(cap / 500.0) * 500.0);
        }
        public float OfflineMinSeconds => offlineMinSeconds;
        public float OfflineRotSeconds => offlineRotSeconds;

        // El logro con ese Id, o null (por ejemplo, una partida vieja que guardó un logro que ya no existe).
        public AchievementData FindAchievement(string id)
        {
            if (string.IsNullOrEmpty(id) || achievements == null) return null;

            for (int i = 0; i < achievements.Length; i++)
            {
                if (achievements[i] != null && achievements[i].Id == id) return achievements[i];
            }

            return null;
        }

        // La plantilla de misión con ese Id, o null (por ejemplo, una partida vieja que guardó una misión que ya no existe).
        public MissionData FindMission(string id)
        {
            if (string.IsNullOrEmpty(id) || missions == null) return null;

            for (int i = 0; i < missions.Length; i++)
            {
                if (missions[i] != null && missions[i].Id == id) return missions[i];
            }

            return null;
        }
    }
}
