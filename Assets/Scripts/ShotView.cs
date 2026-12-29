using UnityEngine;

// 탄 그림 생성, 화면 표시
public class ShotView : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer shotTemplate;

    private SpriteRenderer[] shotSprites;
    private int shownCount;

    // 최대 탄 수만큼 표시 객체 준비
    public void PrepareView(int capacity)
    {
        shotSprites = new SpriteRenderer[capacity];

        for (int index = 0; index < capacity; index++)
        {
            CreateSprite(index);
        }
    }

    // 숨겨 둔 템플릿을 복제
    private void CreateSprite(int index)
    {
        SpriteRenderer sprite = Instantiate(shotTemplate, transform);
        shotSprites[index] = sprite;
    }

    // 활성 탄의 위치 반영 뒤 표시 구간 갱신
    public void ShowFrame(Vector2[] positions, Sprite[] images, int count)
    {
        ApplyImages(images, count);
        MoveSprites(positions, count);
        SetVisibility(shownCount, count, true);
        SetVisibility(count, shownCount, false);
        shownCount = count;
    }

    // 활성 탄의 그림 반영
    private void ApplyImages(Sprite[] images, int count)
    {
        for (int index = 0; index < count; index++)
        {
            shotSprites[index].sprite = images[index];
        }
    }

    // 비행 중인 탄의 월드 위치 표시
    private void MoveSprites(Vector2[] positions, int count)
    {
        for (int index = 0; index < count; index++)
        {
            shotSprites[index].transform.position = positions[index];
        }
    }

    // 표시 수가 달라진 구간만 변경
    private void SetVisibility(int from, int end, bool visible)
    {
        for (int index = from; index < end; index++)
        {
            shotSprites[index].enabled = visible;
        }
    }
}
