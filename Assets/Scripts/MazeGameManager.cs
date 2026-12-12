using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Если используете обычный UI Text, замените TMP_Text на Text и подключите UnityEngine.UI

public class MazeGameManager : MonoBehaviour
{
    public static MazeGameManager Instance { get; private set; }

    [Header("Настройки таймера")]
    [SerializeField] private float levelTime = 60f;
    [SerializeField] private TMP_Text timerText;

    [Header("Окна интерфейса (перетащите панели из Canvas)")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject resumePanel;
    
    [SerializeField] private TMP_Text winCoinsText; // Текст в окне победы для вывода монет

    [Header("Настройки уровней")]
    [Tooltip("Индекс сцены главного меню в Build Settings")]
    [SerializeField] private int mainMenuSceneIndex = 0;

    private float currentTime;
    private bool isGameOver = false;
    private int totalCoins;
    private int collectedCoins;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        currentTime = levelTime;

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        // Считаем все монетки на сцене по тегу "Coin" (убедитесь, что у монет стоит тег Coin)
        totalCoins = GameObject.FindGameObjectsWithTag("bonus").Length;
        collectedCoins = 0;
    }

    private void Update()
    {
        if (isGameOver) return;

        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            TriggerLose();
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Время: {Mathf.CeilToInt(currentTime)}";
        }
    }

    // Вызывайте этот метод при сборе монетки
    public void AddCoin()
    {
        if (isGameOver) return;
        collectedCoins++;
    }

    public void Pause()
    {
        Time.timeScale = 0f;
    }

    // Вызывается при попадании шарика в зону победы
    public void TriggerWin()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            if (winCoinsText != null)
            {
                resumePanel.SetActive(false);
                winCoinsText.text = $"Ура! Ты прошел уровень!\nНабрано {collectedCoins} из {totalCoins} возможных очков";
            }
        }
    }

    // Вызывается при истечении времени или попадании в зону смерти
    public void TriggerLose()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }
    }

    // --- Методы для кнопок UI ---

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextScene);
        // int currentIndex = SceneManager.GetActiveScene().buildIndex;
        // int nextIndex = currentIndex + 1;

        // По ТЗ: после последнего уровня загружается первый игровой уровень (индекс 1, если 0 — это Меню)
        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 1; 
        }

        SceneManager.LoadScene(nextScene);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
}
