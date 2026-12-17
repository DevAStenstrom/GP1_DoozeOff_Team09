using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(menuName = "Game/Tutorial Data", fileName = "NewTutorialData")]
public class TutorialData : ScriptableObject
{
    [SerializeField] string sceneName;
    [SerializeField] string gameName;
    [SerializeField, TextArea] string gameBio;
    [SerializeField] VideoClip videoTutorial;
    [SerializeField] VideoClip videoTutoriaController;

    public string SceneName => sceneName;
    public string GameName => gameName;
    public string GameBio => gameBio;
    public VideoClip VideoTutorial => videoTutorial;
    public VideoClip VideoTutorialController => videoTutoriaController;

}