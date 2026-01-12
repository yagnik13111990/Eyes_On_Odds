using UnityEngine;

public class ColorRule : IGameRule
{
    Color baseColor;
    Color oddColor;

    public ColorRule()
    {
        // Generate a random vivid base color per round
        baseColor = Random.ColorHSV(
            0f, 1f,        // Hue
            0.6f, 1f,      // Saturation (avoid gray)
            0.6f, 1f       // Value (avoid too dark)
        );

        oddColor = baseColor;
    }

    public void Apply(TileEntity tile, bool isOdd, float difficulty)
    {
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();

        // How subtle the difference is (harder = more subtle)
        float delta = Mathf.Lerp(0.25f, 0.05f, difficulty);

        // Convert to HSV for controlled variation
        Color.RGBToHSV(baseColor, out float h, out float s, out float v);

        // Slightly shift brightness only (keeps same "color family")
        float oddV = Mathf.Clamp01(v + (Random.value > 0.5f ? delta : -delta));

        Color oddVariant = Color.HSVToRGB(h, s, oddV);

        sr.color = isOdd ? oddVariant : baseColor;
    }
}
