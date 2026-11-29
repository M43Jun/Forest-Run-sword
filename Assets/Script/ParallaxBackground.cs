using UnityEngine;

/// <summary>
/// Attach script ini ke setiap GameObject layer background.
/// Script ini akan menggerakkan layer mengikuti kamera dengan kecepatan berbeda-beda
/// untuk menciptakan efek parallax, serta melakukan tiling otomatis agar background
/// tidak pernah habis.
/// </summary>
public class ParallaxBackground : MonoBehaviour
{
    [Header("Parallax Settings")]
    [Tooltip("Semakin kecil nilainya (mendekati 0), semakin lambat bergerak (terlihat jauh). " +
             "Semakin besar (mendekati 1), semakin cepat (terlihat dekat).")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffect = 0.5f;

    [Header("Tiling / Looping")]
    [Tooltip("Aktifkan agar background di-loop secara horizontal (infinite scrolling).")]
    [SerializeField] private bool infiniteHorizontal = true;

    [Tooltip("Aktifkan agar background di-loop secara vertikal.")]
    [SerializeField] private bool infiniteVertical = false;

    private Transform cam;
    private Vector3 lastCamPos;
    private float textureUnitSizeX;
    private float textureUnitSizeY;

    void Start()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;

        // Hitung ukuran sprite dalam unit dunia untuk keperluan tiling
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Sprite sprite = sr.sprite;
            textureUnitSizeX = sprite.texture.width / sprite.pixelsPerUnit * transform.localScale.x;
            textureUnitSizeY = sprite.texture.height / sprite.pixelsPerUnit * transform.localScale.y;
        }
    }

    void LateUpdate()
    {
        // Hitung seberapa jauh kamera bergerak sejak frame terakhir
        Vector3 deltaMovement = cam.position - lastCamPos;

        // Gerakkan layer dengan kecepatan proporsional terhadap parallaxEffect
        transform.position += new Vector3(
            deltaMovement.x * parallaxEffect,
            deltaMovement.y * parallaxEffect,
            0f
        );

        lastCamPos = cam.position;

        // --- Infinite Tiling ---
        if (infiniteHorizontal)
        {
            if (Mathf.Abs(cam.position.x - transform.position.x) >= textureUnitSizeX)
            {
                float offsetX = (cam.position.x - transform.position.x) % textureUnitSizeX;
                transform.position = new Vector3(
                    cam.position.x + offsetX,
                    transform.position.y,
                    transform.position.z
                );
            }
        }

        if (infiniteVertical)
        {
            if (Mathf.Abs(cam.position.y - transform.position.y) >= textureUnitSizeY)
            {
                float offsetY = (cam.position.y - transform.position.y) % textureUnitSizeY;
                transform.position = new Vector3(
                    transform.position.x,
                    cam.position.y + offsetY,
                    transform.position.z
                );
            }
        }
    }
}

