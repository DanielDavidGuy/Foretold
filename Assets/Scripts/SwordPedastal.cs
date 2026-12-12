using UnityEngine;
public class SwordPedastal : InteractObject
{
    [SerializeField] protected bool hasSword;
    protected SpriteRenderer spriteRenderer;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void OnInteract()
    {
        if (!hasSword) return;
        Player.instance.hasSword = true;
        Player.instance.swordSprite.SetActive(true);
        hasSword = false;
        showTooltip = false;
        spriteRenderer.gameObject.SetActive(false);
    }
}