using UnityEngine;
using DG.Tweening;

public class TitleBreathe : MonoBehaviour
{
    void Start() => transform.DOScale(1.05f, 2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
}
