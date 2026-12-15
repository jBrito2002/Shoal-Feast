using UnityEngine;

public enum EatSound
{
    Small,
    Big
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Música de fondo")]
    public AudioClip levelMusic;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    public bool playMusicOnStart = true;

    [Header("Sonidos")]
    public AudioClip eatSmall;
    public AudioClip eatBig;
    public AudioClip evolve;
    public AudioClip lose;
    public AudioClip win;

    [Header("Mezcla SFX")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 0.2f)] public float eatPitchVariation = 0.05f;
    public int voices = 8;

    private AudioSource musicSource;
    private AudioSource[] pool;
    private int next;
    private static bool warnedMissingManager;

    void Awake()
    {
        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;
        musicSource.clip = levelMusic;

        pool = new AudioSource[Mathf.Max(1, voices)];
        for (int i = 0; i < pool.Length; i++)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            pool[i] = s;
        }
    }

    void Start()
    {
        if (playMusicOnStart && levelMusic != null)
        {
            PlayMusic(levelMusic);
        }
    }

    void OnValidate()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void PlayMusic(AudioClip clip = null)
    {
        if (!Ready() || Instance.musicSource == null) return;

        AudioClip targetClip = clip != null ? clip : Instance.levelMusic;
        if (targetClip == null) return;

        Instance.musicSource.volume = Instance.musicVolume;
        if (Instance.musicSource.clip != targetClip)
        {
            Instance.musicSource.clip = targetClip;
        }

        if (!Instance.musicSource.isPlaying)
        {
            Instance.musicSource.Play();
        }
    }

    public static void StopMusic()
    {
        if (!Ready() || Instance.musicSource == null) return;
        Instance.musicSource.Stop();
    }

    public static void PauseMusic(bool paused)
    {
        if (!Ready() || Instance.musicSource == null) return;
        if (paused)
            Instance.musicSource.Pause();
        else
            Instance.musicSource.UnPause();
    }

    public static void PlayEat(EatSound size)
    {
        if (!Ready()) return;
        AudioClip clip = (size == EatSound.Big) ? Instance.eatBig : Instance.eatSmall;
        Instance.Play(clip, Instance.eatPitchVariation);
    }

    public static void PlayEvolve()
    {
        if (Ready()) Instance.Play(Instance.evolve, 0f);
    }

    public static void PlayLose()
    {
        if (Ready()) Instance.Play(Instance.lose, 0f);
    }

    public static void PlayWin()
    {
        if (Ready()) Instance.Play(Instance.win, 0f);
    }

    public static void PlaySfx(AudioClip clip, float pitchVariation = 0f)
    {
        if (Ready()) Instance.Play(clip, pitchVariation);
    }

    static bool Ready()
    {
        if (Instance != null) return true;

        if (!warnedMissingManager)
        {
            warnedMissingManager = true;
            Debug.LogWarning("AudioManager: no hay ninguno en esta escena, no sonará nada.");
        }
        return false;
    }

    void Play(AudioClip clip, float pitchVariation)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: falta asignar un clip en el Inspector.", this);
            return;
        }

        AudioSource s = pool[next];
        next = (next + 1) % pool.Length;

        s.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        s.volume = sfxVolume;
        s.clip = clip;
        s.Play();
    }
}