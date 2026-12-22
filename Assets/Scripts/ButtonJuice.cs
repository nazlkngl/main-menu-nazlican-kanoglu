using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonJuice : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image glow;
    public float hoverScale = 1.2f;

    float size = 1f;

    void Awake() => GetComponent<Button>().onClick.AddListener(Punch);
    void OnDisable()
    {
        transform.DOKill();
        size = 1f;
        transform.localScale = Vector3.one;
        if (glow == null) return;
        glow.DOKill();
        var c = glow.color;
        c.a = 0f;
        glow.color = c;
    }
    public void OnPointerEnter(PointerEventData e)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
        Resize(hoverScale, Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData e) => Resize(1f, Ease.OutQuad);

    // Keyboard selection looks the same as the mouse hover
    public void OnSelect(BaseEventData e)
    {
        Resize(hoverScale, Ease.OutBack);
        SetGlow(1f, 0.2f);
    }

    public void OnDeselect(BaseEventData e)
    {
        Resize(1f, Ease.OutQuad);
        SetGlow(0f, 0.2f);
    }

    void Resize(float target, Ease ease)
    {
        if (Mathf.Approximately(size, target)) return;
        size = target;
        transform.DOKill();
        transform.DOScale(size, 0.25f).SetEase(ease).SetUpdate(true).SetLink(gameObject);
    }

    void Punch()
    {
        SfxPlayer.Click();
        transform.DOKill();
        transform.localScale = Vector3.one * size;
        transform.DOPunchScale(Vector3.one * 0.15f, 0.25f).SetUpdate(true).SetLink(gameObject);
    }

    void SetGlow(float alpha, float time)
    {
        if (glow == null) return;
        glow.DOKill();
        glow.DOFade(alpha, time).SetUpdate(true).SetLink(gameObject);
    }
}
