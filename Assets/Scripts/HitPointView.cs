using UnityEngine;

// 판정점 표시
public class HitPointView : MonoBehaviour
{
    // 저속 입력
    [SerializeField]
    private InputReader inputReader;

    // 판정점 그림
    [SerializeField]
    private SpriteRenderer pointRenderer;

    // Shift 입력 시 판정점 표시
    private void Update()
    {
        bool isFocusing = inputReader.IsFocusing;

        pointRenderer.enabled = isFocusing;
    }
}
