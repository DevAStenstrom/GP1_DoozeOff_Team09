using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class DarknessController : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Light Sun;
    [SerializeField] private float fadeDuration = 2f;
    
    //save old values
    AmbientMode oldMode;
    Color oldAmbient;
    float oldReflection;
    Color oldBackground;
    float oldAmbientIntensity;
    float oldSunIntensity;
    Coroutine fadeCoroutine;

    void Awake()
    {
        oldMode = RenderSettings.ambientMode;
        oldAmbient = RenderSettings.ambientLight;
        oldReflection = RenderSettings.reflectionIntensity;
        oldBackground = cam.backgroundColor;
        oldAmbientIntensity = RenderSettings.ambientIntensity;
        if (Sun)
            oldSunIntensity = Sun.intensity;
    }

    public void IncrementalDarkness(bool darkMode)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeDarkness(darkMode));
    }
    
    private IEnumerator FadeDarkness(bool darkMode)
    {
        //sets the start values and the target values
        Color startAmbient = RenderSettings.ambientLight;
        Color startBackground = cam.backgroundColor;
        float startReflection = RenderSettings.reflectionIntensity;
        bool usesFlatAmbient = oldMode == AmbientMode.Flat;
        Color targetAmbient = darkMode ? Color.black : oldAmbient;
        float startAmbientIntensity = RenderSettings.ambientIntensity;
        float targetAmbientIntensity = darkMode ? 0f : oldAmbientIntensity;
        Color targetBackground = darkMode ? Color.black : oldBackground;
        float targetReflection = darkMode ? 0f : oldReflection;
        float startSunIntensity = Sun ? Sun.intensity : 0f;
        float targetSunIntensity = darkMode ? 0f : oldSunIntensity;

        //set the duration and elapsed time
        float duration = Mathf.Max(0f, fadeDuration);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            //smooths the transition using a step with elapsed/duration
            float step = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            
            //if the ambient is flat then lerp the ambientlight else lerp the ambient intensity
            if (usesFlatAmbient)
            {
                RenderSettings.ambientLight = Color.Lerp(startAmbient, targetAmbient, step);
            }
            else
            {
                RenderSettings.ambientIntensity = Mathf.Lerp(startAmbientIntensity, targetAmbientIntensity, step);
            }
            
            //if the camflags is a solidcolor lerp the background color
            if (cam.clearFlags == CameraClearFlags.SolidColor)
            {
                cam.backgroundColor = Color.Lerp(startBackground, targetBackground, step);
            }
            
            //sets the reflectance of materials
            RenderSettings.reflectionIntensity = Mathf.Lerp(startReflection, targetReflection, step);
            
            //if there is a sun then set the intensity 
            if (Sun)
            {
                Sun.intensity = Mathf.Lerp(startSunIntensity, targetSunIntensity, step);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (usesFlatAmbient)
            RenderSettings.ambientLight = targetAmbient;
        else
            RenderSettings.ambientIntensity = targetAmbientIntensity;

        if (cam.clearFlags == CameraClearFlags.SolidColor)
            cam.backgroundColor = targetBackground;
        RenderSettings.reflectionIntensity = targetReflection;
        if (Sun)
            Sun.intensity = targetSunIntensity;
        fadeCoroutine = null;
    }

    public void SetDark(bool darkMode)
    {
        IncrementalDarkness(darkMode);
    }
}
