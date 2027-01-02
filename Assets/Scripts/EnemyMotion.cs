using System.Collections.Generic;
using UnityEngine;

// 등록된 모든 적의 이동 경로를 기체 이동 전에 갱신
[DefaultExecutionOrder(-1)]
public class EnemyMotion : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private Transform playerBody;

    [SerializeField]
    private MotionChannel motionChannel;

    private readonly PathSampler pathSampler                 = new PathSampler();
    private readonly Dictionary<int, PathProgress> stateMap  = new Dictionary<int, PathProgress>();
    private readonly Dictionary<int, EnemyPathLink> linkMap  = new Dictionary<int, EnemyPathLink>();
    private readonly List<int> activeIds                     = new List<int>();

    private int nextMoveId = 1;

    // 등록, 해제 알림 연결
    private void Awake()
    {
        motionChannel.LinkAdded   += RegisterEnemy;
        motionChannel.LinkRemoved += RemoveEnemy;
        enabled                    = false;
    }

    // 등록, 해제 알림 해제
    private void OnDestroy()
    {
        motionChannel.LinkAdded   -= RegisterEnemy;
        motionChannel.LinkRemoved -= RemoveEnemy;
    }

    // 적 1마리의 시작 위치 계산, 이동 번호 부여, 초기 표시
    private void RegisterEnemy(EnemyPathLink pathLink)
    {
        int moveId                 = nextMoveId;
        nextMoveId++;
        EnemyPath enemyPath        = pathLink.EnemyPath;
        Rect areaBounds            = playArea.Bounds;
        Vector2 startPoint         = pathSampler.GetStartPoint(enemyPath, areaBounds);
        StepState firstState       = new StepState(startPoint);
        PathProgress firstProgress = new PathProgress(enemyPath, firstState);

        stateMap[moveId] = firstProgress;
        linkMap[moveId]  = pathLink;
        activeIds.Add(moveId);
        pathLink.BindMotion(moveId);
        pathLink.NotifyPosition(startPoint);
        enabled = true;
    }

    // 비활성 또는 격추된 적의 이동 정보 해제
    private void RemoveEnemy(EnemyPathLink pathLink)
    {
        int moveId = pathLink.MoveId;

        activeIds.Remove(moveId);
        stateMap.Remove(moveId);
        linkMap.Remove(moveId);
        SyncRunning();
    }

    // 진행 중인 모든 적의 한 프레임 이동 호출
    private void Update()
    {
        float deltaTime        = Time.deltaTime;
        Rect areaBounds        = playArea.Bounds;
        Vector2 playerPosition = playerBody.position;

        AdvanceActive(deltaTime, areaBounds, playerPosition);
        SyncRunning();
    }

    // 뒤에서부터 순회해 이동이 끝난 적을 안전하게 제외
    private void AdvanceActive(float deltaTime, Rect areaBounds, Vector2 playerPosition)
    {
        for (int listIndex = activeIds.Count - 1; listIndex >= 0; listIndex--)
        {
            int moveId = activeIds[listIndex];

            AdvanceEnemy(listIndex, moveId, deltaTime, areaBounds, playerPosition);
        }
    }

    // 적 1마리의 다음 경로 상태 반영, 위치 변경 알림, 종료 제외
    private void AdvanceEnemy(int listIndex, int moveId, float deltaTime, Rect areaBounds, Vector2 playerPosition)
    {
        PathProgress current = stateMap[moveId];
        PathProgress next    = pathSampler.SamplePath(current, deltaTime, areaBounds, playerPosition);

        stateMap[moveId] = next;
        NotifyMoved(moveId, current, next);
        FinishActive(listIndex, next);
    }

    // 위치가 바뀐 적만 표시 계층에 알림
    private void NotifyMoved(int moveId, PathProgress current, PathProgress next)
    {
        StepState beforeState = current.StepState;
        StepState afterState  = next.StepState;
        Vector2 beforePoint   = beforeState.CurrentPosition;
        Vector2 afterPoint    = afterState.CurrentPosition;

        if (afterPoint != beforePoint)
        {
            EnemyPathLink pathLink = linkMap[moveId];

            pathLink.NotifyPosition(afterPoint);
        }
    }

    // 마지막 단계에 도달한 적을 진행 대상에서 제외
    private void FinishActive(int listIndex, PathProgress progress)
    {
        if (progress.IsFinished)
        {
            activeIds.RemoveAt(listIndex);
        }
    }

    // 진행 중인 적이 있는 동안만 매 프레임 갱신 실행
    private void SyncRunning()
    {
        bool hasActive = activeIds.Count > 0;
        enabled        = hasActive;
    }
}
