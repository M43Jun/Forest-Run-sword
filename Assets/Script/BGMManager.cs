using UnityEngine;

/// <summary>
/// BGM Manager sederhana yang memutar musik secara loop.
/// Menggunakan singleton agar musik tidak restart saat ganti scene.
///
/// Setup:
/// 1. Buat Empty GameObject bernama "BGMManager".
/// 2. Attach script ini.
/// 3. Drag file audio (mp3/wav/ogg) ke field "Bgm Clip" di Inspector.
/// 4. Atur volume sesuai selera (0 = mute, 1 = full).
/// </summary>
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM Settings")]
    [SerializeField] private AudioClip bgmClip;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton — pastikan hanya ada 1 BGMManager
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Jangan hancurkan saat pindah scene agar musik terus bermain
        DontDestroyOnLoad(gameObject);

        // Setup AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = bgmClip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        PlayBGM();
    }

    /// <summary>
    /// Mulai memutar BGM.
    /// </summary>
    public void PlayBGM()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    /// <summary>
    /// Pause BGM (bisa dilanjutkan dengan Resume).
    /// </summary>
    public void PauseBGM()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    /// <summary>
    /// Lanjutkan BGM setelah di-pause.
    /// </summary>
    public void ResumeBGM()
    {
        if (audioSource != null)
        {
            audioSource.UnPause();
        }
    }

    /// <summary>
    /// Stop BGM sepenuhnya.
    /// </summary>
    public void StopBGM()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    /// <summary>
    /// Ubah volume BGM saat runtime (0 = mute, 1 = full).
    /// </summary>
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
}

