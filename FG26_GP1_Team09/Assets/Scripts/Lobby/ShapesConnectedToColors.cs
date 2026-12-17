using UnityEngine;

[CreateAssetMenu(fileName = "ShapesConnectedToColors", menuName = "Scriptable Objects/ShapesConnectedToColors")]
public class ShapesConnectedToColors : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string name;
        public Color color;
        public Sprite shape;
    }

    public Entry[] entries;

    public Sprite GetShape(int colorIndex)
    {
        if (colorIndex < 0 || colorIndex >= entries.Length)
        {
            return null;
        }
            return entries[colorIndex].shape;
    }
}
