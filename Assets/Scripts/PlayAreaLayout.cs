using UnityEngine;

public class PlayAreaLayout : MonoBehaviour
{
    private const float ScreenRatio = 4f / 3f;

    [SerializeField]
    private Camera gameCamera;

    [SerializeField]
    private SpriteRenderer skyBackground;

    [SerializeField]
    private SpriteMask shotMask;

    // 플레이 영역 기준 화면 배치
    public void FitLayout(Rect area)
    {
        FitCamera(area);
        FitBackground(area);
        FitMask(area);
    }

    // 배경에서 독립된 탄 표시 영역
    private void FitMask(Rect area)
    {
        Vector2 spriteSize = shotMask.sprite.bounds.size;
        float scaleX = area.width / spriteSize.x;
        float scaleY = area.height / spriteSize.y;

        shotMask.transform.position = area.center;
        shotMask.transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    // 플레이 영역이 화면 왼쪽에 오도록 카메라 조정
    private void FitCamera(Rect area)
    {
        float halfHeight = area.height / 2f;
        float halfWidth = halfHeight * ScreenRatio;
        Vector3 position = gameCamera.transform.position;

        position.x = area.xMin + halfWidth;
        position.y = area.center.y;

        gameCamera.orthographicSize = halfHeight;
        gameCamera.transform.position = position;
    }

    // 플레이 영역에 맞춰 배경 위치, 크기 조정
    private void FitBackground(Rect area)
    {
        Vector2 spriteSize = skyBackground.sprite.bounds.size;
        float scaleX = area.width / spriteSize.x;
        float scaleY = area.height / spriteSize.y;

        skyBackground.transform.position = area.center;
        skyBackground.transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }
}
