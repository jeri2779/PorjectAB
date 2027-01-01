using UnityEngine;

// 적 1마리의 다음 발사 시각 관리
public class BulletTimer : MonoBehaviour
{
    // 이 적이 쏠 탄 설정
    [SerializeField]
    private EnemyBulletData bulletData;

    // 다음 발사 시각 (무한대면 예정 없음)
    private double nextTime = double.PositiveInfinity;

    public EnemyBulletData BulletData => bulletData;
    public bool IsEmpty => double.IsPositiveInfinity(nextTime);

    // 지금부터 발사 간격만큼 지난 시각에 첫 발 예정
    public void ScheduleFirst(double currentTime)
    {
        nextTime = currentTime + bulletData.FireInterval;
    }

    // 예정한 발사 취소
    public void ClearTime()
    {
        nextTime = double.PositiveInfinity;
    }

    // 예정한 발사 시각이 됐는지 확인
    public bool CheckTime(double currentTime)
    {
        return currentTime >= nextTime;
    }

    // 예정 시각에 발사 간격을 더해 다음 발사 예정
    public void AdvanceTime()
    {
        nextTime += bulletData.FireInterval;
    }
}
