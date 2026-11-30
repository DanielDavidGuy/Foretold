using UnityEngine;

public abstract class SwordInteractObject : MonoBehaviour
{
    public abstract void OnSwordHit(int hitDirection);
}
