using System.Collections;
using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")]
    [SerializeField] private GameObject attackAlert;

    private void OnDisable()
    {
        if (attackAlert != null)
            attackAlert.SetActive(false);
    }

    public void EnableAttackAlert(bool enable)
    {

        if (attackAlert == null)
            return;

        attackAlert.SetActive(enable);
    }

    public void StartFadeAndDestroy(float fadeDuration = 0.8f, float destroyDelay = 0f)
    {
        StartCoroutine(FadeAndDestroyCo(fadeDuration, destroyDelay));
    }

    private IEnumerator FadeAndDestroyCo(float fadeDuration, float destroyDelay)
    {
        if (destroyDelay > 0f)
            yield return new WaitForSeconds(destroyDelay);

        var renderers = GetComponentsInChildren<SpriteRenderer>();
        if (renderers == null || renderers.Length == 0)
        {
            Destroy(gameObject);
            yield break;
        }

        Color[] startColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            startColors[i] = renderers[i].color;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / fadeDuration);

            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = startColors[i];
                c.a = a;
                renderers[i].color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
