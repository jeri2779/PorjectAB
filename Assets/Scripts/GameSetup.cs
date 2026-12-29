using UnityEngine;

// 씬 초기화, 기체 조작 초기화
public class GameSetup : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private PlayAreaLayout areaLayout;

    [SerializeField]
    private AreaKeeper areaKeeper;

    [SerializeField]
    private PlayerMove playerMove;

    [SerializeField]
    private HitPointView pointView;

    [SerializeField]
    private ShotLoop shotLoop;

    // 화면 배치, 이동 범위 준비, 이동 알림 연결
    private void Awake()
    {
        Rect bounds = playArea.Bounds;

        areaLayout.FitLayout(bounds);
        areaKeeper.Prepare(bounds);
        playerMove.MoveChanged += areaKeeper.SetRunning;
        playerMove.MoveChanged += shotLoop.SetMoving;
        shotLoop.PrepareShots(bounds);
    }

    // 이동 알림 해제 뒤 기체 조작 초기화
    private void OnDisable()
    {
        playerMove.MoveChanged -= areaKeeper.SetRunning;
        playerMove.MoveChanged -= shotLoop.SetMoving;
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
