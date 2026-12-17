using System;
using Unity.VisualScripting;
using UnityEngine;

public class TransitionEvents : MonoBehaviour
{
    public event Action EntryFinished;
    public event Action OutroFinished;
    [SerializeField] Animator animator;

    public void OnEntryFinished() => EntryFinished?.Invoke();
    public void OnOutroFinished() => OutroFinished?.Invoke();

    public void PlayOutroAnimation()
    {
        animator.Play("CloudIn");
    }
}
