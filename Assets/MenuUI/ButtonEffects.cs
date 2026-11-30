using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Button Effects")]
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float clickScale = 0.94f;
    [SerializeField] private float hoverOffsetX = -12f;
    [SerializeField] private float speed = 15f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    private Vector3 targetScale = Vector3.one;
    private Vector2 originalPos;
    private Vector2 targetPos;
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPos = rectTransform.anchoredPosition;
        targetPos = originalPos;
    }

    void OnEnable()
    {
        targetScale = Vector3.one;
        targetPos = originalPos;
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
            rectTransform.anchoredPosition = originalPos;
        }
    }

    void Update()
    {
        rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, targetScale, Time.unscaledDeltaTime * speed);
        rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPos, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
        targetPos = originalPos + new Vector2(hoverOffsetX, 0f);
        PlaySound(hoverSound);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        targetPos = originalPos;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = Vector3.one * clickScale;
        PlaySound(clickSound);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.pitch = 0.85f;
            audioSource.PlayOneShot(clip);
        }
    }
}