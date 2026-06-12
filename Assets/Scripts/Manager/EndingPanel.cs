using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingPanel : BasePanel
{
    protected override void OnClick(string controlName)
    {
        base.OnClick(controlName);

        if (string.IsNullOrEmpty(controlName)) return;

        string key = controlName.ToLower();
        if (key == "button" || key == "retrybutton")
        {
            RetryGame();
        }
        else if (key == "returnbutton")
        {
            ReturnToStart();
        }
    }

    private void RetryGame()
    {
        GameSceneController.EnsureGameSceneLoaded();
        if (GameSceneController.Instance != null)
        {
            GameSceneController.Instance.StartNewRound();
        }
    }

    private void ReturnToStart()
    {
        GameSceneController.EnsureGameSceneLoaded();
        if (GameSceneController.Instance != null)
        {
            GameSceneController.Instance.ReturnToStartMenu();
        }
    }
}
