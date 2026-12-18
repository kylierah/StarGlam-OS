using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DesktopIconAutoAlign : MonoBehaviour
{
    [Header("바탕화면 아이콘 4개 (위에서 아래 순서대로 드래그)")]
    public List<RectTransform> icons = new List<RectTransform>();

    [Header("정렬 위치 설정")]
    public float leftPadding = 140f;      // 왼쪽 끝에서 안쪽으로 들어오는 거리
    public float topStartOffset = -150f;  // 맨 위 아이콘의 시작 Y 위치
    public float verticalSpacing = 165f;  // 아이콘 중심 간 세로 간격

    [Header("아이콘 기준 크기")]
    public float baseIconSize = 115f;

    void Start()
    {
        ArrangeAndBalanceIcons(true);
    }

    void OnValidate()
    {
        if (icons != null && icons.Count > 0)
            ArrangeAndBalanceIcons(false);
    }

    public void ArrangeAndBalanceIcons(bool attachShine = true)
    {
        for (int i = 0; i < icons.Count; i++)
        {
            RectTransform rt = icons[i];
            if (rt == null) continue;

            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);

            float posY = topStartOffset - (i * verticalSpacing);
            rt.anchoredPosition = new Vector2(leftPadding, posY);

            Image img = rt.GetComponent<Image>();
            float adjustedSize = baseIconSize;

            if (img != null && img.sprite != null)
            {
                img.preserveAspect = true;
                float w = img.sprite.rect.width;
                float h = img.sprite.rect.height;
                float aspect = w / h;

                if (aspect > 1.15f)
                    adjustedSize = baseIconSize * 1.25f;
                else if (aspect < 0.85f)
                    adjustedSize = baseIconSize * 0.92f;
            }

            rt.sizeDelta = new Vector2(adjustedSize, adjustedSize);

            if (attachShine && Application.isPlaying && rt.GetComponent<Y2KIconShineItem>() == null)
            {
                rt.gameObject.AddComponent<Y2KIconShineItem>();
            }
        }
    }
}

