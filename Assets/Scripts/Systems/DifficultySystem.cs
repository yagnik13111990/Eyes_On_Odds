using UnityEngine;
using System.Collections.Generic;

public class DifficultySystem : MonoBehaviour
{
    List<float> recentTimes = new List<float>();
    int maxSamples = 5;

    float difficulty = 0f;
    public float Value => difficulty;

    void OnEnable()
    {
        EventBus.RoundCompleted += OnRoundCompleted;
    }

    void OnDisable()
    {
        EventBus.RoundCompleted -= OnRoundCompleted;
    }

    void OnRoundCompleted(bool correct, float reaction)
    {
        if (!correct) return;

        recentTimes.Add(reaction);
        if (recentTimes.Count > maxSamples)
            recentTimes.RemoveAt(0);

        float avg = 0f;
        foreach (float t in recentTimes)
            avg += t;

        avg /= recentTimes.Count;

        difficulty = Mathf.InverseLerp(2.0f, 0.6f, avg);
    }
}
