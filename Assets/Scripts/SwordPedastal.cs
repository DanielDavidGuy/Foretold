using UnityEngine;
public class SwordPedastal : InteractObject
{
    [SerializeField] protected bool hasSword;
    [SerializeField] protected AudioClip pickupSound;
    [SerializeField] protected AreaTrigger areaToReplaceMusic;
    [SerializeField] protected AudioClip newMusic;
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
        AudioSource.PlayClipAtPoint(pickupSound, transform.position, 1f);
        areaToReplaceMusic.ReplaceMusic(newMusic);
        hasSword = false;
        showTooltip = false;
        spriteRenderer.gameObject.SetActive(false);
    }
}