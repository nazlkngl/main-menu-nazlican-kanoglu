using UnityEngine;
using UnityEngine.InputSystem;

// Moves the spirit inside the play field: A/D to move, Space to jump.
// The pivot is at the feet; platforms have their pivot at the top centre.
public class SpiritPlayer : MonoBehaviour
{
    public GameHud hud;
    public RectTransform[] platforms;
    public float speed = 560f, jumpSpeed = 1150f, gravity = 2700f;
    public float halfWidth = 740f, ceiling = 290f;

    public Vector2 Center => rect.anchoredPosition + Vector2.up * 50f;

    RectTransform rect;
    float velocityY;
    bool grounded;

    void Awake() => rect = (RectTransform)transform;

    void Update()
    {
        var k = Keyboard.current;
        if (k == null || !hud.IsPlaying) return;
        float dt = Mathf.Min(Time.deltaTime, 0.03f);

        float x = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (x != 0f) rect.localScale = new Vector3(x, 1f, 1f);

        if (grounded && k.spaceKey.wasPressedThisFrame)
        {
            velocityY = jumpSpeed;
            SfxPlayer.Jump();
        }

        Vector2 pos = rect.anchoredPosition;
        float oldY = pos.y;
        pos.x = Mathf.Clamp(pos.x + x * speed * dt, -halfWidth, halfWidth);
        velocityY -= gravity * dt;
        pos.y += velocityY * dt;
        if (pos.y > ceiling) { pos.y = ceiling; velocityY = Mathf.Min(velocityY, 0f); }

        grounded = false;
        if (velocityY <= 0f)
        {
            foreach (var p in platforms)
            {
                float top = p.anchoredPosition.y;
                bool above = Mathf.Abs(pos.x - p.anchoredPosition.x) < p.sizeDelta.x / 2f + 20f;
                if (!above || oldY < top - 0.5f || pos.y > top) continue;
                pos.y = top;
                velocityY = 0f;
                grounded = true;
                break;
            }
        }
        rect.anchoredPosition = pos;
    }
}
