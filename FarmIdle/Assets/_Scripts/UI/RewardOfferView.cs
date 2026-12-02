using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FarmIdle
{
    // El panel de oferta de un pad de video (D-16). Lo abre AdsManager.TryOpenOffer (el jugador se quedó parado en el pad) con el juego en
    // PAUSA, así el botón del video nunca está en pleno juego (regla de CrazyGames para el Full Launch). Tres botones del MISMO tamaño,
    // fuente y color (la doc pide que la opción de no verlo no sea más chica): "Ver video", "Comprar: N monedas" (la alternativa sin video)
    // y "No, gracias". Solo habla con AdsManager: los Accept*/Decline cierran el panel, sacan la pausa y otorgan lo que corresponda.
    //   - El botón del video se apaga y dice por qué si ahora no se puede (sin anuncio, bloqueador, enfriamiento); se reevalúa cada
    //     recheckSeconds mientras está abierto, y los textos se reescriben solo cuando cambia lo que dicen.
    //   - "Comprar" se esconde si la recompensa no tiene alternativa en monedas y se apaga si no alcanza o no sirve.
    public sealed class RewardOfferView : MonoBehaviour
    {
        [SerializeField, Tooltip("El fondo oscuro con la tarjeta (arranca apagado).")]
        private GameObject panel;

        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text detailLabel;
        [SerializeField] private Button videoButton;
        [SerializeField] private TMP_Text videoLabel;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text buyLabel;
        [SerializeField] private Button declineButton;

        [SerializeField, Min(0.1f)] private float recheckSeconds = 0.25f;

        private AdsManager _ads;
        private RewardData _reward;
        private float _nextCheck;
        private int _shownKey = int.MinValue;

        public bool IsOpen => panel != null && panel.activeSelf;
        public bool CanWatch => videoButton != null && videoButton.gameObject.activeSelf && videoButton.interactable;
        public bool CanBuy => buyButton != null && buyButton.gameObject.activeSelf && buyButton.interactable;

        private void OnEnable()
        {
            _ads = AdsManager.Instance;
            if (panel != null) panel.SetActive(false);
            if (_ads == null) return;

            _ads.OfferOpened += OnOfferOpened;
            _ads.OfferClosed += OnOfferClosed;
            videoButton.onClick.AddListener(OnVideoClicked);
            buyButton.onClick.AddListener(OnBuyClicked);
            declineButton.onClick.AddListener(OnDeclineClicked);
            Loc.Changed += OnLanguageChanged;

            if (_ads.OpenOffer != null) OnOfferOpened(_ads.OpenOffer);
        }

        private void OnDisable()
        {
            if (_ads == null) return;

            _ads.OfferOpened -= OnOfferOpened;
            _ads.OfferClosed -= OnOfferClosed;
            videoButton.onClick.RemoveListener(OnVideoClicked);
            buyButton.onClick.RemoveListener(OnBuyClicked);
            declineButton.onClick.RemoveListener(OnDeclineClicked);
            Loc.Changed -= OnLanguageChanged;
            _ads = null;
            _reward = null;
        }

        // Para pruebas: lo mismo que tocar cada botón.
        public void PressVideo() { OnVideoClicked(); }
        public void PressBuy() { OnBuyClicked(); }
        public void PressDecline() { OnDeclineClicked(); }

        private void OnOfferOpened(RewardData reward)
        {
            _reward = reward;
            _shownKey = int.MinValue;
            panel.SetActive(true);
            Refresh();
        }

        private void OnOfferClosed(RewardData reward)
        {
            _reward = null;
            panel.SetActive(false);
        }

        private void OnLanguageChanged()
        {
            _shownKey = int.MinValue;
            if (IsOpen) Refresh();
        }

        private void OnVideoClicked()
        {
            if (_ads != null && _ads.OpenOffer != null) _ads.AcceptOfferVideo();
        }

        private void OnBuyClicked()
        {
            if (_ads != null && _ads.OpenOffer != null) _ads.AcceptOfferCoins();
        }

        private void OnDeclineClicked()
        {
            if (_ads != null) _ads.DeclineOffer();
        }

        private void Update()
        {
            if (_reward == null || Time.unscaledTime < _nextCheck) return;

            _nextCheck = Time.unscaledTime + recheckSeconds;
            Refresh();
        }

        private void Refresh()
        {
            if (_ads == null || _reward == null) return;

            AdRequestStatus status = _ads.Evaluate(_reward);
            long price = _ads.CoinPrice(_reward);
            bool canBuy = _ads.CanBuyWithCoins(_reward);
            int seconds = Mathf.CeilToInt(Mathf.Max(_ads.RewardCooldownRemaining(_reward), _ads.AdCooldownRemaining()));

            int key = unchecked(((int)status * 1000 + Mathf.Min(seconds, 999)) * 31 + (int)price) * 2 + (canBuy ? 1 : 0);
            if (key == _shownKey) return;
            _shownKey = key;

            titleLabel.text = _reward.DisplayName;
            detailLabel.text = Detail(_reward);

            bool videoOffered = AdPolicy.RewardedAdsOffered;
            videoButton.gameObject.SetActive(videoOffered);
            videoButton.interactable = status == AdRequestStatus.Ready;
            videoLabel.text = VideoText(status);

            buyButton.gameObject.SetActive(price > 0L);
            buyButton.interactable = canBuy;
            buyLabel.text = Loc.Format("offer.buy", price);
        }

        private static string Detail(RewardData reward)
        {
            if (reward.Kind == RewardKind.Fertilizer) return Loc.Format("offer.fertilizer", Mathf.RoundToInt(reward.Magnitude));
            if (reward.IsBuff) return Loc.Format("offer.buff", reward.DescribeMultiplier(), Mathf.RoundToInt(reward.DurationSeconds));
            return string.Empty;
        }

        private string VideoText(AdRequestStatus status)
        {
            switch (status)
            {
                case AdRequestStatus.Ready: return Loc.Get("offer.video");
                case AdRequestStatus.NoAd: return Loc.Get("pad.no_ad");
                case AdRequestStatus.AdBlocked: return Loc.Get("pad.adblock");
                case AdRequestStatus.RewardCooldown: return Loc.Get("pad.in") + " " + Mathf.CeilToInt(_ads.RewardCooldownRemaining(_reward)) + " s";
                case AdRequestStatus.Cooldown: return Loc.Get("pad.wait") + " " + Mathf.CeilToInt(_ads.AdCooldownRemaining()) + " s";
                case AdRequestStatus.NotUseful: return Loc.Get(_reward.Kind == RewardKind.Fertilizer ? "pad.stock_full" : "pad.already_active");
                default: return Loc.Get("offer.video");
            }
        }
    }
}
