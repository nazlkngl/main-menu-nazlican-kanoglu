using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverPanel : MonoBehaviour
{
    public TMP_Text resultText, scoreText;
    public CanvasGroup group;

    public void Show(bool won, int score)
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
        resultText.text = won ? "YOU WIN" : "GAME OVER";
        scoreText.text = "Score  " + score;
        group.alpha = 0f;
        group.DOFade(1f, 0.4f).SetUpdate(true).SetLink(gameObject);
        transform.localScale = Vector3.one * 0.8f;
        transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    public void Restart() { Time.timeScale = 1f; SceneManager.LoadScene("Game"); }
    public void MainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}
