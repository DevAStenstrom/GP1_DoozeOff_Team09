using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    //lists
    private List<AudioClip>  sfxClips;
    private List<AudioClip> musicClips;
    //arrays
    private AudioSource[] sfxSources;
    private AudioSource[] musicSources = new AudioSource[2];
    
    //serialized fields
    [SerializeField] private int totalAmountOfSfxAtOnce = 12;
    
    //private vars
    private GameObject cam;
    private AudioClip sceneMusic;
    
    
    
    private void Awake()
    {
        //make this accessable through Instance
        if (Instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);


        //gets all the sfx & music
        sfxClips = Resources.LoadAll<AudioClip>("SFX").ToList();
        musicClips = Resources.LoadAll<AudioClip>("Music").ToList();
        
        //setup audio sources for music
        for (int i = 0; i < 2; i++)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            musicSources[i] = source;
        }
        
        //setup audio sources for sfx
        sfxSources = new AudioSource[totalAmountOfSfxAtOnce];
        for (int i = 0; i < totalAmountOfSfxAtOnce; i++)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            sfxSources[i] = source;
        }
    }
    
    [CanBeNull]
    private AudioSource GetFreeSFXSoundSource()
    {
        //goes through each one and returns the source that is not playing anything else null
        foreach (AudioSource source in sfxSources)
        {
            if (source.isPlaying == false)
            {
                return source;
            }
        }

        return null;
    }
    
    [CanBeNull]
    private AudioSource GetFreeMusicSoundSource()
    {
        //same as GetFreeSFXSoundSource() but for music sources
        foreach (AudioSource source in musicSources)
        {
            if (source.isPlaying == false)
            {
                return source;
            }
        }

        return null;
    }

    public void PlayMusic(string MusicName)
    {
        //if the music source setup failed then return
        if (musicSources == null) 
        { 
            return; 
        }
        
        //gets a free source and if its null then get the first one in the array
        var source = GetFreeMusicSoundSource();
        if (source == null)
        {
            //music might be cut off
            source = musicSources[0];
        }
        
        //finds the clip in the array by the name if it does not exist then return
        var clip = musicClips.Find(x => x.name == MusicName);
        if (clip == null)
        {
            return;
        }
        //plays the clip
        PlayMusic(source,clip, 1f);
    }

    private void PlayMusic(AudioSource source, AudioClip clip, float volume = 1f)
    {
        //set up for the source 
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        
        //plays it
        source.Play();
    }

    public void PlaySound(string SFXname, float volume)
    {
        //if the sfx source setup failed then return
        if (sfxSources == null) 
        { 
            return; 
        }
        
        //gets a free source and if its null then get the first one in the array
        var source = GetFreeSFXSoundSource();
        if (source == null)
        {
            //sfx might be cut off
            source = sfxSources[0];
        }
        
        //finds the clip in the array by the name if it does not exist then return
        var clip = sfxClips.Find(x => x.name == SFXname);
        if (clip == null)
        {
            return;
        }
        //plays the clip with a slight pitch variation each time
        PlayOneClip(source,clip, volume, Random.Range(0.9f, 1.1f));
    }
    
    private void PlayOneClip(AudioSource source,AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        //set up for the source 
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        //plays it
        source.Play();
    }
    
    void OnEnable()
    {
        //finds the camera
        cam = GameObject.FindGameObjectWithTag("MainCamera");
        //sets the transform to the camera
        gameObject.transform.position = cam.transform.position;
    }
    
    void Update()
    {
        //sets the transform to the camera
        if(cam == null) cam = GameObject.FindGameObjectWithTag("MainCamera");
        else gameObject.transform.position = cam.transform.position;
    }
}
