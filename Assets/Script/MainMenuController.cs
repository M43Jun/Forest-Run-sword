using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pengontrol utama Main Menu: animasi title, transisi sinematik Hero Knight saat Play,
/// panel How To Play, toggle BGM (tersimpan via PlayerPrefs), dan Quit.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    private const string BgmMutePrefKey = "BGM_Muted";

    [Header("Scene Target")]
    [SerializeField] private string gameplaySceneName = "Level1";

    [Header("UI References")]
    [SerializeField] private RectTransform titleGroup;
    [SerializeField] private GameObject mainButtonGroup;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private Text musicButtonLabel;
    [SerializeField] private Image fadeOverlay;

    [Header("Hero Knight Diorama")]
    [SerializeField] private Transform heroKnight;
    [SerializeField] private Animator heroAnimator;
    [SerializeField] private float heroChargeSpeed = 9.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip playSlashSfx;
    [SerializeField] private AudioClip uiClickSfx;

    private Vector2 titleBasePos;
    private bool isTransitioning;
    private bool isMuted;

    void Start()
    {
        Time.timeScale = 1f;

        if (titleGroup != null)
        {
            titleBasePos = titleGroup.anchoredPosition;
        }

        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (mainButtonGroup != null) mainButtonGroup.SetActive(true);

        if (fadeOverlay != null)
        {
            fadeOverlay.gameObject.SetActive(true);
            Color c = fadeOverlay.color;
            c.a = 1f;
            fadeOverlay.color = c;
            StartCoroutine(FadeInRoutine());
        }

        if (heroAnimator != null && heroAnimator.HasState(0, Animator.StringToHash("Idle")))
        {
            heroAnimator.Play("Idle", 0, 0f);
        }

        // Terapkan preferensi audio tersimpan
        isMuted = PlayerPrefs.GetInt(BgmMutePrefKey, 0) == 1;
        ApplyAudioState();
    }

    void Update()
    {
        // Animasi mengambang lembut pada Logo Judul
        if (titleGroup != null)
        {
            float bobY = Mathf.Sin(Time.unscaledTime * 2.1f) * 8f;
            titleGroup.anchoredPosition = titleBasePos + new Vector2(0f, bobY);
        }

        if (isTransitioning) return;

        // Shortcut keyboard praktis
        if (howToPlayPanel != null && howToPlayPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseHowToPlay();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            PlayGame();
        }
    }

    public void PlayGame()
    {
        if (isTransitioning) return;
        StartCoroutine(PlayTransitionRoutine());
    }

    public void OpenHowToPlay()
    {
        if (isTransitioning) return;
        PlaySfx(uiClickSfx, 0.7f);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
        if (mainButtonGroup != null) mainButtonGroup.SetActive(false);
    }

    public void CloseHowToPlay()
    {
        PlaySfx(uiClickSfx, 0.7f);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (mainButtonGroup != null) mainButtonGroup.SetActive(true);
    }

    public void ToggleMusic()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt(BgmMutePrefKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioState();
        PlaySfx(uiClickSfx, 0.65f);
    }

    public void QuitGame()
    {
        if (isTransitioning) return;
        PlaySfx(uiClickSfx, 0.7f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ApplyAudioState()
    {
        AudioListener.volume = isMuted ? 0f : 1f;
        if (bgmSource != null)
        {
            bgmSource.mute = isMuted;
            if (!isMuted && !bgmSource.isPlaying && bgmSource.clip != null)
            {
                bgmSource.Play();
            }
        }

        if (musicButtonLabel != null)
        {
            musicButtonLabel.text = isMuted ? "AUDIO: OFF" : "AUDIO: ON";
        }
    }

    private void PlaySfx(AudioClip clip, float vol)
    {
        if (clip != null && sfxSource != null && !isMuted)
        {
            sfxSource.PlayOneShot(clip, vol);
        }
    }

    private IEnumerator FadeInRoutine()
    {
        float t = 0f;
        float duration = 0.55f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            if (fadeOverlay != null)
            {
                Color c = fadeOverlay.color;
                c.a = Mathf.Lerp(1f, 0f, t / duration);
                fadeOverlay.color = c;
            }
            yield return null;
        }
        if (fadeOverlay != null)
        {
            Color c = fadeOverlay.color;
            c.a = 0f;
            fadeOverlay.color = c;
            fadeOverlay.raycastTarget = false;
        }
    }

    private IEnumerator PlayTransitionRoutine()
    {
        isTransitioning = true;
        if (fadeOverlay != null) fadeOverlay.raycastTarget = true;

        // 1. Hero Knight menebas pedang sambil bunyi sword.mp3!
        PlaySfx(playSlashSfx, 1f);
        if (heroAnimator != null && heroAnimator.HasState(0, Animator.StringToHash("Slash")))
        {
            heroAnimator.Play("Slash", 0, 0f);
        }

        yield return new WaitForSecondsRealtime(0.24f);

        // 2. Hero Knight berlari kencang ke arah hutan sementara layar fade ke gelap!
        if (heroAnimator != null && heroAnimator.HasState(0, Animator.StringToHash("Run")))
        {
            heroAnimator.Play("Run", 0, 0f);
        }

        float t = 0f;
        float fadeDuration = 0.65f;
        while (t < fadeDuration)
        {
            float dt = Time.unscaledDeltaTime;
            t += dt;

            if (heroKnight != null)
            {
                heroKnight.position += Vector3.right * (heroChargeSpeed * dt);
            }

            if (fadeOverlay != null)
            {
                Color c = fadeOverlay.color;
                c.a = Mathf.Clamp01(t / fadeDuration);
                fadeOverlay.color = c;
            }

            yield return null;
        }

        SceneManager.LoadScene(gameplaySceneName);
    }
}
