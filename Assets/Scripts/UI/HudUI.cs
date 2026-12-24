using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DesertTribes
{
    /// <summary>
    /// Arabic HUD built entirely from code (no prefabs).
    /// Game name: قبائل الصحراء — إعداد: عوض شامي — صاحب الفكرة
    /// Unity's legacy Text neither shapes Arabic nor lays it out right-to-left,
    /// so every string passes through ArabicReshaper.Fix at display time (see
    /// SetText). Game strings stay in proper logical Arabic everywhere else.
    /// </summary>
    public class HudUI : MonoBehaviour
    {
        public static HudUI Instance { get; private set; }

        private Text _resourcesText;
        private Text _messageText;
        private Text _raidStatusText;
        private GameObject _buildPanel;
        private GameObject _trainPanel;
        private GameObject _raidPanel;
        private Coroutine _messageRoutine;
        private Font _font;

        private static readonly Color PanelColor = new Color(0.16f, 0.10f, 0.07f, 0.88f);
        private static readonly Color ButtonColor = new Color(0.55f, 0.30f, 0.14f, 0.96f);
        private static readonly Color AccentColor = new Color(0.62f, 0.14f, 0.16f, 0.96f);
        private static readonly Color GoldText = new Color(1.0f, 0.85f, 0.45f);

        private void Awake()
        {
            Instance = this;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildCanvas();
            GameManager.Instance.OnResourcesChanged += RefreshResources;
            GameManager.Instance.OnMessage += ShowMessage;
            RefreshResources();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnResourcesChanged -= RefreshResources;
                GameManager.Instance.OnMessage -= ShowMessage;
            }
        }

        private void Update()
        {
            if (_raidPanel != null && _raidPanel.activeSelf && _raidStatusText != null)
                SetText(_raidStatusText, RaidSystem.Instance != null ? RaidSystem.Instance.StatusText() : "");
        }

        public void RefreshPanels()
        {
            bool raid = GameManager.Instance.InRaid;
            if (_raidPanel != null) _raidPanel.SetActive(raid);
            if (raid)
            {
                if (_buildPanel != null) _buildPanel.SetActive(false);
                if (_trainPanel != null) _trainPanel.SetActive(false);
            }
            RefreshResources();
        }

        private void RefreshResources()
        {
            if (_resourcesText == null) return;
            SaveData d = GameManager.Instance.Data;
            SetText(_resourcesText,
                "ماء " + d.water + "   |   ذهب " + d.gold + "   |   لؤلؤ " + d.pearls +
                "   |   الجيش " + GameManager.Instance.TotalTroops +
                "   |   غزوات ناجحة " + d.raidsWon);
        }

        private void ShowMessage(string message)
        {
            if (_messageText == null) return;
            SetText(_messageText, message);
            _messageText.gameObject.SetActive(true);
            if (_messageRoutine != null) StopCoroutine(_messageRoutine);
            _messageRoutine = StartCoroutine(HideMessageLater());
        }

        private IEnumerator HideMessageLater()
        {
            yield return new WaitForSeconds(4.2f);
            if (_messageText != null) _messageText.gameObject.SetActive(false);
        }

        // ---------- Canvas construction ----------

        private void BuildCanvas()
        {
            GameObject canvasGo = new GameObject("HUD");
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            Transform root = canvasGo.transform;

            // Top bar: game name + signature + resources.
            GameObject top = MakePanel(root, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -86f), new Vector2(0f, 0f), PanelColor);
            MakeText(top.transform, "قبائل الصحراء", 34, GoldText,
                new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(18f, -52f), new Vector2(-8f, -4f),
                TextAnchor.UpperLeft, FontStyle.Bold);
            MakeText(top.transform, "إعداد: عوض شامي — صاحب الفكرة", 17, Color.white,
                new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(18f, -82f), new Vector2(-8f, -54f),
                TextAnchor.UpperLeft, FontStyle.Normal);
            _resourcesText = MakeText(top.transform, "", 21, Color.white,
                new Vector2(0.42f, 0f), new Vector2(1f, 1f), new Vector2(8f, 8f), new Vector2(-18f, -8f),
                TextAnchor.MiddleRight, FontStyle.Bold);

            // Message toast.
            _messageText = MakeText(root, "", 24, GoldText,
                new Vector2(0.15f, 0.78f), new Vector2(0.85f, 0.90f), Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            _messageText.gameObject.SetActive(false);
            Outline outline = _messageText.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            // Bottom action bar.
            GameObject bottom = MakePanel(root, "BottomBar", new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 84f), PanelColor);
            string[] labels = { "بناء", "تدريب", "غزو", "حفظ" };
            for (int i = 0; i < labels.Length; i++)
            {
                int index = i;
                float x0 = 0.04f + i * 0.24f;
                Button btn = MakeButton(bottom.transform, labels[i],
                    new Vector2(x0, 0.12f), new Vector2(x0 + 0.20f, 0.88f),
                    i == 2 ? AccentColor : ButtonColor);
                btn.onClick.AddListener(() => OnMainButton(index));
            }

            _buildPanel = BuildBuildPanel(root);
            _trainPanel = BuildTrainPanel(root);
            _raidPanel = BuildRaidPanel(root);
            _buildPanel.SetActive(false);
            _trainPanel.SetActive(false);
            _raidPanel.SetActive(false);
        }

        private void OnMainButton(int index)
        {
            bool showBuild = index == 0 && !_buildPanel.activeSelf;
            bool showTrain = index == 1 && !_trainPanel.activeSelf;
            if (index == 2)
            {
                if (GameManager.Instance.InRaid) RaidSystem.Instance.ReturnHome();
                else RaidSystem.Instance.StartRaid();
            }
            else if (index == 3)
            {
                GameManager.Instance.Save();
                GameManager.Instance.ShowMessage("تم حفظ قريتك");
            }
            RefreshPanels();
            if (!GameManager.Instance.InRaid)
            {
                _buildPanel.SetActive(showBuild);
                _trainPanel.SetActive(showTrain);
            }
        }

        private GameObject BuildBuildPanel(Transform root)
        {
            GameObject panel = MakePanel(root, "BuildPanel", new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.42f),
                Vector2.zero, Vector2.zero, PanelColor);
            MakeText(panel.transform, "اختر مبنى ثم اضغط على الرمل داخل الأسوار", 20, GoldText,
                new Vector2(0f, 0.82f), new Vector2(1f, 1f), new Vector2(12f, 0f), new Vector2(-12f, 0f),
                TextAnchor.MiddleCenter, FontStyle.Bold);

            BuildingType[] types =
            {
                BuildingType.House, BuildingType.Well, BuildingType.GoldMine, BuildingType.Barracks,
                BuildingType.Tower, BuildingType.Wall, BuildingType.Market
            };
            for (int i = 0; i < types.Length; i++)
            {
                BuildingType type = types[i];
                float x0 = 0.02f + i * 0.138f;
                Button btn = MakeButton(panel.transform,
                    Balance.BuildingNameAr(type) + "\n" + Balance.BuildingGoldCost(type) + " ذهب",
                    new Vector2(x0, 0.14f), new Vector2(x0 + 0.128f, 0.76f), ButtonColor);
                btn.onClick.AddListener(() =>
                {
                    BuildSystem.Instance.BeginPlacement(type);
                    panel.SetActive(false);
                });
            }
            return panel;
        }

        private GameObject BuildTrainPanel(Transform root)
        {
            GameObject panel = MakePanel(root, "TrainPanel", new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.42f),
                Vector2.zero, Vector2.zero, PanelColor);
            MakeText(panel.transform, "التدريب بالماء — الجيش صغير الحجم بجانب المباني كما في الغزوات الكلاسيكية", 20, GoldText,
                new Vector2(0f, 0.82f), new Vector2(1f, 1f), new Vector2(12f, 0f), new Vector2(-12f, 0f),
                TextAnchor.MiddleCenter, FontStyle.Bold);

            TroopType[] types = { TroopType.Spearman, TroopType.Archer, TroopType.CamelRider, TroopType.Giant };
            for (int i = 0; i < types.Length; i++)
            {
                TroopType type = types[i];
                float x0 = 0.03f + i * 0.245f;
                Button btn = MakeButton(panel.transform,
                    Balance.TroopNameAr(type) + "\n" + Balance.TroopWaterCost(type) + " ماء",
                    new Vector2(x0, 0.14f), new Vector2(x0 + 0.225f, 0.76f), ButtonColor);
                btn.onClick.AddListener(() => GameManager.Instance.Train(type));
            }
            return panel;
        }

        private GameObject BuildRaidPanel(Transform root)
        {
            GameObject panel = MakePanel(root, "RaidPanel", new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.36f),
                Vector2.zero, Vector2.zero, PanelColor);
            _raidStatusText = MakeText(panel.transform, "", 20, Color.white,
                new Vector2(0f, 0.68f), new Vector2(1f, 1f), new Vector2(12f, 0f), new Vector2(-12f, 0f),
                TextAnchor.MiddleCenter, FontStyle.Bold);

            Button deploy = MakeButton(panel.transform, "انشر موجة",
                new Vector2(0.06f, 0.12f), new Vector2(0.48f, 0.62f), AccentColor);
            deploy.onClick.AddListener(() => RaidSystem.Instance.DeployWave());

            Button home = MakeButton(panel.transform, "عودة إلى القرية",
                new Vector2(0.52f, 0.12f), new Vector2(0.94f, 0.62f), ButtonColor);
            home.onClick.AddListener(() => RaidSystem.Instance.ReturnHome());
            return panel;
        }

        // ---------- UI primitives ----------

        private GameObject MakePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            Image image = go.AddComponent<Image>();
            image.color = color;
            return go;
        }

        // Single display point: shape + visual-order every HUD string once.
        private static void SetText(Text text, string content)
        {
            if (text != null) text.text = ArabicReshaper.Fix(content);
        }

        private Text MakeText(Transform parent, string content, int size, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            TextAnchor alignment, FontStyle style)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            Text text = go.AddComponent<Text>();
            SetText(text, content);
            text.font = _font;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = style;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private Button MakeButton(Transform parent, string label,
            Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = go.AddComponent<Image>();
            image.color = color;
            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
            button.colors = colors;

            Text text = MakeText(go.transform, label, 22, Color.white,
                Vector2.zero, Vector2.one, new Vector2(4f, 4f), new Vector2(-4f, -4f),
                TextAnchor.MiddleCenter, FontStyle.Bold);
            text.raycastTarget = false;
            return button;
        }
    }
}
