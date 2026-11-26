using UnityEngine;

namespace FarmIdle
{
    // Onda dorada en el suelo (V-08): un anillo que se abre desde el punto donde pasó algo y se aplana hasta desaparecer.
    // Sale en las compras (mejora o zona), en las decoraciones nuevas (más grande) y en las cosechas raras (chica).
    // Es cosmético: lo que lo dispara ya pasó cuando llega el aviso.
    //   - El anillo es un prefab de un solo material de la paleta, sacado del PoolManager (Prewarm al activarse): sin Instantiate.
    //   - Un solo Update para todos, con tiempo sin escala y sin asignaciones por cuadro.
    //   - Sin lugares libres, esa onda no sale; no pasa nada más.
    public sealed class RingFeedback : MonoBehaviour
    {
        private struct Ring
        {
            public GameObject Instance;
            public Vector3 Origin;
            public float StartedAt;
            public float Radius;
        }

        [SerializeField, Tooltip("Anillo de radio 1 (modelo del material de la paleta). Sale del PoolManager.")]
        private GameObject ringPrefab;

        [SerializeField, Min(1), Tooltip("Ondas que se crean de antemano; también es el máximo que puede verse a la vez.")]
        private int prewarm = 8;

        [SerializeField, Min(0.1f)] private float seconds = 0.55f;
        [SerializeField, Min(0.1f)] private float purchaseRadius = 2.2f;
        [SerializeField, Min(0.1f)] private float decorationRadius = 3.4f;
        [SerializeField, Min(0.1f)] private float rareRadius = 1.4f;
        [SerializeField, Min(0f), Tooltip("Altura sobre el suelo, para que no parpadee contra el piso.")]
        private float groundOffset = 0.06f;

        private const float StartScale = 0.25f;   // fracción del radio final con la que nace
        private const float FlattenFrom = 0.55f;  // desde cuándo se aplana (0..1)

        private Ring[] _rings;
        private int _active;
        private bool _wired;

        // Para pruebas y depuración.
        public int ActiveRings => _active;
        public GameObject RingPrefab => ringPrefab;

        private void OnEnable()
        {
            _wired = false;

            if (ringPrefab == null)
            {
                Debug.LogError("[FarmIdle] RingFeedback '" + name + "': falta el prefab del anillo.", this);
                return;
            }

            PoolManager pools = PoolManager.Instance;
            if (pools == null)
            {
                Debug.LogError("[FarmIdle] RingFeedback: no hay PoolManager. Arrancá el juego desde la escena Bootstrap.", this);
                return;
            }

            pools.Prewarm(ringPrefab, prewarm);
            _rings = new Ring[prewarm];

            PurchasePad.PurchaseCompleted += OnPurchased;
            DecorationSet.Placed += OnDecorationPlaced;
            PlotView.RareHarvested += OnRareHarvested;
            _wired = true;
        }

        private void OnDisable()
        {
            if (!_wired) return;

            PurchasePad.PurchaseCompleted -= OnPurchased;
            DecorationSet.Placed -= OnDecorationPlaced;
            PlotView.RareHarvested -= OnRareHarvested;
            _wired = false;

            for (int i = 0; i < _rings.Length; i++) Release(ref _rings[i]);
            _active = 0;
        }

        private void OnPurchased(Vector3 position) => Spawn(position, purchaseRadius);

        private void OnDecorationPlaced(Vector3 position, int charmPercent) => Spawn(position, decorationRadius);

        private void OnRareHarvested(CropData crop, Vector3 position, long bonus) => Spawn(position, rareRadius);

        private void Spawn(Vector3 position, float radius)
        {
            PoolManager pools = PoolManager.Instance;
            if (pools == null || !_wired) return;

            for (int i = 0; i < _rings.Length; i++)
            {
                if (_rings[i].Instance != null) continue;

                Vector3 origin = new Vector3(position.x, groundOffset, position.z);
                GameObject instance = pools.Get(ringPrefab, origin, Quaternion.identity);
                instance.transform.localScale = new Vector3(radius * StartScale, 1f, radius * StartScale);
                _rings[i] = new Ring { Instance = instance, Origin = origin, StartedAt = Time.unscaledTime, Radius = radius };
                _active++;
                return;
            }
        }

        private void LateUpdate()
        {
            if (!_wired || _active == 0) return;

            float now = Time.unscaledTime;

            for (int i = 0; i < _rings.Length; i++)
            {
                if (_rings[i].Instance == null) continue;

                float k = (now - _rings[i].StartedAt) / seconds;
                if (k >= 1f)
                {
                    Release(ref _rings[i]);
                    _active--;
                    continue;
                }

                float ease = 1f - (1f - k) * (1f - k);   // se abre rápido y frena
                float width = _rings[i].Radius * Mathf.Lerp(StartScale, 1f, ease);
                float thickness = k < FlattenFrom ? 1f : 1f - (k - FlattenFrom) / (1f - FlattenFrom);   // se aplana al final
                _rings[i].Instance.transform.localScale = new Vector3(width, Mathf.Max(0.01f, thickness), width);
            }
        }

        private static void Release(ref Ring ring)
        {
            if (ring.Instance == null) return;

            // Sin PoolManager (el juego se está cerrando) el anillo se destruye junto con su contenedor.
            if (PoolManager.Instance != null)
            {
                ring.Instance.transform.localScale = Vector3.one;
                PoolManager.Instance.Release(ring.Instance);
            }

            ring = default;
        }
    }
}
