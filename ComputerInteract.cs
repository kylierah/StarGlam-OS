using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ComputerInteract : MonoBehaviour
{
    [Header("연결 필수")]
    public RoomCameraFollow cameraFollow;
    public Transform monitorFocusPoint;
    public GameObject pinkOSCanvas;
    public Transform player;

    [Header("상호작용 및 전환 시간 설정")]
    public float interactDistance = 3.0f;
    [Tooltip("모니터 클릭 후 OS 화면이 열리기 시작할 때까지의 대기 시간(초)")]
    public float uiOpenDelay = 1.1f;
    [Tooltip("OS 화면이 스르륵 나타나는 페이드인 시간(초)")]
    public float uiFadeDuration = 0.35f;

    private bool isUsingComputer = false;
    private CanvasGroup osCanvasGroup;
    private Coroutine transitionRoutine;

    void Start()
    {
        if (pinkOSCanvas != null)
        {
            // 부드러운 페이드인 전환을 위해 CanvasGroup 자동 확보
            osCanvasGroup = pinkOSCanvas.GetComponent<CanvasGroup>();
            if (osCanvasGroup == null)
                osCanvasGroup = pinkOSCanvas.AddComponent<CanvasGroup>();

            osCanvasGroup.alpha = 0f;
            pinkOSCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (player == null || cameraFollow == null) return;

        // 1. 컴퓨터 화면 사용 중일 때 ESC 키로 복귀
        if (isUsingComputer)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ExitComputer();
            }
            return;
        }

        // 2. 책상 근처에서 E 키로 진입
        float dist = Vector3.Distance(player.position, transform.position);
        if (dist <= interactDistance && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            EnterComputer();
            return;
        }

        // 3. Unity 6 신형 Input System 마우스 클릭(Raycast) 감지
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
                if (Physics.Raycast(ray, out RaycastHit hit, 100f))
                {
                    // 클릭한 오브젝트가 이 모니터이거나 자식 오브젝트면 실행
                    if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    {
                        EnterComputer();
                    }
                }
            }
        }
    }

    public void EnterComputer()
    {
        if (isUsingComputer) return;

        isUsingComputer = true;
        cameraFollow.FocusOn(monitorFocusPoint);

        if (transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(ShowOSRoutine());
    }

    private IEnumerator ShowOSRoutine()
    {
        // 카메라가 모니터 앞으로 줌인한 뒤 설정한 초만큼 여유 있게 대기
        yield return new WaitForSeconds(uiOpenDelay);

        if (!isUsingComputer || pinkOSCanvas == null) yield break;

        pinkOSCanvas.SetActive(true);

        if (osCanvasGroup != null)
        {
            osCanvasGroup.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < uiFadeDuration)
            {
                elapsed += Time.deltaTime;
                osCanvasGroup.alpha = Mathf.Clamp01(elapsed / uiFadeDuration);
                yield return null;
            }
            osCanvasGroup.alpha = 1f;
        }
    }

    public void ExitComputer()
    {
        isUsingComputer = false;

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
        }

        if (osCanvasGroup != null)
            osCanvasGroup.alpha = 0f;

        if (pinkOSCanvas != null)
            pinkOSCanvas.SetActive(false);

        cameraFollow.ResetFocus();
    }
}