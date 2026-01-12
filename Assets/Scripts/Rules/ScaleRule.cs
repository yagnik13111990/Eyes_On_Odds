using UnityEngine;

public class ScaleRule : IGameRule
{
    public void Apply(TileEntity tile, bool isOdd, float difficulty)
    {
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        tile.transform.rotation = Quaternion.identity;

        float scale = isOdd
            ? Mathf.Lerp(1.2f, 1.05f, difficulty)
            : 1f;

        tile.transform.localScale = Vector3.one * scale;
    }
}
