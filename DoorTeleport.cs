using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DoorTeleport : MonoBehaviour
{
    public enum BGMZone
    {
        KeepCurrent, // 지금 나오는 노래 그대로 유지
        Bedroom,     // 베드룸 (cutie_pie)
        School,      // 학교 공간 (elevator music)
        Hallway,     // 복도 (elevator music)
        Stop         // 음악 끄기
    }

    [Header("이동할 목표 위치 (빈 오브젝트)")]
    public Transform destinationPoint;

    [Header("도착 공간의 배경음악 선택")]
    public BGMZone targetBGM = BGMZone.KeepCurrent;

    [Header("페이드 효과용 검은 이미지 (선택)")]
    public Image fadePanel;
    public float fadeDuration = 0.35f; // 페이드 속도 (0.35초면 딱 샥- 느낌)

    [Header("시간 전환 (핑크룸 → 복도 문에만 체크)")]
    public bool advanceToMonday = false;

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        // 1. 무언가 큐브에 닿았는지 무조건 콘솔에 출력
        Debug.Log("큐브에 닿음! 이름: " + other.name + " / 태그: " + other.tag);

        // 플레이어 태그가 붙은 오브젝트가 문 앞 구역에 닿았을 때 실행
        if (other.CompareTag("Player") && !isTeleporting)
        {
            if (destinationPoint == null)
            {
                Debug.LogError("오류: Destination Point가 비어있습니다! School_Spawn을 넣어주세요.");
                return;
            }

            Debug.Log("Player 태그 확인 완료! 순간이동 시작!");
            StartCoroutine(TeleportRoutine(other.transform));
        }
    }

    private IEnumerator TeleportRoutine(Transform player)
    {
        isTeleporting = true;

        // 1. 화면 어두워지기 (Fade Out)
        if (fadePanel != null)
            yield return StartCoroutine(Fade(0f, 1f));

        // 2. CharacterController가 있다면 잠시 끄고 위치 이동 (충돌 꼬임 방지)
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Rigidbody가 있다면 잔여 속도 초기화 및 회전 잠금
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 위치 이동 및 X, Z 기울기 없이 Y축(바라보는 방향)만 반듯하게 적용
        player.position = destinationPoint.position;
        player.rotation = Quaternion.Euler(0f, destinationPoint.eulerAngles.y, 0f);

        if (cc != null) cc.enabled = true;

        // 3. 도착 공간에 맞게 배경음악 전환
        SwitchBGM();
        
        Debug.Log($"[ClockCheck] advanceToMonday={advanceToMonday} | GameClockUI={(GameClockUI.Instance != null ? "OK" : "NULL")}");
        // 4. 핑크룸 → 복도 첫 이동 시 한 번만 월요일 아침으로 전환
        if (advanceToMonday && GameClockUI.Instance != null)
        {
            GameClockUI.Instance.GoToNextDayMonday();
            advanceToMonday = false;
            Debug.Log("[DoorTeleport] 날짜 전환 완료: MON • APR 3, 2006 • 08:15 AM");
        }

        // 5. 화면 다시 밝아지기 (Fade In)
        if (fadePanel != null)
            yield return StartCoroutine(Fade(1f, 0f));

        isTeleporting = false;
    }

    private void SwitchBGM()
    {
        if (BGMManager.Instance == null)
        {
            Debug.LogWarning("BGMManager를 찾을 수 없어요! 씬에 BGMManager가 있는지 확인해주세요.");
            return;
        }

        switch (targetBGM)
        {
            case BGMZone.Bedroom:
                BGMManager.Instance.PlayBedroomBGM();
                break;
            case BGMZone.School:
                BGMManager.Instance.PlaySchoolBGM();
                break;
            case BGMZone.Hallway:
                BGMManager.Instance.PlayHallwayBGM();
                break;
            case BGMZone.Stop:
                BGMManager.Instance.StopBGM();
                break;
            case BGMZone.KeepCurrent:
            default:
                break;
        }
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float timer = 0f;
        Color c = fadePanel.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        c.a = endAlpha;
        fadePanel.color = c;
    }
}