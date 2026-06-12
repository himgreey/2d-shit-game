using UnityEngine;

/// <summary>
/// 在 game 场景正式游玩时监听 ESC，打开/关闭 PausePanel 暂停菜单。
/// </summary>
public class GameplayPauseManager : BaseManager<GameplayPauseManager>
{
    public GameplayPauseManager()
    {
        MonoMgr.GetInstance().AddUpdateListener(HandleEscapeInput);
    }

    private void HandleEscapeInput()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (!GameSceneController.IsGameplayActive) return;

        if (PauseMenu.IsPauseOpen)
        {
            if (PauseMenu.IsSettingsOpenFromPause)
            {
                PauseMenu.CloseSettings();
            }
            else
            {
                PauseMenu.ResumeGameplay();
            }
            return;
        }

        if (!CanOpenPauseMenu()) return;
        PauseMenu.OpenFromGameplay();
    }

    private static bool CanOpenPauseMenu()
    {
        if (!GameSceneController.IsGameplayActive) return false;
        if (Time.timeScale == 0f) return false;
        if (IsPanelVisible("StartPanel")) return false;
        if (IsPanelVisible("WinPanel")) return false;
        if (IsPanelVisible("LostPanel")) return false;
        if (IsPanelVisible("PausePanel")) return false;
        return true;
    }

    private static bool IsPanelVisible(string panelName)
    {
        BasePanel panel = UiManager.GetInstance().GetPanel<BasePanel>(panelName);
        return panel != null && panel.gameObject.activeInHierarchy;
    }
}
