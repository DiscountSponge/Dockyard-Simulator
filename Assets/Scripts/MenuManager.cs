using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public static MenuManager Instance;

    public GameObject mainMenuPanel;
    public GameObject instructionsPanel;
    public GameObject pausePanel;
    public GameObject endPanel;

    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowMainMenu();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !mainMenuPanel.activeSelf && !endPanel.activeSelf)
        {
            PauseGame();
        }
    }

    //turns em all off easy
    private void HideAllPanels()
    {
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(false);
        pausePanel.SetActive(false);

        if (endPanel != null) endPanel.SetActive(false);
    }

   
    public void ShowMainMenu()
    {
        HideAllPanels(); // Turn everything off first
        mainMenuPanel.SetActive(true); // Turn Main Menu on
        Time.timeScale = 0f;
    }

    public void ShowInstructions()
    {
        HideAllPanels(); // Turn everything off first
        instructionsPanel.SetActive(true); // Turn Instructions on
    }

    public void StartGame()
    {
        HideAllPanels(); // Hide all menus
        Time.timeScale = 1f; // Unfreeze the game
    }

    public void PauseGame()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            HideAllPanels();
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            HideAllPanels();
            Time.timeScale = 1f;
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}