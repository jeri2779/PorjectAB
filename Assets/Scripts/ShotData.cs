using UnityEngine;

// 메인샷 설정 (발사 간격, 피해는 메인샷만 사용)
[CreateAssetMenu(menuName = "Shots/Shot Data")]
public class ShotData : ShotPattern
{
    private const float MinInterval = 0.001f;
    private const int MinDamage = 1;

    // 발사 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float interval;

    // 탄 한 발이 적에게 주는 피해
    [SerializeField]
    [Min(MinDamage)]
    private int hitDamage = 1;

    public float Interval => interval;
    public override int HitDamage => hitDamage;
}
