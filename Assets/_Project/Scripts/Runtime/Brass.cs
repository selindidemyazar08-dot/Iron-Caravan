using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

// All coordinates are in the safe 1280 x 720 canvas.
internal static class Brass
{
    internal static readonly Color Ink = Hex(0x17181E), Coal = Hex(0x28282F), Gold = Hex(0xF5C47A),
        Bronze = Hex(0x96704A), Ivory = Hex(0xFFF2D7), Wine = Hex(0x802E2C), Green = Hex(0x99C692);
    static Font font;
    // Recycle individual UI parts between tabs. The scene owns the inactive root.
    static RectTransform storage;
    static ObjectPool<RectTransform> layouts, labels, pictures, buttons;
    internal static void Begin(Transform parent)
    {
        storage = new GameObject("UI storage", typeof(RectTransform)).GetComponent<RectTransform>();
        storage.SetParent(parent, false);
        storage.gameObject.SetActive(false);
        layouts = new ObjectPool<RectTransform>(() => NewPart(0), 1);
        labels = new ObjectPool<RectTransform>(() => NewPart(1), 1);
        pictures = new ObjectPool<RectTransform>(() => NewPart(2), 1);
        buttons = new ObjectPool<RectTransform>(() => NewPart(3), 1);
    }
    static RectTransform NewPart(int kind)
    {
        var r = new GameObject("Part", typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(storage, false);
        if (kind == 1) r.gameObject.AddComponent<Text>();
        if (kind >= 2) r.gameObject.AddComponent<Image>();
        if (kind == 3) r.gameObject.AddComponent<Button>();
        return r;
    }
    internal static void Release(RectTransform r)
    {
        r.SetParent(storage, false);
        while (r.childCount > 0) Release((RectTransform)r.GetChild(r.childCount - 1));
        if (r.TryGetComponent<Button>(out var b))
        {
            b.onClick.RemoveAllListeners();
            b.targetGraphic = null;
            b.interactable = true;
            if (r.TryGetComponent<UnityEngine.EventSystems.EventTrigger>(out var trigger))
                trigger.triggers.Clear();
            buttons.Release(r);
        }
        else if (r.TryGetComponent<Text>(out _)) labels.Release(r);
        else if (r.TryGetComponent<Image>(out _)) pictures.Release(r);
        else layouts.Release(r);
    }
    static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    internal static RectTransform Box(Transform p, string id, float x, float y, float w, float h, int kind = 0)
    {
        var r = (kind == 1 ? labels : kind == 2 ? pictures : kind == 3 ? buttons : layouts).Get();
        r.name = id;
        r.pivot = new Vector2(.5f, .5f);
        r.localRotation = Quaternion.identity;
        r.SetParent(p, false);
        r.anchorMin = r.anchorMax = Vector2.up;
        r.sizeDelta = new Vector2(w, h);
        r.anchoredPosition = new Vector2(x + w / 2, -y - h / 2);
        return r;
    }
    internal static Image Fill(Transform p, string id, float x, float y, float w, float h, Color color)
    {
        var img = Box(p, id, x, y, w, h, 2).GetComponent<Image>();
        img.canvasRenderer.SetColor(Color.white);
        img.color = color; img.raycastTarget = false;
        return img;
    }
    internal static RectTransform Plate(Transform p, string id, int x, int y, int w, int h)
    {
        var r = Box(p, id, x, y, w, h);
        Fill(r, "Shadow", 2, 4, w, h, new Color(0, 0, 0, .4f));
        Fill(r, "Rim", 0, 0, w, h, Bronze);
        Fill(r, "Enamel", 1, 1, w - 2, h - 2, Ink).raycastTarget = true;
        Fill(r, "Lip", 3, 2, w - 6, 1, Gold);
        return r;
    }
    internal static Text Txt(Transform p, string id, string value, int x, int y, int w, int h, int size, Color c, bool centered = false)
    {
        var t = Box(p, id, x, y, w, h, 1).GetComponent<Text>();
        if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.font = font; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = c;
        t.alignment = centered ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        t.raycastTarget = false; t.text = value;
        return t;
    }
    internal static Button Btn(Transform p, string id, string value, int x, int y, int w, int h, UnityAction fn, bool primary = false)
    {
        var r = Box(p, id, x, y, w, h, 3);
        var baseImg = r.GetComponent<Image>();
        baseImg.color = primary ? Gold : Bronze;
        var face = Fill(r, "Face", 1, 1, w - 2, h - 2, primary ? Wine : Coal);
        Fill(r, "Bevel", 2, 2, w - 4, 2, new Color(1, .9f, .7f, .12f));
        var b = r.GetComponent<Button>();
        b.targetGraphic = face;
        var colors = b.colors;
        colors.highlightedColor = new Color(1.6f, 1.45f, 1.2f);
        colors.pressedColor = new Color(.65f, .6f, .55f);
        colors.disabledColor = new Color(.42f, .42f, .42f);
        colors.selectedColor = Color.white;
        colors.colorMultiplier = 1;
        b.colors = colors;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        b.onClick.AddListener(fn);
        Txt(r, "Caption", value, 3, 0, w - 6, h, h >= 50 ? 20 : 17, Ivory, true);
        return b;
    }
    internal static void Line(Transform p, float x, float y, float a, float b, float width, Color color)
    {
        float length = Mathf.Sqrt((a - x) * (a - x) + (b - y) * (b - y));
        var r = Fill(p, "Stroke", (x + a - length) * .5f, (y + b - width) * .5f, length, width, color);
        r.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(y - b, a - x) * Mathf.Rad2Deg);
    }

