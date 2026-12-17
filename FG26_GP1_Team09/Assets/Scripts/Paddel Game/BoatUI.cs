using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoatUI : MonoBehaviour
{
    public TMP_Text label;
    public Image image;

    public void Setup(PlayerData data, Sprite shape)
    {
        label.text = $"P{data.playerID}";
        label.color = data.color;
        image.color = data.color;
        image.sprite = shape;
    }
}
