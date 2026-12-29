using UnityEngine;

// 서브샷 설정 (탄 줄마다 옵션 1개)
[CreateAssetMenu(menuName = "Shots/Sub Shot Data")]
public class SubShotData : ShotPattern
{
    // 옵션에 표시할 그림
    [SerializeField]
    private Sprite optionImage;

    public Sprite OptionImage => optionImage;
}
