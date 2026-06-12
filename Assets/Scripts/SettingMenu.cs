using UnityEngine;
using UnityEngine.UI;

public class SettingMenu : BasePanel
{
    private Slider backMusicSlider;
    private Slider soundSlider;

    protected override void Awake()
    {
        base.Awake();
        backMusicSlider = GetControl<Slider>("BackMusicSlider");
        soundSlider = GetControl<Slider>("SoundSlider");
        InitializeSliders();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        SyncSlidersFromMusicManager();
    }

    private void InitializeSliders()
    {
        if (backMusicSlider != null)
        {
            backMusicSlider.onValueChanged.AddListener(value =>
            {
                MusicManager.GetInstance().ChangeBkMusicVolume(value);
            });
        }

        if (soundSlider != null)
        {
            soundSlider.onValueChanged.AddListener(value =>
            {
                MusicManager.GetInstance().ChangeSoundVolume(value);
            });
        }
    }

    private void SyncSlidersFromMusicManager()
    {
        MusicManager musicManager = MusicManager.GetInstance();

        if (backMusicSlider != null)
        {
            backMusicSlider.SetValueWithoutNotify(musicManager.GetBkMusicVolume());
        }

        if (soundSlider != null)
        {
            soundSlider.SetValueWithoutNotify(musicManager.GetSoundVolume());
        }
    }

    protected override void OnClick(string controlName)
    {
        base.OnClick(controlName);

        if (string.IsNullOrEmpty(controlName)) return;

        string key = controlName.ToLower();

        if (key == "returnbutton")
        {
            if (PauseMenu.IsPauseOpen || PauseMenu.IsSettingsOpenFromPause)
            {
                PauseMenu.CloseSettings();
            }
            else
            {
                UiManager.GetInstance().HidePanel("SettingPanel");
                UiManager.GetInstance().ShowPanel<StartMenu>("StartPanel", UiManager.E_UiLayer.Middle);
            }
        }
    }
}
