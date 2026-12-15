using UnityEngine;

/// <summary>Tamaño del sonido de comer. Los clips reales se asignan en el AudioManager.</summary>
public enum EatSound
{
    Small,
    Big
}

/// <summary>
/// Reproduce todos los efectos de sonido del nivel. Va en un GameObject de cada escena de nivel
/// (conviene hacerlo prefab). Los demás scripts lo usan con llamadas estáticas, por ejemplo
/// AudioManager.PlayEvolve(), sin necesitar una referencia.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sonidos")]
    public AudioClip eatSmall;
    public AudioClip eatBig;
    public AudioClip evolve;
    public AudioClip lose;
    public AudioClip win;

    [Header("Mezcla")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Tooltip("Variación aleatoria del tono al comer, para que no suene siempre idéntico. 0 = desactivado.")]
    [Range(0f, 0.2f)] public float eatPitchVariation = 0.05f;
    [Tooltip("Cuántos sonidos pueden sonar a la vez.")]
    public int voices = 8;

    private AudioSource[] pool;
    private int next;
    private static bool warnedMissingManager;

    void Awake()
    {
        Instance = this;

        // Varios AudioSource en rotación: así los sonidos se pueden solapar
        // y cada uno tiene su propio tono (el pitch es por AudioSource).
        pool = new AudioSource[Mathf.Max(1, voices)];
        for (int i = 0; i < pool.Length; i++)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;   // 2D: suena igual sin importar dónde esté el pez
            pool[i] = s;
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ------------------------------------------------------------------ atajos estáticos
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

    /// <summary>Reproduce cualquier clip. Úsalo para sonidos futuros (habilidades, botones...).</summary>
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

    // ------------------------------------------------------------------ reproducción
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
