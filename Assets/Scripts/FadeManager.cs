using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public Image fadePanel;           // Arrastra aquí tu panel negro desde el Inspector
    public float fadeDuration = 1f;   // Duración del fade en segundos


    // Hace que la pantalla se oscurezca (fade to black)
    public void FadeIn()
    {
        StartCoroutine(FadeTo(1f));
    }

    // Hace que la pantalla se aclare (fade from black)
    public void FadeOut()
    {
        StartCoroutine(FadeTo(0f));
    }

    // Corutina interna: anima el alfa del panel
    IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = fadePanel.color.a;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }

        // Asegura el valor final exacto
        SetAlpha(targetAlpha);
    }

    // Método auxiliar para cambiar solo el alfa (transparencia)
    public void SetAlpha(float alpha)
    {
        Color color = fadePanel.color;
        color.a = alpha;
        fadePanel.color = color;
    }
}