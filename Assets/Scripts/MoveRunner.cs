using UnityEngine;

public sealed class MoveRunner
{
    private const double TimeTolerance = 1e-6;

    private readonly MovePlan movePlan;
    private readonly Rect playArea;
    private int stepIndex;
    private double stepElapsed;
    private IMoveStep activeStep;
    private IStepRun activeRun;

    public MoveState CurrentState { get; private set; }
    public bool IsFinished => stepIndex >= movePlan.StepCount;

    public MoveRunner(MovePlan movePlan, Rect playArea, Vector2 startPoint)
    {
        this.movePlan = movePlan;
        this.playArea = playArea;
        CurrentState  = MoveRules.MakeStart(startPoint);
    }

    // 한 프레임의 남은 시간을 다음 단계로 전달
    public void AdvancePlan(float frameTime)
    {
        double timeLeft = frameTime;
        while (CanAdvance(timeLeft))
        {
            EnterStep();
            double usedTime = GetUsedTime(timeLeft);
            ApplyTick(usedTime);
            ExitStep();
            timeLeft -= usedTime;
        }
    }

    // 시간이 남지 않아도 다음 단계의 시작 설정은 즉시 적용
    private bool CanAdvance(double timeLeft)
    {
        if (IsFinished)
        {
            return false;
        }

        return timeLeft > 0 || activeStep == null;
    }

    private void EnterStep()
    {
        if (activeStep == null)
        {
            activeStep          = movePlan.GetStep(stepIndex);
            StepStart stepStart = activeStep.BeginStep(CurrentState, playArea);
            CurrentState        = stepStart.EntryState;
            activeRun           = stepStart.StepRun;
        }
    }

    // 단계 경계에 남은 부동소수점 오차 흡수
    private double GetUsedTime(double timeLeft)
    {
        double stepRemain   = activeStep.StepSeconds - stepElapsed;
        double shortTime    = stepRemain - timeLeft;
        double allowedError = activeStep.StepSeconds * TimeTolerance;
        if (shortTime <= allowedError)
        {
            return stepRemain;
        }

        return timeLeft;
    }

    // 0초 설정 단계는 속도 제한을 포함한 운동 계산 생략
    private void ApplyTick(double usedTime)
    {
        if (usedTime <= 0)
        {
            return;
        }

        stepElapsed += usedTime;
        float deltaTime = (float)usedTime;
        CurrentState    = activeRun.NextState(CurrentState, stepElapsed, deltaTime);
    }

    private void ExitStep()
    {
        if (stepElapsed < activeStep.StepSeconds)
        {
            return;
        }

        CurrentState = activeRun.FinishState(CurrentState);
        stepIndex++;
        stepElapsed  = 0;
        activeStep   = null;
        activeRun    = null;
    }
}
