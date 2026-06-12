using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiManager : BaseManager<UiManager>
{
    public Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    private Transform top;
    private Transform middle;
    private Transform bottom;
    private Transform system;
    public RectTransform canvas;
    private bool isInitialized = false;

    public enum E_UiLayer
    {
        Top,
        Middle,
        Bottom,
        System
    }

    public UiManager()
    {
        Initialize();
    }

    /// <summary>
    /// 初始化UI系统，自动创建Canvas和EventSystem
    /// </summary>
    private void Initialize()
    {
        if (isInitialized) return;

        // 优先尝试从Resources加载Canvas
        GameObject canvasObj = TryLoadCanvas();

        if (canvasObj == null)
        {
            // 如果加载失败，动态创建Canvas
            canvasObj = CreateCanvas();
        }

        canvas = canvasObj.transform as RectTransform;
        if (canvas == null)
        {
            Debug.LogError("Canvas创建失败！");
            return;
        }

        // 获取或创建UI层级
        SetupUILayers();
        EnsureCanvasLayout();

        // 设置EventSystem
        SetupEventSystem();

        isInitialized = true;
        Debug.Log("UiManager 初始化完成");
    }

    /// <summary>
    /// 尝试从Resources加载Canvas预制体
    /// </summary>
    private GameObject TryLoadCanvas()
    {
        try
        {
            GameObject obj = ResManager.GetInstance().Load<GameObject>("UI/Canvas");
            if (obj != null)
            {
                GameObject.DontDestroyOnLoad(obj);
                Debug.Log("从Resources加载Canvas成功");
                return obj;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"加载Canvas预制体失败: {e.Message}");
        }
        return null;
    }

    /// <summary>
    /// 动态创建Canvas
    /// </summary>
    private GameObject CreateCanvas()
    {
        GameObject canvasObj = new GameObject("Canvas");

        // 添加RectTransform
        RectTransform rectTransform = canvasObj.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        // 添加Canvas组件
        Canvas canvasComp = canvasObj.AddComponent<Canvas>();
        canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasComp.sortingOrder = 0;

        // 添加CanvasScaler（支持分辨率适配）
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 540);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // 添加GraphicRaycaster（用于UI射线检测）
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject.DontDestroyOnLoad(canvasObj);
        Debug.Log("动态创建Canvas成功");

        return canvasObj;
    }

    /// <summary>
    /// 修正 Canvas 渲染模式、Scaler 与各 UI 层布局。
    /// </summary>
    private void EnsureCanvasLayout()
    {
        if (canvas == null) return;

        canvas.localScale = Vector3.one;

        // Overlay Canvas 根节点保持居中，由 CanvasScaler 负责缩放，不能拉伸到全屏。
        RectTransform canvasRect = canvas;
        canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
        canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
        canvasRect.pivot = new Vector2(0.5f, 0.5f);
        canvasRect.anchoredPosition = Vector2.zero;
        canvasRect.sizeDelta = Vector2.zero;

        Canvas canvasComp = canvas.GetComponent<Canvas>();
        if (canvasComp != null)
        {
            canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasComp.sortingOrder = 100;
        }

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        StretchLayer(bottom);
        StretchLayer(middle);
        StretchLayer(top);
        StretchLayer(system);

        Canvas.ForceUpdateCanvases();
    }

    private static void StretchLayer(Transform layer)
    {
        if (layer == null) return;

        RectTransform rect = layer as RectTransform;
        if (rect == null)
        {
            rect = layer.GetComponent<RectTransform>();
        }

        if (rect == null) return;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    /// <summary>
    /// 设置UI层级（Bottom, Middle, Top, System）
    /// </summary>
    private void SetupUILayers()
    {
        // 尝试从Canvas中查找已存在的层级
        bottom = canvas.Find("Bottom");
        middle = canvas.Find("Middle");
        top = canvas.Find("Top");
        system = canvas.Find("System");

        // 如果某个层级不存在，则创建它
        if (bottom == null) bottom = CreateLayer("Bottom");
        if (middle == null) middle = CreateLayer("Middle");
        if (top == null) top = CreateLayer("Top");
        if (system == null) system = CreateLayer("System");
    }

    /// <summary>
    /// 创建UI层级对象
    /// </summary>
    private Transform CreateLayer(string layerName)
    {
        GameObject layer = new GameObject(layerName);
        layer.transform.SetParent(canvas);
        layer.transform.localScale = Vector3.one;
        layer.transform.localPosition = Vector3.zero;

        RectTransform rect = layer.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return layer.transform;
    }

    /// <summary>
    /// 设置EventSystem（用于处理UI事件）
    /// </summary>
    private void SetupEventSystem()
    {
        // 检查场景中是否已有EventSystem
        EventSystem existingEventSystem = Object.FindObjectOfType<EventSystem>();
        if (existingEventSystem != null)
        {
            Debug.Log("场景中已存在EventSystem");
            return;
        }

        // 尝试从Resources加载EventSystem预制体
        GameObject eventSystemObj = null;
        try
        {
            eventSystemObj = ResManager.GetInstance().Load<GameObject>("UI/EventSystem");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"加载EventSystem预制体失败: {e.Message}");
        }

        // 如果加载失败，动态创建EventSystem
        if (eventSystemObj == null)
        {
            eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
            Debug.Log("动态创建EventSystem成功");
        }

        GameObject.DontDestroyOnLoad(eventSystemObj);
    }

    /// <summary>
    /// 显示面板（支持异步加载）
    /// </summary>
    public void ShowPanel<T>(string panelName, E_UiLayer layer, UnityAction<T> callback = null) where T : BasePanel
    {
        // 确保UI系统已初始化
        if (!isInitialized)
        {
            Initialize();
        }

        // 检查面板是否已存在
        if (panelDic.ContainsKey(panelName))
        {
            BasePanel existingPanel = panelDic[panelName];
            if (existingPanel != null)
            {
                existingPanel.ShowMe();
                callback?.Invoke(existingPanel as T);
                return;
            }
            else
            {
                // 如果面板对象为null但字典中有记录，清理无效记录
                panelDic.Remove(panelName);
            }
        }

        // 异步加载面板
        ResManager.GetInstance().LoadAsync<GameObject>("UI/" + panelName, (obj) =>
        {
            // 检查加载是否成功
            if (obj == null)
            {
                Debug.LogError($"加载面板失败！路径：UI/{panelName}");
                Debug.LogError($"请检查：Assets/Resources/UI/{panelName}.prefab 是否存在");
                callback?.Invoke(null);
                return;
            }

            // 获取目标层级父对象
            Transform father = GetLayerFather(layer);
            if (father == null)
            {
                Debug.LogError($"获取层级父对象失败！Layer: {layer}");
                Object.Destroy(obj);
                return;
            }

            // 设置父对象和Transform
            obj.transform.SetParent(father);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;

            RectTransform rectTransform = obj.transform as RectTransform;
            if (rectTransform != null)
            {
                rectTransform.offsetMax = Vector2.zero;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
            }

            // 获取面板组件
            T panel = obj.GetComponent<T>();
            if (panel == null)
            {
                Debug.LogError($"预制体 {panelName} 上没有找到 {typeof(T)} 组件！");
                Object.Destroy(obj);
                return;
            }

            // 回调并显示
            callback?.Invoke(panel);
            panel.ShowMe();

            // 添加到字典
            if (panelDic.ContainsKey(panelName))
            {
                panelDic[panelName] = panel;
            }
            else
            {
                panelDic.Add(panelName, panel);
            }

            Debug.Log($"面板加载成功：{panelName}");
        });
    }

    /// <summary>
    /// 同步显示面板（用于特殊情况）
    /// </summary>
    public T ShowPanelSync<T>(string panelName, E_UiLayer layer) where T : BasePanel
    {
        if (!isInitialized) Initialize();

        if (panelDic.ContainsKey(panelName))
        {
            T existingPanel = panelDic[panelName] as T;
            existingPanel?.ShowMe();
            return existingPanel;
        }

        GameObject obj = ResManager.GetInstance().Load<GameObject>("UI/" + panelName);
        if (obj == null)
        {
            Debug.LogError($"同步加载面板失败：UI/{panelName}");
            return null;
        }

        Transform father = GetLayerFather(layer);
        obj.transform.SetParent(father);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localScale = Vector3.one;

        T panel = obj.GetComponent<T>();
        if (panel != null)
        {
            panel.ShowMe();
            panelDic.Add(panelName, panel);
        }

        return panel;
    }

    /// <summary>
    /// 隐藏并销毁面板
    /// </summary>
    public void HidePanel(string panelName)
    {
        if (panelDic.ContainsKey(panelName))
        {
            BasePanel panel = panelDic[panelName];
            if (panel != null)
            {
                panel.HideMe();
                Object.Destroy(panel.gameObject);
            }
            panelDic.Remove(panelName);
            Debug.Log($"面板已隐藏并销毁：{panelName}");
        }
    }

    /// <summary>
    /// 获取已加载的面板
    /// </summary>
    public T GetPanel<T>(string panelName) where T : BasePanel
    {
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }
        return null;
    }

    /// <summary>
    /// 获取UI层级父对象
    /// </summary>
    public Transform GetLayerFather(E_UiLayer layer)
    {
        switch (layer)
        {
            case E_UiLayer.Top:
                return top;
            case E_UiLayer.Middle:
                return middle;
            case E_UiLayer.Bottom:
                return bottom;
            case E_UiLayer.System:
                return system;
            default:
                return middle;
        }
    }

    /// <summary>
    /// 添加自定义事件监听器
    /// </summary>
    public static void AddCustomEventListener(UIBehaviour control, EventTriggerType type, UnityAction<BaseEventData> callBack)
    {
        if (control == null)
        {
            Debug.LogError("控件为空，无法添加事件监听器");
            return;
        }

        EventTrigger trigger = control.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = control.gameObject.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(callBack);
        trigger.triggers.Add(entry);
    }

    /// <summary>
    /// 清空所有面板（场景切换时使用）
    /// </summary>
    public void ClearAllPanels()
    {
        foreach (var panel in panelDic.Values)
        {
            if (panel != null && panel.gameObject != null)
            {
                Object.Destroy(panel.gameObject);
            }
        }
        panelDic.Clear();
        Debug.Log("所有面板已清空");
    }
}