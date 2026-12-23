using UnityEngine;
using DG.Tweening;
using TMPro;

public class GameHud : MonoBehaviour
{
    public TMP_Text scoreText, timeText, livesText;
    public GameOverPanel gameOver;
    public HitEffect hitEffect;
    public int targetScore = 20;
    public float timeLeft = 90f;
    int score, lives = 3;
    bool ended;

    public bool IsPlaying => !ended && Time.timeScale > 0f;

    void Start() => Refresh();

    void Update()
    {
        if (ended || Time.timeScale == 0f) return;
        int before = Mathf.CeilToInt(timeLeft);
        timeLeft -= Time.deltaTime;
        // The last 10 seconds tick visibly
        if (timeLeft <= 10f && Mathf.CeilToInt(timeLeft) != before) Pop(timeText);
        if (timeLeft <= 0f) End(false);
        Refresh();
    }

    public void AddScore()
    {
        if (ended) return;
        score++;
        Pop(scoreText);
        Refresh();
        if (score >= targetScore) End(true);
    }

    public void LoseLife()
    {
        if (ended) return;
        lives--;
        SfxPlayer.Hurt();
        Pop(livesText);
        if (hitEffect != null) hitEffect.Play();
        Refresh();
        if (lives <= 0) End(false);
    }

    void Pop(TMP_Text text)
    {
        text.transform.DOKill(true);
        text.transform.DOPunchScale(Vector3.one * 0.35f, 0.3f).SetLink(text.gameObject);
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
