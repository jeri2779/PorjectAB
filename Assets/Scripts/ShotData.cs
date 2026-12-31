using UnityEngine;

// 메인샷 설정 (발사 간격, 충돌 반지름은 메인샷만 사용)
[CreateAssetMenu(menuName = "Shots/Shot Data")]
public class ShotData : ShotPattern
{
    private const float MinInterval = 0.001f;
    private const float MinRadius = 0.001f;

    // 발사 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float interval;

    // 충돌 판정에 쓰는 탄 반지름 (유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius;

    public float Interval => interval;
    public override float HitRadius => hitRadius;
}
