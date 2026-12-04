using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CreditsController : MonoBehaviour
{
    private const string MAIN_MENU_SCENE = "menu_scene";
    private const float LOGO_FADE_IN = 0.8f;
    private const float LOGO_HOLD = 2.2f;
    private const float LOGO_FADE_OUT = 0.7f;
    private const float SCROLL_START_Y = 760f;
    private const float SCROLL_END_Y = -1250f;
    private const float FAST_FORWARD_MULTIPLIER = 3f;

    [SerializeField] private float scrollSpeed = 52f;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip creditsMusic;

    private VisualElement logoStage;
    private VisualElement scrollStage;
    private VisualElement scrollContent;
    private Button menuButton;

    private float currentScrollY = SCROLL_START_Y;
    private bool isScrolling = false;

    private void OnEnable()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        logoStage = root.Q<VisualElement>("LogoStage");
        scrollStage = root.Q<VisualElement>("ScrollStage");
        scrollContent = root.Q<VisualElement>("ScrollContent");
        menuButton = root.Q<Button>("MenuButton");

        if (menuButton != null)
        {
            menuButton.clicked += ReturnToMenu;
        }

        if (musicSource != null && creditsMusic != null)
        {
            musicSource.clip = creditsMusic;
            musicSource.loop = true;
            musicSource.Play();
        }

        StartCoroutine(PlayCreditsSequence());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToMenu();
            return;
        }

        if (!isScrolling || scrollContent == null) return;

        float speed = scrollSpeed;
        if (Input.GetKey(KeyCode.Space))
        {
            speed *= FAST_FORWARD_MULTIPLIER;
        }

        currentScrollY -= speed * Time.deltaTime;
        scrollContent.style.top = currentScrollY;

        if (currentScrollY <= SCROLL_END_Y)
        {
            isScrolling = false;
        }
    }

    private IEnumerator PlayCreditsSequence()
    {
        // 1. Apparition du logo WARM games
        if (logoStage != null)
        {
            logoStage.style.opacity = 0f;
            float t = 0f;
            while (t < LOGO_FADE_IN)
            {
                t += Time.deltaTime;
                logoStage.style.opacity = Mathf.Clamp01(t / LOGO_FADE_IN);
                yield return null;
            }

            logoStage.style.opacity = 1f;
            yield return new WaitForSeconds(LOGO_HOLD);

            t = 0f;
            while (t < LOGO_FADE_OUT)
            {
                t += Time.deltaTime;
                logoStage.style.opacity = 1f - Mathf.Clamp01(t / LOGO_FADE_OUT);
                yield return null;
            }

            logoStage.style.opacity = 0f;
            logoStage.style.display = DisplayStyle.None;
        }

        // 2. Lancement du generique defilant
        if (scrollStage != null && scrollContent != null)
        {
            currentScrollY = SCROLL_START_Y;
            scrollContent.style.top = currentScrollY;
            scrollStage.style.opacity = 1f;
            isScrolling = true;
        }
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }
}
