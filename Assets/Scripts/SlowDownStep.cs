using System;

// 처음에 빠르고 도착할 때 느려지는 이동
[Serializable]
public class SlowDownStep : PointStep
{
    // 절반 시간에 전체 거리의 3/4 이동
    protected override float GetMoveRatio(float timeRatio)
    {
        return 2f * timeRatio - timeRatio * timeRatio;
    }
}
