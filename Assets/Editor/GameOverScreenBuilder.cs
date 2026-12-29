using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class GameOverScreenBuilder
{
    [MenuItem("Tools/Create Game Over Screen")]
    static void Create()
    {
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null)
        {
            EditorUtility.DisplayDialog("Game Over Screen",
                "Add a GameManager to the scene first.", "OK");
            return;
        }

        // canvas
        GameObject root = new GameObject("GameOverCanvas", typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // dark background
        RectTransform bg = MakeRect("Background", root.transform);
        Stretch(bg);
        bg.gameObject.AddComponent<Image>().color = new Color(0.06f, 0.02f, 0.03f, 0.88f);

        // content
        RectTransform content = MakeRect("Content", root.transform);
        Stretch(content);
        MakeText("Title", content, "GAME OVER", 150, new Color(1f, 0.3f, 0.15f),
            new Vector2(0, 150), new Vector2(1400, 200)).fontStyle = FontStyles.Bold;
        MakeText("Subtitle", content, "That looked like it hurt.", 44,
            new Color(0.85f, 0.8f, 0.78f), new Vector2(0, 20), new Vector2(1200, 80));

        // button
        RectTransform btnRect = MakeRect("TryAgainButton", content);
        btnRect.anchoredPosition = new Vector2(0, -140);
        btnRect.sizeDelta = new Vector2(420, 110);
        Image btnImage = btnRect.gameObject.AddComponent<Image>();
        Button button = btnRect.gameObject.AddComponent<Button>();
        button.targetGraphic = btnImage;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.8f, 0.2f, 0.1f);
        colors.highlightedColor = new Color(1f, 0.35f, 0.15f);
        colors.selectedColor = new Color(1f, 0.35f, 0.15f);
        colors.pressedColor = new Color(0.55f, 0.12f, 0.06f);
        button.colors = colors;
        MakeText("Label", btnRect, "Try Again", 48, Color.white,
            Vector2.zero, new Vector2(420, 110));
        UnityEventTools.AddPersistentListener(button.onClick, gm.Restart);

        // animation
        GameOverScreen screen = root.AddComponent<GameOverScreen>();
        screen.group = root.GetComponent<CanvasGroup>();
        screen.content = content;
        screen.firstSelected = button.gameObject;

        // put it in the GameManager slot
        SerializedObject so = new SerializedObject(gm);
        so.FindProperty("gameOverCanvas").objectReferenceValue = root;
        so.ApplyModifiedProperties();

        // buttons need an EventSystem
        if (Object.FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);
    }

    static RectTransform MakeRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    static TextMeshProUGUI MakeText(string name, Transform parent, string text,
        float size, Color color, Vector2 pos, Vector2 box)
    {
        RectTransform r = MakeRect(name, parent);
        r.anchoredPosition = pos;
        r.sizeDelta = box;
        TextMeshProUGUI t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }
}