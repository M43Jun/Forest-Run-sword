using UnityEngine;

/// <summary>
/// Memberikan efek parallax 2.5D halus berdasarkan posisi mouse + gerakan bernapas lembut.
/// </summary>
public class MenuParallaxLayer : MonoBehaviour
{
    [Tooltip("Semakin besar nilainya, semakin dekat layer dengan kamera (0 = langit jauh, 0.8 = depan).")]
    [SerializeField] private float parallaxStrength = 0.25f;
    [SerializeField] private float smoothSpeed = 4f;
    [SerializeField] private float swayAmplitude = 0.08f;
    [SerializeField] private float swaySpeed = 0.6f;

    private Vector3 basePosition;

    void Start()
    {
        basePosition = transform.position;
    }

    void Update()
    {
        Vector2 mouseNorm = Vector2.zero;
        if (Screen.width > 0 && Screen.height > 0)
        {
            mouseNorm.x = Mathf.Clamp((Input.mousePosition.x / Screen.width) * 2f - 1f, -1f, 1f);
            mouseNorm.y = Mathf.Clamp((Input.mousePosition.y / Screen.height) * 2f - 1f, -1f, 1f);
        }

        float swayX = Mathf.Sin(Time.unscaledTime * swaySpeed) * swayAmplitude * parallaxStrength;
        Vector3 target = basePosition + new Vector3(
            -mouseNorm.x * parallaxStrength + swayX,
            -mouseNorm.y * parallaxStrength * 0.35f,
            0f
        );

        transform.position = Vector3.Lerp(transform.position, target, Time.unscaledDeltaTime * smoothSpeed);
    }
}
