using UnityEngine;

/// <summary>
/// Animator ringan untuk memainkan urutan sprite (misal Torch & Finish Portal).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 8f;

    private SpriteRenderer sr;
    private float timer;
    private int currentFrame;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0 && sr != null)
        {
            currentFrame = Random.Range(0, frames.Length);
            sr.sprite = frames[currentFrame];
        }
    }

    void Update()
    {
        if (frames == null || frames.Length <= 1 || sr == null || framesPerSecond <= 0f) return;

        timer += Time.deltaTime;
        float frameDuration = 1f / framesPerSecond;
        if (timer >= frameDuration)
        {
            timer -= frameDuration;
            currentFrame = (currentFrame + 1) % frames.Length;
            sr.sprite = frames[currentFrame];
        }
    }
}
