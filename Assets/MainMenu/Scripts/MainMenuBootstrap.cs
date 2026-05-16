using TestDemo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.MainMenu
{
    public sealed class MainMenuBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            var canvas = CommonUiBuilder.CreateCanvas(
                "Main Menu Canvas",
                new Color(0.12f, 0.15f, 0.2f, 1f));

            var title = CommonUiBuilder.CreateText(
                canvas.transform,
                "Title",
                "\u6e38\u620f Demo \u5165\u53e3",
                48,
                Color.white);
            CommonUiBuilder.AnchorCenter(title.GetComponent<RectTransform>(), new Vector2(760f, 110f), new Vector2(0f, 170f));

            var buttonGroup = new GameObject("Button Group");
            buttonGroup.transform.SetParent(canvas.transform, false);

            var groupRect = buttonGroup.AddComponent<RectTransform>();
            CommonUiBuilder.AnchorCenter(groupRect, new Vector2(460f, 230f), new Vector2(0f, -10f));

            var layout = buttonGroup.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 28f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            CommonUiBuilder.CreateButton(
                buttonGroup.transform,
                "Demo3DAI Button",
                "\u8fdb\u5165 Demo3DAI",
                SceneLoader.LoadDemo3DAI);

            CommonUiBuilder.CreateButton(
                buttonGroup.transform,
                "Demo2DAI Button",
                "\u8fdb\u5165 Demo2DAI",
                SceneLoader.LoadDemo2DAI);
        }
    }
}
