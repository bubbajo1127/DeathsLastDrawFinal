using UnityEngine;

public enum SFX
{
    ArrowShot,
    ArrowHit,
    PlayerDamage,
    Footstep,
    Dash,
    Blast,
    SpiritBallThrow,
    ChargedShot,
    SpiritBallExplosion,
    BossSecondPhase,
    EnemyDeath,
    EnemySpawn,
    MeleeSwing,
    SwingImpact,
    RangedEnemySpell,
    EnemyCharge,
    UIButtonClick,
    UIError,
    Upgrade,
    CoinCollect,
    DoorUnlock,
    Lose
}

public enum MusicTrack
{
    None,
    Menu,
    Dungeon,
    Boss
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Player SFX")]
    [SerializeField] private AudioClip arrowShot;
    [SerializeField] private AudioClip arrowHit;
    [SerializeField] private AudioClip playerDamage;
    [SerializeField] private AudioClip footstep;

    [Header("Ability SFX")]
    [SerializeField] private AudioClip dash;
    [SerializeField] private AudioClip blast;
    [SerializeField] private AudioClip spiritBallThrow;
    [SerializeField] private AudioClip chargedShot;
    [SerializeField] private AudioClip spiritBallExplosion;

    [Header("Enemy SFX")]
    [SerializeField] private AudioClip bossSecondPhase;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private AudioClip enemySpawn;
    [SerializeField] private AudioClip meleeSwing;
    [SerializeField] private AudioClip swingImpact;
    [SerializeField] private AudioClip rangedEnemySpell;
    [SerializeField] private AudioClip enemyCharge;

    [Header("UI SFX")]
    [SerializeField] private AudioClip uiButtonClick;
    [SerializeField] private AudioClip uiError;
    [SerializeField] private AudioClip upgrade;
    [SerializeField] private AudioClip coinCollect;
    [SerializeField] private AudioClip doorUnlock;
    [SerializeField] private AudioClip lose;

    [Header("Music and Ambience")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip dungeonMusic;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private AudioClip dungeonAmbience;

    [Header("Volume Settings")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.2f;
    [SerializeField, Range(0f, 1f)] private float dungeonMusicMultiplier = 0.5f;
    [SerializeField, Range(0f, 1f)] private float bossMusicMultiplier = 0.5f;

    private AudioSource sfxSource;
    private AudioSource musicSource;
    private AudioSource ambienceSource;
    private MusicTrack currentMusicTrack = MusicTrack.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        sfxSource = CreateAudioSource(false, sfxVolume);
        musicSource = CreateAudioSource(true, musicVolume);
        ambienceSource = CreateAudioSource(true, ambienceVolume);
    }

    private AudioSource CreateAudioSource(bool loop, float volume)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = loop;
        source.volume = volume;
        source.spatialBlend = 0f;

        return source;
    }

    // SOUND EFFECTS

    public static void Play(SFX sound, float volume = 1f)
    {
        if (Instance == null)
            return;

        Instance.PlaySFX(sound, volume);
    }

    private void PlaySFX(SFX sound, float volume)
    {
        AudioClip clip = GetClip(sound);

        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    private AudioClip GetClip(SFX sound)
    {
        switch (sound)
        {
            case SFX.ArrowShot: return arrowShot;
            case SFX.ArrowHit: return arrowHit;
            case SFX.PlayerDamage: return playerDamage;
            case SFX.Footstep: return footstep;
            case SFX.Dash: return dash;
            case SFX.Blast: return blast;
            case SFX.SpiritBallThrow: return spiritBallThrow;
            case SFX.ChargedShot: return chargedShot;
            case SFX.SpiritBallExplosion: return spiritBallExplosion;
            case SFX.BossSecondPhase: return bossSecondPhase;
            case SFX.EnemyDeath: return enemyDeath;
            case SFX.EnemySpawn: return enemySpawn;
            case SFX.MeleeSwing: return meleeSwing;
            case SFX.SwingImpact: return swingImpact;
            case SFX.RangedEnemySpell: return rangedEnemySpell;
            case SFX.EnemyCharge: return enemyCharge;
            case SFX.UIButtonClick: return uiButtonClick;
            case SFX.UIError: return uiError;
            case SFX.Upgrade: return upgrade;
            case SFX.CoinCollect: return coinCollect;
            case SFX.DoorUnlock: return doorUnlock;
            case SFX.Lose: return lose;

            default: return null;
        }
    }

    // MUSIC

    public void PlayMusic(MusicTrack track)
    {
        AudioClip clip = null;

        switch (track)
        {
            case MusicTrack.Menu:
                clip = menuMusic;
                break;

            case MusicTrack.Dungeon:
                clip = dungeonMusic;
                break;

            case MusicTrack.Boss:
                clip = bossMusic;
                break;
        }

        if (clip == null)
        {
            StopMusic();
            return;
        }

        //Apply track-specific volume
        currentMusicTrack = track;
        RefreshMusicVolume();

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
        musicSource.clip = null;
    }

    // AMBIENCE

    public void SetDungeonAmbience(bool active)
    {
        if (!active)
        {
            ambienceSource.Stop();
            return;
        }

        if (dungeonAmbience == null || ambienceSource.isPlaying)
            return;

        ambienceSource.clip = dungeonAmbience;
        ambienceSource.Play();
    }

    // VOLUME

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        RefreshMusicVolume();
    }

    public void SetAmbienceVolume(float volume)
    {
        ambienceVolume = Mathf.Clamp01(volume);
        ambienceSource.volume = ambienceVolume;
    }

    private void RefreshMusicVolume()
    {
        float multiplier = 1f;

        switch (currentMusicTrack)
        {
            case MusicTrack.Dungeon:
                multiplier = dungeonMusicMultiplier;
                break;

            case MusicTrack.Boss:
                multiplier = bossMusicMultiplier;
                break;
        }

        musicSource.volume = musicVolume * multiplier;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}