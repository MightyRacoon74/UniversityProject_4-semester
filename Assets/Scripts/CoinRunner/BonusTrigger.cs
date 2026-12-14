using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Зона бонуса. При входе игрока включает состояние Active в Animator,
    /// при выходе возвращает Idle и один раз начисляет бонусные монеты.
    /// </summary>
    public sealed class BonusTrigger : MonoBehaviour
    {
        public Animator bonusAnimator;
        public Wallet wallet;
        public int bonusCoins = 5;

        private bool _rewarded;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (bonusAnimator != null)
            {
                bonusAnimator.SetBool("PlayerInside", true);
            }

            if (!_rewarded)
            {
                _rewarded = true;

                if (wallet != null)
                {
                    wallet.AddCoins(bonusCoins);
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (bonusAnimator != null)
            {
                bonusAnimator.SetBool("PlayerInside", false);
            }
        }
    }
}
