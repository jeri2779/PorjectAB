using System;
using UnityEngine;

// 모든 이동 단계의 공통 계약
[Serializable]
public abstract class PathStep
{
    private const float MinSeconds = 0.001f;

    // 단계에 걸리는 시간 (초)
    [SerializeField]
    [Min(MinSeconds)]
    private float stepSeconds = MinSeconds;

    public float StepSeconds => stepSeconds;

    // 단계를 시작할 때의 상태 조회
    public abstract StepState GetStartState(StepState stepState, StepInput stepInput);

    // 경과 시간이 반영된 상태를 받아 위치가 바뀐 상태 조회
    public abstract StepState GetNextState(StepState stepState, StepInput stepInput);
}
