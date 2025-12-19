using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BlackOutTransition : MonoBehaviour
{
    public static BlackOutTransition Instance;
    [SerializeField] CanvasGroup BlackOutScreen;
    [SerializeField] private float fadeDuration = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance == null)
        {
            Instance = this;

        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if(BlackOutScreen != null)
        {
            BlackOutScreen.alpha = 0.0f;
            BlackOutScreen.gameObject.SetActive(true);
        }
    }

    public void StartBlackOut()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        yield return StartCoroutine(FadeToBlack());

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("Defeat");
    }

    private IEnumerator FadeToBlack()
    {
        if(BlackOutScreen == null)
        {
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            BlackOutScreen.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        BlackOutScreen.alpha = 1f;
    }

}
