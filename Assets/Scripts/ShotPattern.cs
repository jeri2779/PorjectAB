using UnityEngine;

// 메인샷, 서브샷이 함께 쓰는 탄 설정
public abstract class ShotPattern : ShotSpec
{
    private const int MinCapacity = 1;

    private const float MinRadius = 0.001f;
    private const int MinDamage   = 1;

    // 한 번에 나가는 탄 줄 목록 (줄마다 1발)
    [SerializeField]
    private ShotLane[] lanes;

    // 동시에 비행할 수 있는 최대 탄 수 (발)
    [SerializeField]
    [Min(MinCapacity)]
    private int capacity;

    // 탄 판정 범위 (탄 중심에서의 거리, 유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius;

    // 탄 한 발이 적에게 주는 피해
    [SerializeField]
    [Min(MinDamage)]
    private int hitDamage = 1;

    public ShotLane[] Lanes => lanes;
    public int LaneCount => lanes.Length;
    public int Capacity => capacity;
    public float HitRadius => hitRadius;
    public int HitDamage => hitDamage;
}
