using UnityEngine;

namespace CoinRunner
{
    /// <summary>
    /// Взрывная бочка. Срабатывает при столкновении игрока на скорости не ниже minImpactSpeed:
    /// запускает частицы взрыва, уничтожает игрока и саму бочку.
    /// </summary>
    public sealed class ExplosiveBarrel : MonoBehaviour
    {
        public float minImpactSpeed = 5f;
        public int explosionDamage = 999;
        public ParticleSystem explosionEffect;

        private bool _exploded;

        public void Explode(PlayerHealth player)
        {
            if (_exploded)
            {
                return;
            }

            _exploded = true;

            if (explosionEffect != null)
            {
                explosionEffect.transform.SetParent(null, true);
                explosionEffect.gameObject.SetActive(true);
                explosionEffect.Play();
                Destroy(explosionEffect.gameObject, 2f);
            }

            if (player != null)
            {
                player.TakeDamage(explosionDamage);
            }

            Destroy(gameObject);
        }
    }
}
