using UnityEngine;

// 판정점 표시 담당: 저속 키(왼쪽 Shift)를 누르는 동안만 판정점 그림을 보여 준다
public class HitPointView : MonoBehaviour
{
    // 저속 키 상태를 읽어 주는 입력 담당
    [SerializeField]
    private InputReader inputReader;

    // 켜고 끌 판정점 그림
    [SerializeField]
    private SpriteRenderer pointRenderer;

    // 매 프레임: Shift를 누르고 있으면 보이고, 떼면 숨긴다
    private void Update()
    {
        bool isFocusing = inputReader.IsFocusing;

        pointRenderer.enabled = isFocusing;
    }
}
