using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class MonitorScreenGlow : MonoBehaviour
{
    [Header("1. 화면 선명도 유지 (Bloom 하얗게 날아감 방지)")]
    [Range(0.75f, 0.98f)]
    public float screenBrightness = 0.93f; // 1.0 미만 유지 -> 그림이 절대 안 날아감
    [Range(0f, 0.05f)]
    public float pulseAmount = 0.025f;
    public float pulseSpeed = 2.0f;

    [Header("2. 깨끗한 흰색 모니터 불빛")]
    public Color glowLightColor = new Color(0.95f, 0.97f, 1.0f); // 깔끔한 모니터 백색광
    [Range(0f, 3.0f)]
    public float frontLightIntensity = 1.1f; // 책상·키보드에 비치는 흰빛 세기
    public float lightRange = 1.8f;

    private Material screenMat;
    private Light frontLight;
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        screenMat = GetComponent<Renderer>().material;

        // 혹시 이전에 생성된 후광(Halo) 라이트가 남아있다면 제거
        Transform oldHalo = transform.Find("MonitorHaloGlowLight");
        if (oldHalo != null) Destroy(oldHalo.gameObject);

        // 모니터 앞면(키보드 쪽)으로만 비치는 흰색 광원 설정
        Transform existing = transform.Find("MonitorFrontGlowLight");
        GameObject obj = existing != null ? existing.gameObject : new GameObject("MonitorFrontGlowLight");
        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = new Vector3(0f, -0.05f, -0.22f);

        frontLight = obj.GetComponent<Light>();
        if (frontLight == null) frontLight = obj.AddComponent<Light>();

        frontLight.type = LightType.Spot; // 360도 후광 방지! 앞쪽으로만 빛 발사
        frontLight.spotAngle = 110f;      // 책상과 키보드를 넓고 부드럽게 비추는 각도
        frontLight.innerSpotAngle = 40f;
        frontLight.color = glowLightColor;
        frontLight.intensity = frontLightIntensity;
        frontLight.range = lightRange;
        frontLight.shadows = LightShadows.None;
    }

    void Update()
    {
        if (screenMat == null) return;

        float wave = Mathf.Sin(Time.time * pulseSpeed);
        // 최대 밝기를 0.97 이하로 제한해 하얀 안개(Bloom) 원천 차단
        float b = Mathf.Clamp(screenBrightness + (wave * pulseAmount), 0.7f, 0.97f);

        screenMat.SetColor(BaseColorID, new Color(b, b, b, 1f));

        if (frontLight != null)
        {
            frontLight.color = glowLightColor;
            frontLight.intensity = frontLightIntensity + (wave * 0.1f);
            frontLight.range = lightRange;
        }
    }
}