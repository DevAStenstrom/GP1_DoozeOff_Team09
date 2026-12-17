using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PressFlash : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float brightness = 0.7f;
    [SerializeField] float restoreSeconds = 0.15f;

    Image image;
    Color baseColor;
    float t = 1f;

    void Awake()
    {
        image = GetComponent<Image>();
        baseColor = image.color;
    }

    public void Flash()
    {
        t = 0f;
        Apply();
    }

    void Update()
    {
        if (t >= 1f) return;
        t += Time.unscaledDeltaTime / Mathf.Max(restoreSeconds, 0.0001f);
        Apply();
    }

    void Apply()
    {
        Color dark = new Color(baseColor.r * brightness, baseColor.g * brightness, baseColor.b * brightness, baseColor.a);
        image.color = Color.Lerp(dark, baseColor, Mathf.Clamp01(t));
    }

    void OnDisable()
    {
        if (image != null) image.color = baseColor;
        t = 1f;
    }
}