using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenuController : MonoBehaviour
{
    private const string MAIN_MENU_SCENE = "menu_scene";

    private PanelRenderer panelRenderer;
    private VisualElement pauseMenu;
    private bool isPaused;
    private int uiVersion = -1;

    private void Awake()
    {
        panelRenderer = GetComponent<PanelRenderer>();
    }

    private void OnEnable()
    {
        if (panelRenderer != null)
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        if (panelRenderer != null)
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);

        Time.timeScale = 1f;
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == uiVersion)
            return;

        uiVersion = version;
        pauseMenu = root;
        pauseMenu.style.display = DisplayStyle.None;

        Button continueButton = root.Q<Button>("ContinueButton");
        if (continueButton != null)
            continueButton.clicked += ResumeGame;

        Button restartButton = root.Q<Button>("RestartButton");
        if (restartButton != null)
            restartButton.clicked += RestartGame;

        Button menuButton = root.Q<Button>("MenuButton");
        if (menuButton != null)
            menuButton.clicked += ReturnToMainMenu;
    }

    private void Update()
    {
        if (pauseMenu == null)
            return;

        bool pausePressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
        if (!pausePressed)
            return;

        // Ne pas ouvrir la pause par-dessus un autre ecran qui a deja fige le jeu (Journal, Game Over)
        if (!isPaused && Time.timeScale == 0f)
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PauseGame()
    {
        isPaused = true;
        pauseMenu.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    private void ResumeGame()
    {
        isPaused = false;
        pauseMenu.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    private void RestartGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ReturnToMainMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }
}
