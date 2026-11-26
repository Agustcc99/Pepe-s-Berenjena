using UnityEngine;

namespace FarmIdle
{
    // Nubes lentas (ambiente vivo). La cámara mira desde arriba y no ve el cielo, así que la nube no se dibuja: solo proyecta su
    // sombra (ShadowCastingMode.ShadowsOnly, lo arma el builder) y la sombra cruza el césped.
    //   - La posición sale de Time.time (sin estado): cruza de 'minX' a 'maxX' y vuelve a empezar fuera de la vista. Sin asignaciones.
    //   - Reloj de juego: con el juego en pausa, quieta. Es solo cosmético.
    public sealed class CloudDrift : MonoBehaviour
    {
        [SerializeField, Tooltip("Unidades por segundo hacia +X.")] private float speed = 0.8f;
        [SerializeField] private float minX = -60f;
        [SerializeField] private float maxX = 60f;
        [SerializeField, Tooltip("Desplazamiento inicial dentro del recorrido, en unidades.")] private float offset;

        private Transform _transform;
        private float _y;
        private float _z;

        public void Configure(float newSpeed, float newMinX, float newMaxX, float newOffset)
        {
            speed = newSpeed;
            minX = newMinX;
            maxX = newMaxX;
            offset = newOffset;
        }

        private void Awake()
        {
            _transform = transform;
            Vector3 position = _transform.position;
            _y = position.y;
            _z = position.z;
        }

        private void Update()
        {
            float range = Mathf.Max(0.01f, maxX - minX);
            _transform.position = new Vector3(minX + Mathf.Repeat(offset + Time.time * speed, range), _y, _z);
        }
    }
}
