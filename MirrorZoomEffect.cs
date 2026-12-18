using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MirrorZoomEffect : MonoBehaviour
{
    [Header("연결 (사진 Image & 버튼)")]
    public RectTransform photoRect;      // BuzzBoard_Leak 사진의 RectTransform
    public RectTransform zoomButtonRect; // "Zoom Into Right Wall Mirror" 버튼
    public Image flashOverlay;           // 선택: 사진 위 흰색 반투명 Image (없어도 동작)

    [Header("줌 설정 (오른쪽 거울 방향)")]
    public float zoomScale = 2.2f;
    public Vector2 mirrorFocusOffset = new Vector2(-210f, 10f); // 오른쪽 거울을 가운데로 당김
    public float zoomDuration = 0.45f;

    private Vector3 initialScale = Vector3.one;
    private Vector2 initialPos = Vector2.zero;
    private bool isZoomed = false;
    private Coroutine animRoutine;

    private void Awake()
    {
        if (photoRect == null) photoRect = GetComponent<RectTransform>();
        if (photoRect != null)
        {
            initialScale = photoRect.localScale;
            initialPos = photoRect.anchoredPosition;
        }
        if (flashOverlay != null)
        {
            Color c = flashOverlay.color;
            c.a = 0f;
            flashOverlay.color = c;
            flashOverlay.raycastTarget = false;
        }
    }

    // 버튼 OnClick에서 호출
    public void ZoomToMirror()
    {
        if (isZoomed || photoRect == null) return;
        isZoomed = true;

        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(PlayZoomRoutine());
    }

    // 창 닫을 때 / 리셋할 때 호출
    public void ResetZoom()
    {
        isZoomed = false;
        if (animRoutine != null) StopCoroutine(animRoutine);
        if (photoRect != null)
        {
            photoRect.localScale = initialScale;
            photoRect.anchoredPosition = initialPos;
        }
        if (flashOverlay != null)
        {
            Color c = flashOverlay.color;
            c.a = 0f;
            flashOverlay.color = c;
        }
    }

    private IEnumerator PlayZoomRoutine()
    {
        // 1. 버튼 톡 눌리는 펀치 효과
        if (zoomButtonRect != null)
        {
            Vector3 btnOrig = zoomButtonRect.localScale;
            zoomButtonRect.localScale = btnOrig * 0.92f;
            yield return new WaitForSecondsRealtime(0.07f);
            zoomButtonRect.localScale = btnOrig;
        }

        // 2. 사진 줌인 + 오른쪽 거울로 이동 + 가벼운 플래시
        float elapsed = 0f;
        Vector3 targetScale = initialScale * zoomScale;
        Vector2 targetPos = initialPos + mirrorFocusOffset;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / zoomDuration);
            float ease = 1f - Mathf.Pow(1f - t, 3f); // EaseOutCubic

            photoRect.localScale = Vector3.Lerp(initialScale, targetScale, ease);
            photoRect.anchoredPosition = Vector2.Lerp(initialPos, targetPos, ease);

            if (flashOverlay != null)
            {
                Color c = flashOverlay.color;
                // 초반에 반짝했다가 빠르게 사라짐
                c.a = Mathf.Max(0f, (1f - t * 2.5f) * 0.45f);
                flashOverlay.color = c;
            }

            yield return null;
        }

        photoRect.localScale = targetScale;
        photoRect.anchoredPosition = targetPos;
        if (flashOverlay != null)
        {
            Color c = flashOverlay.color;
            c.a = 0f;
            flashOverlay.color = c;
        }
    }
}