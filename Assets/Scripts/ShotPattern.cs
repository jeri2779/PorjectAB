using UnityEngine;

// 메인샷, 서브샷이 함께 쓰는 탄 설정
public abstract class ShotPattern : ScriptableObject
{
    private const float MinSpeed = 0.001f;
    private const int MinCapacity = 1;
    private const float NoHitRadius = 0f;

    // 탄속 (유닛/초)
    [SerializeField]
    [Min(MinSpeed)]
    private float speed;

    // 한 번에 나가는 탄 줄 목록 (줄마다 1발)
    [SerializeField]
    private ShotLane[] lanes;

    // 탄에 표시할 그림
    [SerializeField]
    private Sprite image;

    // 동시에 비행할 수 있는 최대 탄 수 (발)
    [SerializeField]
    [Min(MinCapacity)]
    private int capacity;

    public float Speed => speed;
    public ShotLane[] Lanes => lanes;
    public int LaneCount => lanes.Length;
    public Sprite Image => image;
    public int Capacity => capacity;

    // 충돌 판정에 쓰는 탄 반지름 (0이면 적에 닿지 않는 탄)
    public virtual float HitRadius => NoHitRadius;
    public bool CanHitEnemy => HitRadius > NoHitRadius;
}
