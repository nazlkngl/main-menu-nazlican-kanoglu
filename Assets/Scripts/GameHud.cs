using UnityEngine;
using DG.Tweening;
using TMPro;

public class GameHud : MonoBehaviour
{
    public TMP_Text scoreText, timeText, livesText;
    public GameOverPanel gameOver;
    public int targetScore = 20;
    public float timeLeft = 90f;
    int score, lives = 3;
    bool ended;

    public bool IsPlaying => !ended && Time.timeScale > 0f;

    void Start() => Refresh();

    void Update()
    {
        if (ended || Time.timeScale == 0f) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) End(false);
        Refresh();
    }

    public void AddScore()
    {
        if (ended) return;
        score++;
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.35f, 0.3f).SetLink(scoreText.gameObject);
        Refresh();
        if (score >= targetScore) End(true);
    }

    public void LoseLife()
    {
        if (ended) return;
        lives--;
        SfxPlayer.Hurt();
        Refresh();
        if (lives <= 0) End(false);
    }

    void Refresh()
    {
        scoreText.text = "Score  " + score + " / " + targetScore;
        timeText.text = "Time  " + Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        livesText.text = "Lives  " + lives;
    }

    void End(bool won)
    {
        ended = true;
        if (won) SfxPlayer.Win(); else SfxPlayer.Lose();
        gameOver.Show(won, score);
    }
}
