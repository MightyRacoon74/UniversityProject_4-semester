using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Подвижное препятствие: движется по горизонтали или по оси Z
    /// и периодически наносит урон игроку, находящемуся в его триггере.
    /// </summary>
    public sealed class Hazard : MonoBehaviour
    {
        public int damage = 25;
        public float damageInterval = 0.6f;

        [Header("Движение")]
        public float moveDistance = 8f;
        public float moveSpeed = 2f;
        public bool moveAlongX = true;

        private Vector3 _startPosition;
        private float _lastDamageTime = -10f;

        private void Awake()
        {
            _startPosition = transform.position;
        }

        private void Update()
        {
            float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance);
            transform.position = _startPosition + (moveAlongX ? Vector3.right : Vector3.forward) * offset;
        }

        private void OnTriggerStay(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (Time.time - _lastDamageTime < damageInterval)
            {
                return;
            }

            _lastDamageTime = Time.time;

            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}
