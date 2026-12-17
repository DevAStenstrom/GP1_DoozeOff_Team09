using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    Dictionary<GameObject, PlayerCursor> cursorSlotPairs = new Dictionary<GameObject, PlayerCursor>();

    [SerializeField] List<GameObject> playerSlots;

    Image[] colorImages;
    TMP_Text[] texts;

    void Awake()
    {
        colorImages = new Image[playerSlots.Count];
        texts = new TMP_Text[playerSlots.Count];
        for (int i = 0; i < playerSlots.Count; i++)
        {
            colorImages[i] = playerSlots[i].transform.Find("PlayerColor").GetComponent<Image>();
            texts[i] = playerSlots[i].transform.Find("PlayerText").GetComponent<TMP_Text>();
        }
    }


    public void UpdateUI(IEnumerable<PlayerCursor> cursors)
    {
        for (int i = 0; i < playerSlots.Count; i++)
        {
            colorImages[i].color = Color.gray;
            texts[i].text = "Tryck B för att ansluta";
        }

        foreach (PlayerCursor c in cursors)
        {
            int i = c.PlayerID - 1;
            if (i < 0 || i >= playerSlots.Count) continue;

            colorImages[i].color = c.HoverColor;
            texts[i].text = $"Spelare {c.PlayerID}" + (c.Locked ? " - Redo" : "");
        }
    }
}
