using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeShopUI : MonoBehaviour
{
    [SerializeField] private UpgradeShopStation station;
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject openPrompt;
    [SerializeField] private Transform listParent;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 2.5f;

    private const float NodeWidth = 248f;
    private const float NodeHeight = 118f;
    private const float RowSpacing = 122f;
    private const float EdgeThickness = 5f;

    private static readonly Color LockedColor = new Color(0.20f, 0.25f, 0.29f, 0.98f);
    private static readonly Color UnaffordableColor = new Color(0.31f, 0.34f, 0.31f, 0.98f);
    private static readonly Color AvailableColor = new Color(0.08f, 0.35f, 0.37f, 0.98f);
    private static readonly Color MaxedColor = new Color(0.43f, 0.31f, 0.12f, 0.98f);
    private static readonly Color EdgeLockedColor = new Color(0.48f, 0.55f, 0.57f, 0.75f);
    private static readonly Color EdgeUnlockedColor = new Color(0.96f, 0.69f, 0.25f, 0.95f);

    private readonly Dictionary<UpgradeDefinition, Vector2> nodePositions = new Dictionary<UpgradeDefinition, Vector2>();
    private readonly Dictionary<UpgradeDefinition, int> nodeDepths = new Dictionary<UpgradeDefinition, int>();

    private RectTransform contentRect;
    private RectTransform graphRect;
    private RectTransform viewportRect;
    private ScrollRect scrollRect;
    private LayoutGroup contentLayout;
    private ContentSizeFitter contentSizeFitter;
    private Sprite uiSprite;
    private UpgradeDefinition selectedUpgrade;
    private float messageHideTime;
    private bool treeContainerReady;

    private void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (openPrompt != null) openPrompt.SetActive(false);
        if (messageText != null) messageText.text = string.Empty;
        if (titleText != null) titleText.text = "SHOP";

        uiSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        PrepareTreeContainer();
    }

    private void OnEnable()
    {
        if (station == null) return;
        station.PlayerEntered += OnPlayerEntered;
        station.PlayerExited += OnPlayerExited;
        station.AimChanged += OnAimChanged;
        station.Opened += OnOpened;
        station.Closed += OnClosed;
        station.Changed += Refresh;
        station.PurchaseAttempted += OnPurchaseAttempted;
    }

    private void OnDisable()
    {
        if (station == null) return;
        station.PlayerEntered -= OnPlayerEntered;
        station.PlayerExited -= OnPlayerExited;
        station.AimChanged -= OnAimChanged;
        station.Opened -= OnOpened;
        station.Closed -= OnClosed;
        station.Changed -= Refresh;
        station.PurchaseAttempted -= OnPurchaseAttempted;
    }

    private void OnDestroy()
    {
        if (uiSprite != null) Destroy(uiSprite);
    }

    private void Update()
    {
        if (messageText != null && messageText.text.Length > 0 && Time.unscaledTime >= messageHideTime)
            messageText.text = string.Empty;
    }

    private void OnPlayerEntered()
    {
        UpdateOpenPrompt();
    }

    private void OnPlayerExited()
    {
        if (openPrompt != null) openPrompt.SetActive(false);
    }

    private void OnAimChanged() => UpdateOpenPrompt();

    private void UpdateOpenPrompt()
    {
        if (openPrompt != null) openPrompt.SetActive(station.PlayerInRange && station.PlayerAimingAtStation && !station.IsOpen);
    }

    private void OnOpened()
    {
        if (openPrompt != null) openPrompt.SetActive(false);
        if (panel != null) panel.SetActive(true);
        Refresh();
    }

    private void OnClosed()
    {
        if (panel != null) panel.SetActive(false);
        UpdateOpenPrompt();
    }

    private void OnPurchaseAttempted(UpgradeDefinition upgrade, PurchaseResult result, string message)
    {
        if (messageText == null) return;
        messageText.text = message;
        messageHideTime = Time.unscaledTime + messageDuration;
    }

    public void Refresh()
    {
        if (station == null || !station.IsOpen || !PrepareTreeContainer()) return;

        IReadOnlyList<UpgradeShopEntry> entries = station.GetEntries();
        if (coinsText != null) coinsText.text = $"Coins: {station.Coins}";

        ClearGraph();
        if (entries.Count == 0)
        {
            CreateText("EmptyTree", "No upgrades are configured yet.", graphRect, 22f,
                Color.white, TextAlignmentOptions.Center, Vector2.zero, new Vector2(500f, 50f));
            return;
        }

        LayoutNodes(entries);
        CreateConnections(entries);
        CreateNodes(entries);

        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    private bool PrepareTreeContainer()
    {
        if (treeContainerReady) return listParent != null && graphRect != null;
        if (listParent == null)
        {
            Debug.LogWarning("[UpgradeShopUI] Assign the skill tree content transform.", this);
            return false;
        }

        contentRect = listParent as RectTransform;
        if (contentRect == null)
        {
            Debug.LogWarning("[UpgradeShopUI] The skill tree content must use a RectTransform.", this);
            return false;
        }

        scrollRect = listParent.GetComponentInParent<ScrollRect>();
        viewportRect = scrollRect != null ? scrollRect.viewport : null;
        contentLayout = listParent.GetComponent<LayoutGroup>();
        contentSizeFitter = listParent.GetComponent<ContentSizeFitter>();
        if (contentLayout != null) contentLayout.enabled = false;
        if (contentSizeFitter != null) contentSizeFitter.enabled = false;

        if (scrollRect != null)
        {
            scrollRect.horizontal = true;
            scrollRect.vertical = true;
        }

        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;

        var graphObject = new GameObject("SkillTreeGraph", typeof(RectTransform));
        graphObject.layer = listParent.gameObject.layer;
        graphObject.transform.SetParent(listParent, false);
        graphRect = graphObject.GetComponent<RectTransform>();
        graphRect.anchorMin = Vector2.zero;
        graphRect.anchorMax = Vector2.one;
        graphRect.offsetMin = Vector2.zero;
        graphRect.offsetMax = Vector2.zero;

        treeContainerReady = true;
        return true;
    }

    private void LayoutNodes(IReadOnlyList<UpgradeShopEntry> entries)
    {
        nodeDepths.Clear();
        nodePositions.Clear();

        var rankGroups = new SortedDictionary<int, List<UpgradeShopEntry>>();
        var visiting = new HashSet<UpgradeDefinition>();
        int maxDepth = 0;
        int maxRows = 1;

        for (int i = 0; i < entries.Count; i++)
        {
            UpgradeShopEntry entry = entries[i];
            int depth = GetDepth(entry.Upgrade, visiting);
            if (!rankGroups.TryGetValue(depth, out List<UpgradeShopEntry> group))
            {
                group = new List<UpgradeShopEntry>();
                rankGroups.Add(depth, group);
            }
            group.Add(entry);
            maxDepth = Mathf.Max(maxDepth, depth);
            maxRows = Mathf.Max(maxRows, group.Count);
        }

        Canvas.ForceUpdateCanvases();
        float viewWidth = viewportRect != null ? viewportRect.rect.width : contentRect.rect.width;
        float viewHeight = viewportRect != null ? viewportRect.rect.height : 500f;
        float columnSpacing = Mathf.Clamp((viewWidth - NodeWidth - 80f) * 0.5f, 210f, 300f);
        float graphWidth = Mathf.Max(viewWidth, maxDepth * columnSpacing + NodeWidth + 80f);
        float graphHeight = Mathf.Max(viewHeight, (maxRows - 1) * RowSpacing + NodeHeight + 32f);

        contentRect.sizeDelta = new Vector2(graphWidth - viewWidth, graphHeight);
        graphRect.anchorMin = Vector2.zero;
        graphRect.anchorMax = Vector2.one;
        graphRect.offsetMin = Vector2.zero;
        graphRect.offsetMax = Vector2.zero;

        float firstColumnX = -maxDepth * columnSpacing * 0.5f;
        foreach (KeyValuePair<int, List<UpgradeShopEntry>> group in rankGroups)
        {
            List<UpgradeShopEntry> rankedEntries = group.Value;
            float rankOffset = (rankedEntries.Count - 1) * RowSpacing * 0.5f;
            for (int i = 0; i < rankedEntries.Count; i++)
            {
                UpgradeDefinition upgrade = rankedEntries[i].Upgrade;
                float x = firstColumnX + group.Key * columnSpacing;
                float y = -rankOffset + i * RowSpacing;
                nodePositions[upgrade] = new Vector2(x, y);
                nodeDepths[upgrade] = group.Key;
            }
        }
    }

    private int GetDepth(UpgradeDefinition upgrade, HashSet<UpgradeDefinition> visiting)
    {
        if (upgrade == null) return 0;
        if (nodeDepths.TryGetValue(upgrade, out int cachedDepth)) return cachedDepth;
        if (!visiting.Add(upgrade)) return 0;

        int depth = 0;
        if (upgrade.requirements != null)
        {
            foreach (UpgradePrerequisite requirement in upgrade.requirements)
            {
                if (requirement == null || requirement.upgrade == null) continue;
                depth = Mathf.Max(depth, GetDepth(requirement.upgrade, visiting) + 1);
            }
        }

        visiting.Remove(upgrade);
        nodeDepths[upgrade] = depth;
        return depth;
    }

    private void CreateConnections(IReadOnlyList<UpgradeShopEntry> entries)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            UpgradeDefinition child = entries[i].Upgrade;
            if (child == null || child.requirements == null) continue;

            foreach (UpgradePrerequisite requirement in child.requirements)
            {
                if (requirement == null || requirement.upgrade == null ||
                    !nodePositions.TryGetValue(requirement.upgrade, out Vector2 parentPosition) ||
                    !nodePositions.TryGetValue(child, out Vector2 childPosition)) continue;

                Vector2 start = parentPosition + Vector2.right * (NodeWidth * 0.5f);
                Vector2 end = childPosition + Vector2.left * (NodeWidth * 0.5f);
                Vector2 delta = end - start;
                if (delta.x <= 0f) continue;

                var lineObject = new GameObject($"Dependency_{requirement.upgrade.Id}_{child.Id}",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                lineObject.layer = listParent.gameObject.layer;
                lineObject.transform.SetParent(graphRect, false);
                var lineRect = lineObject.GetComponent<RectTransform>();
                lineRect.anchorMin = new Vector2(0.5f, 0.5f);
                lineRect.anchorMax = new Vector2(0.5f, 0.5f);
                lineRect.pivot = new Vector2(0f, 0.5f);
                lineRect.anchoredPosition = start;
                lineRect.sizeDelta = new Vector2(delta.magnitude, EdgeThickness);
                lineRect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

                Image lineImage = lineObject.GetComponent<Image>();
                lineImage.sprite = uiSprite;
                lineImage.color = IsRequirementMet(child) ? EdgeUnlockedColor : EdgeLockedColor;
                lineImage.raycastTarget = false;
            }
        }
    }

    private void CreateNodes(IReadOnlyList<UpgradeShopEntry> entries)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            UpgradeShopEntry entry = entries[i];
            if (!nodePositions.TryGetValue(entry.Upgrade, out Vector2 position)) continue;

            CreateNode(entry, position);
        }
    }

    private void CreateNode(UpgradeShopEntry entry, Vector2 position)
    {
        var nodeObject = new GameObject($"UpgradeNode_{entry.Upgrade.Id}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(Outline));
        nodeObject.layer = listParent.gameObject.layer;
        nodeObject.transform.SetParent(graphRect, false);

        RectTransform nodeRect = nodeObject.GetComponent<RectTransform>();
        nodeRect.anchorMin = new Vector2(0.5f, 0.5f);
        nodeRect.anchorMax = new Vector2(0.5f, 0.5f);
        nodeRect.pivot = new Vector2(0.5f, 0.5f);
        nodeRect.anchoredPosition = position;
        nodeRect.sizeDelta = new Vector2(NodeWidth, NodeHeight);

        Image background = nodeObject.GetComponent<Image>();
        background.sprite = uiSprite;
        background.color = GetNodeColor(entry.State);

        Button button = nodeObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        UpgradeDefinition selected = entry.Upgrade;
        button.onClick.AddListener(() => OnNodeSelected(selected));

        Outline outline = nodeObject.GetComponent<Outline>();
        outline.effectColor = selectedUpgrade == selected ? EdgeUnlockedColor : new Color(0f, 0f, 0f, 0.4f);
        outline.effectDistance = selectedUpgrade == selected ? new Vector2(4f, -4f) : new Vector2(2f, -2f);
        outline.useGraphicAlpha = true;

        if (entry.Upgrade.icon != null)
        {
            Image icon = CreateImage("Icon", nodeObject.transform, entry.Upgrade.icon,
                new Vector2(12f, -10f), new Vector2(34f, 34f), new Color(1f, 1f, 1f, 0.95f));
            icon.preserveAspect = true;
        }

        TMP_FontAsset font = coinsText != null ? coinsText.font : TMP_Settings.defaultFontAsset;
        CreateAnchoredText("Name", entry.Upgrade.DisplayName, nodeObject.transform, font, 19f,
            Color.white, TextAlignmentOptions.Left, new Vector2(54f, -8f), new Vector2(-8f, -35f), true);

        string levelAndCost = entry.IsMaxed
            ? $"LEVEL {entry.Level}/{entry.MaxLevel}  ·  MAXED"
            : $"LEVEL {entry.Level}/{entry.MaxLevel}  ·  {entry.NextCost} COINS";
        CreateAnchoredText("LevelAndCost", levelAndCost, nodeObject.transform, font, 14f,
            new Color(1f, 0.88f, 0.65f), TextAlignmentOptions.Left,
            new Vector2(12f, -38f), new Vector2(-12f, -57f), false);

        CreateAnchoredText("Description", entry.Upgrade.GetDisplayDescription(), nodeObject.transform, font, 12.5f,
            new Color(0.91f, 0.93f, 0.91f), TextAlignmentOptions.TopLeft,
            new Vector2(12f, -61f), new Vector2(-12f, -87f), false);

        string stateLabel = GetStateLabel(entry);
        CreateAnchoredText("State", stateLabel, nodeObject.transform, font, 12.5f,
            GetStateTextColor(entry.State), TextAlignmentOptions.Center,
            new Vector2(8f, -90f), new Vector2(-8f, -110f), false);
    }

    private void OnNodeSelected(UpgradeDefinition upgrade)
    {
        selectedUpgrade = upgrade;
        station.Purchase(upgrade);
        Refresh();
    }

    private bool IsRequirementMet(UpgradeDefinition upgrade)
    {
        if (upgrade == null || upgrade.requirements == null) return true;
        foreach (UpgradePrerequisite requirement in upgrade.requirements)
        {
            if (requirement == null || requirement.upgrade == null) continue;
            if (UpgradeManager.Instance == null ||
                UpgradeManager.Instance.GetLevel(requirement.upgrade) < requirement.minLevel) return false;
        }
        return true;
    }

    private string GetStateLabel(UpgradeShopEntry entry)
    {
        switch (entry.State)
        {
            case UpgradeEntryState.Maxed:
                return "MAX LEVEL";
            case UpgradeEntryState.Locked:
                return entry.RequirementText.ToUpperInvariant();
            case UpgradeEntryState.NotEnoughCoins:
                return $"UNLOCKED  ·  NEED {Mathf.Max(0, entry.NextCost - station.Coins)} MORE COINS";
            default:
                return "UNLOCKED  ·  CLICK TO BUY";
        }
    }

    private static Color GetNodeColor(UpgradeEntryState state)
    {
        switch (state)
        {
            case UpgradeEntryState.Available: return AvailableColor;
            case UpgradeEntryState.NotEnoughCoins: return UnaffordableColor;
            case UpgradeEntryState.Maxed: return MaxedColor;
            default: return LockedColor;
        }
    }

    private static Color GetStateTextColor(UpgradeEntryState state)
    {
        switch (state)
        {
            case UpgradeEntryState.Available: return new Color(0.65f, 1f, 0.85f);
            case UpgradeEntryState.NotEnoughCoins: return new Color(1f, 0.84f, 0.52f);
            case UpgradeEntryState.Maxed: return new Color(1f, 0.83f, 0.32f);
            default: return new Color(0.74f, 0.80f, 0.83f);
        }
    }

    private Image CreateImage(string objectName, Transform parent, Sprite sprite, Vector2 position,
        Vector2 size, Color color)
    {
        var imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.layer = parent.gameObject.layer;
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private TMP_Text CreateAnchoredText(string objectName, string value, Transform parent, TMP_FontAsset font,
        float fontSize, Color color, TextAlignmentOptions alignment, Vector2 offsetMin, Vector2 offsetMax,
        bool autoSize)
    {
        var textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.layer = parent.gameObject.layer;
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.offsetMin = new Vector2(offsetMin.x, offsetMax.y);
        rect.offsetMax = new Vector2(offsetMax.x, offsetMin.y);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableAutoSizing = autoSize;
        text.fontSizeMin = autoSize ? 15f : fontSize;
        text.fontSizeMax = fontSize;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        return text;
    }

    private TMP_Text CreateText(string objectName, string value, Transform parent, float fontSize,
        Color color, TextAlignmentOptions alignment, Vector2 position, Vector2 size)
    {
        TMP_FontAsset font = coinsText != null ? coinsText.font : TMP_Settings.defaultFontAsset;
        var textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.layer = parent.gameObject.layer;
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        return text;
    }

    private void ClearGraph()
    {
        for (int i = graphRect.childCount - 1; i >= 0; i--)
        {
            Transform child = graphRect.GetChild(i);
            if (Application.isPlaying) Destroy(child.gameObject);
            else DestroyImmediate(child.gameObject);
        }
    }

}
