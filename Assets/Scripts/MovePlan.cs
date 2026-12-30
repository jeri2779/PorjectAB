using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Move Plan")]
public sealed class MovePlan : ScriptableObject
{
    [SerializeReference]
    private List<IMoveStep> moveSteps = new List<IMoveStep>();

    public int StepCount => moveSteps.Count;

    public IMoveStep GetStep(int stepIndex)
    {
        IMoveStep moveStep = moveSteps[stepIndex];
        return moveStep;
    }

#if UNITY_EDITOR
    private const string AddMotion = "단계 추가/운동 설정";
    private const string AddTarget = "단계 추가/목표점 이동";
    private const string AddWait   = "단계 추가/운동 유지";
    private const string EditPlan  = "이동 단계 추가";

    [ContextMenu(AddMotion)]
    private void AddSetMove()
    {
        SetMove newStep = new SetMove();
        AppendStep(newStep);
    }

    [ContextMenu(AddTarget)]
    private void AddMoveTo()
    {
        MoveTo newStep = new MoveTo();
        AppendStep(newStep);
    }

    [ContextMenu(AddWait)]
    private void AddWaitStep()
    {
        WaitStep newStep = new WaitStep();
        AppendStep(newStep);
    }

    private void AppendStep(IMoveStep newStep)
    {
        UnityEditor.Undo.RecordObject(this, EditPlan);
        moveSteps.Add(newStep);
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}

public readonly struct StepStart
{
    public readonly MoveState EntryState;
    public readonly IStepRun StepRun;

    public StepStart(MoveState entryState, IStepRun stepRun)
    {
        EntryState = entryState;
        StepRun    = stepRun;
    }
}

// 경로 에셋에서 공유하는 단계 설정
public interface IMoveStep
{
    float StepSeconds { get; }
    StepStart BeginStep(MoveState nowState, Rect playArea);
}

// 실행기마다 따로 생성하는 단계 진행 정보
public interface IStepRun
{
    MoveState NextState(MoveState nowState, double stepElapsed, float deltaTime);
    MoveState FinishState(MoveState nowState);
}
