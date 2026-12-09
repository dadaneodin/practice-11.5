using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Панели меню")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject aboutAuthorPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        ShowMenu();
    }

    public void StartGame()
    {
        // Загружаем первый уровень (индекс 1 в Build Settings)
        SceneManager.LoadScene(1);
    }

    public void ShowAboutAuthor()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (aboutAuthorPanel != null) aboutAuthorPanel.SetActive(true);
    }

    public void ShowMenu()
    {
        if (aboutAuthorPanel != null) aboutAuthorPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }
}


