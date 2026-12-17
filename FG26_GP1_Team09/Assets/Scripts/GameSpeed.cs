using System;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class GameSpeed : MonoBehaviour
{
    [InfoBox("1 = Lower game speed", EInfoBoxType.Normal)]
    [InfoBox("2 = Reset game speed", EInfoBoxType.Normal)]
    [InfoBox("3 = Increase game speed", EInfoBoxType.Normal)]
    [InfoBox("R = Reset current game", EInfoBoxType.Normal)]
    [InfoBox("M = Go to Main menu", EInfoBoxType.Normal)]
    [InfoBox("S = Skip Minigame", EInfoBoxType.Normal)]
    
    //serializedfield
    [SerializeField] private TMP_Text timerText;
    
    //public vars
    public float currentTimeScale = 1;
    
    //private vars
    private float lastTimeScale = 1;

    public string[] scenes = new[] { "ConfirmDenyScene", "HoleInTheWallGame", "Boat REWORK", "AutoRunGameScene 1" };
    
    void Update()
    {
        //updates the currentTimeScale variable
        currentTimeScale = Time.timeScale;
        //if num1 or num3 decrease or increase the speed and clamp it to 0.25f to 10f
        //if num2 then reset the speed to 1

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            Time.timeScale = 0;
        }
        if (Keyboard.current.numpad1Key.wasPressedThisFrame|| Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Time.timeScale = Mathf.Clamp(Time.timeScale - 0.25f, 0.25f, 20f);
        }
        if (Keyboard.current.numpad3Key.wasPressedThisFrame || Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            Time.timeScale = Mathf.Clamp(Time.timeScale + 0.25f, 0.25f, 20f);;
        }
        if (Keyboard.current.numpad2Key.wasPressedThisFrame || Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Time.timeScale = Time.timeScale = 1;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("RegisterTest");
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("TutorialTest");
        }

        //if the current timescale is not the last timescale then set the last to the current and activate & update the text 
        if (currentTimeScale != lastTimeScale)
        {
            
            timerText.gameObject.SetActive(true);
            lastTimeScale.DoFloat(Time.timeScale, 0.2f, v => lastTimeScale = v);
            timerText.text = "Game Speed : x" + lastTimeScale.ToString("0.00");;
            lastTimeScale = currentTimeScale;
            
        }
        //if the timescale is 1 then hide the text
        if (currentTimeScale == 1)
        {
            timerText.gameObject.SetActive(false);
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(scenes[0]);
        }
        
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(scenes[1]);
        }
        
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(scenes[2]);
        }
        
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(scenes[3]);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1;
    }
}
