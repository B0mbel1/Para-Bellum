using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Playlist Settings")]
    [SerializeField] private List<AudioClip> playlist = new List<AudioClip>();
    [SerializeField] private bool avoidImmediateRepeat = true;

    private AudioSource audioSource;
    private int lastTrackIndex = -1;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
    }

    void Start()
    {
        PlayRandomTrack();
    }

    void Update()
    {
        if (playlist.Count > 0 && !audioSource.isPlaying && Application.isFocused)
        {
            PlayRandomTrack();
        }
    }

    public void PlayRandomTrack()
    {
        if (playlist == null || playlist.Count == 0) return;

        int nextIndex = 0;

        if (playlist.Count == 1)
        {
            nextIndex = 0;
        }
        else if (avoidImmediateRepeat)
        {
            do
            {
                nextIndex = Random.Range(0, playlist.Count);
            } while (nextIndex == lastTrackIndex);
        }
        else
        {
            nextIndex = Random.Range(0, playlist.Count);
        }

        lastTrackIndex = nextIndex;
        audioSource.clip = playlist[nextIndex];
        audioSource.Play();
    }

    public void SetVolume(float volume)
    {
        if (audioSource != null)
            audioSource.volume = Mathf.Clamp01(volume);
    }
}