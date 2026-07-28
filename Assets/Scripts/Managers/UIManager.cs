using UnityEngine;
using UnityEngine.UI;
using ShadowEscape.Core;

namespace ShadowEscape.UI
{
    public class UIManager : Singleton<UIManager>
    {
        [Header("Screens")]
        public GameObject mainMenuScreen;
        public GameObject hudScreen;
        public GameObject pauseScreen;
        public GameObject gameOverScreen;

        [Header("HUD Elements")]
        public Slider healthBar;
        public Slider staminaBar;

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Unsubscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged);
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            mainMenuScreen?.SetActive(evt.NewState == GameState.MainMenu);
            hudScreen?.SetActive(evt.NewState == GameState.Playing);
            pauseScreen?.SetActive(evt.NewState == GameState.Paused);
            gameOverScreen?.SetActive(evt.NewState == GameState.GameOver);
        }

        private void OnPlayerHealthChanged(PlayerHealthChangedEvent evt)
        {
            if (healthBar != null)
            {
                healthBar.value = evt.CurrentHealth / evt.MaxHealth;
            }
        }

        // Methods to be linked to UI Buttons
        public void StartGameBtn() => GameManager.Instance.ChangeState(GameState.Playing);
        public void PauseGameBtn() => GameManager.Instance.ChangeState(GameState.Paused);
        public void ResumeGameBtn() => GameManager.Instance.ChangeState(GameState.Playing);
        public void MainMenuBtn() => GameManager.Instance.ChangeState(GameState.MainMenu);
    }
}
