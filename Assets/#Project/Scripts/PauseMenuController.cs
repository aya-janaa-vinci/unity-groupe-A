using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuController : MonoBehaviour
{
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
    }

    private void Update()
    {
        if (pauseMenu == null || !Input.GetKeyDown(KeyCode.Escape))
            return;

        isPaused = !isPaused;
        pauseMenu.style.display = isPaused ? DisplayStyle.Flex : DisplayStyle.None;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    private void ResumeGame()
    {
        isPaused = false;
        pauseMenu.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
    }
}