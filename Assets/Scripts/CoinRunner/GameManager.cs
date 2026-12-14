using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace CoinRunner
{
    /// <summary>
    /// Управляет окончанием игры: показывает панель поражения и перезапускает сцену по R.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public PlayerHealth playerHealth;
        public PlayerController playerController;
        public GameObject gameOverPanel;

        private bool _gameOver;

        private void Awake()
        {
            Instance = this;

            if (playerHealth != null)
            {
                playerHealth.OnDied += HandlePlayerDied;
            }
        }

        private void Start()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_gameOver)
            {
                return;
            }

            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void HandlePlayerDied()
        {
            _gameOver = true;

            if (playerController != null)
            {
                playerController.SetDead(true);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnDied -= HandlePlayerDied;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
