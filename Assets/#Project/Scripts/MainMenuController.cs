using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private const string GAME_SCENE_NAME = "main_game";
    [SerializeField] private AudioClip playClickSound;

    private PanelRenderer panelRenderer;
    private int uiVersion = -1;

    private void Awake()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        panelRenderer = GetComponent<PanelRenderer>();
        if (panelRenderer == null)
        {
            Debug.LogError("Panel Renderer introuvable sur l'objet du menu.");
            return;
        }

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
        if (playButton != null)
        {
            playButton.clicked += () =>
            {
                playButton.style.color = new StyleColor(new Color(1f, 0.85f, 0.82f, 1f));
                playButton.style.scale = new Scale(new Vector3(0.94f, 0.94f, 1f));
                SceneTransitionFader.LoadScene(GAME_SCENE_NAME, playClickSound, root);
            };
        }
        else
        {
            Debug.LogError("Bouton introuvable : vérifie que son nom est PlayButton dans UI Builder.");
        }

        Button creditsButton = root.Q<Button>("QuitButton");
        if (creditsButton != null)
            {
                creditsButton.clicked += () => SceneManager.LoadScene("credits_menu_scene");
            }
        else
            {
                Debug.LogError("Bouton introuvable : vérifie que son nom est QuitButton dans UI Builder.");
            }
    }
}
