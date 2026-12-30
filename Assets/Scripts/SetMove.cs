using System;
using UnityEngine;

[Serializable]
public struct KeepValue
{
    public static readonly KeepValue KeptValue = new KeepValue
    {
        keepValue = true
    };

    public bool keepValue;
    public float newValue;

    public float ApplyValue(float nowValue)
    {
        if (keepValue)
        {
            return nowValue;
        }

        return newValue;
    }
}

public enum AngleMode
{
    KeepAngle,
    SetAngle,
    AddAngle
}

[Serializable]
public struct AngleValue
{
    public AngleMode angleMode;
    public float newAngle;

    public float ApplyAngle(float nowAngle)
    {
        if (angleMode == AngleMode.SetAngle)
        {
            return newAngle;
        }

        if (angleMode == AngleMode.AddAngle)
        {
            float addedAngle = nowAngle + newAngle;
            return addedAngle;
        }

        return nowAngle;
    }
}

[Serializable]
public sealed class SetMove : IMoveStep
{
    [Min(0)] public float stepSeconds;
    public KeepValue moveSpeed = KeepValue.KeptValue;
    public AngleValue moveAngle;
    public KeepValue moveAccel = KeepValue.KeptValue;
    public KeepValue turnRate  = KeepValue.KeptValue;
    public KeepValue minSpeed  = KeepValue.KeptValue;
    public KeepValue maxSpeed  = KeepValue.KeptValue;

    public float StepSeconds => stepSeconds;

    public StepStart BeginStep(MoveState nowState, Rect playArea)
    {
        MoveState entryState = ApplyValues(nowState);
        MotionRun motionRun  = new MotionRun();
        StepStart stepStart  = new StepStart(entryState, motionRun);
        return stepStart;
    }

    private MoveState ApplyValues(MoveState nowState)
    {
        nowState.moveSpeed = moveSpeed.ApplyValue(nowState.moveSpeed);
        nowState.moveAngle = moveAngle.ApplyAngle(nowState.moveAngle);
        nowState.moveAccel = moveAccel.ApplyValue(nowState.moveAccel);
        nowState.turnRate  = turnRate.ApplyValue(nowState.turnRate);
        nowState.minSpeed  = minSpeed.ApplyValue(nowState.minSpeed);
        nowState.maxSpeed  = maxSpeed.ApplyValue(nowState.maxSpeed);
        return nowState;
    }
}

[Serializable]
public sealed class WaitStep : IMoveStep
{
    [Min(0)] public float stepSeconds;

    public float StepSeconds => stepSeconds;

    public StepStart BeginStep(MoveState nowState, Rect playArea)
    {
        MotionRun motionRun = new MotionRun();
        StepStart stepStart = new StepStart(nowState, motionRun);
        return stepStart;
    }
}

// 운동 설정, 운동 유지 단계의 공통 계산
internal sealed class MotionRun : IStepRun
{
    public MoveState NextState(MoveState nowState, double stepElapsed, float deltaTime)
    {
        MoveState nextState = MoveRules.StepMotion(nowState, deltaTime);
        return nextState;
    }

    public MoveState FinishState(MoveState nowState)
    {
        return nowState;
    }
}
