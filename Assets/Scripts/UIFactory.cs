using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Small helper that builds Unity UI (uGUI Canvas, Text, Button, Image) from code.
/// Building the UI in code means there are no Inspector references to forget to connect.
/// </summary>
public static class UIFactory
{
    private static Font cachedFont;

    /// <summary>Unity's built-in font (no font asset needed).</summary>
    public static Font DefaultFont
    {
        get
        {
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (cachedFont == null)
                {
                    cachedFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
                }
            }

            return cachedFont;
        }
    }

    /// <summary>Creates a full-screen overlay Canvas that scales with screen size.</summary>
    public static Canvas CreateCanvas(string name, Transform parent, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        if (parent != null)
        {
            go.transform.SetParent(parent, false);
        }

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    /// <summary>Creates a full-screen coloured panel.</summary>
    public static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        Stretch(go.GetComponent<RectTransform>());

        Image image = go.GetComponent<Image>();
        image.color = color;
        return go;
    }

    /// <summary>Creates a Text label with a dark outline so it is readable on any background.</summary>
    public static Text CreateText(Transform parent, string name, string content, int fontSize,
                                  TextAnchor alignment, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);

        Text text = go.GetComponent<Text>();
        text.font = DefaultFont;
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    /// <summary>Creates a clickable Button with a centred label.</summary>
    public static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPosition,
                                      Vector2 size, Color backgroundColor, UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        SetRect(go.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                anchoredPosition, size);

        Image image = go.GetComponent<Image>();
        image.color = backgroundColor;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        if (onClick != null)
        {
            button.onClick.AddListener(onClick);
        }

        Text text = CreateText(go.transform, "Label", label, 48, TextAnchor.MiddleCenter, Color.white);
        Stretch(text.GetComponent<RectTransform>());
        return button;
    }

    /// <summary>Positions a RectTransform using a single anchor point.</summary>
    public static void SetRect(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
    }

    /// <summary>Makes a RectTransform fill its parent.</summary>
    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>UI buttons only work if the scene contains an EventSystem.</summary>
    public static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }
}
