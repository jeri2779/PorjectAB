using UnityEngine;

// 모든 탄 데이터의 속도, 그림, 판정 반지름
public abstract class ShotSpec : ScriptableObject
{
    private const float MinSpeed  = 0.001f;
    private const float MinRadius = 0.001f;

    // 탄속 (유닛/초)
    [SerializeField]
    [Min(MinSpeed)]
    private float speed;

    // 탄에 표시할 그림
    [SerializeField]
    private Sprite image;

    // 탄 판정 범위 (탄 중심에서의 거리, 유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius = 0.15f;

    public float Speed => speed;
    public Sprite Image => image;
    public float HitRadius => hitRadius;
}
