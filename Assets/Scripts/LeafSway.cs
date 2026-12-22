using UnityEngine;
using DG.Tweening;

// Swings a hanging branch gently around its top, like in a light wind.
public class LeafSway : MonoBehaviour
{
    public float angle = 1.2f, duration = 3f;
    [Range(0f, 1f)] public float startOffset;

    void Start()
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, -angle);
        transform.DOLocalRotate(new Vector3(0f, 0f, angle), duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject)
            .Goto(startOffset * duration, true);
    }
}
