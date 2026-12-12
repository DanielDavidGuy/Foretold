using System.Collections.Generic;
using UnityEngine;

public class ScreenTint : MonoBehaviour
{
    public static ScreenTint instance;

    private List<Tintable> tintableObjects = new();
    private Color currentTint = Color.white;

    private void Awake()
    {
        instance = this;
    }

    public void Register(Tintable obj)
    {
        tintableObjects.Add(obj);
        obj.ApplyTint(currentTint);
    }

    public void Unregister(Tintable obj)
    {
        tintableObjects.Remove(obj);
    }

    public void SetTint(Color tint)
    {
        currentTint = tint;

        foreach (Tintable obj in tintableObjects)
        {
            if (obj != null)
                obj.ApplyTint(tint);
        }
    }

    public void ClearTint()
    {
        SetTint(Color.white);
    }
}