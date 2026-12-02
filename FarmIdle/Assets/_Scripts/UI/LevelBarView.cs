using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

namespace FarmIdle
{
    // Barra de experiencia y nivel del HUD. Solo escucha: ProgressionManager ya tiene la XP, el nivel y los puntos finales y esta
    // vista muestra lo que dice. La UI no conoce al jugador ni al entorno, solo a Managers.
    //   - Muestra "Nv N", la barra del nivel actual y, cuando hay puntos de perk sin gastar, un aviso con cuántos son y dónde
    //     gastarlos (los pads de la plaza).
    //   - Al subir de nivel (LevelChanged, jugando; no al cargar una partida) la barra late y aparece un cartel "¡Nivel N!" unos segundos.
    //   Las animaciones usan tiempo sin escala y se detienen solas al desactivarse; nada de esto cambia ningún valor del juego.
    public sealed class LevelBarView : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField, Tooltip("Barra que se llena (escala en X, de 0 a 1) con la XP del nivel actual.")]
        private RectTransform fill;
        [SerializeField] private TMP_Text xpLabel;
        [SerializeField, Tooltip("Aviso de puntos sin gastar. Se muestra solo si hay puntos.")]
        private TMP_Text pointsLabel;
        [SerializeField, Tooltip("Cartel temporal \"¡Nivel N!\" al subir de nivel.")]
        private TMP_Text levelUpLabel;
        [SerializeField, Tooltip("Lo que \"late\" al subir de nivel.")]
        private RectTransform pulseTarget;

        [SerializeField, Min(0.1f)] private float levelUpSeconds = 2f;
        [SerializeField, Min(1f)] private float pulseScale = 1.15f;

        private ProgressionManager _progression;
        private readonly StringBuilder _text = new StringBuilder(48);
        private Coroutine _levelUpRoutine;
        private Coroutine _fillRoutine;
        private const float FillSeconds = 0.5f;   // lo que tarda la barra en recorrer de vacía a llena
        private bool _fillShown;                   // false hasta que se escribe la primera fracción (esa va sin animar)
        private bool _fillWrap;
        private int _fillLevel;
        private float _fillValue = 0.001f;
        private float _fillTarget = 0.001f;

        private void OnEnable()
        {
            _progression = ProgressionManager.Instance;
            if (_progression == null)
            {
                Debug.LogError("[FarmIdle] LevelBarView: no hay ProgressionManager. Arrancá el juego desde la escena Bootstrap.", this);
                return;
            }

            _progression.Changed += OnProgressChanged;
            _progression.LevelChanged += OnLevelChanged;
            _progression.BonusPointEarned += OnBonusPointEarned;
            _progression.XpRewardEarned += OnXpRewardEarned;
            Loc.Changed += Refresh;
            if (levelUpLabel != null) levelUpLabel.gameObject.SetActive(false);
            Refresh();
        }

        private void OnDisable()
        {
            if (_progression != null)
            {
                Loc.Changed -= Refresh;
                _progression.Changed -= OnProgressChanged;
                _progression.LevelChanged -= OnLevelChanged;
                _progression.BonusPointEarned -= OnBonusPointEarned;
                _progression.XpRewardEarned -= OnXpRewardEarned;
                _progression = null;
            }

            // Al desactivarse Unity detiene las corrutinas; hay que dejar todo en su estado de reposo.
            _levelUpRoutine = null;
            _fillRoutine = null;
            _fillShown = false;
            _fillWrap = false;
            if (pulseTarget != null) pulseTarget.localScale = Vector3.one;
            if (levelUpLabel != null) levelUpLabel.gameObject.SetActive(false);
        }

        private void OnProgressChanged(ProgressChange change)
        {
            if (change.Kind == ProgressChangeKind.PaymentChanged || change.Kind == ProgressChangeKind.ZoneUnlocked || change.Kind == ProgressChangeKind.UpgradeLevelChanged) return;

            Refresh();
        }

        private void OnLevelChanged(int level)
        {
            Refresh();
            StartBanner(Loc.Format("hud.level_up", level));
        }

        private void OnBonusPointEarned(int total)
        {
            Refresh();
            StartBanner(Loc.Get("hud.bonus_point"));
        }

        // Con los perks llenos cada paso de XP da un fertilizante (o sus monedas si el stock está lleno): mismo cartel que el punto extra.
        private void OnXpRewardEarned(int fertilizer, long coins)
        {
            Refresh();
            StartBanner(fertilizer > 0 ? Loc.Format("hud.xp_reward_fertilizer", fertilizer) : Loc.Format("hud.xp_reward_coins", AchievementData.FormatNumber(coins)));
        }

        private void StartBanner(string text)
        {
            if (_levelUpRoutine != null) StopCoroutine(_levelUpRoutine);
            _levelUpRoutine = StartCoroutine(LevelUp(text));
        }

        private void Refresh()
        {
            if (_progression == null) return;

            int level = _progression.Level;
            _progression.GetLevelProgress(out long into, out long needed);
            // En el nivel máximo la barra muestra el avance al próximo punto extra y, con los perks llenos, a la próxima recompensa.
            if (needed <= 0L && _progression.IsMaxLevel) _progression.GetBonusProgress(out into, out needed);

            if (levelLabel != null)
            {
                _text.Clear();
                _text.Append(Loc.Get("hud.level_short")).Append(' ').Append(level);
                if (_progression.IsMaxLevel) _text.Append(' ').Append(Loc.Get("pad.max"));
                levelLabel.text = _text.ToString();
            }

            float fraction = needed > 0L ? Mathf.Clamp01(into / (float)needed) : 1f;
            SetFill(fraction, level);

            if (xpLabel != null)
            {
                _text.Clear();
                if (needed > 0L) _text.Append(into).Append(" / ").Append(needed).Append(' ').Append(Loc.Get("hud.xp"));
                xpLabel.text = _text.ToString();   // cambia con cada venta; son unos pocos caracteres
            }

            if (pointsLabel != null)
            {
                int points = _progression.PerkPoints;
                pointsLabel.gameObject.SetActive(points > 0);
                if (points > 0)
                {
                    pointsLabel.text = Loc.Format(points == 1 ? "hud.points_one" : "hud.points_many", points);
                }
            }
        }

        // La barra no salta: sube suave hasta la fracción nueva. Si la fracción baja (subió de nivel) primero llega a lleno y
        // recién ahí arranca de cero. La primera vez (al abrir la escena o cargar) se pone directo, sin animar.
        private void SetFill(float fraction, int level)
        {
            if (fill == null) return;

            fraction = Mathf.Max(0.001f, fraction);
            int previousLevel = _fillLevel;
            _fillLevel = level;
            if (!_fillShown || !isActiveAndEnabled)
            {
                _fillShown = true;
                _fillValue = fraction;
                _fillTarget = fraction;
                fill.localScale = new Vector3(fraction, 1f, 1f);
                return;
            }

            // Nivel nuevo: llenar y reiniciar. Si la fracción baja sin subir de nivel (nueva temporada), solo baja.
            if (fraction < _fillTarget - 0.0001f && level > previousLevel) _fillWrap = true;
            else if (fraction < _fillTarget - 0.0001f) _fillValue = Mathf.Min(_fillValue, fraction);
            _fillTarget = fraction;
            if (_fillRoutine == null) _fillRoutine = StartCoroutine(AnimateFill());
        }

        private IEnumerator AnimateFill()
        {
            while (true)
            {
                float goal = _fillWrap ? 1f : _fillTarget;
                _fillValue = Mathf.MoveTowards(_fillValue, goal, Time.unscaledDeltaTime / FillSeconds);
                fill.localScale = new Vector3(Mathf.Max(0.001f, _fillValue), 1f, 1f);

                if (Mathf.Approximately(_fillValue, goal))
                {
                    if (!_fillWrap) break;
                    _fillWrap = false;
                    _fillValue = 0.001f;
                }

                yield return null;
            }

            _fillRoutine = null;
        }

        private IEnumerator LevelUp(string text)
        {
            if (levelUpLabel != null)
            {
                levelUpLabel.text = text;
                levelUpLabel.gameObject.SetActive(true);
            }

            float elapsed = 0f;
            while (elapsed < levelUpSeconds)
            {
                elapsed += Time.unscaledDeltaTime;

                if (pulseTarget != null)
                {
                    float k = Mathf.Clamp01(elapsed / 0.35f);
                    float scale = 1f + (pulseScale - 1f) * Mathf.Sin(k * Mathf.PI);   // sube y vuelve a 1 en el primer tercio de segundo
                    pulseTarget.localScale = new Vector3(scale, scale, 1f);
                }

                yield return null;
            }

            if (pulseTarget != null) pulseTarget.localScale = Vector3.one;
            if (levelUpLabel != null) levelUpLabel.gameObject.SetActive(false);
            _levelUpRoutine = null;
        }
    }
}
