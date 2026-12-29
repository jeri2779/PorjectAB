using UnityEngine;
#if UNITY_EDITOR
using System.Threading;
#endif

// 배경 두 장의 스크롤 속도 조절
public class SkyScrollSpeed : MonoBehaviour
{
    // SkyScroll 클립이 한 화면을 이동하는 시간 (초)
    private const float ScreenSeconds = 5f;

    [SerializeField, Min(0f)]
    [Tooltip("초당 아래로 이동하는 월드 거리입니다. 0이면 멈춥니다.")]
    private float scrollSpeed = 6f;

    [SerializeField, HideInInspector]
    private Animator upperSky;

    [SerializeField, HideInInspector]
    private Animator centerSky;

#if UNITY_EDITOR
    private SynchronizationContext playThread;
#endif

    // 화면 배치가 끝난 뒤 초기 속도 적용
    private void Start()
    {
#if UNITY_EDITOR
        playThread = SynchronizationContext.Current;
#endif
        ApplySpeed();
    }

    // 로컬 높이가 1인 배경의 월드 높이를 기준으로 재생 배율 설정
    private void ApplySpeed()
    {
        float height = transform.lossyScale.y;
        float rate = scrollSpeed * ScreenSeconds / height;
        upperSky.speed = rate;
        centerSky.speed = rate;
    }

#if UNITY_EDITOR
    // 인스펙터 변경을 에디터 메인 스레드에서 처리
    private void OnValidate()
    {
        playThread?.Post(PreviewSpeed, null);
    }

    // 플레이 중인 배경에만 변경값 적용
    private void PreviewSpeed(object state)
    {
        if (this == null)
        {
            return;
        }

        if (!Application.IsPlaying(gameObject))
        {
            return;
        }

        ApplySpeed();
    }
#endif
}
