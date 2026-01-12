using UnityEngine;
using System.Collections.Generic;

public class GameLoop : MonoBehaviour
{
    [SerializeField] GridSpawner gridSpawner;
    [SerializeField] DifficultySystem difficulty;

    [Header("Shapes For Shape Rule")]
    [SerializeField] Sprite Square;
    [SerializeField] Sprite Circle;

    List<IGameRule> rules;
    float roundStartTime;
    int roundNumber = 0;
    bool roundActive = false;   

    void Awake()
    {
        rules = new List<IGameRule>
        {
            new ColorRule(),
            new RotationRule(),
            new ScaleRule(),
            new ShapeRule(Square, Circle)
        };

        EventBus.TileClicked += OnTileClicked;
        EventBus.RoundCompleted += OnRoundCompleted;
    }

    void OnDestroy()
    {
        EventBus.TileClicked -= OnTileClicked;
        EventBus.RoundCompleted -= OnRoundCompleted;
    }

    void Start()
    {
        StartRound();
    }

    void StartRound()
    {
        roundActive = true;      
        roundNumber++;
        roundStartTime = Time.time;

        EventBus.RoundStarted?.Invoke(roundNumber);

        IGameRule rule = rules[Random.Range(0, rules.Count)];
        gridSpawner.Spawn(rule, difficulty.Value);
    }

    void OnTileClicked(TileEntity tile)
    {
        if (!roundActive) return; 

        roundActive = false;      

        float reactionTime = Time.time - roundStartTime;
        EventBus.RoundCompleted?.Invoke(tile.IsOdd, reactionTime);
    }

    void OnRoundCompleted(bool correct, float reactionTime)
    {
        StartRound();
    }
}
