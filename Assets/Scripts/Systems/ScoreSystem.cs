using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    int score;
    int wrongClicks;

    void OnEnable()
    {
        EventBus.RoundCompleted += OnRoundCompleted;
    }

    void OnDisable()
    {
        EventBus.RoundCompleted -= OnRoundCompleted;
    }

    void OnRoundCompleted(bool correct, float time)
    {
        if (!correct)
        {
            wrongClicks++;
            score -= 25;
            return;
        }

        int gain = Mathf.RoundToInt(100 * (1f - time / 3f));
        score += Mathf.Max(gain, 5);
    }
}
