using UnityEngine;
using TMPro;

// Script that applies the players color, shape and their label for them once it gets that information from the setup script
public class AutoRunPlayerColor : MonoBehaviour
{
    [SerializeField] Renderer[] playerToColor;
    [SerializeField] TMP_Text playerIdLabel; 
    [SerializeField] SpriteRenderer shapeIcon;

    // Applies the correct color for each player and paints them that color
    public void ApplyColor(Color color)
    {
        foreach (Renderer r in playerToColor)
        {
            Material mat = r.material;

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
            else
            {
                mat.color = color;
            }
        }
    }
    
    // Sets the correct label for each player depending on their corresponding ID (P1, P2, P3 etc.)
    public void SetPlayerIdLabel(int playerID, Color color)
    {
        playerIdLabel.text = $"P{playerID}";
        playerIdLabel.color = color;
    }

    // Sets the correct shape for each player that is connected to a color (if you are blue you get star, if you are orange you get square etc.)
    public void SetShape(Sprite shape, Color color)
    {
        shapeIcon.sprite = shape;
        shapeIcon.color = color;
        shapeIcon.enabled = shape != null;
    }
}
