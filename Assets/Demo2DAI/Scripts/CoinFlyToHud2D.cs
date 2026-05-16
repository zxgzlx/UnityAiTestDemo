using System;
using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.Demo2DAI
{
    public sealed class CoinFlyToHud2D : MonoBehaviour
    {
        private RectTransform rect;
        private RectTransform[] trail;
        private Vector2 start;
        private Vector2 control;
        private Vector2 end;
        private Action arrived;
        private float timer;

        public void Initialize(RectTransform coinRect, RectTransform[] trailDots, Vector2 startPoint, Vector2 endPoint, Action onArrived)
        {
            rect = coinRect;
            trail = trailDots;
            start = startPoint;
            end = endPoint;
            control = (start + end) * 0.5f + Vector2.up * 150f;
            arrived = onArrived;
            rect.anchoredPosition = start;
        }

        private void Update()
        {
            timer += Time.deltaTime / 0.55f;
            var t = Mathf.Clamp01(timer);
            var oneMinus = 1f - t;
            var position = oneMinus * oneMinus * start + 2f * oneMinus * t * control + t * t * end;
            rect.anchoredPosition = position;
            rect.localScale = Vector3.one * Mathf.Lerp(0.82f, 0.46f, t);

            for (var i = 0; i < trail.Length; i++)
            {
                var delay = (i + 1) * 0.065f;
                var trailT = Mathf.Clamp01(t - delay);
                var trailOneMinus = 1f - trailT;
                trail[i].anchoredPosition = trailOneMinus * trailOneMinus * start + 2f * trailOneMinus * trailT * control + trailT * trailT * end;
                trail[i].localScale = Vector3.one * Mathf.Lerp(0.55f, 0.18f, t);
            }

            if (t < 1f)
            {
                return;
            }

            arrived?.Invoke();
            Destroy(gameObject);
        }
    }
}
