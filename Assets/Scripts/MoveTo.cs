using System;
using UnityEngine;

public enum MoveEase
{
    EaseLinear,
    EaseIn,
    EaseOut,
    EaseInOut
}

[Serializable]
public sealed class MoveTo : IMoveStep
{
    [Min(0)] public float stepSeconds;
    public Vector2 targetRatio;
    public bool fromCurrent;
    public MoveEase moveEase;

    public float StepSeconds => stepSeconds;

    // 시작 방향 계산에 쓴 목표점을 도착할 때까지 유지
    public StepStart BeginStep(MoveState nowState, Rect playArea)
    {
        Vector2 startPoint   = nowState.worldPoint;
        Vector2 endPoint     = GetTarget(startPoint, playArea);
        MoveState entryState = FaceTarget(nowState, endPoint);
        TargetRun targetRun  = new TargetRun(startPoint, endPoint, stepSeconds, moveEase);
        StepStart stepStart  = new StepStart(entryState, targetRun);
        return stepStart;
    }

    private static MoveState FaceTarget(MoveState nowState, Vector2 endPoint)
    {
        Vector2 targetOffset = endPoint - nowState.worldPoint;
        if (targetOffset.Equals(Vector2.zero))
        {
            return nowState;
        }

        float angleRadians = Mathf.Atan2(targetOffset.y, targetOffset.x);
        nowState.moveAngle = angleRadians * Mathf.Rad2Deg;
        return nowState;
    }

    // 비율이 0~1 밖이어도 자르지 않음 (화면 밖 퇴장 경로)
    private Vector2 GetTarget(Vector2 startPoint, Rect playArea)
    {
        Vector2 areaOffset = Vector2.Scale(playArea.size, targetRatio);
        if (fromCurrent)
        {
            Vector2 currentPoint = startPoint + areaOffset;
            return currentPoint;
        }

        Vector2 areaPoint = playArea.min + areaOffset;
        return areaPoint;
    }
}

internal sealed class TargetRun : IStepRun
{
    private readonly Vector2 startPoint;
    private readonly Vector2 endPoint;
    private readonly float stepSeconds;
    private readonly MoveEase moveEase;

    public TargetRun(Vector2 startPoint, Vector2 endPoint, float stepSeconds, MoveEase moveEase)
    {
        this.startPoint  = startPoint;
        this.endPoint    = endPoint;
        this.stepSeconds = stepSeconds;
        this.moveEase    = moveEase;
    }

    public MoveState NextState(MoveState nowState, double stepElapsed, float deltaTime)
    {
        float stepRatio     = GetRatio(stepElapsed);
        float easedRatio    = GetEased(stepRatio);
        nowState.worldPoint = Vector2.Lerp(startPoint, endPoint, easedRatio);
        return nowState;
    }

    public MoveState FinishState(MoveState nowState)
    {
        MoveState stopState = MoveRules.MakeStart(endPoint);
        stopState.moveAngle = nowState.moveAngle;
        return stopState;
    }

    private float GetRatio(double stepElapsed)
    {
        double stepProgress = stepElapsed / stepSeconds;
        return (float)stepProgress;
    }

    private float GetEased(float stepRatio)
    {
        switch (moveEase)
        {
            case MoveEase.EaseIn:
                return stepRatio * stepRatio;
            case MoveEase.EaseOut:
                float ratioLeft   = 1f - stepRatio;
                float leftSquared = ratioLeft * ratioLeft;
                return 1f - leftSquared;
            case MoveEase.EaseInOut:
                return Mathf.SmoothStep(0f, 1f, stepRatio);
            default:
                return stepRatio;
        }
    }
}
