using UnityEngine;
using UnityEngine.UI;

namespace CoinRunner
{
    /// <summary>
    /// Отображение кошелька и здоровья игрока в HUD.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        public Wallet wallet;
        public PlayerHealth playerHealth;
        public Text coinsText;
        public Text healthText;

        private void Start()
        {
            if (wallet != null)
            {
                wallet.OnCoinsChanged += HandleCoinsChanged;
                HandleCoinsChanged(wallet.Coins);
            }

            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += HandleHealthChanged;
                HandleHealthChanged(playerHealth.CurrentHealth, playerHealth.maxHealth);
            }
        }

        private void OnDestroy()
        {
            if (wallet != null)
            {
                wallet.OnCoinsChanged -= HandleCoinsChanged;
            }

            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= HandleHealthChanged;
            }
        }

        private void HandleCoinsChanged(int coins)
        {
            if (coinsText != null)
            {
                coinsText.text = $"Монеты: {coins}";
            }
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (healthText != null)
            {
                healthText.text = $"HP: {current}/{max}";
            }
        }
    }
}
