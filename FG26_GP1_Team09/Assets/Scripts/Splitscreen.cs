using UnityEngine;

public class SplitScreen : MonoBehaviour
{
    [SerializeField] Camera[] cameras;

    static readonly Rect Full = new Rect(0f,   0f,   1f,   1f);
    static readonly Rect Top = new Rect(0f,   0.5f, 1f,   0.5f);
    static readonly Rect Bottom = new Rect(0f,   0f,   1f,   0.5f);
    static readonly Rect Left = new Rect(0f,   0f, 0.5f,   1f);
    static readonly Rect Right = new Rect(0.5f,   0f,   0.5f,   1f);
    static readonly Rect TopLeft = new Rect(0f,   0.5f, 0.5f, 0.5f);
    static readonly Rect TopMiddle = new Rect(0.25f,   0.5f,   0.5f,   0.5f);
    static readonly Rect TopRight = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
    static readonly Rect BottomLeft = new Rect(0f,   0f,   0.5f, 0.5f);
    static readonly Rect BottomRight = new Rect(0.5f, 0f,   0.5f, 0.5f);

    public void Apply(int playerCount)
    {
        Rect[] layout = playerCount switch
        {
            1 => new[] { Full },
            2 => new[] { Left, Right },
            3 => new[] { TopMiddle, BottomLeft, BottomRight},
            _ => new[] { TopLeft, TopRight, BottomLeft, BottomRight},
        };

        for (int i = 0; i < cameras.Length; i++)
        {
            bool inUse = i < playerCount;
            cameras[i].enabled = inUse;
            if (inUse) cameras[i].rect = layout[i];
        }
    }

    public Camera[] GetCameras()
    {
        return cameras;
    }
}