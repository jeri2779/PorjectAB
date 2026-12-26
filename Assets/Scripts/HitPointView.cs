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

    // 저속 입력 구독, 초기 표시 설정
    private void OnEnable()
    {
        inputReader.FocusChanged += SetPointVisible;
        SetPointVisible(inputReader.IsFocusing);
    }

    // 저속 입력 구독 해제
    private void OnDisable()
    {
        inputReader.FocusChanged -= SetPointVisible;
    }

    // 저속 입력에 따른 판정점 표시
    private void SetPointVisible(bool isFocusing)
    {
        pointRenderer.enabled = isFocusing;
    }
}
