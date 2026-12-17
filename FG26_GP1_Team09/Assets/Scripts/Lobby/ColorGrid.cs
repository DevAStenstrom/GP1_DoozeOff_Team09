using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorGrid : MonoBehaviour
{
    [SerializeField] Image[] tiles;
    [SerializeField] Color[] palette;
    [SerializeField] int columns = 4;

    int[] owner;

    public Vector3 TilePosition(int i) => tiles[i].rectTransform.position;
    public Color GetColor(int i) => palette[i];

    void Awake()
    {
        owner = new int[palette.Length];
        for (int i = 0; i < tiles.Length; i++) Refresh(i);
    }
    
    void Refresh(int i)
    {
        Color c = palette[i];
        // if (owner[i] != 0) c = new Color(c.r * , c.g , c.b , c.a);
        tiles[i].color = c;
    }

    public int FirstFree()
    {
        for (int i = 0; i < owner.Length; i++) if (owner[i] == 0) return i;
        return 0;
    }

    public int Move(int index, Vector2Int dir)
    {
        int rows = Mathf.CeilToInt(tiles.Length / (float)columns);
        int col = Mathf.Clamp(index % columns + dir.x, 0, columns - 1);
        int row = Mathf.Clamp(index / columns - dir.y, 0, rows - 1);
        int n = row * columns + col;
        return n < tiles.Length ? n : index;
    }

    public bool TryClaim(int index, int playerID)
    {
        if (owner[index] != 0) return false;
        owner[index] = playerID;
        return true;
    }

    public void Release(int index, int playerID)
    {
        if (owner[index] == playerID) owner[index] = 0;
    }

    public void RemapOwners(Dictionary<int, int> map)
    {
        for (int i = 0; i < owner.Length; i++) 
        {
            if (owner[i] != 0 && map.TryGetValue(owner[i], out int newID)) owner[i] = newID;
        }
    }
    public void ClearAll()
    {
        if (owner == null) return;

        for (int i = 0; i < owner.Length; i++)
        {
            owner[i] = 0;
            Refresh(i);
        }
    }
}