public class Y2KIconShineItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Image img;
    private RectTransform rectTransform;
    private Vector3 baseScale;
    private Vector3 targetScale;

    private static Sprite ringSprite;
    private static Sprite sparkleSprite;

    void Awake()
    {
        img = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        baseScale = transform.localScale;
        targetScale = baseScale;

        // 코드로 고해상도 링 & 4각 별(✦) 스프라이트 자동 생성
        if (ringSprite == null) ringSprite = CreateRingSprite(128);
        if (sparkleSprite == null) sparkleSprite = CreateSparkleSprite(64);
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 15f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = baseScale * 1.12f;
        // 마우스 올리면 주변에 작은 반짝이 2개 살짝 띄움
        SpawnSparkles(2, 45f, 0.35f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = baseScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        StartCoroutine(ClickVFXSequence());
    }

    private IEnumerator ClickVFXSequence()
    {
        // 1. 쫀득하게 눌렸다가 튕겨오르는 바운스
        transform.localScale = baseScale * 0.88f;
        yield return new WaitForSecondsRealtime(0.05f);
        transform.localScale = baseScale * 1.25f;

        // 2. 아이콘 모양 그대로 하얗게 번쩍이는 플래시 + 바깥으로 퍼지는 핑크 링 + ✦ 별 파티클 6개 발사
        StartCoroutine(SpawnWhiteFlashOverlay());
        StartCoroutine(SpawnShockwaveRing());
        SpawnSparkles(6, 85f, 0.45f);

        yield return new WaitForSecondsRealtime(0.12f);
        targetScale = baseScale * 1.08f;
    }

    // 아이콘 모양 그대로 하얀 빛이 번쩍였다 사라지는 효과
    private IEnumerator SpawnWhiteFlashOverlay()
    {
        if (img == null || img.sprite == null) yield break;

        GameObject flashObj = new GameObject("ClickFlash");
        flashObj.transform.SetParent(transform, false);
        RectTransform rt = flashObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.sprite = img.sprite;
        flashImg.preserveAspect = true;
        flashImg.raycastTarget = false;
        // Additive에 가까운 밝은 핑크화이트 틴트
        flashImg.color = new Color(1f, 0.85f, 0.98f, 0.85f);

        float duration = 0.25f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / duration;
            flashImg.color = new Color(1f, 0.85f, 0.98f, Mathf.Lerp(0.85f, 0f, p));
            yield return null;
        }
        Destroy(flashObj);
    }

    // 아이콘 주위로 둥근 핑크빛 파동 링이 퍼지는 VFX
    private IEnumerator SpawnShockwaveRing()
    {
        GameObject ringObj = new GameObject("ClickRingVFX");
        ringObj.transform.SetParent(transform, false);
        ringObj.transform.SetAsFirstSibling(); // 아이콘 뒤쪽에서 퍼지도록 배치

        RectTransform rt = ringObj.AddComponent<RectTransform>();
        rt.anchoredPosition = Vector2.zero;
        float startSize = rectTransform.sizeDelta.x * 0.7f;
        float endSize = rectTransform.sizeDelta.x * 1.85f;
        rt.sizeDelta = new Vector2(startSize, startSize);

        Image ringImg = ringObj.AddComponent<Image>();
        ringImg.sprite = ringSprite;
        ringImg.raycastTarget = false;
        Color ringColor = new Color(1f, 0.45f, 0.85f, 0.95f); // Y2K 핫핑크-화이트
        ringImg.color = ringColor;

        float duration = 0.38f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = 1f - Mathf.Pow(1f - (t / duration), 3f); // 빠르게 퍼지다 부드럽게 감속
            float curSize = Mathf.Lerp(startSize, endSize, p);
            rt.sizeDelta = new Vector2(curSize, curSize);
            ringImg.color = new Color(ringColor.r, ringColor.g, ringColor.b, Mathf.Lerp(0.95f, 0f, t / duration));
            yield return null;
        }
        Destroy(ringObj);
    }

    // ✦ 모양 반짝이 별 파티클 여러 개 발사
    private void SpawnSparkles(int count, float radius, float duration)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i + Random.Range(-25f, 25f);
            float dist = Random.Range(radius * 0.65f, radius * 1.15f);
            StartCoroutine(AnimateSingleSparkle(angle * Mathf.Deg2Rad, dist, duration));
        }
    }

    private IEnumerator AnimateSingleSparkle(float rad, float distance, float duration)
    {
        GameObject starObj = new GameObject("SparkleVFX");
        starObj.transform.SetParent(transform, false);

        RectTransform rt = starObj.AddComponent<RectTransform>();
        Vector2 startPos = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * 18f;
        Vector2 endPos = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * distance;
        rt.anchoredPosition = startPos;

        float starSize = Random.Range(22f, 34f);
        rt.sizeDelta = new Vector2(starSize, starSize);

        Image starImg = starObj.AddComponent<Image>();
        starImg.sprite = sparkleSprite;
        starImg.raycastTarget = false;
        // 흰색과 연핑크 별이 섞여서 나오도록 설정
        Color c = (Random.value > 0.4f) ? Color.white : new Color(1f, 0.6f, 0.9f, 1f);
        starImg.color = c;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = t / duration;
            float ease = 1f - Mathf.Pow(1f - p, 2f);

            rt.anchoredPosition = Vector2.Lerp(startPos, endPos, ease);
            rt.localRotation = Quaternion.Euler(0f, 0f, p * 120f);
            float scaleCurve = Mathf.Sin(p * Mathf.PI); // 작게 시작해 커졌다가 사라짐
            rt.localScale = Vector3.one * (scaleCurve * 1.2f);
            starImg.color = new Color(c.r, c.g, c.b, 1f - p);
            yield return null;
        }
        Destroy(starObj);
    }

    // 코드로 동그란 발광 링 텍스처 생성
    private static Sprite CreateRingSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;
        float outerR = size * 0.46f;
        float innerR = size * 0.36f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha = 0f;
                if (d >= innerR && d <= outerR)
                {
                    float mid = (innerR + outerR) * 0.5f;
                    float halfThick = (outerR - innerR) * 0.5f;
                    alpha = 1f - Mathf.Clamp01(Mathf.Abs(d - mid) / halfThick);
                    alpha = Mathf.Pow(alpha, 1.5f);
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    // 코드로 Y2K 십자 별(✦) 텍스처 생성
    private static Sprite CreateSparkleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - c) / c;
                float dy = Mathf.Abs(y - c) / c;
                // 십자 별 모양 수식
                float star = Mathf.Clamp01(1f - (Mathf.Pow(dx, 0.45f) + Mathf.Pow(dy, 0.45f)));
                float glow = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / (c * 0.7f));
                float alpha = Mathf.Clamp01(star * 1.4f + glow * 0.35f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}