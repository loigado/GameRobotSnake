using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Cài đặt UI")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1f;     

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        StartCoroutine(Fade(1f, 0f));
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        Time.timeScale = 0f; 

        yield return StartCoroutine(Fade(0f, 1f));

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    // Thuật toán làm mờ siêu mượt
    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        if (fadeCanvasGroup == null) yield break;

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = endAlpha;

        fadeCanvasGroup.blocksRaycasts = (endAlpha == 1f); 
    }
public void TeleportWithFade(Transform targetLocation)
{
    StartCoroutine(TeleportRoutine(targetLocation));
}

private IEnumerator TeleportRoutine(Transform targetLocation)
{
    yield return StartCoroutine(Fade(0f, 1f));

    GameObject player = GameObject.FindGameObjectWithTag("Player");
    if (player != null && targetLocation != null)
    {
        player.transform.position = targetLocation.position;
    }

    yield return new WaitForSecondsRealtime(0.5f);
    yield return StartCoroutine(Fade(1f, 0f));
}
}