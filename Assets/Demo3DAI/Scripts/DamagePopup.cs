using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.Demo3DAI
{
    public sealed class DamagePopup : MonoBehaviour
    {
        private const float Lifetime = 0.85f;

        private Text label;
        private Vector3 velocity;
        private float createdAt;
        private Color baseColor;

        public static void Spawn(Vector3 worldPosition, float damage, bool fromPlayer)
        {
            var popupObject = new GameObject("Damage Popup");
            popupObject.transform.position = worldPosition;

            var canvas = popupObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.transform.localScale = Vector3.one * 0.018f;

            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120f, 42f);

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(popupObject.transform, false);
            var textRect = textObject.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObject.AddComponent<Text>();
            text.text = "-" + Mathf.RoundToInt(damage);
            text.font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 28);
            text.fontSize = 28;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = fromPlayer ? new Color(1f, 0.95f, 0.2f, 1f) : new Color(1f, 0.25f, 0.18f, 1f);

            popupObject.AddComponent<FaceCamera>();
            var popup = popupObject.AddComponent<DamagePopup>();
            popup.label = text;
            popup.baseColor = text.color;
            popup.velocity = new Vector3(Random.Range(-0.25f, 0.25f), 1.6f, 0f);
            popup.createdAt = Time.time;
        }

        private void Update()
        {
            var age = Time.time - createdAt;
            if (age >= Lifetime)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            if (label != null)
            {
                var color = baseColor;
                color.a = 1f - age / Lifetime;
                label.color = color;
            }
        }
    }
}
