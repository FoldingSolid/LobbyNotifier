using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LobbyNotifier;

internal sealed class NotificationHud
{
    private const int Capacity = 4;
    private readonly List<(string Name, bool Joined, double Until)> pending = new(Capacity);
    private readonly Row[] rows = new Row[Capacity];
    private GameObject root;
    private TMP_Text source;
    private Material material;
    private bool dirty;

    public bool HasMessages => pending.Count > 0;

    public void Push(string name, bool joined, double until)
    {
        if (pending.Count == Capacity) pending.RemoveAt(0);
        pending.Add((name, joined, until));
        dirty = true;
    }

    public void Clear()
    {
        pending.Clear();
        ReleaseCanvas();
    }

    private void ReleaseCanvas()
    {
        if (root) Object.Destroy(root);
        if (material) Object.Destroy(material);
        root = null;
        material = null;
        source = null;
        System.Array.Clear(rows, 0, rows.Length);
    }

    public void Tick(double now)
    {
        if (pending.Count == 0) return;
        for (int i = pending.Count - 1; i >= 0; i--)
        {
            if (pending[i].Until > now) continue;
            pending.RemoveAt(i);
            dirty = true;
        }
        if (pending.Count == 0)
        {
            if (root) root.SetActive(false);
            return;
        }

        var template = FindTemplate();
        if (!template)
        {
            if (root) root.SetActive(false);
            return;
        }
        if (!root || source != template || rows[0] == null || rows[0].Name.font != template.font)
            CreateCanvas(template);

        root.SetActive(true);
        for (int i = 0; i < Capacity; i++)
        {
            if (i >= pending.Count)
            {
                if (dirty && rows[i] != null) rows[i].Group.gameObject.SetActive(false);
                continue;
            }
            var item = pending[i];
            var row = rows[i] ??= new Row(root.transform, i, source, material);
            if (dirty) row.Show(item.Name, item.Joined);
            row.Group.alpha = Mathf.Clamp01((float)(item.Until - now) / 0.25f);
        }
        dirty = false;
    }

    private static TMP_Text FindTemplate()
    {
        if (HealthUI.instance && HealthUI.instance.uiText && HealthUI.instance.uiText.font)
            return HealthUI.instance.uiText;
        if (EnergyUI.instance && EnergyUI.instance.uiText && EnergyUI.instance.uiText.font)
            return EnergyUI.instance.uiText;
        // The pre-game lobby can exist before the gameplay HUD.
        if (MenuPageLobby.instance && MenuPageLobby.instance.roomNameText && MenuPageLobby.instance.roomNameText.font)
            return MenuPageLobby.instance.roomNameText;
        if (MenuPageLobby.instance && MenuPageLobby.instance.chatPromptText && MenuPageLobby.instance.chatPromptText.font)
            return MenuPageLobby.instance.chatPromptText;
        if (ChatUI.instance && ChatUI.instance.chatText && ChatUI.instance.chatText.font)
            return ChatUI.instance.chatText;
        return null;
    }

    private void CreateCanvas(TMP_Text template)
    {
        ReleaseCanvas();
        source = template;
        root = new GameObject("LobbyNotifier", typeof(RectTransform), typeof(Canvas));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 540);
        scaler.matchWidthOrHeight = 1;

        // Keep the HUD atlas and outline. Apply shadow only to our own material.
        material = new Material(template.fontSharedMaterial ? template.fontSharedMaterial : template.font.material);
        if (material.HasProperty("_UnderlayColor"))
        {
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", new Color(0, 0, 0, 0.85f));
            material.SetFloat("_UnderlayOffsetY", -0.65f);
        }
        dirty = true;
    }

    private sealed class Row
    {
        public readonly CanvasGroup Group;
        public readonly TextMeshProUGUI Name;
        private readonly TextMeshProUGUI action;

        public Row(Transform parent, int index, TMP_Text template, Material style)
        {
            var obj = new GameObject("Notification", typeof(RectTransform), typeof(CanvasGroup));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.55f, 1);
            rect.anchorMax = rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(-16, 24);
            rect.anchoredPosition = new Vector2(-16, -14 - index * 24);
            Group = obj.GetComponent<CanvasGroup>();
            Group.blocksRaycasts = Group.interactable = false;
            Name = CreateLabel("Player", rect, template, style);
            action = CreateLabel("Event", rect, template, style);
        }

        public void Show(string name, bool joined)
        {
            Group.gameObject.SetActive(true);
            action.text = joined ? "joined" : "left";
            action.color = joined ? new Color32(255, 224, 68, 255) : new Color32(255, 94, 80, 255);
            // Reserve the event width even when a long nickname needs truncation.
            float width = Mathf.Ceil(action.preferredWidth) + 6;
            Name.rectTransform.offsetMax = new Vector2(-width, 0);
            Name.text = name;
        }

        private static TextMeshProUGUI CreateLabel(string title, Transform parent, TMP_Text template, Material style)
        {
            var obj = new GameObject(title, typeof(RectTransform));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var text = obj.AddComponent<TextMeshProUGUI>();
            text.font = template.font;
            text.fontSharedMaterial = style;
            text.fontStyle = template.fontStyle;
            text.characterSpacing = template.characterSpacing;
            text.fontSize = 17;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Right;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.richText = text.parseCtrlCharacters = text.raycastTarget = false;
            return text;
        }
    }
}
