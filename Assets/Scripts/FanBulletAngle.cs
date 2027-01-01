// 부채꼴 첫 탄의 각도 계산
public class FanBulletAngle
{
    // 중심 방향에서 첫 탄까지 벌어진 각도 조회 (도, 1발이면 0도)
    public float GetFirstAngle(int bulletCount, float angleGap)
    {
        float centerIndex = (bulletCount - 1) / 2f;

        return -centerIndex * angleGap;
    }
}
