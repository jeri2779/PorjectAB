using UnityEngine;

[CreateAssetMenu(menuName = "Shots/Shot Data")]
public class ShotData : ScriptableObject
{
    private const float MinInterval = 0.001f;
    private const float MinSpeed = 0.001f;
    private const int MinCapacity = 1;

    // 발사 간격 (초)
    [SerializeField]
    [Min(MinInterval)]
    private float interval;

    // 탄속 (유닛/초)
    [SerializeField]
    [Min(MinSpeed)]
    private float speed;

    // 위쪽을 기준으로 한 탄별 발사 각도 (도)
    [SerializeField]
    private float[] angles;

    // 탄에 표시할 그림
    [SerializeField]
    private Sprite image;

    // 동시에 비행할 수 있는 최대 탄 수 (발)
    [SerializeField]
    [Min(MinCapacity)]
    private int capacity;

    public float Interval => interval;
    public float Speed => speed;
    public float[] Angles => angles;
    public Sprite Image => image;
    public int Capacity => capacity;
}
