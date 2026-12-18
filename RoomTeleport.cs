using UnityEngine;
using UnityEngine.AI;

public class RoomTeleport : MonoBehaviour
{
    [Header("이동할 위치")]
    public Transform destination;        // 카페테리아 스폰 포인트 (빈 오브젝트)
    public Transform player;             // Sera 오브젝트

    [Header("작동 방식")]
    public bool useKeyPress = true;      // 체크: E키 눌러서 이동 / 해제: 닿으면 자동 이동
    public KeyCode interactKey = KeyCode.E;
    public float interactDistance = 1.8f;

    [Header("선택: 이동 후 카메라도 같이 당기기")]
    public bool snapCamera = false;
    public Vector3 cameraOffset = new Vector3(0f, 5f, -5f);

    void Start()
    {
        if (destination == null)
            Debug.LogError($"[RoomTeleport] {gameObject.name}: Destination이 비어 있습니다!");
        if (player == null)
            Debug.LogError($"[RoomTeleport] {gameObject.name}: Player가 비어 있습니다!");
        if (!useKeyPress && GetComponent<Collider>() == null)
            Debug.LogWarning($"[RoomTeleport] {gameObject.name}: 자동 이동 모드인데 Collider가 없습니다!");
    }

    void Update()
    {
        if (!useKeyPress || player == null || destination == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        if (Input.GetKeyDown(interactKey))
        {
            Debug.Log($"[RoomTeleport] {interactKey} 키 눌림! 현재 거리: {dist:F2} / 허용 거리: {interactDistance:F2}");

            if (dist <= interactDistance)
            {
                TeleportPlayer();
            }
            else
            {
                Debug.Log($"[RoomTeleport] 너무 멀어서 이동 안 함 (더 가까이 가거나 interactDistance를 키우세요)");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[RoomTeleport] OnTriggerEnter 감지됨: {other.name}");

        if (useKeyPress)
        {
            Debug.Log("[RoomTeleport] 현재 Use Key Press가 켜져 있어서 자동 이동은 무시함");
            return;
        }

        if (player != null && other.transform == player)
        {
            TeleportPlayer();
        }
        else
        {
            Debug.Log($"[RoomTeleport] 닿은 오브젝트({other.name})가 지정된 Player({(player != null ? player.name : "null")})와 다름");
        }
    }

    public void TeleportPlayer()
    {
        if (player == null || destination == null)
        {
            Debug.LogError("[RoomTeleport] player 또는 destination이 null이라 이동 실패!");
            return;
        }

        Debug.Log($"[RoomTeleport] 텔레포트 실행! {player.position} -> {destination.position}");

        // CharacterController가 있으면 잠시 껐다 켜기
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null)
        {
            Debug.Log("[RoomTeleport] CharacterController 감지됨 -> 잠시 비활성화 후 이동");
            cc.enabled = false;
        }

        // NavMeshAgent가 있으면 Warp로 이동
        NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            Debug.Log("[RoomTeleport] NavMeshAgent 감지됨 -> Warp로 이동");
            agent.Warp(destination.position);
            player.rotation = destination.rotation;
        }
        else
        {
            player.position = destination.position;
            player.rotation = destination.rotation;
        }

        if (cc != null) cc.enabled = true;

        if (snapCamera && Camera.main != null)
        {
            Camera.main.transform.position = destination.position + cameraOffset;
            Debug.Log($"[RoomTeleport] 카메라 스냅 완료: {Camera.main.transform.position}");
        }

        Debug.Log($"[RoomTeleport] 이동 완료! 현재 Sera 위치: {player.position}");
    }
}