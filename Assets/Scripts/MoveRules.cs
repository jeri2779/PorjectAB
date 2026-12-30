using UnityEngine;

public struct MoveState
{
    public Vector2 worldPoint;
    public float moveSpeed;
    public float moveAngle;
    public float moveAccel;
    public float turnRate;
    public float minSpeed;
    public float maxSpeed;
}

public static class MoveRules
{
    public const float NoSpeedLimit = float.PositiveInfinity;

    public static MoveState MakeStart(Vector2 startPoint)
    {
        MoveState startState  = new MoveState();
        startState.worldPoint = startPoint;
        startState.maxSpeed   = NoSpeedLimit;
        return startState;
    }

    // 가속 → 속도 제한 → 회전 → 위치 이동
    public static MoveState StepMotion(MoveState nowState, float deltaTime)
    {
        MoveState accelState = AddAccel(nowState, deltaTime);
        MoveState limitState = ClampSpeed(accelState);
        MoveState turnState  = AddTurn(limitState, deltaTime);
        MoveState nextState  = MovePoint(turnState, deltaTime);
        return nextState;
    }

    private static MoveState AddAccel(MoveState moveState, float deltaTime)
    {
        float speedChange    = moveState.moveAccel * deltaTime;
        moveState.moveSpeed += speedChange;
        return moveState;
    }

    private static MoveState ClampSpeed(MoveState moveState)
    {
        float nowSpeed      = moveState.moveSpeed;
        moveState.moveSpeed = Mathf.Clamp(nowSpeed, moveState.minSpeed, moveState.maxSpeed);
        return moveState;
    }

    private static MoveState AddTurn(MoveState moveState, float deltaTime)
    {
        float angleChange    = moveState.turnRate * deltaTime;
        moveState.moveAngle += angleChange;
        return moveState;
    }

    private static MoveState MovePoint(MoveState moveState, float deltaTime)
    {
        float angleRadians    = moveState.moveAngle * Mathf.Deg2Rad;
        float xDirection      = Mathf.Cos(angleRadians);
        float yDirection      = Mathf.Sin(angleRadians);
        Vector2 moveDirection = new Vector2(xDirection, yDirection);
        float moveDistance    = moveState.moveSpeed * deltaTime;
        Vector2 moveOffset    = moveDirection * moveDistance;
        moveState.worldPoint += moveOffset;
        return moveState;
    }
}
