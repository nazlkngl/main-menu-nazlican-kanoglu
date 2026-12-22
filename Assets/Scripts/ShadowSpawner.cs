using UnityEngine;

// Shadows fall from above. Touching one costs a life.
public class ShadowSpawner : MonoBehaviour
{
    public GameHud hud;
    public SpiritPlayer player;
    public RectTransform[] shadows;
    public float fallSpeed = 240f, halfWidth = 700f;
    public float topY = 480f, bottomY = -340f;
    public float touchDistance = 60f, safeTime = 1.5f;

    float safeUntil;

    void Start()
    {
        for (int i = 0; i < shadows.Length; i++) Restart(shadows[i], i * 400f);
    }

    void Update()
    {
        if (!hud.IsPlaying) return;
        foreach (var s in shadows)
        {
            s.anchoredPosition += Vector2.down * fallSpeed * Time.deltaTime;
            if (s.anchoredPosition.y < bottomY) { Restart(s, 0f); continue; }
            if (Time.time < safeUntil) continue;
            if (Vector2.Distance(s.anchoredPosition, player.Center) > touchDistance) continue;
            safeUntil = Time.time + safeTime;
            Restart(s, 0f);
            hud.LoseLife();
            if (!hud.IsPlaying) return;
        }
    }

    void Restart(RectTransform shadow, float extraHeight)
    {
        shadow.anchoredPosition = new Vector2(Random.Range(-halfWidth, halfWidth), topY + extraHeight);
    }
}
