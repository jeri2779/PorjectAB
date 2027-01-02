// 입력 예약, 마지막 발사 시각 관리
public class ShotGate
{
    private bool isHeld;
    private bool shotPending;
    private double lastShot = double.NegativeInfinity;

    // 같은 누름을 한 번만 예약하고 키를 떼도 예약 유지
    public void SetTrigger(bool pressed)
    {
        if (pressed == isHeld)
        {
            return;
        }

        isHeld = pressed;
        shotPending = shotPending || pressed;
    }

    // 발사 요청, 최소 간격, 남은 자리 확인
    public bool CheckShot(double now, int free, int needed, float interval)
    {
        bool requested = isHeld || shotPending;
        double nextTime = lastShot + interval;
        bool elapsed = now >= nextTime;
        bool fits = free >= needed;

        return requested && elapsed && fits;
    }

    // 발사 성공 뒤 예약 소진, 실제 발사 시각 기록
    public void RecordShot(double now)
    {
        shotPending = false;
        lastShot = now;
    }

    // 진행 중인 발사 입력, 예약 취소
    public void CancelShot()
    {
        isHeld      = false;
        shotPending = false;
    }

    // 발사 요청이나 비행 중인 탄이 남았는지 확인
    public bool NeedsTick(int count)
    {
        bool hasShots = count > 0;
        return isHeld || shotPending || hasShots;
    }
}
