using UnityEngine;

// 메인샷 설정 (발사 간격은 메인샷만 사용)
[CreateAssetMenu(menuName = "Shots/Shot Data")]
public class ShotData : ShotPattern
{
    private const float MinInterval = 0.001f;

    // 발사 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float interval;

    public float Interval => interval;
}
