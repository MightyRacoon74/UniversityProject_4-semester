using System;
using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Здоровье игрока. При нуле HP объект игрока уничтожается,
    /// а подписчики получают уведомление о поражении.
    /// </summary>
    public sealed class PlayerHealth : MonoBehaviour
    {
        [Header("Здоровье")]
        public int maxHealth = 100;
        public bool destroyOnDeath = true;

        public int CurrentHealth { get; private set; }

        public bool IsDead => CurrentHealth <= 0;

        public event Action<int, int> OnHealthChanged;

        public event Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0)
            {
                OnDied?.Invoke();

                if (destroyOnDeath)
                {
                    Destroy(gameObject);
                }
            }
        }

        public void Kill()
        {
            TakeDamage(CurrentHealth);
        }
    }
}
