using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// 메인샷, 서브샷 발사
public partial class ShotLoop : MonoBehaviour
{
    [SerializeField]
    private ShotData mainShot;

    [SerializeField]
    private SubShotData subShot;

    [SerializeField]
    private Transform muzzle;

    // 옵션 위치의 기준점 (기체 중심)
    [SerializeField]
    private Transform optionCenter;

    [SerializeField]
    private UnityEvent<int> viewReady;

    [SerializeField]
    private UnityEvent<Vector2[], Sprite[], int> frameReady;

    [SerializeField]
    private UnityEvent<int> optionReady;

    [SerializeField]
    private UnityEvent<Vector2[], Sprite[], int> optionMoved;

    // 매 프레임 실행이 필요한지 알림 (전투 순서 담당 연결)
    public event Action<bool> RunningChanged = delegate { };

    public ShotPool<ShotPattern> PlayerShots => shotPool;

    private readonly ShotGate shotGate = new ShotGate();
    private readonly ShotPool<ShotPattern> shotPool = new ShotPool<ShotPattern>();
    private readonly ShotSlot<ShotData> mainSlot = new ShotSlot<ShotData>();
    private readonly ShotSlot<SubShotData> subSlot = new ShotSlot<SubShotData>();

    private Rect playBounds;
    private Rect optionBounds;
    private Sprite[] optionImages;
    private bool isFocused;
    private bool isMoving;
    private bool optionsVisible = true;

    partial void ReserveSlots(ref int mainCapacity, ref int subCapacity, ref int optionCount);

    // 무기 데이터로 탄 이동, 탄 표시, 옵션 표시 준비
    public void PrepareShots(Rect area)
    {
        playBounds = area;
        int mainCapacity = mainShot.Capacity;
        int subCapacity = subShot.Capacity;
        int optionCount = subShot.LaneCount;
        ReserveSlots(ref mainCapacity, ref subCapacity, ref optionCount);

        int capacity = mainCapacity + subCapacity;
        shotPool.PreparePool(capacity);
        optionImages = new Sprite[optionCount];
        viewReady.Invoke(capacity);
        optionReady.Invoke(optionCount);
        EquipWeapon(mainShot);
        EquipSub(subShot);

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // 다음 발사에 사용할 메인샷 설정
    private void EquipWeapon(ShotData weapon)
    {
        mainSlot.EquipShot(weapon, playBounds, isFocused);
    }

    // 다음 발사에 사용할 서브샷, 옵션 설정
    private void EquipSub(SubShotData weapon)
    {
        subSlot.EquipShot(weapon, playBounds, isFocused);
        Sprite optionImage = weapon.OptionImage;
        optionBounds = ShrinkArea(playBounds, optionImage);
        FillImages(optionImage);
        RefreshOptions();
    }

    // 옵션 그림 전체가 영역 안에 남도록 중심의 이동 범위 축소
    private Rect ShrinkArea(Rect area, Sprite image)
    {
        Vector2 halfSize = image.bounds.extents;
        Vector2 min = area.min + halfSize;
        Vector2 max = area.max - halfSize;

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    // 옵션 표시 칸에 같은 그림 지정
    private void FillImages(Sprite image)
    {
        for (int index = 0; index < optionImages.Length; index++)
        {
            optionImages[index] = image;
        }
    }

    // PlayerInput의 발사 버튼 상태 전달
    public void OnShoot(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        shotGate.SetTrigger(pressed);

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // PlayerInput의 Shift 상태 전달
    public void OnFocus(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        SetFocus(pressed);
    }

    // Shift 상태에 맞춰 출발 위치, 옵션 위치 변경
    private void SetFocus(bool focused)
    {
        isFocused = focused;
        mainSlot.ApplyFocus(focused);
        subSlot.ApplyFocus(focused);
        RefreshOptions();
    }

    // 기체 이동 시작, 정지에 맞춰 옵션 위치 갱신 여부 반영
    public void SetMoving(bool moving)
    {
        isMoving = moving;

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // 발사 입력, 예약 취소 뒤 실행 여부 갱신
    public void StopShot()
    {
        shotGate.CancelShot();

        int count = shotPool.Count;
        SyncLoop(count);
    }

    // 옵션 표시 여부 설정 뒤 화면 갱신
    public void SetOptions(bool visible)
    {
        optionsVisible = visible;
        RefreshOptions();
    }

    // 옵션 위치 갱신 뒤 새 탄 추가
    public void FireShots(double now)
    {
        PlaceOptions();
        FireVolley(now);
    }

    // 탄, 옵션 화면 갱신
    public void ShowShots()
    {
        Vector2[] positions = shotPool.Positions;
        int count = shotPool.Count;
        Sprite[] images = shotPool.Images;
        frameReady.Invoke(positions, images, count);
        ShowOptions();
    }

    // 옵션 위치 계산 뒤 화면 갱신
    public void RefreshOptions()
    {
        PlaceOptions();
        ShowOptions();
    }

    // 기체 중심 기준 옵션 위치를 영역 안으로 제한해 계산
    private void PlaceOptions()
    {
        Vector2 center = optionCenter.position;
        subSlot.PlaceLanes(center);
        subSlot.ClampLanes(optionBounds);
    }

    // 옵션 위치, 그림 전달
    private void ShowOptions()
    {
        Vector2[] positions = subSlot.Positions;
        int count           = 0;

        if (optionsVisible)
        {
            count = subSlot.Count;
        }

        optionMoved.Invoke(positions, optionImages, count);
    }

    // 메인샷, 서브샷 묶음이 모두 들어갈 때 함께 발사하고 발사 시각 기록
    private void FireVolley(double now)
    {
        ShotData mainData = mainSlot.Data;
        SubShotData subData = subSlot.Data;
        int total = mainData.Capacity + subData.Capacity;
        int free = total - shotPool.Count;
        int needed = mainSlot.Count + subSlot.Count;
        float interval = mainData.Interval;
        bool ready = shotGate.CheckShot(now, free, needed, interval);

        if (ready)
        {
            Vector2 origin = muzzle.position;
            mainSlot.PlaceLanes(origin);
            AddSlot(mainSlot);
            AddSlot(subSlot);
            shotGate.RecordShot(now);
        }
    }

    // 한 칸의 묶음을 탄 보관에 추가
    private void AddSlot<T>(ShotSlot<T> slot) where T : ShotPattern
    {
        Vector2[] origins = slot.Positions;
        Vector2[] volley = slot.Volley;
        T weapon = slot.Data;
        Rect limits = slot.Limits;
        shotPool.AddVolley(origins, volley, weapon, limits);
    }

    // 다음 프레임 실행 여부 반영 (탄, 발사 요청, 기체 이동 중 하나라도 있으면 실행)
    public void SyncLoop(int count)
    {
        bool needed = shotGate.NeedsTick(count);
        bool running = needed || isMoving;
        RunningChanged(running);
    }
}
