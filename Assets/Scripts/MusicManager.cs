
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Music")]
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;
    [SerializeField] private AudioClip defaultMusic;
    [SerializeField] private float fadeDuration = 2f;

    private AudioSource activeSource;
    private Coroutine fadeCoroutine;

    private List<AreaTrigger> activeTriggers = new();

    private void Awake()
    {
        instance = this;

        activeSource = musicSourceA;

        musicSourceA.volume = 1f;
        musicSourceB.volume = 0f;

        if (defaultMusic != null)
        {
            musicSourceA.clip = defaultMusic;
            musicSourceA.Play();
        }
    }

    public void EnterTrigger(AreaTrigger trigger, AudioClip clip)
    {
        activeTriggers.Remove(trigger);
        activeTriggers.Add(trigger);

        CrossfadeMusic(clip);
    }

    public void ExitTrigger(AreaTrigger trigger)
    {
        activeTriggers.Remove(trigger);

        AudioClip nextMusic = activeTriggers.Count > 0
            ? activeTriggers[activeTriggers.Count - 1].music
            : defaultMusic;

        CrossfadeMusic(nextMusic);
    }

    public void RefreshMusic()
    {
        if (activeTriggers.Count == 0)
            return;

        CrossfadeMusic(activeTriggers[activeTriggers.Count - 1].music);
    }

    public void CrossfadeMusic(AudioClip clip)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        AudioSource targetSource = null;

        if (clip != null)
        {
            if (musicSourceA.clip == clip && musicSourceA.isPlaying)
                targetSource = musicSourceA;
            else if (musicSourceB.clip == clip && musicSourceB.isPlaying)
                targetSource = musicSourceB;
            else
                targetSource = activeSource == musicSourceA
                    ? musicSourceB
                    : musicSourceA;

            if (targetSource.clip != clip)
            {
                targetSource.Stop();
                targetSource.clip = clip;
                targetSource.time = 0f;
                targetSource.Play();
            }
            else if (!targetSource.isPlaying)
            {
                targetSource.Play();
            }
        }

        fadeCoroutine = StartCoroutine(FadeMusic(targetSource));
    }

    private IEnumerator FadeMusic(AudioSource targetSource)
    {
        float startingVolumeA = musicSourceA.volume;
        float startingVolumeB = musicSourceB.volume;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = fadeDuration > 0f
                ? Mathf.SmoothStep(0f, 1f, elapsed / fadeDuration)
                : 1f;

            musicSourceA.volume = Mathf.Lerp(
                startingVolumeA,
                targetSource == musicSourceA ? 1f : 0f,
                t
            );

            musicSourceB.volume = Mathf.Lerp(
                startingVolumeB,
                targetSource == musicSourceB ? 1f : 0f,
                t
            );

            yield return null;
        }

        musicSourceA.volume = targetSource == musicSourceA ? 1f : 0f;
        musicSourceB.volume = targetSource == musicSourceB ? 1f : 0f;

        if (targetSource != musicSourceA)
            musicSourceA.Stop();

        if (targetSource != musicSourceB)
            musicSourceB.Stop();

        if (targetSource != null)
            activeSource = targetSource;

        fadeCoroutine = null;
    }
}
