using UnityEngine;

public class GridSpawner : MonoBehaviour
{
    [SerializeField] TileEntity tilePrefab;

    int activeTileCount;
    int roundToken = 0;   

    void OnEnable()
    {
        EventBus.TileGone += OnTileGone;
    }

    void OnDisable()
    {
        EventBus.TileGone -= OnTileGone;
    }

    public void Spawn(IGameRule rule, float difficulty)
    {
        ClearExistingTiles();

        roundToken++;          
        activeTileCount = 9;

        int oddIndex = Random.Range(0, 9);
        int localToken = roundToken; 

        for (int i = 0; i < 9; i++)
        {
            TileEntity tile = Instantiate(
                tilePrefab,
                GetGridPosition(i),
                Quaternion.identity,
                transform
            );

            bool isOdd = i == oddIndex;
            tile.Initialize(isOdd);
            rule.Apply(tile, isOdd, difficulty);

            TileVisibilityController visibility =
                tile.GetComponent<TileVisibilityController>();

            if (visibility != null)
                visibility.Begin(difficulty, i);
        }
    }

    void OnTileGone()
    {
        
        if (activeTileCount <= 0) return; 

        activeTileCount--;

        if (activeTileCount == 0)
        {
            EventBus.EndRun?.Invoke();
        }
    }

    void ClearExistingTiles()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }

    Vector3 GetGridPosition(int index)
    {
        int x = index % 3;
        int y = index / 3;
        return new Vector3(x * 1.2f, -y * 1.2f, 0);
    }
}
