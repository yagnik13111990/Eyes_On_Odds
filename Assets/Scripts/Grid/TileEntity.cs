using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class TileEntity : MonoBehaviour
{
    public bool IsOdd { get; private set; }

    public void Initialize(bool isOdd)
    {
        IsOdd = isOdd;
    }

    void OnMouseDown()
    {
        EventBus.TileClicked?.Invoke(this);
    }
}
