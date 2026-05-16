using System.Collections.Generic;
using TestDemo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.Demo3DAI
{
    public sealed class Demo3DAIHud : MonoBehaviour
    {
        private Canvas screenCanvas;
        private Health playerHealth;
        private Image playerHealthFill;
        private Text playerHealthValue;
        private readonly List<HealthBarBinding> enemyHealthBars = new();
        private GameObject modalRoot;

        private sealed class HealthBarBinding
        {
            public Health Health;
            public Image Fill;
            public Text Value;
        }

        public void Initialize()
        {
            screenCanvas = CommonUiBuilder.CreateCanvas("Demo3DAI Screen HUD", new Color(0f, 0f, 0f, 0f));
            CreatePlayerHealthPanel();
            CreateCrosshair();
            CreateModal();
        }

        public void BindPlayer(Health playerHealth)
        {
            this.playerHealth = playerHealth;
            playerHealth.Changed += UpdatePlayerHealth;
            UpdatePlayerHealth(playerHealth);
        }

        public void CreateEnemyHealthBar(Health enemyHealth)
        {
            var canvasObject = new GameObject(enemyHealth.name + " Health Bar");
            canvasObject.transform.SetParent(enemyHealth.transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 2.35f, 0f);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.transform.localScale = Vector3.one * 0.012f;

            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(150f, 38f);

            canvasObject.AddComponent<FaceCamera>();

            var background = CreateImage(canvas.transform, "Background", new Color(0.08f, 0.08f, 0.08f, 0.9f));
            Stretch(background.rectTransform, new Vector2(0f, 0f), new Vector2(0f, -18f));

            var fill = CreateImage(canvas.transform, "Fill", new Color(1f, 0.16f, 0.1f, 1f));
            Stretch(fill.rectTransform, new Vector2(3f, 3f), new Vector2(-3f, -21f));

            var valueText = CommonUiBuilder.CreateText(canvas.transform, "Value", FormatHealth(enemyHealth), 18, Color.white);
            var valueRect = valueText.GetComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(0f, 1f);
            valueRect.anchorMax = new Vector2(1f, 1f);
            valueRect.pivot = new Vector2(0.5f, 1f);
            valueRect.anchoredPosition = Vector2.zero;
            valueRect.sizeDelta = new Vector2(0f, 18f);

            enemyHealth.Changed += health =>
            {
                UpdateHealthBar(health, fill, valueText);
            };
            enemyHealth.Died += _ => Destroy(canvasObject);
            enemyHealthBars.Add(new HealthBarBinding
            {
                Health = enemyHealth,
                Fill = fill,
                Value = valueText
            });
            UpdateHealthBar(enemyHealth, fill, valueText);
        }

        public void ShowFailure()
        {
            ShowModal("\u5931\u8d25", "\u590d\u6d3b\u91cd\u65b0\u5f00\u59cb\u6e38\u620f");
        }

        public void ShowVictory()
        {
            ShowModal("\u80dc\u5229", "\u91cd\u65b0\u5f00\u59cb\u6e38\u620f");
        }

        private void Update()
        {
            if (playerHealth != null)
            {
                UpdatePlayerHealth(playerHealth);
            }

            for (var i = enemyHealthBars.Count - 1; i >= 0; i--)
            {
                var binding = enemyHealthBars[i];
                if (binding.Health == null || binding.Fill == null || binding.Value == null)
                {
                    enemyHealthBars.RemoveAt(i);
                    continue;
                }

                UpdateHealthBar(binding.Health, binding.Fill, binding.Value);
            }
        }

        private void CreatePlayerHealthPanel()
        {
            var panel = new GameObject("Player Health Panel");
            panel.transform.SetParent(screenCanvas.transform, false);
            var panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0f, 1f);
            panelRect.anchorMax = new Vector2(0f, 1f);
            panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(32f, -32f);
            panelRect.sizeDelta = new Vector2(360f, 72f);

            var label = CommonUiBuilder.CreateText(panel.transform, "Label", "\u73a9\u5bb6\u8840\u91cf", 24, Color.white);
            var labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 0.45f);
            labelRect.anchorMax = new Vector2(0f, 1f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = new Vector2(0f, 0f);
            labelRect.sizeDelta = new Vector2(150f, 38f);
            label.alignment = TextAnchor.MiddleLeft;

            playerHealthValue = CommonUiBuilder.CreateText(panel.transform, "Value", "", 24, Color.white);
            var valueRect = playerHealthValue.GetComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(1f, 0.45f);
            valueRect.anchorMax = new Vector2(1f, 1f);
            valueRect.pivot = new Vector2(1f, 0.5f);
            valueRect.anchoredPosition = Vector2.zero;
            valueRect.sizeDelta = new Vector2(180f, 38f);
            playerHealthValue.alignment = TextAnchor.MiddleRight;

            var barRoot = new GameObject("Health Bar");
            barRoot.transform.SetParent(panel.transform, false);
            var barRect = barRoot.AddComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0f, 0f);
            barRect.anchorMax = new Vector2(1f, 0f);
            barRect.pivot = new Vector2(0f, 0f);
            barRect.anchoredPosition = new Vector2(0f, 4f);
            barRect.sizeDelta = new Vector2(0f, 26f);

            var background = CreateImage(barRoot.transform, "Background", new Color(0.04f, 0.04f, 0.05f, 0.9f));
            Stretch(background.rectTransform);

            playerHealthFill = CreateImage(barRoot.transform, "Fill", new Color(0.15f, 0.7f, 1f, 1f));
            Stretch(playerHealthFill.rectTransform, new Vector2(3f, 3f), new Vector2(-3f, -3f));
        }

        private void CreateCrosshair()
        {
            var crosshair = new GameObject("Crosshair");
            crosshair.transform.SetParent(screenCanvas.transform, false);
            var crosshairRect = crosshair.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(crosshairRect, new Vector2(42f, 42f), Vector2.zero);

            var horizontal = CreateImage(crosshair.transform, "Horizontal", new Color(1f, 1f, 1f, 0.92f));
            var horizontalRect = horizontal.rectTransform;
            CommonUiBuilder.AnchorCenter(horizontalRect, new Vector2(34f, 3f), Vector2.zero);

            var vertical = CreateImage(crosshair.transform, "Vertical", new Color(1f, 1f, 1f, 0.92f));
            var verticalRect = vertical.rectTransform;
            CommonUiBuilder.AnchorCenter(verticalRect, new Vector2(3f, 34f), Vector2.zero);

            var center = CreateImage(crosshair.transform, "Center Dot", new Color(0.15f, 0.75f, 1f, 1f));
            var centerRect = center.rectTransform;
            CommonUiBuilder.AnchorCenter(centerRect, new Vector2(7f, 7f), Vector2.zero);
        }

        private void CreateModal()
        {
            modalRoot = new GameObject("Result Modal");
            modalRoot.transform.SetParent(screenCanvas.transform, false);
            var modalRect = modalRoot.AddComponent<RectTransform>();
            Stretch(modalRect);

            var dim = CreateImage(modalRoot.transform, "Dim", new Color(0f, 0f, 0f, 0.58f));
            Stretch(dim.rectTransform);

            var panel = new GameObject("Panel");
            panel.transform.SetParent(modalRoot.transform, false);
            var panelRect = panel.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(panelRect, new Vector2(560f, 330f), Vector2.zero);
            CreateImage(panel.transform, "Panel Background", new Color(0.1f, 0.12f, 0.16f, 0.96f));
            Stretch(panel.GetComponentInChildren<Image>().rectTransform);

            var title = CommonUiBuilder.CreateText(panel.transform, "Title", "", 52, Color.white);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -36f);
            titleRect.sizeDelta = new Vector2(-72f, 86f);

            var buttonGroup = new GameObject("Button Group");
            buttonGroup.transform.SetParent(panel.transform, false);
            var groupRect = buttonGroup.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(groupRect, new Vector2(460f, 110f), new Vector2(0f, -82f));

            var layout = buttonGroup.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 28f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var lobbyButton = CommonUiBuilder.CreateButton(buttonGroup.transform, "Back Lobby Button", "\u56de\u5230\u5927\u5385", SceneLoader.LoadMainScene);
            lobbyButton.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 76f);

            var restartButton = CommonUiBuilder.CreateButton(buttonGroup.transform, "Restart Button", "", SceneLoader.LoadDemo3DAI);
            restartButton.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 76f);

            modalRoot.SetActive(false);
        }

        private void ShowModal(string title, string restartText)
        {
            modalRoot.SetActive(true);
            modalRoot.transform.Find("Panel/Title").GetComponent<Text>().text = title;
            modalRoot.transform.Find("Panel/Button Group/Restart Button/Text").GetComponent<Text>().text = restartText;
        }

        private void UpdatePlayerHealth(Health health)
        {
            UpdateHealthBar(health, playerHealthFill, playerHealthValue);
        }

        private static void UpdateHealthBar(Health health, Image fill, Text value)
        {
            if (health == null)
            {
                return;
            }

            if (fill != null)
            {
                SetFillWidth(fill.rectTransform, health.Normalized);
            }

            if (value != null)
            {
                value.text = FormatHealth(health);
            }
        }

        private static string FormatHealth(Health health)
        {
            return Mathf.CeilToInt(health.Current) + "/" + Mathf.CeilToInt(health.Max);
        }

        private static void SetFillWidth(RectTransform fillRect, float normalized)
        {
            normalized = Mathf.Clamp01(normalized);
            var minY = fillRect.offsetMin.y;
            var maxY = fillRect.offsetMax.y;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(normalized, 1f);
            fillRect.offsetMin = new Vector2(3f, minY);
            fillRect.offsetMax = new Vector2(normalized <= 0.001f ? 3f : -3f, maxY);
        }

        private static Image CreateImage(Transform parent, string name, Color color)
        {
            var imageObject = new GameObject(name);
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static void Stretch(RectTransform rect)
        {
            Stretch(rect, Vector2.zero, Vector2.zero);
        }

        private static void Stretch(RectTransform rect, Vector2 minOffset, Vector2 maxOffset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = minOffset;
            rect.offsetMax = maxOffset;
        }
    }
}
