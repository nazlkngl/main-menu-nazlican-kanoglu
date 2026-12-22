using UnityEngine;

// Plays the short UI and gameplay sounds. One per scene.
[RequireComponent(typeof(AudioSource))]
public class SfxPlayer : MonoBehaviour
{
    public AudioClip click, collect, jump, hurt, win, lose;

    static SfxPlayer current;
    AudioSource source;

    void Awake()
    {
        current = this;
        source = GetComponent<AudioSource>();
    }

    public static void Click() { if (current != null) current.Play(current.click); }
    public static void Collect() { if (current != null) current.Play(current.collect); }
    public static void Jump() { if (current != null) current.Play(current.jump); }
    public static void Hurt() { if (current != null) current.Play(current.hurt); }
    public static void Win() { if (current != null) current.Play(current.win); }
    public static void Lose() { if (current != null) current.Play(current.lose); }

    void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip);
    }
}
