using UnityEngine;
using System.Collections;

public class TileVisibilityController : MonoBehaviour
{
    SpriteRenderer sr;
    bool isActive = true;   

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnDisable()
    {
        isActive = false;   
    }

    public void Begin(float difficulty, int staggerIndex)
    {
        StopAllCoroutines();
        isActive = true;    
        StartCoroutine(FadeRoutine(difficulty, staggerIndex));
    }

    IEnumerator FadeRoutine(float difficulty, int staggerIndex)
    {
        float baseDelay = Mathf.Lerp(1.5f, 0.4f, difficulty);
        float staggerDelay = 0.15f * staggerIndex;

        yield return new WaitForSeconds(baseDelay + staggerDelay);

        if (!isActive) yield break; 

        float t = 0f;
        while (t < 1f)
        {
            if (!isActive) yield break; 

            t += Time.deltaTime;
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f - t);
            yield return null;
        }

        if (!isActive) yield break; 

        gameObject.SetActive(false);
        EventBus.TileGone?.Invoke();
    }
}
