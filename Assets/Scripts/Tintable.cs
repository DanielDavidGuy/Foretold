using UnityEngine;
using UnityEngine.Tilemaps;

public class Tintable : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Tilemap tilemap;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        tilemap = GetComponent<Tilemap>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
        else if (tilemap != null)
            originalColor = tilemap.color;
    }

    public void ApplyTint(Color tint)
    {
        Color newColor = new Color(
            originalColor.r * tint.r,
            originalColor.g * tint.g,
            originalColor.b * tint.b,
            originalColor.a
        );

        if (spriteRenderer != null)
            spriteRenderer.color = newColor;
        else if (tilemap != null)
            tilemap.color = newColor;
    }
}