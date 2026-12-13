using PrimeTween;
using UnityEngine;

// Called from an MMF_Events feedback on the buttons. Fades the whole menu out with PrimeTween.
public class MenuTween : MonoBehaviour
{
    public CanvasGroup group;
    public float fadeDuration = 0.35f;

    public void FadeOut()
    {
        Tween.Alpha(group, 0f, fadeDuration, useUnscaledTime: true);
    }
}
