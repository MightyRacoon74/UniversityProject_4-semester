using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Монетка: вращается, покачивается и при входе игрока в триггер добавляет деньги в кошелёк.
    /// </summary>
    public sealed class Coin : MonoBehaviour
    {
        public int value = 1;
        public Wallet wallet;

        [Header("Анимация")]
        public float rotationSpeed = 140f;
        public float bobAmplitude = 0.15f;
        public float bobFrequency = 2f;

        private Vector3 _startPosition;
        private bool _collected;

        private void Awake()
        {
            _startPosition = transform.position;

            if (wallet == null)
            {
                wallet = FindFirstObjectByType<Wallet>();
            }
        }

        private void Update()
        {
            if (_collected)
            {
                return;
            }

            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
            transform.position = _startPosition + Vector3.up * (Mathf.Sin(Time.time * bobFrequency) * bobAmplitude);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected || !other.CompareTag("Player"))
            {
                return;
            }

            _collected = true;

            if (wallet != null)
            {
                wallet.AddCoins(value);
            }

            Destroy(gameObject);
        }
    }
}
