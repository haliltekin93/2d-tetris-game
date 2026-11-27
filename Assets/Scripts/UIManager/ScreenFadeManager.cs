using System.Collections;
using UnityEngine;
using DG.Tweening;

public class ScreenFadeManager : MonoBehaviour
{
    public float startAlpha = 1f;
    public float endAlpha = 0f;

    public float waitSeconds = 0f;
    public float fadeTime = 1f;

    private void Start()
    {
        GetComponent<CanvasGroup>().alpha = startAlpha;

        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine() 
    {
        yield return new WaitForSeconds(waitSeconds);
        GetComponent<CanvasGroup>().DOFade(endAlpha, fadeTime);
    }
}
