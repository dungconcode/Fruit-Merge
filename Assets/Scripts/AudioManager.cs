using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [Header("-----------------AudioSource-------------------")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource SFXSource;
    [Header("-----------------AudioClip-------------------")]
    public AudioClip background;
    public AudioClip merge;
    public AudioClip boom;
    public AudioClip levelUp;
    public AudioClip Shake;
    public AudioClip gameOver;
    public AudioClip click;

    [Header("-----------------UI-------------------")]
    public Image musicIcon;
    public Image SFXIcon;
    private Color buttonOn;
    private Color buttonOff;
    public bool isMute { get; private set; }
    public bool isSFXMute { get; private set; }

    private void Awake()
    {
        Instance = this;

        isMute = PlayerPrefs.GetInt("MusicMute", 0) == 1;
        isSFXMute = PlayerPrefs.GetInt("SFXMute", 0) == 1;

        musicSource.mute = isMute;
        SFXSource.mute = isSFXMute;

        buttonOn = new Color(1f, 1f, 1f, 1f);
        buttonOff = new Color(0.5f, 0.5f, 0.5f, 1f);
    }
    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
        UpdateIcon();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
    public void ToggleMusic()
    {
        isMute = !isMute;
        musicSource.mute = isMute;
        PlayerPrefs.SetInt("MusicMute", isMute ? 1 : 0);
        PlayerPrefs.Save();
        UpdateIcon();

    }

    public void ToggleSFX()
    {
        isSFXMute = !isSFXMute;
        SFXSource.mute = isSFXMute;
        UpdateIcon();
        PlayerPrefs.SetInt("SFXMute", isSFXMute ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void UpdateIcon()
    {
        musicIcon.color = isMute ? buttonOff : buttonOn;
        SFXIcon.color = isSFXMute ? buttonOff : buttonOn;
    }
}
