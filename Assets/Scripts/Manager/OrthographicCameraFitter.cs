using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 根据 Tilemap 边界调整正交相机，保证关卡完整可见，并用同色背景填满视口空白区域。
/// </summary>
[RequireComponent(typeof(Camera))]
public class OrthographicCameraFitter : MonoBehaviour
{
    [SerializeField] private string tilemapObjectName = "Tilemap";
    [SerializeField] private float padding = 0.05f;
    [SerializeField] private Color backgroundFillColor = new Color(0.12f, 0.09f, 0.1f, 1f);
    [SerializeField] private int backgroundSortingOrder = -50;

    private Camera targetCamera;
    private Tilemap targetTilemap;
    private SpriteRenderer backgroundRenderer;
    private Vector2Int lastScreenSize;
    private static Sprite solidSprite;

    void Awake()
    {
        targetCamera = GetComponent<Camera>();
        targetTilemap = FindTargetTilemap();
        EnsureBackgroundRenderer();
    }

    void Start()
    {
        ApplyFit();
    }

    void Update()
    {
        Vector2Int currentSize = new Vector2Int(Screen.width, Screen.height);
        if (currentSize != lastScreenSize)
        {
            lastScreenSize = currentSize;
            ApplyFit();
        }
    }

    public void ApplyFit()
    {
        if (targetCamera == null || !targetCamera.orthographic) return;
        if (Screen.height <= 0) return;

        if (targetTilemap == null)
        {
            targetTilemap = FindTargetTilemap();
            if (targetTilemap == null) return;
        }

        EnsureBackgroundRenderer();

        Bounds localBounds = targetTilemap.localBounds;
        Vector3 worldCenter = targetTilemap.transform.TransformPoint(localBounds.center);
        float halfWidth = localBounds.extents.x + padding;
        float halfHeight = localBounds.extents.y + padding;

        float aspect = (float)Screen.width / Screen.height;
        float sizeForHeight = halfHeight;
        float sizeForWidth = halfWidth / aspect;
        targetCamera.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
        targetCamera.rect = new Rect(0f, 0f, 1f, 1f);
        targetCamera.backgroundColor = backgroundFillColor;
        targetCamera.transform.position = new Vector3(
            worldCenter.x,
            worldCenter.y,
            targetCamera.transform.position.z);

        UpdateBackgroundFill();
    }

    private Tilemap FindTargetTilemap()
    {
        foreach (Tilemap tilemap in FindObjectsOfType<Tilemap>(true))
        {
            if (tilemap.name == tilemapObjectName)
            {
                return tilemap;
            }
        }

        return null;
    }

    private void EnsureBackgroundRenderer()
    {
        if (backgroundRenderer != null) return;

        GameObject backgroundObject = new GameObject("LevelViewportBackground");
        backgroundRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        backgroundRenderer.sprite = GetSolidSprite();
        backgroundRenderer.color = backgroundFillColor;
        backgroundRenderer.sortingOrder = backgroundSortingOrder;
    }

    private void UpdateBackgroundFill()
    {
        if (backgroundRenderer == null || targetCamera == null) return;

        float halfHeight = targetCamera.orthographicSize;
        float halfWidth = halfHeight * ((float)Screen.width / Screen.height);
        Vector3 cameraPosition = targetCamera.transform.position;

        backgroundRenderer.transform.position = new Vector3(cameraPosition.x, cameraPosition.y, 0f);
        backgroundRenderer.transform.localScale = new Vector3(halfWidth * 2f, halfHeight * 2f, 1f);
        backgroundRenderer.color = backgroundFillColor;
    }

    private static Sprite GetSolidSprite()
    {
        if (solidSprite != null) return solidSprite;

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        solidSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return solidSprite;
    }
}
