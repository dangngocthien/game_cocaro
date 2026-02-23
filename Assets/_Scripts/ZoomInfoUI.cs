using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoomInfoUI : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 2f;
    
    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        UpdateZoomInfo();
    }

    private void Update()
    {
        UpdateZoomInfo();
    }

    private void UpdateZoomInfo()
    {


        Camera camera = Camera.main;
        float zoomPercent = Mathf.Clamp01((15f - camera.orthographicSize) / (15f - 5f)) * 100f;

    }

    /// <summary>
    /// Hiển thị thông báo tạm thời
    /// </summary>
    public void ShowNotification(string message)
    {
        StopAllCoroutines();
        canvasGroup.alpha = 1f;
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(fadeDuration);
        
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed);
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
    }
}
