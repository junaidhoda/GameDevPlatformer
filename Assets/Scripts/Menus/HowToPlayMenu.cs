using UnityEngine;
using UnityEngine.Events;
using TMPro;

// "How to Play" screen with the controls and a few tips, in the same style as
// the other menus. Opened from the main menu and from the pause menu.
public static class HowToPlayMenu
{
    static readonly Color KeyColour = new Color(0.9608f, 0.7765f, 0.3647f, 1f);
    static readonly Color TextColour = new Color(0.7843f, 0.9137f, 0.9451f, 1f);

    const string Keys =
        "W A S D\n" +
        "SPACE\n" +
        "LEFT SHIFT\n" +
        "LEFT CTRL\n" +
        "Q  /  RIGHT CLICK\n" +
        "ARROW KEYS\n" +
        "ESC  /  P";

    const string Actions =
        "Move\n" +
        "Jump (tap for a small hop)\n" +
        "Sprint\n" +
        "Crouch\n" +
        "Dash (works in the air too)\n" +
        "Turn the camera (or hold left click)\n" +
        "Pause";

    const string Tips =
        "Collect the treasure and reach the end of each level before the timer runs out.\n" +
        "Dash straight through enemies to defeat them. Glowing rings are checkpoints.\n" +
        "Dark trash clouds your visor, brown trash slows you down. In Level 4, grab air bubbles!";

    // Returns the menu object; it closes itself when BACK is pressed.
    public static GameObject Show(UnityAction onClosed = null)
    {
        GameObject root = null;
        root = GameMenuUI.Build("HowToPlayMenu", "HOW TO", "PLAY", null,
            new GameMenuUI.ButtonSpec("BACK", () =>
            {
                Object.Destroy(root);
                if (onClosed != null) onClosed();
            }));

        Canvas canvas = root.GetComponent<Canvas>();
        if (canvas != null) canvas.sortingOrder = 110; // above the pause menu

        // Make the panel wider and taller to fit the controls
        RectTransform panel = FindRect(root.transform, "Menu Panel");
        if (panel == null) return root;
        panel.sizeDelta = new Vector2(980f, 860f);
        float top = 430f;

        Place(FindRect(panel, "TitleTop"), top - 85f);
        Place(FindRect(panel, "TitleBottom"), top - 145f);

        TMP_FontAsset font = null;
        TMP_Text title = panel.GetComponentInChildren<TMP_Text>();
        if (title != null) font = title.font;

        AddText(panel, "Keys", Keys, KeyColour, TextAlignmentOptions.TopRight, font,
            new Vector2(-225f, top - 400f), new Vector2(380f, 330f), 30f);
        AddText(panel, "Actions", Actions, TextColour, TextAlignmentOptions.TopLeft, font,
            new Vector2(215f, top - 400f), new Vector2(470f, 330f), 30f);
        AddText(panel, "Tips", Tips, TextColour, TextAlignmentOptions.Top, font,
            new Vector2(0f, top - 660f), new Vector2(880f, 150f), 22f);

        foreach (RectTransform child in panel)
            if (child.name.EndsWith("Button")) Place(child, -top + 75f);

        return root;
    }

    static void AddText(RectTransform parent, string name, string text, Color colour,
        TextAlignmentOptions alignment, TMP_FontAsset font, Vector2 position, Vector2 size, float fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = colour;
        tmp.alignment = alignment;
        tmp.lineSpacing = 18f;
        tmp.raycastTarget = false;

        RectTransform rect = tmp.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static void Place(RectTransform rect, float y)
    {
        if (rect != null) rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
    }

    static RectTransform FindRect(Transform parent, string name)
    {
        foreach (RectTransform child in parent.GetComponentsInChildren<RectTransform>(true))
            if (child.name == name) return child;
        return null;
    }
}
