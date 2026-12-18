using UnityEngine;

[RequireComponent(typeof(Animator))]
public class LeoLookAt : MonoBehaviour
{
    [Header("기본 바라볼 대상")]
    public Transform playerHead; // 평소 대상 (플레이어 또는 Main Camera)
    public Transform evanHead;   // Evan의 머리(또는 Evan 오브젝트)

    [Header("감지 거리 및 속도")]
    public float lookDistance = 4f;
    public float turnSpeed = 4f;
    public float lookHeightOffset = 1.0f; // 눈높이 보정 (발밑 대신 얼굴 보게)

    [Header("회전 비중 (0 ~ 1)")]
    [Range(0f, 1f)] public float bodyWeight = 0f;
    [Range(0f, 1f)] public float headWeight = 0.8f;
    [Range(0f, 1f)] public float eyesWeight = 1.0f;

    private Animator animator;
    private Transform currentTarget; // 실제로 지금 바라보는 대상
    private bool forceLook = false;  // Evan과 대화 중일 때는 거리 상관없이 고정
    private float currentWeight = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentTarget = playerHead;
    }

    void Update()
    {
        if (currentTarget == null) return;

        float distance = Vector3.Distance(transform.position, currentTarget.position);
        float targetWeight = (forceLook || distance <= lookDistance) ? 1f : 0f;

        currentWeight = Mathf.Lerp(currentWeight, targetWeight, Time.deltaTime * turnSpeed);
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || currentTarget == null) return;

        animator.SetLookAtWeight(currentWeight, bodyWeight, headWeight, eyesWeight, 0.5f);
        animator.SetLookAtPosition(currentTarget.position + Vector3.up * lookHeightOffset);
    }

    // 대화 상태 전환
    public void SetTalking(bool talking)
    {
        if (animator != null)
            animator.SetBool("isTalking", talking);
    }

    // Evan을 바라보며 대화 시작할 때 호출
    public void LookAtEvan()
    {
        currentTarget = evanHead;
        forceLook = true;
    }

    // 다시 플레이어 감지 모드로 돌아올 때 호출
    public void LookAtPlayer()
    {
        currentTarget = playerHead;
        forceLook = false;
    }
}