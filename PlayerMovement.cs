using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3.0f;
    public float turnSpeed = 10.0f;
    public float gravity = -9.81f; // 중력 추가
    
    // 컴퓨터 UI나 대화창이 열리면 false로 바꿔서 이동을 잠그는 스위치
    public bool canMove = true;

    [Header("UI 충돌 방지")]
    [Tooltip("Inspector에서 StarGlamOS_Canvas를 연결하세요")]
    public GameObject starGlamOSCanvas;

    private Animator anim;
    private CharacterController controller;
    private float verticalVelocity = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 바닥에 닿아 있으면 아래로 누르는 힘 유지, 공중에 떠 있으면 중력으로 내려앉음
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // UI나 대화가 열려있거나, OS 캔버스/채팅 입력창을 조작 중이면 제자리에서 Idle 자세 유지
        if (!canMove || IsStarGlamOSOpen() || IsTypingInInputField())
        {
            anim.SetBool("isWalking", false);
            controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
            return;
        }

        float h = Input.GetAxisRaw("Horizontal"); // A, D 또는 좌우 화살표
        float v = Input.GetAxisRaw("Vertical");   // W, S 또는 상하 화살표

        // 현재 메인 카메라가 바라보는 화면 기준으로 앞/오른쪽 방향 계산
        Vector3 moveDir = Vector3.zero;
        if (Camera.main != null)
        {
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            moveDir = (camForward * v + camRight * h).normalized;
        }
        else
        {
            moveDir = new Vector3(h, 0f, v).normalized;
        }

        if (moveDir.magnitude >= 0.1f)
        {
            // 이동 방향으로 부드럽게 회전
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            // 걷기 애니메이션 켜기
            anim.SetBool("isWalking", true);
        }
        else
        {
            // 멈추면 대기(Idle) 애니메이션으로 복귀
            anim.SetBool("isWalking", false);
        }

        // 수평 이동 + 수직 중력을 매 프레임 항상 함께 적용
        Vector3 finalMove = (moveDir * moveSpeed) + new Vector3(0f, verticalVelocity, 0f);
        controller.Move(finalMove * Time.deltaTime);
    }

    private bool IsStarGlamOSOpen()
    {
        return starGlamOSCanvas != null && starGlamOSCanvas.activeInHierarchy;
    }

    private bool IsTypingInInputField()
    {
        if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
            return false;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        return selected.GetComponent<InputField>() != null ||
               selected.GetComponent<TMP_InputField>() != null;
    }
}