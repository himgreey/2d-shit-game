using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenu : BasePanel
{
    protected override void Awake()
    {
        base.Awake();
        UiManager.GetInstance().HidePanel("SettingPanel");
    }

    void Start()
    {
        Time.timeScale = 0f;
    }

    protected override void OnClick(string controlName)
    {
        base.OnClick(controlName);

        if (string.IsNullOrEmpty(controlName)) return;

        string key = controlName.ToLower();

        if (key == "startbutton")
        {
            GameSceneController.EnsureGameSceneLoaded();
            if (GameSceneController.Instance != null)
            {
                GameSceneController.Instance.StartNewRound();
            }
        }
        else if (key == "settingbutton")
        {
            UiManager.GetInstance().ShowPanel<SettingMenu>("SettingPanel", UiManager.E_UiLayer.Middle);
            UiManager.GetInstance().HidePanel("StartPanel");
        }
        else if (key == "exitbutton")
        {
            Application.Quit();
        }
    }
}
