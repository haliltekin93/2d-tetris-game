using UnityEngine;
using UnityEngine.UI;

public class DragSettingsManager : MonoBehaviour
{
    private GameManager gameManager;
    private TouchManager touchManager;

    public Slider TouchSlider; //Dokunma
    public Slider DragSlider; //Sürükleme
    public Slider DragSpeedSlider; //Sürükleme Hýzý


    private void Start()
    {
        gameManager = GameObject.FindObjectOfType<GameManager>();
        touchManager = GameObject.FindObjectOfType<TouchManager>();
        
        if(TouchSlider != null) 
        {
            TouchSlider.value = 100;
            TouchSlider.minValue = 50;
            TouchSlider.maxValue = 150;
        }

        if (DragSlider != null) 
        {
            DragSlider.value = 50;
            DragSlider.minValue = 20;
            DragSlider.maxValue = 250;
        }

        if (DragSpeedSlider != null)
        {
            DragSpeedSlider.value = 0.15f;
            DragSpeedSlider.minValue = 0.05f;
            DragSpeedSlider.maxValue = 0.5f;
        }
    }

    public void UpdateSettingsPanel()
    {
        if (TouchSlider != null && touchManager != null)
        {
            touchManager.minDragScale = (int) TouchSlider.value;
        }

        if(DragSlider != null && touchManager != null) 
        {
            touchManager.minDragRange = (int) DragSlider.value;
        }

        if(DragSpeedSlider != null && gameManager != null) 
        {
            gameManager.minTouchTime = DragSpeedSlider.value;
        }
    }
}
