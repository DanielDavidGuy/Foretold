using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Gem : InteractObject
{
    //calls player script of collecting gem
    void CollectGem()
    {
        Player.instance.equipGem(this);
        gameObject.SetActive(false);
    }

    public void DropGem(Vector3 newPosition)
    {
        RemoveEffects(Player.instance);
        transform.position = newPosition;
        gameObject.SetActive(true);
        playerInRange = false;
    }

    public abstract void ApplyEffects(Player player);

    protected abstract void RemoveEffects(Player player);

    protected override void Update()
    {
        base.Update();
        transform.Rotate(new Vector3(0,45,0) * Time.deltaTime);
    }

    protected override void OnInteract() {CollectGem();}
}
