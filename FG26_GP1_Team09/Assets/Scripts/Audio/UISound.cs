using System.Collections;
using UnityEngine;


public class UISound : MonoBehaviour
{
[System.Serializable]
    public class Sound
    {
        public string sfxName;
        [Range(0f, 1f)] public float volume = 1f;
        public float delay;
    }

    [SerializeField] Sound[] sounds;

    public void PlayAll()
    {
        for (int i = 0; i < sounds.Length; i++) Play(i);
    }

    public void Play(int index)
    {
        if (index < 0 || index >= sounds.Length) return;
        StartCoroutine(PlayRoutine(sounds[index]));
    }

    IEnumerator PlayRoutine(Sound s)
    {
        if (s.delay > 0f) yield return new WaitForSecondsRealtime(s.delay);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySound(s.sfxName, s.volume);
    }

}