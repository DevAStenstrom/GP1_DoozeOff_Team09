using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class StartCountdown : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] int from = 3;
    [SerializeField] float stepSeconds = 1f;
    [SerializeField] string goText = "KÖR!";
    [SerializeField] float goHoldSeconds = 0.6f;

    public event Action<int> Ticked;
    public event Action Finished;

    public bool Running { get; private set; }
    Coroutine routine;

    void Awake() => label.gameObject.SetActive(false);

    public void Begin()
    {
        Cancel();
        routine = StartCoroutine(Run());
    }

    public void Cancel()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        Running = false;
        label.gameObject.SetActive(false);
    }

    IEnumerator Run()
    {
        Running = true;
        label.gameObject.SetActive(true);

        for (int i = from; i > 0; i--)
        {
            label.text = i.ToString();
            Ticked?.Invoke(i);
            AudioManager.Instance.PlaySound("ClockTick", 0.1f);
            yield return new WaitForSecondsRealtime(stepSeconds);
        }

        label.text = goText;
        Ticked?.Invoke(0);
        Running = false;
        Finished?.Invoke();
        AudioManager.Instance.PlaySound("RaceStart", 0.1f);

        yield return new WaitForSecondsRealtime(goHoldSeconds);
        label.gameObject.SetActive(false);
        routine = null;
    }
}