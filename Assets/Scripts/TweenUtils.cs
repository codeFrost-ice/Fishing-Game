using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TweenUtils : MonoBehaviour
{
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private readonly Dictionary<RectTransform, Coroutine> runningTweens = new();

    /// <summary>从 offset 处滑入到原位（以 RectTransform.anchoredPosition 为基准）</summary>
    public Coroutine SlideIn(RectTransform target, Vector2 offset, float duration = 0.25f, Action onComplete = null)
    {
        Vector2 to = target.anchoredPosition;
        return Slide(target, to + offset, to, duration, onComplete);
    }

    /// <summary>从原位滑出到 offset 处</summary>
    public Coroutine SlideOut(RectTransform target, Vector2 offset, float duration = 0.25f, Action onComplete = null)
    {
        Vector2 from = target.anchoredPosition;
        return Slide(target, from, from + offset, duration, onComplete);
    }

    /// <summary>停止指定目标上正在播放的补间（不会触发 onComplete）</summary>
    public void Stop(RectTransform target)
    {
        if (runningTweens.TryGetValue(target, out Coroutine routine) && routine != null)
        {
            StopCoroutine(routine);
        }
        runningTweens.Remove(target);
    }

    public Coroutine Slide(RectTransform target, Vector2 from, Vector2 to, float duration, Action onComplete)
    {
        Stop(target);
        Coroutine routine = StartCoroutine(SlideRoutine(target, from, to, duration, onComplete));
        runningTweens[target] = routine;
        return routine;
    }

    private IEnumerator SlideRoutine(RectTransform targetUI, Vector2 from, Vector2 to, float duration, Action onComplete)
    {
        targetUI.anchoredPosition = from;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;      // 用非缩放时间，暂停(timeScale=0)时也能播
            float t = ease.Evaluate(Mathf.Clamp01(elapsed / duration));
            targetUI.anchoredPosition = Vector2.LerpUnclamped(from, to, t);
            yield return null;
        }
        targetUI.anchoredPosition = to;
        runningTweens.Remove(targetUI);
        onComplete?.Invoke();
    }
}
