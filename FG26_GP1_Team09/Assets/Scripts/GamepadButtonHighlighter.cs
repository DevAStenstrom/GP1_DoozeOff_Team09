using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamepadButtonHighlighter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<Image> Buttons = new List<Image>();
    [SerializeField] private float FlashLength = 0.5f;
    private bool Active = false;
    
    //example code for highlighting the button in script
    //     
    
    
    void Start()
    {
        //sets each button in the list for ease of access
        foreach (Transform childTransform in transform)
        {
           Image component = childTransform.GetComponent<Image>();
           Buttons.Add(component);
        }
        HightlightButton("Button_DPADUP");
    }

    private IEnumerator FlashButton(Image image, Color originalColor,int timesToRepeat)
    {
        //repeat the button flashing an amount of times
        for (int i = 0; i < timesToRepeat; i++)
        {
            image.color = Color.green;
            yield return new WaitForSeconds(FlashLength);

            image.color = originalColor;
            yield return new WaitForSeconds(FlashLength);
        }

        //deactives the button after the flashing
        image.gameObject.SetActive(false);
    }
    
    //pass the button name into the function to highlight it and times to repeat the flash effect if not the default value of 5 times
    public void HightlightButton(string buttonName,int TimesToRepeat = 5)
    {
        //finds the correct button in the list
        foreach (Image component in Buttons)
        {
            if (buttonName == component.name)
            {
                //sets active and grabs the original color
                component.gameObject.SetActive(true);
                Color originalColor = component.color;
                //calls the flashing event
                StartCoroutine(FlashButton(component,originalColor,TimesToRepeat));
            }
        }
    }
}