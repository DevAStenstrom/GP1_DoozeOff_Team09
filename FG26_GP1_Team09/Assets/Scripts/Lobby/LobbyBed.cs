using UnityEngine;

public class LobbyBed : MonoBehaviour
{
    [SerializeField] Renderer[] renderers;
    [SerializeField] int materialIndex = 0;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int LegacyColor = Shader.PropertyToID("_Color");
    MaterialPropertyBlock block;

    public void SetColor(Color c)
    {
        block ??= new MaterialPropertyBlock();
        foreach (Renderer r in renderers)
        {
            r.GetPropertyBlock(block, materialIndex);
            block.SetColor(BaseColor, c);
            block.SetColor(LegacyColor, c);
            r.SetPropertyBlock(block, materialIndex);
        }
    }
}
