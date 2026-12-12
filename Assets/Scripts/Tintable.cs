using UnityEngine;
using UnityEngine.Tilemaps;

public class Tintable : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Tilemap tilemap;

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

    private void OnEnable()
    {
        ScreenTint.instance?.Register(this);
    }

    private void OnDisable()
    {
        ScreenTint.instance?.Unregister(this);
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