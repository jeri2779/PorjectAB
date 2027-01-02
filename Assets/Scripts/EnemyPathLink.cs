using UnityEngine;
using UnityEngine.Events;

// 적 1마리의 경로 등록, 표시 알림 연결
public class EnemyPathLink : MonoBehaviour
{
    private const int NoMoveId = -1;

    [SerializeField]
    private MotionChannel motionChannel;

    [SerializeField]
    private EnemyPath enemyPath;

    // 확정된 위치 변경 알림 (적 위치 표시 연결)
    [SerializeField]
    private UnityEvent<Vector2> positionChanged;

    private int moveId = NoMoveId;

    public EnemyPath EnemyPath => enemyPath;
    public int MoveId => moveId;

    // 적 활성화 시 이동 시스템에 경로 등록 요청
    private void OnEnable()
    {
        motionChannel.AddLink(this);
    }

    // 적 비활성화 또는 파괴 시 이동 시스템에서 해제 요청
    private void OnDisable()
    {
        motionChannel.RemoveLink(this);
        moveId = NoMoveId;
    }

    // 이동 시스템이 발급한 번호 연결
    public void BindMotion(int assignedId)
    {
        moveId = assignedId;
    }

    // 확정된 월드 위치를 표시 계층에 전달
    public void NotifyPosition(Vector2 worldPosition)
    {
        positionChanged.Invoke(worldPosition);
    }
}
