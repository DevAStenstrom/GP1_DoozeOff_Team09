using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[System.Serializable]
public class PlayerData
{
    public int playerID;
    public int score;
    public int Health;
    public Image healthImage = null;
    public InputDevice device;
    public int colorIndex = -1;
    public Color color;
}