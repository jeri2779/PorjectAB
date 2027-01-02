using UnityEngine;

// 이동 시스템이 확정한 위치를 적 오브젝트에 반영
public class EnemyView : MonoBehaviour
{
    // 전달받은 월드 위치를 현재 위치로 적용
    public void ShowPosition(Vector2 worldPosition)
    {
        transform.position = worldPosition;
    }
}
