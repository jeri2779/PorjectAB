using UnityEngine;

// 씬 초기화, 기체 조작 초기화
public class GameSetup : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private PlayAreaLayout areaLayout;

    [SerializeField]
    private PlayerMove playerMove;

    [SerializeField]
    private HitPointView pointView;

    // 화면 배치, 이동 범위 준비
    private void Awake()
    {
        Rect bounds = playArea.Bounds;

        areaLayout.FitLayout(bounds);
        playerMove.Prepare(bounds);
    }

    // 벽 접촉 복원
    private void OnEnable()
    {
        playerMove.SyncContact();
    }

    // 기체 조작 초기화
    private void OnDisable()
    {
        ResetPlayer();
    }

    // 기체 조작 초기화 (씬 종료로 기체가 먼저 지워졌으면 생략)
    private void ResetPlayer()
    {
        if (playerMove == null)
        {
            return;
        }

        playerMove.StopMove();
        pointView.SetVisible(false);
    }
}
