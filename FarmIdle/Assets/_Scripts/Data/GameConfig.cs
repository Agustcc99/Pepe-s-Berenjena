using UnityEngine;

namespace FarmIdle
{
    // Ajustes globales del juego. Hay un solo asset (Assets/ScriptableObjects/Config/GameConfig) y el Bootstrapper
    // se lo entrega a los servicios que lo necesitan. Es de solo lectura; como es único no lleva Id.
    // Está partido por tema en GameConfig.<Tema>.cs (Economy, Progression, Goals, Farm, Rewards); acá queda lo general:
    // mochila, guardado, audio y rendimiento. Un campo nuevo va en el archivo de su tema.
    [CreateAssetMenu(fileName = "GameConfig", menuName = "FarmIdle/Datos/Game Config")]
    public sealed partial class GameConfig : ScriptableObject
    {
        [Header("Mochila")]
        [SerializeField, Min(1), Tooltip("Cuántos productos entran en la mochila del granjero (una sola capacidad, cultivos mezclados).")]
        private int backpackCapacity = 10;

        [Header("Guardado (Fase 7)")]
        [SerializeField, Min(0.2f), Tooltip("Segundos que se espera tras un cambio importante (compra, venta...) antes de escribir la partida. Los cambios seguidos se juntan en un solo guardado.")]
        private float saveDelaySeconds = 3f;

        [SerializeField, Min(0.2f), Tooltip("Igual que 'saveDelaySeconds' pero en la WEB: más corto, porque cerrar la pestaña de golpe es lo más común. Sigue siendo un solo guardado por tanda de cambios (no escribe en cada cuadro).")]
        private float webSaveDelaySeconds = 1f;

        [Header("Audio (Fase 9)")]
        [SerializeField, Tooltip("Los sonidos y la música (AudioManager). Sin banco no hay audio.")]
        private AudioBank audioBank;

        [SerializeField, Range(1, 32), Tooltip("Cuántos sonidos pueden sonar a la vez (fuentes de audio que se crean una sola vez al arrancar).")]
        private int audioVoices = 10;

        [Header("Rendimiento")]
        [SerializeField, Range(30, 120), Tooltip("FPS objetivo en móvil (en WebGL manda el navegador).")]
        private int targetFrameRate = 60;

        [SerializeField, Tooltip("Evita que la pantalla se apague mientras se juega.")]
        private bool keepScreenOn = true;

        public int BackpackCapacity => backpackCapacity;
        public float SaveDelaySeconds => saveDelaySeconds;
        public float WebSaveDelaySeconds => webSaveDelaySeconds;
        public AudioBank AudioBank => audioBank;
        public int AudioVoices => audioVoices;
        public int TargetFrameRate => targetFrameRate;
        public bool KeepScreenOn => keepScreenOn;

        // La mayor capacidad que puede llegar a tener la mochila: la base más lo que dan las mejoras de capacidad al
        // máximo nivel y los perks de capacidad elegidos hasta agotarse. Sirve para dimensionar el Prewarm de la pila
        // visible una sola vez, al cargar el nivel.
        public int MaxBackpackCapacity
        {
            get
            {
                int bonus = 0;
                if (upgrades != null)
                {
                    foreach (UpgradeData upgrade in upgrades)
                    {
                        if (upgrade == null || upgrade.Kind != UpgradeKind.BackpackCapacity) continue;
                        bonus += Mathf.Max(0, Mathf.RoundToInt(upgrade.ValueAtLevel(upgrade.MaxLevel)));
                    }
                }

                if (perks != null)
                {
                    foreach (PerkData perk in perks)
                    {
                        if (perk == null || perk.Kind != PerkKind.BackpackCapacity) continue;
                        bonus += Mathf.Max(0, Mathf.RoundToInt(perk.TotalAt(perk.MaxPicks)));
                    }
                }

                return backpackCapacity + bonus;
            }
        }
    }
}