    // Silhouettes composed of angled brass facets, in a 32-unit square.
    internal static void Icon(Transform p, int x, int y, int kind)
    {
        var r = Box(p, "Emblem", x, y, 32, 32);
        void Bar(int a, int b, int c, int d, int w = 4) => Line(r, a, b, c, d, w, Gold);
        void Bolt(int a, int b, int size) => Fill(r, "Bolt", a - size / 2, b - size / 2, size, size, Gold).rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        switch (kind)
        {
            case 0: Bar(3, 27, 3, 8); Bar(3, 8, 12, 4); Bar(12, 4, 21, 9); Bar(21, 9, 29, 5); Bar(29, 5, 29, 24); Bar(12, 4, 12, 24); Bar(21, 8, 21, 28); break;
            case 1: Bar(3, 16, 29, 16, 12); Bar(8, 6, 24, 6); Bolt(8, 26, 6); Bolt(24, 26, 6); break;
            case 2: Bolt(16, 8, 10); Bar(5, 25, 11, 18, 6); Bar(10, 19, 22, 19, 6); Bar(21, 18, 27, 25, 6); Bar(5, 26, 27, 26); break;
            case 3: Bar(4, 29, 11, 3); Bar(28, 29, 21, 3); for (int i = 0; i < 3; i++) Bar(6 - i * 2, 8 + 8 * i, 26 + i * 2, 8 + 8 * i, 3); break;
            case 4: Bar(3, 13, 9, 5, 6); Bar(23, 5, 29, 13, 6); Bar(8, 6, 24, 6); Bar(2, 14, 30, 14); Bar(6, 16, 6, 27); Bar(26, 16, 26, 27); Bar(4, 27, 28, 27); break;
            case 5: Bar(3, 10, 16, 3); Bar(16, 3, 29, 10); Bar(3, 10, 16, 17); Bar(16, 17, 29, 10); Bar(5, 10, 5, 24); Bar(27, 10, 27, 24); Bar(16, 17, 16, 30); break;
            case 6: Bar(5, 4, 27, 4); Bar(5, 28, 27, 28); Bar(8, 5, 24, 27); Bar(24, 5, 8, 27); break;
            case 7: Bar(5, 28, 25, 8, 6); Bar(19, 3, 30, 14, 6); Bolt(6, 26, 7); break;
            case 8: Bar(6, 29, 6, 17, 6); Bar(16, 29, 16, 4, 6); Bar(26, 29, 26, 11, 6); break;
            default: Bar(3, 7, 29, 7); Bar(3, 25, 29, 25); Bar(3, 6, 3, 26); Bar(29, 6, 29, 26); Bar(4, 8, 16, 18, 3); Bar(16, 18, 28, 8, 3); break;
        }
    }
}
