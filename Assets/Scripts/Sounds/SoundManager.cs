using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private AudioClip[] musicClips;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] AudioSource[] fxEfects;
    [SerializeField] AudioSource[] vocalClip;

    private AudioClip randomMusicClip;

    public bool isPlayMusic = true;
    public bool isFXMusic = true;

    public IconManager musicIcon;
    public IconManager fxIcon;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        randomMusicClip= RandomClipSelect(musicClips);
        PlayBackgroundMusic(randomMusicClip);
    }

    public void vocalPlay()
    {
        if (isFXMusic)
        {
            AudioSource source = vocalClip[Random.Range(0, vocalClip.Length)];

            source.Stop();
            source.Play();
        }
    }

    public void fxEffectPlay(int choseSound) 
    {
        if(isFXMusic && choseSound < fxEfects.Length) 
        {
            fxEfects[choseSound].volume = PlayerPrefs.GetFloat("FXVolume");
            fxEfects[choseSound].Stop();
            fxEfects[choseSound].Play();
        }
    }

    AudioClip RandomClipSelect(AudioClip[] clips) 
    {
        AudioClip randomClip = clips[Random.Range(0, clips.Length)];
        return randomClip;
    }

    public void PlayBackgroundMusic(AudioClip musicClip)
    {
        if(!musicClip || !musicSource || !isPlayMusic) 
        {
            return;
        }

        musicSource.volume = PlayerPrefs.GetFloat("musicVolume");

        musicSource.clip = musicClip;
        musicSource.Play();
    }

    void MusicUpdate() 
    {
        if (musicSource.isPlaying != isPlayMusic) 
        {
            if (isPlayMusic) 
            { 
                randomMusicClip = RandomClipSelect(musicClips);
                PlayBackgroundMusic(randomMusicClip);
            }
            else 
            {
                musicSource.Stop();
            }
        }
    }

    public void MusicOnOff()
    {
        isPlayMusic = !isPlayMusic;
        MusicUpdate();
        musicIcon.IconOnOff(isPlayMusic);
    }

    public void FXOnOff()
    {
        isFXMusic = !isFXMusic;
        fxIcon.IconOnOff(isFXMusic);
    }
}
