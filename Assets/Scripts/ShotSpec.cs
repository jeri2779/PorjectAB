using UnityEngine;

// 모든 탄 데이터의 속도, 그림
public abstract class ShotSpec : ScriptableObject
{
    private const float MinSpeed = 0.001f;

    // 탄속 (유닛/초)
    [SerializeField]
    [Min(MinSpeed)]
    private float speed;

    // 탄에 표시할 그림
    [SerializeField]
    private Sprite image;

    public float Speed => speed;
    public Sprite Image => image;
}
