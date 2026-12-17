using TMPro;
using UnityEngine;

// Script that handles the distance and shows it in the UI.
public class AutoRunDistance : MonoBehaviour
{

    [SerializeField] TMP_Text distanceText;
    [SerializeField] float topMargin = 20f;
    [SerializeField] float sideMargin = 20f;

    // If we are playing in multiplayer we want to change the position of the distance text from the top right corner to the top middle.
    public void SetLayout(bool multiplayer)
    {
        RectTransform rect = distanceText.rectTransform;
    
        if (multiplayer)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -topMargin);
            distanceText.alignment = TextAlignmentOptions.Top;
        }
        else
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-sideMargin, -topMargin);
            distanceText.alignment = TextAlignmentOptions.TopRight;
        }
    }

    public float Distance { get; private set; }
    public bool IsRunning { get; set; } = true;
   
   // If player isn't running we stop calculating their distance and don't change the UI from what it last showed.
    void Update()
    {
        if (!IsRunning)
        {
            return;
        }

        Distance += Mathf.Abs(AutoRunGameSpeed.Speed) * Time.deltaTime;     // Otherwise if player is running we continue updating distance.
        distanceText.text = $"{Mathf.FloorToInt(Distance)} m";              // Updating UI text to show how far player has ran.
    }
}
