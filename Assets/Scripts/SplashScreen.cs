using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    public Image fill;

    void Start()
    {
        fill.fillAmount = 0f;
        DOTween.Sequence()
            .Append(fill.DOFillAmount(1f, 2.5f))
            .Append(fill.transform.parent.DOPunchScale(Vector3.one * 0.1f, 0.3f))
            .AppendInterval(0.2f)
            .OnComplete(() => SceneManager.LoadScene("MainMenu"))
            .SetLink(gameObject);
    }
}
