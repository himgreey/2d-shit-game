using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 管理 game 场景的附加加载、复位与菜单/游玩模式切换。
/// </summary>
public class GameSceneController : MonoBehaviour
{
    private static GameSceneController instance;
    private static bool isGameplayActive;

    private struct EntitySnapshot
    {
        public GameObject gameObject;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 localScale;
        public bool activeSelf;
    }

    private readonly List<EntitySnapshot> snapshots = new List<EntitySnapshot>();
    private Camera gameCamera;
    private bool hasCapturedInitialState;

    public static GameSceneController Instance => instance;
    public static bool IsGameplayActive => isGameplayActive;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        Scene scene = gameObject.scene;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Camera cam = root.GetComponent<Camera>();
            if (cam != null)
            {
                gameCamera = cam;
                break;
            }
        }

        EnsureCameraFitter();
        EnsureHudScale();
    }

    private static void EnsureHudScale()
    {
        GameObject heartbar = GameObject.Find("heartbar");
        if (heartbar == null) return;

        if (heartbar.GetComponent<TilemapHudAnchor>() == null)
        {
            heartbar.AddComponent<TilemapHudAnchor>();
        }
    }

    private void EnsureCameraFitter()
    {
        if (gameCamera == null) return;

        OrthographicCameraFitter fitter = gameCamera.GetComponent<OrthographicCameraFitter>();
        if (fitter == null)
        {
            fitter = gameCamera.gameObject.AddComponent<OrthographicCameraFitter>();
        }

        fitter.ApplyFit();
    }

    void Start()
    {
        CaptureInitialStateIfNeeded();
    }

    public static void EnsureGameSceneLoaded()
    {
        if (!IsGameSceneLoaded())
        {
            SceneManager.LoadScene("game", LoadSceneMode.Additive);
        }

        EnsureControllerExists();
    }

    private static void EnsureControllerExists()
    {
        if (Instance != null) return;

        Scene gameScene = SceneManager.GetSceneByName("game");
        if (!gameScene.isLoaded) return;

        foreach (GameObject root in gameScene.GetRootGameObjects())
        {
            if (root.GetComponent<GameSceneController>() != null) return;
        }

        GameObject controllerObject = new GameObject("GameSceneController");
        SceneManager.MoveGameObjectToScene(controllerObject, gameScene);
        controllerObject.AddComponent<GameSceneController>();
    }

    public static bool IsGameSceneLoaded()
    {
        return SceneManager.GetSceneByName("game").isLoaded;
    }

    public void CaptureInitialStateIfNeeded()
    {
        if (hasCapturedInitialState) return;

        snapshots.Clear();
        Scene scene = gameObject.scene;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            CaptureTransformRecursive(root.transform);
        }

        hasCapturedInitialState = true;
    }

    private void CaptureTransformRecursive(Transform current)
    {
        if (ShouldTrack(current.gameObject))
        {
            snapshots.Add(new EntitySnapshot
            {
                gameObject = current.gameObject,
                position = current.position,
                rotation = current.rotation,
                localScale = current.localScale,
                activeSelf = current.gameObject.activeSelf
            });
        }

        for (int i = 0; i < current.childCount; i++)
        {
            CaptureTransformRecursive(current.GetChild(i));
        }
    }

    private static bool ShouldTrack(GameObject go)
    {
        if (go.GetComponent<MonsterAttack>() != null) return true;
        if (go.GetComponent<PlayerHealth>() != null) return true;
        if (go.GetComponent<MonsterMoveBase>() != null) return true;
        if (go.name == "player") return true;
        return false;
    }

    public void ResetToInitialState()
    {
        CaptureInitialStateIfNeeded();
        MonsterAttack.PauseWinCheck();
        MonsterAttack.ResetStaticState();

        foreach (EntitySnapshot snapshot in snapshots)
        {
            if (snapshot.gameObject == null) continue;

            Transform t = snapshot.gameObject.transform;
            t.SetPositionAndRotation(snapshot.position, snapshot.rotation);
            t.localScale = snapshot.localScale;
            snapshot.gameObject.SetActive(snapshot.activeSelf);
        }

        foreach (MonsterAttack monster in FindObjectsOfType<MonsterAttack>(true))
        {
            monster.ResetForNewRound();
        }

        foreach (PlayerHealth playerHealth in FindObjectsOfType<PlayerHealth>())
        {
            playerHealth.ResetForNewRound();
        }

        foreach (MonsterMoveBase mover in FindObjectsOfType<MonsterMoveBase>())
        {
            mover.ResetForNewRound();
        }

        Rigidbody2D playerRb = GameObject.Find("player")?.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.velocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }
    }

    public void EnterMenuMode()
    {
        if (gameCamera != null) gameCamera.enabled = false;
        SetStartSceneCameraEnabled(true);
    }

    public void EnterGameplayMode()
    {
        if (gameCamera != null)
        {
            gameCamera.enabled = true;
            gameCamera.GetComponent<OrthographicCameraFitter>()?.ApplyFit();
        }
        SetStartSceneCameraEnabled(false);
    }

    private static void SetStartSceneCameraEnabled(bool enabled)
    {
        Scene startScene = SceneManager.GetSceneByName("startScene");
        if (!startScene.isLoaded) return;

        foreach (GameObject root in startScene.GetRootGameObjects())
        {
            Camera cam = root.GetComponent<Camera>();
            if (cam != null)
            {
                cam.enabled = enabled;
            }
        }
    }

    public void ReturnToStartMenu()
    {
        isGameplayActive = false;
        PauseMenu.ForceClose();
        Time.timeScale = 0f;
        ResetToInitialState();
        EnterMenuMode();
        MusicManager.GetInstance().PlayMenuBgm();

        UiManager uiManager = UiManager.GetInstance();
        uiManager.HidePanel("WinPanel");
        uiManager.HidePanel("LostPanel");
        uiManager.ShowPanel<StartMenu>("StartPanel", UiManager.E_UiLayer.Middle);
    }

    public void StartNewRound()
    {
        isGameplayActive = true;
        PauseMenu.ForceClose();
        Time.timeScale = 1f;
        ResetToInitialState();
        EnterGameplayMode();
        MonsterAttack.BeginGameplay();
        MusicManager.GetInstance().PlayGameBgm();

        UiManager.GetInstance().HidePanel("WinPanel");
        UiManager.GetInstance().HidePanel("LostPanel");
        UiManager.GetInstance().HidePanel("StartPanel");
    }
}
