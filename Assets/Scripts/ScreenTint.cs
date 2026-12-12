using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ScreenTint : MonoBehaviour
{
    public static ScreenTint instance;

    [SerializeField] private Tilemap[] tilemaps;
    [SerializeField] private float transitionDuration = 1f;

    private Color[] originalColors;
    private Coroutine tintCoroutine;

    private HashSet<AreaTrigger> activeTriggers = new();

    private void Awake()
    {
        instance = this;

        originalColors = new Color[tilemaps.Length];

        for (int i = 0; i < tilemaps.Length; i++)
            originalColors[i] = tilemaps[i].color;
    }

    public void EnterTrigger(AreaTrigger trigger, Color tint)
    {
        activeTriggers.Add(trigger);
        StartTintTransition(tint);
    }

    public void ExitTrigger(AreaTrigger trigger)
    {
        activeTriggers.Remove(trigger);

        if (activeTriggers.Count == 0)
            ClearTint();
    }


    public void SetTint(Color tint)
    {
        StartTintTransition(tint);
    }

    public void ClearTint()
    {
        // Restore each Tilemap's original color.
        if (tintCoroutine != null)
            StopCoroutine(tintCoroutine);

        tintCoroutine = StartCoroutine(TransitionToOriginal());
    }

    private void StartTintTransition(Color tint)
    {
        if (tintCoroutine != null)
            StopCoroutine(tintCoroutine);

        tintCoroutine = StartCoroutine(TransitionTint(tint));
    }

    private IEnumerator TransitionTint(Color tint)
    {
        Color[] startingColors = new Color[tilemaps.Length];

        for (int i = 0; i < tilemaps.Length; i++)
            startingColors[i] = tilemaps[i].color;

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f,
                elapsed / transitionDuration);

            for (int i = 0; i < tilemaps.Length; i++)
                tilemaps[i].color = Color.Lerp(
                    startingColors[i], tint, t);

            yield return null;
        }

        for (int i = 0; i < tilemaps.Length; i++)
            tilemaps[i].color = tint;

        tintCoroutine = null;
    }

    private IEnumerator TransitionToOriginal()
    {
        Color[] startingColors = new Color[tilemaps.Length];

        for (int i = 0; i < tilemaps.Length; i++)
            startingColors[i] = tilemaps[i].color;

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f,
                elapsed / transitionDuration);

            for (int i = 0; i < tilemaps.Length; i++)
                tilemaps[i].color = Color.Lerp(
                    startingColors[i], originalColors[i], t);

            yield return null;
        }

        for (int i = 0; i < tilemaps.Length; i++)
            tilemaps[i].color = originalColors[i];

        tintCoroutine = null;
    }
}