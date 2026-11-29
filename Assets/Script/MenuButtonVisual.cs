using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Efek hover responsif untuk tombol Main Menu (membesar halus + sorotan border emas).
/// </summary>
public class MenuButtonVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float transitionSpeed = 12f;
    [SerializeField] private Color normalBgColor = new Color(0.11f, 0.14f, 0.19f, 0.92f);
    [SerializeField] private Color hoverBgColor = new Color(0.19f, 0.27f, 0.22f, 0.98f);

    private Image bgImage;
    private bool isHovered;
    private Vector3 baseScale;

    void Awake()
    {
        bgImage = GetComponent<Image>();
        baseScale = transform.localScale;
        if (bgImage != null) bgImage.color = normalBgColor;
    }

    void OnDisable()
    {
        isHovered = false;
        transform.localScale = baseScale;
        if (bgImage != null) bgImage.color = normalBgColor;
    }

    void Update()
    {
        Vector3 targetScale = isHovered ? baseScale * hoverScale : baseScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * transitionSpeed);

        if (bgImage != null)
        {
            Color targetColor = isHovered ? hoverBgColor : normalBgColor;
            bgImage.color = Color.Lerp(bgImage.color, targetColor, Time.unscaledDeltaTime * transitionSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }
}
