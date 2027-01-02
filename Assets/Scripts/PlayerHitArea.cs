using UnityEngine;

// 플레이어 기체의 피격 판정 원 제공
public class PlayerHitArea : MonoBehaviour
{
    private const float MinRadius = 0.001f;

    // 피격 판정에 쓰는 기체 반지름 (유닛)
    [SerializeField]
    [Min(MinRadius)]
    private float hitRadius = 0.15f;

    public Vector2 HitCenter => transform.position;
    public float HitRadius => hitRadius;
}
