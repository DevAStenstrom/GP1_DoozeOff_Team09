using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Scene = Unity.VectorGraphics.Scene;

public class MiniGameSwitcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<string> gameScenes =  new List<string>();
    [SerializeField] private int maxGames;
    [SerializeField] List<TutorialData> miniGames = new List<TutorialData>();
    [SerializeField] string tutorialSceneName = "TutorialTest";
    [SerializeField] string resultsSceneName = "ScoreManager";
    public TutorialData CurrentGame { get; private set; }
    TutorialData lastGame;
    List<TutorialData> orderedGames = new List<TutorialData>();
    public static MiniGameSwitcher Instance
    {
        get
        {
            return instance;
        }
    }

    private static MiniGameSwitcher instance = null;
    
    void Awake ()
    {
        if (instance)
        {
            DestroyImmediate(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        // GetGameScenes();

        // foreach(var scene in miniGameScenes) if(SceneManager.GetActiveScene().name == scene) lastMinigame = scene;
    }

    private void GetGameScenes()
    {
        int sceneCount = SceneManager.sceneCount;
        for (int i = 0; i < sceneCount; i++)
        {
            gameScenes.Add(SceneManager.GetSceneAt(i).name);
        }

        foreach (var VARIABLE in gameScenes)
        {
            Debug.Log(VARIABLE);
        }
    }

    public void StartRandomMinigame()
    {
        var sm = ScoreManager.Instance;
        if (sm.PlayerCount > 0 && sm.GetRanking()[0].score >= sm.GetWinScore())
        {
            SceneManager.LoadScene(resultsSceneName);
            return;
        }

        CurrentGame = MoveDown();
        if (CurrentGame == null)
        {
            Debug.LogError("MiniGameSwitcher has no minigames assigned");
            return;
        }

        lastGame = CurrentGame;
        SceneManager.LoadScene(tutorialSceneName);
    }

    TutorialData PickGame()
    {
        if (miniGames.Count == 0) return null;

        var options = miniGames.FindAll(g => g != lastGame);
        if (options.Count == 0) options = miniGames;
        return options[Random.Range(0, options.Count)];
    }

    TutorialData MoveDown()
    {
        CheckIfEmpty();

        TutorialData newGame = orderedGames[0];
        orderedGames.RemoveAt(0);
        return newGame;
    }

    private void CheckIfEmpty()
    {
        if(orderedGames.Count > 0) return;

        orderedGames = new(miniGames);
    }
    
}
