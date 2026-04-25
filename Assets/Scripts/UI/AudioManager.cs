using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    #region Constants (Tránh gõ sai chính tả)
    private const string MASTER_PARAM = "MasterVol";
    private const string MUSIC_PARAM = "MusicVol";
    private const string SFX_PARAM = "SFXVol";

    private const string PREF_MASTER = "MasterKey";
    private const string PREF_MUSIC = "MusicKey";
    private const string PREF_SFX = "SFXKey";
    #endregion

    #region Variables
    [Header("Configuration")]
    [SerializeField] private AudioMixer myMixer;

    [Header("UI Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    #endregion

    #region Unity Lifecycle
    private void Start()
    {
        LoadAndApplyVolume();
        RegisterSliderEvents();
    }
    #endregion

    #region Volume Initialization
    private void LoadAndApplyVolume()
    {
        float masterVal = PlayerPrefs.GetFloat(PREF_MASTER, 1f);
        float musicVal = PlayerPrefs.GetFloat(PREF_MUSIC, 1f);
        float sfxVal = PlayerPrefs.GetFloat(PREF_SFX, 1f);

        if (masterSlider) masterSlider.value = masterVal;
        if (musicSlider) musicSlider.value = musicVal;
        if (sfxSlider) sfxSlider.value = sfxVal;

        SetMasterVolume(masterVal);
        SetMusicVolume(musicVal);
        SetSFXVolume(sfxVal);
    }

    private void RegisterSliderEvents()
    {
        if (masterSlider) masterSlider.onValueChanged.AddListener(SetMasterVolume);
        if (musicSlider) musicSlider.onValueChanged.AddListener(SetMusicVolume);
        if (sfxSlider) sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }
    #endregion

    #region Volume Control Methods
    public void SetMasterVolume(float value)
    {
        ApplyVolume(MASTER_PARAM, value);
        PlayerPrefs.SetFloat(PREF_MASTER, value);
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume(MUSIC_PARAM, value);
        PlayerPrefs.SetFloat(PREF_MUSIC, value);
    }

    public void SetSFXVolume(float value)
    {
        ApplyVolume(SFX_PARAM, value);
        PlayerPrefs.SetFloat(PREF_SFX, value);
    }

    private void ApplyVolume(string paramName, float sliderValue)
    {
        float dbValue = sliderValue <= 0.001f ? -80f : Mathf.Log10(sliderValue) * 20f;
        myMixer.SetFloat(paramName, dbValue);
    }
    #endregion
}