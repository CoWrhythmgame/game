using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Audio;

public class OptionMenuUI : MonoBehaviour
{
    public static bool IsOptionOpen { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject optionLane;
    [Header("SEManager")]
    [SerializeField] private SEManager _KeySound;
    [SerializeField] private SEManager _MusicSound;

    [Header("Option Name Texts")]
    [SerializeField] private TextMeshProUGUI[] nameTexts;

    [Header("Option Value Texts")]
    [SerializeField] private TextMeshProUGUI[] valueTexts;

    [Header("Selected Option Colors")]
    [SerializeField] private Color normalOptionTextColor = Color.white;
    [SerializeField] private Color selectedOptionTextColor = Color.yellow;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Key Setting")]
    [SerializeField] private KeySettingManager keySettingManager;
    [Header("Lane")]
    [SerializeField] private PatternManager patternManager;
    [SerializeField] private JudgementManager judgementManager;
    [SerializeField] private TextPannel _LaneKeyPannel;

    private const int LaneKeyOptionStartIndex = 8;
    private const int LaneKeyOptionCount = 4;
    private int currentIndex = 0;
    private bool wasWaitingForKey = false;

    private readonly string[] optionNames =
    {
        "Full Screen",
        "Frame",
        "Master Volume",
        "Music Volume",
        "Sound Effect",
        "Key Volume",
        "Scroll Speed",
        "Note Offset",
        "Lane 1 Key",
        "Lane 2 Key",
        "Lane 3 Key",
        "Lane 4 Key"
    };

    private bool isFullScreen = true;

    private int frameIndex = 1;
    private readonly int[] frameValues = { 60, 120 };
    private readonly string[] frameTexts = { "60", "120" };

    private int masterVolume = 100;
    private int musicVolume = 100;
    private int soundEffectVolume = 100;
    private int keyVolume = 100;

    private float scrollSpeed = 1.0f;
    private float noteOffset = 0.0f;

    
    private void Awake()
    {
        LoadOptions();
        ApplyOptions();
    }

    private void Start()
    {
        CloseOption();
        RefreshUI();
    }

    private void OnDisable()
    {
        IsOptionOpen = false;

        if (optionPanel != null){
            optionPanel.SetActive(false);
            optionLane.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        IsOptionOpen = false;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            ToggleOption();
            return;
        }

        if (!IsOptionOpen)
            return;

        bool isWaitingForKey = keySettingManager != null && keySettingManager.IsWaitingForKey;

        if (isWaitingForKey)
        {
            wasWaitingForKey = true;
            RefreshUI();
            return;
        }

        if (wasWaitingForKey)
        {
            wasWaitingForKey = false;
            RefreshUI();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseOption();
            return;
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            MoveCursor(-1);
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            MoveCursor(1);
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            ChangeValue(-1);
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            ChangeValue(1);
        }
    }
    private void ApplyOptions()
    {
        ApplyFullScreen();
        ApplyFrameRate();

        if (audioMixer == null)
        {
            Debug.LogWarning("OptionMenuUI: AudioMixer�� ������� �ʾҽ��ϴ�.");
            return;
        }

        SetMixerVolume("MasterVolume", masterVolume);
        SetMixerVolume("MusicVolume", musicVolume);
        SetMixerVolume("SFXVolume", soundEffectVolume);
        SetMixerVolume("KeySoundVolume", keyVolume);
    }

    private void ApplyFullScreen()
    {
        if (isFullScreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Screen.fullScreen = true;
        }
        else
        {
            Screen.fullScreen = false;
        }

        Debug.Log("Full Screen = " + isFullScreen);
    }

    private void ApplyFrameRate()
    {
        if (frameIndex < 0 || frameIndex >= frameValues.Length)
        {
            frameIndex = 0;
        }

        int targetFrame = frameValues[frameIndex];

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrame;

        Debug.Log(
            $"Frame Setting Applied | " +
            $"Selected: {targetFrame} | " +
            $"targetFrameRate: {Application.targetFrameRate} | " +
            $"vSyncCount: {QualitySettings.vSyncCount}"
        );
    }
    public void ToggleOption()
    {
        if (IsOptionOpen)
            CloseOption();
        else
            OpenOption();
    }

    public void OpenOption()
    {
        IsOptionOpen = true;
        currentIndex = 0;

        if (optionPanel != null){
            optionPanel.SetActive(true);
            optionLane.SetActive(true);
        }

        RefreshUI();

        Debug.Log("Option Open");
    }

    public void CloseOption()
    {
        IsOptionOpen = false;

        if (optionPanel != null){

            optionPanel.SetActive(false);
            optionLane.GetComponentInChildren<JudgementManager>().ReleaseAll();
            optionLane.SetActive(false);
        }

        Debug.Log("Option Close");
    }

    private void MoveCursor(int direction)
    {
        if (nameTexts == null || nameTexts.Length == 0)
            return;

        currentIndex += direction;

        if (currentIndex < 0)
            currentIndex = nameTexts.Length - 1;
        else if (currentIndex >= nameTexts.Length)
            currentIndex = 0;

        RefreshUI();
    }

    private void ChangeValue(int direction)
    {
        switch (currentIndex)
        {
            case 0: // Full Screen
                isFullScreen = !isFullScreen;
                break;

            case 1: // Frame
                frameIndex += direction;

                if (frameIndex < 0)
                    frameIndex = frameValues.Length - 1;
                else if (frameIndex >= frameValues.Length)
                    frameIndex = 0;

                break;

            case 2: // Master Volume
                masterVolume = Mathf.Clamp(masterVolume + direction * 5, 0, 100);
                break;

            case 3: // Music Volume
                musicVolume = Mathf.Clamp(musicVolume + direction * 5, 0, 100);
                _MusicSound?.PlayHitSound();
                break;

            case 4: // Sound Effect
                soundEffectVolume = Mathf.Clamp(soundEffectVolume + direction * 5, 0, 100);
                break;

            case 5: // Key Volume
                keyVolume = Mathf.Clamp(keyVolume + direction * 5, 0, 100);
                _KeySound?.PlayHitSound();
                break;

            case 6: // Scroll Speed
                scrollSpeed += direction * 0.1f;
                scrollSpeed = Mathf.Clamp(scrollSpeed, 0.1f, 10.0f);
                scrollSpeed = Mathf.Round(scrollSpeed * 10f) / 10f;
                break;

            case 7: // Note Offset
                noteOffset += direction * 0.01f;
                noteOffset = Mathf.Clamp(noteOffset, -5.0f, 5.0f);
                noteOffset = Mathf.Round(noteOffset * 100f) / 100f;
                break;
            case 8:
            case 9:
            case 10:
            case 11:
                StartLaneKeyChange(currentIndex - LaneKeyOptionStartIndex);
                return;
        }

        ApplyOptions();
        SaveOptions();
        RefreshUI();
    }
    private void SetMixerVolume(string parameterName, int volume)
    {
        float dbValue = VolumeToDb(volume);
        bool success = audioMixer.SetFloat(parameterName, dbValue);

        if (!success)
        {
            Debug.LogWarning("AudioMixer parameter not found: " + parameterName);
            return;
        }

        Debug.Log(parameterName + " = " + volume + " / " + dbValue + " dB");
    }
    private float VolumeToDb(int volume)
    {
        if (volume <= 0)
            return -80f;

        return Mathf.Log10(volume / 100f) * 20f;
    }

    private void SaveOptions()
    {
        PlayerPrefs.SetInt("Option_IsFullScreen", isFullScreen ? 1 : 0);
        PlayerPrefs.SetInt("Option_FrameIndex", frameIndex);

        PlayerPrefs.SetInt("Option_MasterVolume", masterVolume);
        PlayerPrefs.SetInt("Option_MusicVolume", musicVolume);
        PlayerPrefs.SetInt("Option_SoundEffectVolume", soundEffectVolume);
        PlayerPrefs.SetInt("Option_KeyVolume", keyVolume);

        PlayerPrefs.SetFloat("Option_ScrollSpeed", scrollSpeed);
        PlayerPrefs.SetFloat("Option_NoteOffset", noteOffset);

        PlayerPrefs.Save();
    }

    private void LoadOptions()
    {
        isFullScreen = PlayerPrefs.GetInt("Option_IsFullScreen", 1) == 1;
        frameIndex = PlayerPrefs.GetInt("Option_FrameIndex", 0);

        masterVolume = PlayerPrefs.GetInt("Option_MasterVolume", 100);
        musicVolume = PlayerPrefs.GetInt("Option_MusicVolume", 100);
        soundEffectVolume = PlayerPrefs.GetInt("Option_SoundEffectVolume", 100);
        keyVolume = PlayerPrefs.GetInt("Option_KeyVolume", 100);

        scrollSpeed = PlayerPrefs.GetFloat("Option_ScrollSpeed", 1.0f);
        noteOffset = PlayerPrefs.GetFloat("Option_NoteOffset", 0.0f);

        frameIndex = Mathf.Clamp(frameIndex, 0, frameValues.Length - 1);

        masterVolume = Mathf.Clamp(masterVolume, 0, 100);
        musicVolume = Mathf.Clamp(musicVolume, 0, 100);
        soundEffectVolume = Mathf.Clamp(soundEffectVolume, 0, 100);
        keyVolume = Mathf.Clamp(keyVolume, 0, 100);

        scrollSpeed = Mathf.Clamp(scrollSpeed, 0.1f, 10.0f);
        noteOffset = Mathf.Clamp(noteOffset, -5.0f, 5.0f);
    }

    private void RefreshUI()
    {
        RefreshNameTexts();
        RefreshValueTexts();
        patternManager.UpdatePlayOption();
        judgementManager.UpdatePlayOption();
    }

    private void RefreshNameTexts()
    {
        if (nameTexts == null)
            return;

        for (int i = 0; i < nameTexts.Length; i++)
        {
            if (nameTexts[i] == null)
                continue;

            string optionName = GetOptionName(i);
            nameTexts[i].text = optionName;

            if (i == currentIndex)
                nameTexts[i].color = selectedOptionTextColor;
            else
                nameTexts[i].color = normalOptionTextColor;
        }
    }

    private void RefreshValueTexts()
    {
        if (valueTexts == null)
            return;

        SetValueText(0, isFullScreen ? "ON" : "OFF");
        SetValueText(1, frameTexts[frameIndex]);
        SetValueText(2, masterVolume.ToString());
        SetValueText(3, musicVolume.ToString());
        SetValueText(4, soundEffectVolume.ToString());
        SetValueText(5, keyVolume.ToString());
        SetValueText(6, scrollSpeed.ToString("0.0"));
        SetValueText(7, noteOffset.ToString("0.00"));
        for (int i = 0; i < LaneKeyOptionCount; i++)
        {
            int optionIndex = LaneKeyOptionStartIndex + i;

            if (keySettingManager == null)
            {
                SetValueText(optionIndex, "-");
            }
            else
            {
                SetValueText(optionIndex, keySettingManager.GetLaneKeyDisplayName(i));
            }
        }
        _LaneKeyPannel.SetContent(keySettingManager.GetLaneKeyDisplayName(0));
    }

    private void SetValueText(int index, string value)
    {
        if (valueTexts == null)
            return;

        if (index < 0 || index >= valueTexts.Length)
            return;

        if (valueTexts[index] == null)
            return;

        valueTexts[index].text = value;
    }

    private string GetOptionName(int index)
    {
        if (index >= 0 && index < optionNames.Length)
            return optionNames[index];

        return "Option " + index;
    }
    private void StartLaneKeyChange(int laneIndex)
    {
        if (keySettingManager == null)
        {
            Debug.LogWarning("OptionMenuUI: KeySettingManager�� ������� �ʾҽ��ϴ�.");
            return;
        }

        keySettingManager.BeginChangeLaneKey(laneIndex);
        RefreshUI();
    }
    public PlayOption GetCurrentPlayOption()
    {
        PlayOption playOption = new PlayOption
        {
            masterVol = masterVolume,
            musicVol = musicVolume,
            SEVol = soundEffectVolume,
            noteSoundVol = keyVolume,
            scrollSpeed = scrollSpeed,
            noteOffset = noteOffset
        };

        return playOption;
    }
}