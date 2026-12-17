using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance { get; private set; }

    [SerializeField, Range(0f, 1f)] float volume = 0.6f;
    [SerializeField] float defaultFade = 1f;
    [SerializeField] AudioClip startingTrack;

    readonly AudioSource[] sources = new AudioSource[2];
    readonly float[] target = new float[2];
    int active;
    float fadeSpeed = 1f;
    AudioClip currentClip;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < 2; i++)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = true;
            s.spatialBlend = 0f; 
            s.volume = 0f;
            s.ignoreListenerPause = true; 
            sources[i] = s;
        }
    }

    void Start()
    {
        if (Instance != this) return; 
        if (startingTrack != null) Play(startingTrack, 0f);
    }

    void Update()
    {
        for (int i = 0; i < 2; i++)
        {
            AudioSource s = sources[i];
            s.volume = Mathf.MoveTowards(s.volume, target[i], fadeSpeed * Time.unscaledDeltaTime);
            if (s.isPlaying && s.volume <= 0f && target[i] <= 0f) s.Stop();
        }
    }

    public void Play(AudioClip clip, float fade = -1f)
    {
        if (clip == null) return;
        if (fade < 0f) fade = defaultFade;
        if (clip == currentClip && sources[active].isPlaying) return;

        target[active] = 0f;
        active = 1 - active;
        currentClip = clip;

        AudioSource s = sources[active];
        s.Stop();
        s.clip = clip;
        s.volume = 0f;
        s.Play();
        target[active] = volume;

        fadeSpeed = fade <= 0f ? 1000f : volume / fade;
    }

    public void Stop(float fade = -1f)
    {
        if (fade < 0f) fade = defaultFade;
        currentClip = null;
        target[0] = target[1] = 0f;
        fadeSpeed = fade <= 0f ? 1000f : volume / fade;
    }

    public void SetVolume(float v)
    {
        volume = Mathf.Clamp01(v);
        if (currentClip != null) target[active] = volume;
        fadeSpeed = 1000f;
    }
}