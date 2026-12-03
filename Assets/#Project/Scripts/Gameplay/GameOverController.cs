using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameOverController : MonoBehaviour
{
    private const string MAIN_MENU_SCENE = "menu_scene";
    private const string DEFAULT_TITLE = "ATTRAPE";
    private const string DEFAULT_REASON = "Un gardien t'a repéré.";
    private const KeyCode DEBUG_TEST_KEY = KeyCode.K;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpscareClip;
    [SerializeField] private bool enableDebugKey = true; // Mettre sur false avant la remise finale

    private VisualElement overlay;
    private Label titleLabel;
    private Label reasonLabel;
    private Button retryButton;
    private Button menuButton;

    private bool isGameOver = false;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        overlay = root.Q<VisualElement>("GameOverOverlay");
        titleLabel = root.Q<Label>("TitleLabel");
        reasonLabel = root.Q<Label>("ReasonLabel");
        retryButton = root.Q<Button>("RetryButton");
        menuButton = root.Q<Button>("MenuButton");

        overlay.style.display = DisplayStyle.None;

        retryButton.clicked += OnRetryClicked;
        menuButton.clicked += OnMenuClicked;
    }

    void Update()
    {
        // Touche K temporaire pour tester l'écran Game Over en solo dans ta scène de test
        if (enableDebugKey && !isGameOver && Input.GetKeyDown(DEBUG_TEST_KEY))
        {
            TriggerGameOver(DEFAULT_REASON, DEFAULT_TITLE);
        }
    }

    // Méthode publique que Walid appelle dès qu'un gardien repère le chien !
    public void TriggerGameOver(string reason = DEFAULT_REASON, string title = DEFAULT_TITLE)
    {
        if (isGameOver) return;
        isGameOver = true;

        titleLabel.text = title;
        reasonLabel.text = reason;
        overlay.style.display = DisplayStyle.Flex;

        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        if (audioSource != null && jumpscareClip != null)
        {
            audioSource.PlayOneShot(jumpscareClip);
        }
    }

    private void OnRetryClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }
}
