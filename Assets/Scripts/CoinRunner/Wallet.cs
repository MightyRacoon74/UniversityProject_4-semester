using System;
using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Кошелёк игрока: хранит количество собранных монет и уведомляет интерфейс.
    /// </summary>
    public sealed class Wallet : MonoBehaviour
    {
        public int Coins { get; private set; }

        public event Action<int> OnCoinsChanged;

        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Coins += amount;
            OnCoinsChanged?.Invoke(Coins);
        }

        public bool Spend(int amount)
        {
            if (amount <= 0 || Coins < amount)
            {
                return false;
            }

            Coins -= amount;
            OnCoinsChanged?.Invoke(Coins);
            return true;
        }

        public void ResetWallet()
        {
            Coins = 0;
            OnCoinsChanged?.Invoke(Coins);
        }
    }
}
