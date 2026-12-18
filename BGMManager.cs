using System.Collections;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("공간별 배경음악")]
    public AudioClip bedroomBGM;  // cutie_pie 넣기
    public AudioClip schoolBGM;   // elevator music 넣기
    public AudioClip hallwayBGM;  // 비워두면 복도에서는 조용해짐

    [Header("볼륨 & 전환 설정")]
    [Range(0f, 1f)]
    public float targetVolume = 0.3f;
    public float fadeDuration = 1.0f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void Start()
    {
        // 게임 시작은 베드룸 음악(cutie_pie)으로
        if (bedroomBGM != null)
        {
            audioSource.clip = bedroomBGM;
            audioSource.volume = targetVolume;
            audioSource.Play();
        }
    }

    public void PlayBedroomBGM() => ChangeBGM(bedroomBGM);
    public void PlaySchoolBGM()  => ChangeBGM(schoolBGM);
    public void PlayHallwayBGM() => ChangeBGM(hallwayBGM); // 비워두면 페이드아웃 정지
    public void StopBGM()        => ChangeBGM(null);

    public void ChangeBGM(AudioClip newClip)
    {
        // 이미 같은 곡이 재생 중이면 그대로 이어서 재생 (끊김 방지)
        if (newClip != null && audioSource.clip == newClip && audioSource.isPlaying)
            return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeSwitch(newClip));
    }

    private IEnumerator FadeSwitch(AudioClip newClip)
    {
        float halfDur = Mathf.Max(0.05f, fadeDuration * 0.5f);
        float startVol = audioSource.volume;

        // 1. 기존 곡 서서히 줄이기
        if (audioSource.isPlaying && startVol > 0f)
        {
            for (float t = 0f; t < halfDur; t += Time.unscaledDeltaTime)
            {
                audioSource.volume = Mathf.Lerp(startVol, 0f, t / halfDur);
                yield return null;
            }
        }

        audioSource.volume = 0f;

        // 새 곡이 없으면(복도 등) 정지하고 종료
        if (newClip == null)
        {
            audioSource.Stop();
            audioSource.clip = null;
            yield break;
        }

        // 2. 곡 교체 후 재생
        audioSource.clip = newClip;
        audioSource.Play();

        // 3. 새 곡 서서히 키우기
        for (float t = 0f; t < halfDur; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, targetVolume, t / halfDur);
            yield return null;
        }

        audioSource.volume = targetVolume;
    }
}