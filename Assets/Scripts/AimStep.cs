using System;
using UnityEngine;

// 시작할 때 플레이어가 있던 쪽으로 직진
[Serializable]
public class AimStep : PathStep
{
    private const float MinSpeed = 0.001f;

    // 이동 속도 (유닛/초)
    [SerializeField]
    [Min(MinSpeed)]
    private float moveSpeed = MinSpeed;

    // 플레이어 쪽 방향을 한 번 정한 상태 조회
    public override StepState GetStartState(StepState stepState, StepInput stepInput)
    {
        Vector2 playerOffset  = stepInput.PlayerPosition - stepState.CurrentPosition;
        Vector2 nextDirection = playerOffset.normalized;

        return stepState.GetAimedState(nextDirection);
    }

    // 정한 방향으로 직진한 위치 계산
    public override StepState GetNextState(StepState stepState, StepInput stepInput)
    {
        float moveDistance   = moveSpeed * stepState.ElapsedSeconds;
        Vector2 moveOffset   = stepState.MoveDirection * moveDistance;
        Vector2 nextPosition = stepState.StartPosition + moveOffset;

        return stepState.GetMovedState(nextPosition);
    }
}
