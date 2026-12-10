using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.InputSystem;

public class GameHud : MonoBehaviour
{
    public TMP_Text scoreText, timeText, livesText;
    public GameOverPanel gameOver;
    public int targetScore = 20;
    public float timeLeft = 90f;
    int score, lives = 3;
    bool ended;

    void Start() => Refresh();

    void Update()
    {
        if (ended || Time.timeScale == 0f) return;
        timeLeft -= Time.deltaTime;
        var k = Keyboard.current;
        // Temporary test keys until the platform gameplay exists
        if (k != null && k.cKey.wasPressedThisFrame) AddScore();
        if (k != null && k.hKey.wasPressedThisFrame) LoseLife();
        if (timeLeft <= 0f) End(false);
        Refresh();
    }

    public void AddScore()
    {
        if (ended) return;
        score++;
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * 0.35f, 0.3f);
        Refresh();
        if (score >= targetScore) End(true);
    }

    public void LoseLife()
    {
        if (ended) return;
        lives--;
        Refresh();
        if (lives <= 0) End(false);
    }

    void Refresh()
    {
        scoreText.text = "Score  " + score + " / " + targetScore;
        timeText.text = "Time  " + Mathf.CeilToInt(Mathf.Max(0f, timeLeft));
        livesText.text = "Lives  " + lives;
    }

    void End(bool won) { ended = true; gameOver.Show(won, score); }
}
