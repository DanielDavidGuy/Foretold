using UnityEngine;

public class RedGem : Gem
{
    public override void ApplyEffects(Player player)
    {
        player.hasAirDash = true;
        SwordHitbox.instance.attackDuration += 0.2f;
    }

    protected override void RemoveEffects(Player player)
    {
        player.hasAirDash = false;
        SwordHitbox.instance.attackDuration -= 0.2f;
    }
}
