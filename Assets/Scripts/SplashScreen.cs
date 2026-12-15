using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    public Image fill;
    public RectTransform logo;
    public CanvasGroup logoGroup;
    public CanvasGroup fadeOverlay;

    void Start()
    {
        if (logoGroup == null && logo != null)
        {
            logoGroup = logo.GetComponent<CanvasGroup>();
            if (logoGroup == null) logoGroup = logo.gameObject.AddComponent<CanvasGroup>();
        }
        if (fadeOverlay == null)
        {
            GameObject go = GameObject.Find("FadeOverlay");
            if (go != null) fadeOverlay = go.GetComponent<CanvasGroup>();
        }

        fill.fillAmount = 0f;
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.one * 0.6f;
        fadeOverlay.alpha = 0f;

        DOTween.Sequence()
            .Append(logoGroup.DOFade(1f, 0.8f))
            .Join(logo.DOScale(1f, 0.8f).SetEase(Ease.OutBack))
            .Append(fill.DOFillAmount(1f, 2.5f))
            .Append(fill.transform.parent.DOPunchScale(Vector3.one * 0.1f, 0.3f))
            .Join(logo.DOPunchScale(Vector3.one * 0.05f, 0.3f))
            .Append(fadeOverlay.DOFade(1f, 0.6f))
            .OnComplete(() => SceneManager.LoadScene("MainMenu"))
            .SetLink(gameObject);
    }
}