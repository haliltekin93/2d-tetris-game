using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Transform mainMenu, settingsMenu;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private Slider musicBackSlider, FXSlider;

    private void Start()
    {
        if(!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            musicBackSlider.value = PlayerPrefs.GetFloat("musicVolume");
        }
        else
        {
            musicBackSlider.value = PlayerPrefs.GetFloat("musicVolume");
        }

        FXSlider.value = 1;
    }

    public void SettingMenuOpen() 
    {
        mainMenu.GetComponent<RectTransform>().DOLocalMoveX(-1200, .5f);
        settingsMenu.GetComponent<RectTransform>().DOLocalMoveX(0f, .5f);
    }

    public void SettingMenuClose()
    {
        mainMenu.GetComponent<RectTransform>().DOLocalMoveX(0, .5f);
        settingsMenu.GetComponent<RectTransform>().DOLocalMoveX(1200, .5f);
    }

    public void GamePlay() 
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void BackVolumeChange() 
    {
        musicSource.volume = musicBackSlider.value;
        PlayerPrefs.SetFloat("musicVolume",musicBackSlider.value);
    }

    public void FXVolumeChange()
    {
        PlayerPrefs.SetFloat("FXVolume", FXSlider.value);
    }
}
