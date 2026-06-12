using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 将 heartbar 等世界空间 HUD 固定在主 Tilemap 内部左上角，并补偿相机缩放。
/// </summary>
public class TilemapHudAnchor : MonoBehaviour
{
    [SerializeField] private string tilemapObjectName = "Tilemap";
    [SerializeField] private Vector2 padding = new Vector2(1.86f, 1.49f);
    [SerializeField] private float referenceOrthographicSize = 5f;

    private Tilemap targetTilemap;
    private Vector3 baseScale;
    private Camera targetCamera;

    void Awake()
    {
        baseScale = transform.localScale;
        targetTilemap = FindTargetTilemap();
    }

    void LateUpdate()
    {
        if (targetTilemap == null)
        {
            targetTilemap = FindTargetTilemap();
            if (targetTilemap == null) return;
        }

        if (targetCamera == null || !targetCamera.isActiveAndEnabled)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera != null && targetCamera.orthographic)
        {
            float ratio = targetCamera.orthographicSize / referenceOrthographicSize;
            transform.localScale = baseScale * ratio;
        }

        Vector3 targetTopLeft = GetTilemapInnerTopLeft();
        Vector3 currentTopLeft = GetHeartsTopLeftWorld();
        transform.position += targetTopLeft - currentTopLeft;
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

    private Vector3 GetTilemapInnerTopLeft()
    {
        Bounds bounds = targetTilemap.localBounds;
        Vector3 worldMin = targetTilemap.transform.TransformPoint(bounds.min);
        Vector3 worldMax = targetTilemap.transform.TransformPoint(bounds.max);

        return new Vector3(
            worldMin.x + padding.x,
            worldMax.y - padding.y,
            transform.position.z);
    }

    private Vector3 GetHeartsTopLeftWorld()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0)
        {
            return transform.position;
        }

        float minX = float.MaxValue;
        float maxY = float.MinValue;
        bool foundVisible = false;

        foreach (SpriteRenderer renderer in renderers)
        {
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            Bounds bounds = renderer.bounds;
            if (bounds.min.x < minX) minX = bounds.min.x;
            if (bounds.max.y > maxY) maxY = bounds.max.y;
            foundVisible = true;
        }

        if (!foundVisible)
        {
            return transform.position;
        }

        return new Vector3(minX, maxY, transform.position.z);
    }
}
