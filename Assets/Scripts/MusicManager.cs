using System;
using UnityEngine;

public class MusicManager : MonoBehaviour {

    public static MusicManager Instance { get; private set; }

    private const int MUSIC_VOLUME_MAX = 10;

    private static int musicVolume = 4;
    private static float musicTime;

    public event EventHandler OnMusicVolumeChanged;

    private AudioSource musicAudioSource;


    private void Awake() {
        musicAudioSource = GetComponent<AudioSource>();
        musicAudioSource.time = musicTime;

        musicAudioSource.volume = GetMusicVolumeNormalized();

        Instance = this;
    }

    private void Update() {
        musicTime = musicAudioSource.time;
    }

    public void ChangeMusicVolume() {
        musicVolume = (musicVolume + 1) % MUSIC_VOLUME_MAX;
        musicAudioSource.volume = GetMusicVolumeNormalized();
        OnMusicVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetMusicVolume() {
        return musicVolume;
    }

    public float GetMusicVolumeNormalized() {
        return ((float)musicVolume) / MUSIC_VOLUME_MAX;
    }
}