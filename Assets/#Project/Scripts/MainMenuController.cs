using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    private const string GAME_SCENE_NAME = "main_game";

    private PanelRenderer panelRenderer;
    private int uiVersion = -1;

    private void Awake()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDestroy()
    {
        if (panelRenderer != null)
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == uiVersion)
            return;

        uiVersion = version;

        Button playButton = root.Q<Button>("PlayButton");

        if (playButton == null)
        {
            Debug.LogError("Bouton introuvable : vérifie que son nom est bien PlayButton dans UI Builder.");
            return;
        }

        playButton.clicked += () => SceneManager.LoadScene(GAME_SCENE_NAME);
    }
}
