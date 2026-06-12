using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BootPanel : MonoBehaviour
{
    void Start()
    {
        HideBootstrapVisuals();
        InitializeManagers();
        PreloadScenes();

        ShowStartPanel();
        DontDestroyOnLoad(gameObject);
    }

    private void HideBootstrapVisuals()
    {
        UnityEngine.UI.Image image = GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.enabled = false;
        }
    }

    private void InitializeManagers()
    {
        UiManager.GetInstance();
        ResManager.GetInstance();
        GameplayPauseManager.GetInstance();
        MusicManager.GetInstance().PlayMenuBgm();

        Debug.Log("所有管理器初始化完成");
    }

    private void PreloadScenes()
    {
        GameSceneController.EnsureGameSceneLoaded();

        if (GameSceneController.Instance != null)
        {
            GameSceneController.Instance.CaptureInitialStateIfNeeded();
            GameSceneController.Instance.EnterMenuMode();
        }
    }

    private void ShowStartPanel()
    {
        UiManager.GetInstance().ShowPanel<StartMenu>("StartPanel", UiManager.E_UiLayer.Middle);
    }
}
