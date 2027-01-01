using UnityEngine;

// 이동 단계에 전달하는 이번 갱신의 입력
public readonly struct StepInput
{
    // 이번에 진행할 시간 (초)
    private readonly float moveSeconds;

    // 플레이 영역 경계 (월드 좌표)
    private readonly Rect areaBounds;

    // 플레이어 위치 (월드 좌표)
    private readonly Vector2 playerPosition;

    public float MoveSeconds => moveSeconds;
    public Rect AreaBounds => areaBounds;
    public Vector2 PlayerPosition => playerPosition;

    // 이번 갱신의 입력 보관
    public StepInput(float moveSeconds, Rect areaBounds, Vector2 playerPosition)
    {
        this.moveSeconds    = moveSeconds;
        this.areaBounds     = areaBounds;
        this.playerPosition = playerPosition;
    }
}
