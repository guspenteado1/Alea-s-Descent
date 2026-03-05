using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource MusicSource;
    public AudioSource SFXSource;   

    [Header("Music Clips")]
    public AudioClip DungeonTheme;
    public AudioClip BossTheme;
    public AudioClip IntroTheme;
    public AudioClip GameOverTheme;
    public AudioClip TrueEndingMusic;

    [Header("Minigame SFX")]
    public AudioClip MinigameWin;
    public AudioClip MinigameLose;

    [Header("Warnings")]
    public AudioClip ObsessionAlarm;

    [Header("Sound Effects (SFX)")]
    public AudioClip CoinPickup;
    public AudioClip MushroomPickup;
    public AudioClip PotionPickup;
    public AudioClip ChestOpen;
    public AudioClip ShopBuy;

    [Header("Combat & Movement SFX")]
    public AudioClip PlayerStep;
    public AudioClip PlayerAttack;
    public AudioClip PlayerHit;
    public AudioClip PlayerDeath;
    public AudioClip EnemyAttack;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (MusicSource.clip == clip) return;

        MusicSource.Stop();
        MusicSource.clip = clip;
        MusicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1.0f)
    {
        if (clip != null)
        {
            SFXSource.PlayOneShot(clip, volume);
        }
    }

    public void StopMusic()
    {
        MusicSource.Stop();
    }
}
