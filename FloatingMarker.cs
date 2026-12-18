using UnityEngine;

public class FloatingMarker : MonoBehaviour
{
    [Header("아이콘 & 대상 연결")]
    public Sprite iconSprite;         // Magnifying-Glass.png (Sprite로 변경 후 연결)
    public Transform player;          // Sera 오브젝트
    public Vector3 offset = new Vector3(0f, 1.4f, 0f); // 사물함 위 띄울 높이

    [Header("움직임 & 크기")]
    public float baseScale = 0.6f;
    public float nearScale = 0.85f;
    public float detectDistance = 2.5f;
    public float bobHeight = 0.12f;
    public float bobSpeed = 2.5f;

    [Header("사물함 해금 시 숨기기")]
    public bool hideWhenLockerUnlocked = true;

    private GameObject markerGo;
    private SpriteRenderer sr;

    void Start()
    {
        if (iconSprite == null) return;

        markerGo = new GameObject("ClueMarkerIcon");
        markerGo.transform.SetParent(transform, false);
        markerGo.transform.localPosition = offset;
        markerGo.transform.localScale = Vector3.one * baseScale;

        sr = markerGo.AddComponent<SpriteRenderer>();
        sr.sprite = iconSprite;
        sr.sortingOrder = 20;
    }

    void Update()
    {
        if (markerGo == null) return;

        // 사물함이 열리면 아이콘 숨기기
        if (hideWhenLockerUnlocked && ClueManager.Instance != null && ClueManager.Instance.hasUnlockedLocker)
        {
            markerGo.SetActive(false);
            return;
        }

        // 1. 위아래로 둥둥 떠 있는 효과
        float newY = offset.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        markerGo.transform.localPosition = new Vector3(offset.x, newY, offset.z);

        // 2. 항상 메인 카메라를 바라보게 (빌보드)
        if (Camera.main != null)
            markerGo.transform.rotation = Camera.main.transform.rotation;

        // 3. Sera가 가까이 오면 살짝 커지게
        float targetScale = baseScale;
        if (player != null)
        {
            float dist = Vector3.Distance(player.position, transform.position);
            if (dist <= detectDistance)
                targetScale = nearScale;
        }
        float cur = markerGo.transform.localScale.x;
        float next = Mathf.Lerp(cur, targetScale, Time.deltaTime * 8f);
        markerGo.transform.localScale = Vector3.one * next;
    }
}