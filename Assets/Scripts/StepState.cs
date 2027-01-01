using UnityEngine;

// 적 1마리의 이동 단계 진행 상태
public struct StepState
{
    // 단계 시작 위치 (월드 좌표)
    private Vector2 startPosition;

    // 현재 위치 (월드 좌표)
    private Vector2 currentPosition;

    // 도착점 (월드 좌표, 도착점이 없으면 0)
    private Vector2 targetPosition;

    // 이동 방향 (길이 1, 방향이 없으면 0)
    private Vector2 moveDirection;

    // 단계 시작 후 지난 시간 (초)
    private float elapsedSeconds;

    public Vector2 StartPosition => startPosition;
    public Vector2 CurrentPosition => currentPosition;
    public Vector2 TargetPosition => targetPosition;
    public Vector2 MoveDirection => moveDirection;
    public float ElapsedSeconds => elapsedSeconds;

    // 단계를 시작할 위치의 빈 상태 준비
    public StepState(Vector2 firstPosition)
    {
        startPosition   = firstPosition;
        currentPosition = firstPosition;
        targetPosition  = Vector2.zero;
        moveDirection   = Vector2.zero;
        elapsedSeconds  = 0f;
    }

    // 지난 시간을 더한 새 상태 조회
    public StepState GetLaterState(float addedSeconds)
    {
        StepState laterState = this;

        laterState.elapsedSeconds += addedSeconds;

        return laterState;
    }

    // 현재 위치가 바뀐 새 상태 조회
    public StepState GetMovedState(Vector2 nextPosition)
    {
        StepState movedState = this;

        movedState.currentPosition = nextPosition;

        return movedState;
    }

    // 도착점이 정해진 새 상태 조회
    public StepState GetTargetState(Vector2 nextTarget)
    {
        StepState targetState = this;

        targetState.targetPosition = nextTarget;

        return targetState;
    }

    // 이동 방향이 정해진 새 상태 조회
    public StepState GetAimedState(Vector2 nextDirection)
    {
        StepState aimedState = this;

        aimedState.moveDirection = nextDirection;

        return aimedState;
    }
}
