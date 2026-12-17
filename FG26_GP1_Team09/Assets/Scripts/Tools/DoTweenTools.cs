using System;
using DG.Tweening;
using UnityEngine;

public static class DoTweenTools
{
    /// <summary>
    /// Use like "float.DoFloat(to, duration, v => float = v)";
    /// </summary>
    public static Tween DoFloat(this float from, float to, float duration, Action<float> onUpdate = null, Action onStart = null, Action onComplete = null, Ease ease = Ease.Linear, GameObject linkTarget = null)
    {
        float value = from;

        Tween tween = DOTween.To(() => value, x => value = x, to, duration)
            .SetEase(ease)
            .OnStart(() => onStart?.Invoke())
            .OnUpdate(() => onUpdate?.Invoke(value))
            .OnComplete(() => onComplete?.Invoke());
        
        if(linkTarget != null)
            tween.SetLink(linkTarget);
        
        return tween;
    }
}
