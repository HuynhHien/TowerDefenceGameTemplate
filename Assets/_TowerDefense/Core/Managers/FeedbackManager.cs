using UnityEngine;

/// <summary>
/// Singleton that handles all VFX and SFX playback.
/// Any entity calls <see cref="PlayVFX"/> or <see cref="PlaySFX"/> to fire feedback
/// without coupling game logic to audio/visual assets.
/// </summary>
public class FeedbackManager : MonoBehaviour
{
    // ── Singleton ────────────────────────────────────────────────────────────
    public static FeedbackManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;

    // ── Lifecycle ────────────────────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // ── VFX ──────────────────────────────────────────────────────────────────
    /// <summary>
    /// Instantiates a VFX prefab at the given world position and auto-destroys it
    /// after its <see cref="ParticleSystem"/> finishes (or after 2 s as a fallback).
    /// </summary>
    public void PlayVFX(GameObject vfxPrefab, Vector3 position)
    {
        if (vfxPrefab == null) return;

        GameObject instance = Instantiate(vfxPrefab, position, Quaternion.identity);
        ParticleSystem ps    = instance.GetComponent<ParticleSystem>();

        float lifetime = ps != null
            ? ps.main.duration + ps.main.startLifetime.constantMax
            : 2f;

        Destroy(instance, lifetime);
    }

    // ── SFX ──────────────────────────────────────────────────────────────────
    /// <summary>Plays a one-shot audio clip at the given world position.</summary>
    public void PlaySFX(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position);
    }
}

