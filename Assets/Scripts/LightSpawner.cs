using UnityEngine;
using DG.Tweening;

// Keeps a few lights on the platforms and gives a point when the spirit touches one.
public class LightSpawner : MonoBehaviour
{
    public GameHud hud;
    public SpiritPlayer player;
    public RectTransform[] lights;
    public Vector2[] spots;
    public float touchDistance = 80f;

    int[] spotOfLight;

    void Start()
    {
        spotOfLight = new int[lights.Length];
        for (int i = 0; i < lights.Length; i++) spotOfLight[i] = -1;
        for (int i = 0; i < lights.Length; i++) Place(i);
    }

    void Update()
    {
        if (!hud.IsPlaying) return;
        for (int i = 0; i < lights.Length; i++)
        {
            if (Vector2.Distance(lights[i].anchoredPosition, player.Center) > touchDistance) continue;
            SfxPlayer.Collect();
            Place(i);
            hud.AddScore();
            if (!hud.IsPlaying) return;
        }
    }

    // Moves a light to a random spot that no light is using now
    void Place(int light)
    {
        int spot;
        do spot = Random.Range(0, spots.Length);
        while (System.Array.IndexOf(spotOfLight, spot) >= 0);
        spotOfLight[light] = spot;

        lights[light].anchoredPosition = spots[spot];
        lights[light].DOKill();
        lights[light].localScale = Vector3.zero;
        lights[light].DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
