using UnityEngine;

// 적 1마리의 격추 점수 보관
public class EnemyScore : MonoBehaviour
{
    private const int MinScore = 1;

    // 격추하면 오르는 점수
    [SerializeField]
    [Min(MinScore)]
    private int killScore = 100;

    public int KillScore => killScore;
}
