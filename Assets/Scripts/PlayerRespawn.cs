using UnityEngine;
using UnityEngine.InputSystem;

// 기체 체력 0 시 사출, 적 탄 소거, 하단 중앙 좌표 고정 재등장 처리
public class PlayerRespawn : MonoBehaviour
{
    private const float MinSeconds = 0.001f;

    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private PlayerGuard playerGuard;

    [SerializeField]
    private PlayerMove playerMove;

    [SerializeField]
    private PlayerInput playerInput;

    [SerializeField]
    private EnemyBulletLoop bulletLoop;

    [SerializeField]
    private ShotLoop shotLoop;

    [SerializeField]
    private SpriteRenderer bodyRenderer;

    // 사출 후 재등장 시작까지 대기 시간 (초)
    [SerializeField]
    [Min(MinSeconds)]
    private float ejectSeconds = 0.45f;

    // 시작 좌표에서 도착 좌표까지 진입 시간 (초)
    [SerializeField]
    [Min(MinSeconds)]
    private float enterSeconds = 0.3f;

    // 재등장 시작 위치 비율 (플레이 영역 기준, 영역 밖 허용)
    [SerializeField]
    private Vector2 startRatio = new Vector2(0.5f, -0.06f);

    // 재등장 도착 위치 비율 (플레이 영역 기준)
    [SerializeField]
    private Vector2 targetRatio = new Vector2(0.5f, 0.18f);

    // 재등장 도착 직후 부여할 무적 시간 (초)
    [SerializeField]
    [Min(MinSeconds)]
    private float guardSeconds = 2.5f;

    private Vector2 startPoint;
    private Vector2 targetPoint;
    private float elapsedSeconds;
    private bool isEntering;

    // 체력 소진 알림 연결, 평시 비활성 대기
    private void Awake()
    {
        playerHealth.HealthEmpty += StartRespawn;
        enabled                   = false;
    }

    // 체력 소진 알림 해제
    private void OnDestroy()
    {
        playerHealth.HealthEmpty -= StartRespawn;
    }

    // 사출 시작: 기체 숨김, 옵션 숨김, 조작 잠금, 발사 취소, 적 탄 소거, 대기 진입
    public void StartRespawn()
    {
        playerGuard.SetLocked(true);
        bodyRenderer.enabled = false;
        playerInput.DeactivateInput();
        playerMove.StopMove();
        shotLoop.StopShot();
        shotLoop.SetOptions(false);
        bulletLoop.ClearBullets();
        elapsedSeconds = 0f;
        isEntering     = false;
        enabled        = true;
    }

    // 사출 대기, 재등장 진입 진행 호출
    private void Update()
    {
        float deltaTime = Time.deltaTime;

        StepRespawn(deltaTime);
    }

    // 현재 단계에 맞는 진행 함수 호출
    private void StepRespawn(float deltaTime)
    {
        if (isEntering)
        {
            StepEnter(deltaTime);
            return;
        }

        StepWait(deltaTime);
    }

    // 사출 대기 시간 누적, 만료 시 재등장 진입 시작
    private void StepWait(float deltaTime)
    {
        elapsedSeconds += deltaTime;

        if (elapsedSeconds >= ejectSeconds)
        {
            BeginEnter();
        }
    }

    // 체력 최대 복구, 하단 시작 좌표 배치, 기체, 옵션 표시
    private void BeginEnter()
    {
        Rect areaBounds      = playArea.Bounds;
        startPoint           = GetRatioPoint(areaBounds, startRatio);
        targetPoint          = GetRatioPoint(areaBounds, targetRatio);
        elapsedSeconds       = 0f;
        isEntering           = true;
        playerHealth.ResetHealth();
        transform.position   = startPoint;
        bodyRenderer.enabled = true;
        shotLoop.SetOptions(true);
    }

    // 플레이 영역 비율 좌표를 월드 좌표로 변환 (영역 밖 비율 허용)
    private Vector2 GetRatioPoint(Rect areaBounds, Vector2 ratio)
    {
        float pointX = Mathf.LerpUnclamped(areaBounds.xMin, areaBounds.xMax, ratio.x);
        float pointY = Mathf.LerpUnclamped(areaBounds.yMin, areaBounds.yMax, ratio.y);

        return new Vector2(pointX, pointY);
    }

    // 시작 좌표에서 도착 좌표까지 감속 보간 이동
    private void StepEnter(float deltaTime)
    {
        elapsedSeconds += deltaTime;
        float rawRatio  = elapsedSeconds / enterSeconds;
        float timeRatio = Mathf.Clamp01(rawRatio);

        if (timeRatio >= 1f)
        {
            FinishRespawn();
            return;
        }

        float moveRatio    = 2f * timeRatio - timeRatio * timeRatio;
        Vector2 nextPoint  = Vector2.Lerp(startPoint, targetPoint, moveRatio);
        transform.position = nextPoint;
        shotLoop.RefreshOptions();
    }

    // 도착 좌표 고정, 옵션 위치 갱신, 재등장 무적 시작, 조작 잠금 해제
    private void FinishRespawn()
    {
        transform.position = targetPoint;
        enabled            = false;
        shotLoop.RefreshOptions();
        playerGuard.SetLocked(false);
        playerGuard.StartGuardFor(guardSeconds);
        playerInput.ActivateInput();
    }
}
