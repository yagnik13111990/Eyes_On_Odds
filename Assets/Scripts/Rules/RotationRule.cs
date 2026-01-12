using UnityEngine;

public class RotationRule : IGameRule
{
    public void Apply(TileEntity tile, bool isOdd, float difficulty)
    {
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
        sr.color = Color.white;

        float angle = Mathf.Lerp(45f, 8f, difficulty);
        tile.transform.rotation =
            Quaternion.Euler(0, 0, isOdd ? angle : 0);

        tile.transform.localScale = Vector3.one;
    }
}
