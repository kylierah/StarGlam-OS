using UnityEngine;

public class RoomCameraFollow : MonoBehaviour
{
    public enum CameraViewMode
    {
        QuestExplore, // 1. 걸어서 퀘스트할 때: 쭉 빠지는 3인칭 뷰
        SeraPOV       // 2. 세라 입장에서 보는 뷰: 어깨너머/1인칭 시점
    }

    [Header("따라갈 대상 (주인공 캐릭터)")]
    public Transform target;

    [Header("현재 카메라 시점 모드 (V키로 전환 가능)")]
    public CameraViewMode currentMode = CameraViewMode.QuestExplore;
    public KeyCode toggleViewKey = KeyCode.V; // 세라 시점 <-> 퀘스트 뷰 전환 키

    [Header("기본 추적 속도 & 퀘스트 뷰(쭉 빠진 시점) 설정")]
    public float smoothSpeed = 6.0f;
    [Range(0.5f, 1.8f)]
    public float defaultZoomRatio = 1.0f; // 1.0이면 기본 거리, 1.25면 25% 더 쭉 빠진 퀘스트 뷰!

    [Header("세라 입장 뷰(SeraPOV) 오프셋 (캐릭터 기준 로컬 위치)")]
    public Vector3 seraLocalOffset = new Vector3(0.25f, 1.35f, -0.65f); // 살짝 어깨너머 시점 (완전 1인칭은 (0, 1.35f, 0.15f))
    public float seraLookAheadDistance = 4.0f;

    [Header("카메라 이동 제한 범위 (침실용)")]
    public bool useBounds = true;
    public Vector2 minXAndZ = new Vector2(-4f, -4f);
    public Vector2 maxXAndZ = new Vector2(4f, 4f);

    [Header("인터랙션 & 친구 대화 포커스(클로즈업) 상태")]
    public bool isFocused = false;
    private Transform focusPoint;

    private Vector3 baseOffset;
    private Quaternion defaultRotation;

    void Start()
    {
        if (target != null)
        {
            baseOffset = transform.position - target.position;
            defaultRotation = transform.rotation;
        }
    }

    void Update()
    {
        // 대화나 PC 포커스 중이 아닐 때 V키로 [세라 입장 뷰 <-> 퀘스트 쭉 빠진 뷰] 전환
        if (!isFocused && Input.GetKeyDown(toggleViewKey))
        {
            currentMode = (currentMode == CameraViewMode.QuestExplore)
                ? CameraViewMode.SeraPOV
                : CameraViewMode.QuestExplore;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. 친구(NPC) 대화 또는 PC/침대 클릭으로 줌인 포커스 중일 때
        if (isFocused && focusPoint != null)
        {
            transform.position = Vector3.Lerp(transform.position, focusPoint.position, smoothSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, focusPoint.rotation, smoothSpeed * Time.deltaTime);
            return;
        }

        // 2. 세라 입장에서 보는 뷰 (어깨너머 / 1인칭 시점)
        if (currentMode == CameraViewMode.SeraPOV)
        {
            Vector3 povPosition = target.TransformPoint(seraLocalOffset);
            Vector3 lookTarget = target.position + Vector3.up * 1.25f + target.forward * seraLookAheadDistance;
            Quaternion povRotation = Quaternion.LookRotation(lookTarget - povPosition);

            transform.position = Vector3.Lerp(transform.position, povPosition, smoothSpeed * 1.5f * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, povRotation, smoothSpeed * 1.5f * Time.deltaTime);
            return;
        }

        // 3. 평소 걸어서 퀘스트할 때: 쭉 빠지는 3인칭 시점
        Vector3 zoomedOffset = baseOffset * defaultZoomRatio;
        Vector3 desiredPosition = target.position + zoomedOffset;

        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minXAndZ.x, maxXAndZ.x);
            desiredPosition.z = Mathf.Clamp(desiredPosition.z, minXAndZ.y, maxXAndZ.y);
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, defaultRotation, smoothSpeed * Time.deltaTime);
    }

    // 텔레포트(침실 -> 학교 등) 직후 새로운 구역의 카메라 각도와 거리를 등록하는 함수
    public void SetZoneCameraView(Vector3 newWorldOffset, Quaternion newWorldRotation, bool enableBounds, float zoomRatio = 1.15f)
    {
        baseOffset = newWorldOffset;
        defaultRotation = newWorldRotation;
        useBounds = enableBounds;
        defaultZoomRatio = zoomRatio;
        currentMode = CameraViewMode.QuestExplore;
    }

    // 외부(PC, 침대, 친구 NPC 스크립트)에서 호출할 줌인 함수
    public void FocusOn(Transform targetViewPoint)
    {
        focusPoint = targetViewPoint;
        isFocused = true;
    }

    // 대화/상호작용 종료 시 다시 퀘스트 뷰로 복귀
    public void ResetFocus()
    {
        focusPoint = null;
        isFocused = false;
    }
}