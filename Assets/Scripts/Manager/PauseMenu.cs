using UnityEngine;

public class PauseMenu : BasePanel
{
    private static bool isPauseOpen;
    private static bool settingsOpenedFromPause;

    public static bool IsPauseOpen => isPauseOpen;
    public static bool IsSettingsOpenFromPause => settingsOpenedFromPause;

    public static void OpenFromGameplay()
    {
        if (!GameSceneController.IsGameplayActive) return;

        isPauseOpen = true;
        settingsOpenedFromPause = false;
        Time.timeScale = 0f;

        UiManager uiManager = UiManager.GetInstance();
        uiManager.HidePanel("SettingPanel");
        uiManager.ShowPanel<PauseMenu>("PausePanel", UiManager.E_UiLayer.Middle);
    }

    public static void ResumeGameplay()
    {
        if (!isPauseOpen) return;

        isPauseOpen = false;
        settingsOpenedFromPause = false;
        Time.timeScale = 1f;

        UiManager uiManager = UiManager.GetInstance();
        uiManager.HidePanel("SettingPanel");
        uiManager.HidePanel("PausePanel");
    }

    public static void ForceClose()
    {
        isPauseOpen = false;
        settingsOpenedFromPause = false;

        UiManager uiManager = UiManager.GetInstance();
        uiManager.HidePanel("SettingPanel");
        uiManager.HidePanel("PausePanel");
    }

    public static void CloseSettings()
    {
        settingsOpenedFromPause = false;
        UiManager.GetInstance().HidePanel("SettingPanel");

        if (isPauseOpen)
        {
            UiManager.GetInstance().ShowPanel<PauseMenu>("PausePanel", UiManager.E_UiLayer.Middle);
        }
    }

    protected override void OnClick(string controlName)
    {
        base.OnClick(controlName);
        if (string.IsNullOrEmpty(controlName)) return;

        switch (controlName.ToLower())
        {
            case "escape":
                ResumeGameplay();
                break;
            case "menu":
                OpenSettings();
                break;
            case "restart":
                RestartGame();
                break;
            case "return":
                ReturnToStart();
                break;
        }
    }

    private static void OpenSettings()
    {
        settingsOpenedFromPause = true;
        UiManager uiManager = UiManager.GetInstance();
        uiManager.HidePanel("PausePanel");
        uiManager.ShowPanel<SettingMenu>("SettingPanel", UiManager.E_UiLayer.Middle);
    }

    private static void ReturnToStart()
    {
        ForceClose();
        Time.timeScale = 0f;
        GameSceneController.EnsureGameSceneLoaded();
        GameSceneController.Instance?.ReturnToStartMenu();
    }

    private static void RestartGame()
    {
        ForceClose();
        GameSceneController.EnsureGameSceneLoaded();
        GameSceneController.Instance?.StartNewRound();
    }
}
