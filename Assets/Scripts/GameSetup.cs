using UnityEngine;

// 씬 초기화, 입력 연결 관리
public class GameSetup : MonoBehaviour
{
    [SerializeField]
    private PlayArea playArea;

    [SerializeField]
    private PlayAreaLayout areaLayout;

    [SerializeField]
    private InputReader inputReader;

    [SerializeField]
    private PlayerMove playerMove;

    [SerializeField]
    private HitPointView pointView;

    // 화면 배치, 입력 액션, 이동 범위 준비
    private void Awake()
    {
        Rect bounds = playArea.Bounds;

        areaLayout.FitLayout(bounds);
        inputReader.Prepare();
        playerMove.Prepare(bounds);
    }

    // 벽 접촉 복원 후 초기 입력 전달
    private void OnEnable()
    {
        playerMove.SyncContact();

        inputReader.MoveChanged += playerMove.SetMove;
        inputReader.FocusChanged += playerMove.SetFocus;
        inputReader.FocusChanged += pointView.SetVisible;

        inputReader.StartInput();
    }

    // 입력 연결 해제, 기체 조작 초기화
    private void OnDisable()
    {
        inputReader.StopInput();

        inputReader.MoveChanged -= playerMove.SetMove;
        inputReader.FocusChanged -= playerMove.SetFocus;
        inputReader.FocusChanged -= pointView.SetVisible;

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
