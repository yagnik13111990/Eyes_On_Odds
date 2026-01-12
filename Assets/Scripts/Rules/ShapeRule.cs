using UnityEngine;

public class ShapeRule : IGameRule
{
    Sprite square;
    Sprite circle;

    public ShapeRule(Sprite sq, Sprite cir)
    {
        square = sq;
        circle = cir;
    }

    public void Apply(TileEntity tile, bool isOdd, float difficulty)
    {
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
        sr.sprite = isOdd ? circle : square;

        tile.transform.rotation = Quaternion.identity;
        tile.transform.localScale = Vector3.one;
    }
}
