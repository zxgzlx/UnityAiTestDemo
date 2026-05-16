using TestDemo.Common;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.Demo2DAI
{
    public sealed class Demo2DAIHud : MonoBehaviour
    {
        private Canvas canvas;
        private RectTransform canvasRect;
        private RectTransform coinTarget;
        private Text scoreText;
        private Text distanceText;
        private GameObject modalRoot;
        private Vector3 coinTargetBaseScale;

        public void Initialize()
        {
            canvas = CommonUiBuilder.CreateCanvas("Demo2DAI HUD", new Color(0f, 0f, 0f, 0f));
            canvasRect = canvas.GetComponent<RectTransform>();
            CreateStats();
            CreateModal();
        }

        public void SetStats(int score, float distance)
        {
            scoreText.text = "\u91d1\u5e01 " + score;
            distanceText.text = "\u8ddd\u79bb " + Mathf.Max(0, Mathf.FloorToInt(distance)) + "m";
        }

        public void SetCoinIcon(Sprite sprite)
        {
            if (coinTarget != null && coinTarget.TryGetComponent<Image>(out var image))
            {
                image.sprite = sprite;
                image.preserveAspect = true;
            }
        }

        public void ShowFailure()
        {
            modalRoot.SetActive(true);
        }

        public void PlayCoinCollect(Sprite coinSprite, Vector3 worldPosition, Action onArrived)
        {
            var screenPoint = Camera.main.WorldToScreenPoint(worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out var startPoint);

            var flyRoot = new GameObject("Flying Coin");
            flyRoot.transform.SetParent(canvas.transform, false);
            var flyRect = flyRoot.AddComponent<RectTransform>();
            flyRect.sizeDelta = new Vector2(44f, 44f);

            var image = flyRoot.AddComponent<Image>();
            image.sprite = coinSprite;
            image.preserveAspect = true;
            image.raycastTarget = false;

            var trail = new RectTransform[5];
            for (var i = 0; i < trail.Length; i++)
            {
                var dot = new GameObject("Trail " + i);
                dot.transform.SetParent(flyRoot.transform.parent, false);
                var rect = dot.AddComponent<RectTransform>();
                rect.sizeDelta = new Vector2(28f - i * 3f, 28f - i * 3f);
                var dotImage = dot.AddComponent<Image>();
                dotImage.sprite = coinSprite;
                dotImage.color = new Color(1f, 0.82f, 0.2f, 0.45f - i * 0.06f);
                dotImage.preserveAspect = true;
                dotImage.raycastTarget = false;
                trail[i] = rect;
            }

            var endPoint = (Vector2)canvasRect.InverseTransformPoint(coinTarget.position);
            flyRoot.AddComponent<CoinFlyToHud2D>().Initialize(flyRect, trail, startPoint, endPoint, () =>
            {
                for (var i = 0; i < trail.Length; i++)
                {
                    if (trail[i] != null)
                    {
                        Destroy(trail[i].gameObject);
                    }
                }

                StartCoroutine(PulseCoinTarget());
                onArrived?.Invoke();
            });
        }

        private void CreateStats()
        {
            var panel = new GameObject("Stats Panel");
            panel.transform.SetParent(canvas.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(32f, -28f);
            rect.sizeDelta = new Vector2(420f, 110f);

            scoreText = CommonUiBuilder.CreateText(panel.transform, "Score", "", 34, Color.white);
            var scoreRect = scoreText.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0f, 0.5f);
            scoreRect.anchorMax = Vector2.one;
            scoreRect.offsetMin = new Vector2(50f, 0f);
            scoreRect.offsetMax = Vector2.zero;
            scoreText.alignment = TextAnchor.MiddleLeft;

            var coinIcon = new GameObject("Coin Icon");
            coinIcon.transform.SetParent(panel.transform, false);
            coinTarget = coinIcon.AddComponent<RectTransform>();
            coinTarget.anchorMin = new Vector2(0f, 0.5f);
            coinTarget.anchorMax = new Vector2(0f, 1f);
            coinTarget.pivot = new Vector2(0f, 0.5f);
            coinTarget.anchoredPosition = new Vector2(0f, 0f);
            coinTarget.sizeDelta = new Vector2(42f, 42f);
            coinTargetBaseScale = Vector3.one;
            var iconImage = coinIcon.AddComponent<Image>();
            iconImage.color = new Color(1f, 0.82f, 0.16f, 1f);
            iconImage.raycastTarget = false;

            distanceText = CommonUiBuilder.CreateText(panel.transform, "Distance", "", 28, Color.white);
            var distanceRect = distanceText.GetComponent<RectTransform>();
            distanceRect.anchorMin = Vector2.zero;
            distanceRect.anchorMax = new Vector2(1f, 0.5f);
            distanceRect.offsetMin = Vector2.zero;
            distanceRect.offsetMax = Vector2.zero;
            distanceText.alignment = TextAnchor.MiddleLeft;
        }

        private void CreateModal()
        {
            modalRoot = new GameObject("Failure Modal");
            modalRoot.transform.SetParent(canvas.transform, false);
            var modalRect = modalRoot.AddComponent<RectTransform>();
            CommonUiBuilder.Stretch(modalRect);

            var dim = CreateImage(modalRoot.transform, "Dim", new Color(0f, 0f, 0f, 0.58f));
            CommonUiBuilder.Stretch(dim.rectTransform);

            var panel = new GameObject("Panel");
            panel.transform.SetParent(modalRoot.transform, false);
            var panelRect = panel.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(panelRect, new Vector2(560f, 330f), Vector2.zero);
            var panelImage = CreateImage(panel.transform, "Panel Background", new Color(0.08f, 0.1f, 0.16f, 0.96f));
            CommonUiBuilder.Stretch(panelImage.rectTransform);

            var title = CommonUiBuilder.CreateText(panel.transform, "Title", "\u5931\u8d25", 54, Color.white);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = Vector2.one;
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -36f);
            titleRect.sizeDelta = new Vector2(-72f, 86f);

            var group = new GameObject("Button Group");
            group.transform.SetParent(panel.transform, false);
            var groupRect = group.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(groupRect, new Vector2(460f, 110f), new Vector2(0f, -82f));

            var layout = group.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 28f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var lobbyButton = CommonUiBuilder.CreateButton(group.transform, "Back Lobby Button", "\u56de\u5230\u5927\u5385", SceneLoader.LoadMainScene);
            lobbyButton.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 76f);

            var restartButton = CommonUiBuilder.CreateButton(group.transform, "Restart Button", "\u590d\u6d3b\u91cd\u65b0\u5f00\u59cb\u6e38\u620f", SceneLoader.LoadDemo2DAI);
            restartButton.GetComponent<RectTransform>().sizeDelta = new Vector2(240f, 76f);

            modalRoot.SetActive(false);
        }

        private static Image CreateImage(Transform parent, string name, Color color)
        {
            var imageObject = new GameObject(name);
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private System.Collections.IEnumerator PulseCoinTarget()
        {
            var elapsed = 0f;
            while (elapsed < 0.22f)
            {
                elapsed += Time.deltaTime;
                var scale = 1f + Mathf.Sin(elapsed / 0.22f * Mathf.PI) * 0.32f;
                coinTarget.localScale = coinTargetBaseScale * scale;
                yield return null;
            }

            coinTarget.localScale = coinTargetBaseScale;
        }
    }
}
