using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class Y2KIconShine : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("크기 탄성 효과")]
    public float hoverScale = 1.12f;
    public float clickPopScale = 1.25f;
    public float smoothSpeed = 14f;

    [Header("반짝임(Shining) 설정")]
    public Color shineColor = new Color(1.4f, 1.3f, 1.45f, 1f); // 1보다 큰 값으로 영롱하게 밝아짐
    public float shineDuration = 0.25f;

    private Image iconImage;
    private Vector3 baseScale;
    private Vector3 targetScale;
    private Color baseColor;
    private Coroutine shineRoutine;

    void Awake()
    {
        iconImage = GetComponent<Image>();
        baseScale = transform.localScale;
        targetScale = baseScale;
        baseColor = iconImage.color;
    }

    void OnEnable()
    {
        transform.localScale = baseScale;
        targetScale = baseScale;
        if (iconImage != null) iconImage.color = baseColor;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * smoothSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = baseScale * hoverScale;
        // 마우스 올릴 때 살짝 밝게 반짝
        iconImage.color = Color.Lerp(baseColor, shineColor, 0.4f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = baseScale;
        iconImage.color = baseColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (shineRoutine != null) StopCoroutine(shineRoutine);
        shineRoutine = StartCoroutine(ShineFlashEffect());
    }

    private IEnumerator ShineFlashEffect()
    {
        // 1. 클릭 순간 최대 밝기로 번쩍 + 통통 튀어오름
        transform.localScale = baseScale * clickPopScale;
        iconImage.color = shineColor;

        float elapsed = 0f;
        while (elapsed < shineDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / shineDuration;
            // 서서히 원래 밝기와 호버 크기로 복귀
            iconImage.color = Color.Lerp(shineColor, baseColor, t);
            yield return null;
        }

        iconImage.color = baseColor;
        targetScale = baseScale;
    }
}