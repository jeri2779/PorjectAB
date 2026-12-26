using UnityEngine;

// 판정점 표시
public class HitPointView : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer pointRenderer;

    // Shift 입력에 따른 판정점 표시
    public void SetVisible(bool visible)
    {
        pointRenderer.enabled = visible;
    }
}
