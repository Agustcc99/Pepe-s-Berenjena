using UnityEngine;

namespace FarmIdle
{
    // La columna de botones del HUD izquierdo (Misiones, Nueva temporada, Semillas), de arriba hacia abajo. Los que están apagados no
    // dejan hueco: los de abajo suben a ocupar su lugar (si no hay misiones, "Semillas" queda donde estaba "Misiones").
    // Se mira cada 0,2 s si cambió cuáles están prendidos; sin asignaciones. Los botones se anclan arriba a la izquierda.
    public sealed class LeftButtonColumn : MonoBehaviour
    {
        [SerializeField, Tooltip("De arriba a abajo. Cada uno con su alto propio (sizeDelta.y).")] private RectTransform[] buttons = new RectTransform[0];
        [SerializeField, Tooltip("Borde de arriba del primero, en unidades del Canvas (negativo: hacia abajo desde el borde de arriba).")] private float top = -208f;
        [SerializeField, Min(0f), Tooltip("Espacio entre un botón y el siguiente.")] private float gap = 24f;

        private const float CheckSeconds = 0.2f;

        private int _lastMask = -1;
        private float _nextCheck;

        // Para pruebas y para el builder.
        public void Configure(RectTransform[] newButtons, float newTop, float newGap)
        {
            buttons = newButtons;
            top = newTop;
            gap = newGap;
            _lastMask = -1;
            Restack();
        }

        private void OnEnable()
        {
            _lastMask = -1;
            Restack();
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (now < _nextCheck) return;

            _nextCheck = now + CheckSeconds;
            Restack();
        }

        // Pone cada botón prendido justo debajo del anterior. Solo toca los transforms si cambió algo.
        public void Restack()
        {
            if (buttons == null) return;

            int mask = 0;
            for (int i = 0; i < buttons.Length && i < 30; i++)
            {
                if (buttons[i] != null && buttons[i].gameObject.activeSelf) mask |= 1 << i;
            }

            if (mask == _lastMask) return;
            _lastMask = mask;

            float edge = top;
            for (int i = 0; i < buttons.Length; i++)
            {
                RectTransform button = buttons[i];
                if (button == null || !button.gameObject.activeSelf) continue;

                float height = button.sizeDelta.y;
                Vector2 position = button.anchoredPosition;
                position.y = edge - height * (1f - button.pivot.y);   // el pivote decide dónde cae el centro respecto del borde de arriba
                button.anchoredPosition = position;
                edge -= height + gap;
            }
        }
    }
}
