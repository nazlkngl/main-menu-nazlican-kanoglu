using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Feedback when a shadow hits the spirit: shake, red flash and a blinking spirit.
public class HitEffect : MonoBehaviour
{
    public RectTransform playField;
    public Image redFlash, spirit;
    public float shakeStrength = 35f, flashAlpha = 0.5f;

    public void Play()
    {
        // SetUpdate(true): it also plays on the last life, when the game stops
        playField.DOKill(true);
        playField.DOShakeAnchorPos(0.4f, shakeStrength, 25).SetUpdate(true).SetLink(playField.gameObject);

        redFlash.DOKill();
        redFlash.color = new Color(1f, 0.05f, 0.1f, flashAlpha);
        redFlash.DOFade(0f, 0.5f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(redFlash.gameObject);

        // Blinks as long as the spirit is safe from a second hit (1.5 s)
        spirit.DOKill();
        spirit.color = Color.white;
        spirit.DOColor(new Color(1f, 0.25f, 0.3f), 0.15f).SetLoops(10, LoopType.Yoyo).SetUpdate(true).SetLink(spirit.gameObject);
    }
}
