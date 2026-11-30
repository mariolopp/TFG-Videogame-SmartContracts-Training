using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeeWarningFeedback : MonoBehaviour
{
    private static readonly AnimationCurve FeeWarningScale = new(
        new Keyframe(0f, 1f),
        new Keyframe(0.15f, 1.45f),
        new Keyframe(0.37f, 0.9f),
        new Keyframe(0.60f, 1.2f),
        new Keyframe(0.82f, 0.98f),
        new Keyframe(1f, 1f));

    [SerializeField] private Image feeBagIcon;
    [SerializeField] private TMP_Text feeDisplayText;

    private Coroutine feeWarningCoroutine;
    private Vector3 feeBagBaseScale;
    private Color feeBagBaseColor;
    private Color feeTextBaseColor;

    public void Play()
    {
        if (!isActiveAndEnabled || feeBagIcon == null || feeDisplayText == null) return;

        if (feeWarningCoroutine != null)
        {
            StopCoroutine(feeWarningCoroutine);
        }
        else
        {
            feeBagBaseScale = feeBagIcon.rectTransform.localScale;
            feeBagBaseColor = feeBagIcon.color;
            feeTextBaseColor = feeDisplayText.color;
        }

        feeWarningCoroutine = StartCoroutine(AnimateFeeWarning());
    }

    private IEnumerator AnimateFeeWarning()
    {
        const float duration = 0.7f;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / duration;
            float scale = FeeWarningScale.Evaluate(progress);
            float tint = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.45f, 1f, progress));
            ApplyFeeWarning(scale, tint);
            yield return null;
        }

        ApplyFeeWarning(1f, 0f);
        feeWarningCoroutine = null;
    }

    private void ApplyFeeWarning(float scale, float tint)
    {
        if (feeBagIcon != null)
        {
            float widthScale = 1f + (scale - 1f) * 0.5f;
            feeBagIcon.rectTransform.localScale = Vector3.Scale(feeBagBaseScale, new Vector3(widthScale, scale, 1f));
            feeBagIcon.color = Color.Lerp(feeBagBaseColor, new Color(1f, 1f, 1f, feeBagBaseColor.a), tint);
        }

        if (feeDisplayText != null)
        {
            feeDisplayText.color = Color.Lerp(feeTextBaseColor, new Color(1f, 0.25f, 0.25f, feeTextBaseColor.a), tint);
        }
    }

    private void OnDisable()
    {
        if (feeWarningCoroutine == null) return;

        StopCoroutine(feeWarningCoroutine);
        feeWarningCoroutine = null;
        ApplyFeeWarning(1f, 0f);
    }
}
