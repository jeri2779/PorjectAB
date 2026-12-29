using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// 기체의 벽 보정이 끝난 뒤 발사
[DefaultExecutionOrder(1)]
public partial class ShotLoop : MonoBehaviour
{
    [SerializeField]
    private ShotData mainShot;

    [SerializeField]
    private Transform muzzle;

    [SerializeField]
    private UnityEvent<int> viewReady;

    [SerializeField]
    private UnityEvent<Vector2[], Sprite[], int> frameReady;

    private readonly ShotGate shotGate = new ShotGate();
    private readonly ShotPool shotPool = new ShotPool();
    private Vector2[] shotVolley;

    private Rect playBounds;
    private Rect shotLimits;

    partial void ReserveSlots(ref int capacity);

    // 다음 발사에 사용할 무기 설정
    private void EquipWeapon(ShotData weapon)
    {
        mainShot = weapon;
        shotVolley = BuildVolley(weapon);
        Sprite image = weapon.Image;
        shotLimits = GetLimits(playBounds, image);
    }

    // 무기 데이터로 탄 이동, 표시 준비
    public void PrepareShots(Rect area)
    {
        playBounds = area;
        EquipWeapon(mainShot);
        int capacity = mainShot.Capacity;
        ReserveSlots(ref capacity);
        shotPool.PreparePool(capacity);
        viewReady.Invoke(capacity);

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // 한 번에 나갈 탄의 속도를 미리 계산
    private Vector2[] BuildVolley(ShotData data)
    {
        float[] angles = data.Angles;
        Vector2[] speeds = new Vector2[angles.Length];
        Vector3 forward = Vector3.up * data.Speed;

        for (int index = 0; index < angles.Length; index++)
        {
            Quaternion rotation = Quaternion.AngleAxis(angles[index], Vector3.forward);
            speeds[index] = rotation * forward;
        }

        return speeds;
    }

    // 탄 그림 전체가 나갔을 때 반환할 수 있도록 중심의 이동 범위 확장
    private Rect GetLimits(Rect area, Sprite image)
    {
        Vector2 halfSize = image.bounds.extents;
        Vector2 min = area.min - halfSize;
        Vector2 max = area.max + halfSize;

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    // PlayerInput의 발사 버튼 상태 전달
    public void OnShoot(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        shotGate.SetTrigger(pressed);

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // 기존 탄 이동 뒤 새 탄을 추가하고 화면 갱신
    private void LateUpdate()
    {
        float delta = Time.deltaTime;
        double now = Time.timeAsDouble;
        shotPool.MoveShots(delta);
        FireVolley(now);

        Vector2[] positions = shotPool.Positions;
        int count = shotPool.Count;
        Sprite[] images = shotPool.Images;
        frameReady.Invoke(positions, images, count);
        SyncLoop(count);
    }

    // 한 묶음이 모두 들어갈 때 발사 시각 기록
    private void FireVolley(double now)
    {
        int free = mainShot.Capacity - shotPool.Count;
        float interval = mainShot.Interval;
        int needed = shotVolley.Length;
        bool ready = shotGate.CheckShot(now, free, needed, interval);

        if (ready)
        {
            Vector2 origin = muzzle.position;
            Sprite image = mainShot.Image;
            shotPool.AddVolley(origin, shotVolley, image, shotLimits);
            shotGate.RecordShot(now);
        }
    }

    // 다음 프레임 실행 여부 반영
    private void SyncLoop(int count)
    {
        bool needed = shotGate.NeedsTick(count);
        enabled = needed;
    }
}
