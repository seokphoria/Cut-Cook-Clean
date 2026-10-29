using System.Collections;
using UnityEngine;

// Handles fading between scene transitions and reinstating scenes
public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeDuration = 0.5f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    private IEnumerator FadeOutAndLoad(
    string sceneName)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySceneClose();
        }

        yield return Fade(0f, 1f);

        UnityEngine.SceneManagement
            .SceneManager.LoadScene(sceneName);

        yield return null;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySceneOpen();
        }

        yield return Fade(1f, 0f);
    }

    private IEnumerator FadeIn()
    {
        yield return Fade(1f, 0f);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            fadeCanvas.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeCanvas.alpha = endAlpha;
    }
}