using System.Collections;
using UnityEngine;

public class flash : MonoBehaviour
{
    
    public CanvasGroup canvasGroupFlash;
    public float duracionFlash = 0.5f;

    void Start()
    {
        StartCoroutine(EfectoFlash());
    }

    IEnumerator EfectoFlash()
    {
        if (canvasGroupFlash != null)
        {
            canvasGroupFlash.gameObject.SetActive(true);
            canvasGroupFlash.alpha = 1f;
        }

        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionFlash)
        {
            tiempoTranscurrido += Time.deltaTime;

            if (canvasGroupFlash != null)
            {
                canvasGroupFlash.alpha = Mathf.Clamp01(1f - (tiempoTranscurrido / duracionFlash));
            }

            yield return null;
        }

      

        if (canvasGroupFlash != null)
        {
            canvasGroupFlash.alpha = 0f;
        }
    }
}
