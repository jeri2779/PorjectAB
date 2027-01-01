using System;

// 일정한 속도로 도착점까지 이동
[Serializable]
public class StraightStep : PointStep
{
    // 시간 비율 그대로 이동
    protected override float GetMoveRatio(float timeRatio)
    {
        return timeRatio;
    }
}
