using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Música de Fondo")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float musicVolume = 0.4f;

    [Header("Efectos de Sonido (SFX)")]
    public AudioClip eatClip;
    public AudioClip evolveClip;
    public AudioClip hurtClip;
    public AudioClip winClip;
    public AudioClip gameOverClip;
    public AudioClip clickClip;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    void Awake()
    {
        // Evita duplicados al pasar entre escenas
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Canal dedicado a la música en bucle
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        // Canal dedicado a efectos de sonido
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        if (backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip, float pitchVariation = 0f)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // Métodos directos para cada evento del juego
    public void PlayEat() => PlaySFX(eatClip, 0.12f);       // Ligera variación de tono por mordida
    public void PlayEvolve() => PlaySFX(evolveClip, 0f);
    public void PlayHurt() => PlaySFX(hurtClip, 0.05f);
    public void PlayWin() => PlaySFX(winClip, 0f);
    public void PlayGameOver() => PlaySFX(gameOverClip, 0f);
    public void PlayClick() => PlaySFX(clickClip, 0.05f);
}