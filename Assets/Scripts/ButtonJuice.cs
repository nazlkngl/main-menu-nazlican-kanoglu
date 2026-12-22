using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonJuice : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    public Image glow;

    void Awake() => GetComponent<Button>().onClick.AddListener(Punch);
    void OnDisable()
    {
        transform.DOKill(true);
        if (glow == null) return;
        glow.DOKill();
        var c = glow.color;
        c.a = 0f;
        glow.color = c;
    }
    public void OnPointerEnter(PointerEventData e) => EventSystem.current.SetSelectedGameObject(gameObject);
    public void OnSelect(BaseEventData e) => SetGlow(1f, 0.2f);
    public void OnDeselect(BaseEventData e) => SetGlow(0f, 0.2f);

    void Punch()
    {
        SfxPlayer.Click();
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * 0.15f, 0.25f).SetUpdate(true);
    }

    void SetGlow(float alpha, float time)
    {
        if (glow == null) return;
        glow.DOKill();
        glow.DOFade(alpha, time).SetUpdate(true);
    }
}
