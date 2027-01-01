using UnityEngine;
using UnityEngine.UI;

// 현재 점수 표시
public class ScoreView : MonoBehaviour
{
    [SerializeField]
    private Text scoreText;

    // 현재 점수를 글자로 바꿔 표시
    public void ShowScore(int currentScore)
    {
        string scoreLabel = currentScore.ToString();
        scoreText.text    = scoreLabel;
    }
}
