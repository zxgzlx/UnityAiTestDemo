using UnityEngine;
using UnityEngine.UI;

namespace TestDemo.Common
{
    public static class DemoSceneUi
    {
        public static void Build(string title, Color backgroundColor)
        {
            var canvas = CommonUiBuilder.CreateCanvas("Game Scene Canvas", backgroundColor);

            var titleText = CommonUiBuilder.CreateText(
                canvas.transform,
                "Scene Title",
                title,
                48,
                Color.white);
            CommonUiBuilder.AnchorCenter(titleText.GetComponent<RectTransform>(), new Vector2(760f, 120f), Vector2.zero);

            var hintText = CommonUiBuilder.CreateText(
                canvas.transform,
                "Scene Hint",
                "\u6e38\u620f\u5185\u5bb9\u540e\u7eed\u5728\u672c\u573a\u666f\u72ec\u7acb\u6269\u5c55",
                26,
                new Color(0.88f, 0.92f, 1f, 1f));
            CommonUiBuilder.AnchorCenter(hintText.GetComponent<RectTransform>(), new Vector2(900f, 70f), new Vector2(0f, -86f));

            var returnButton = CommonUiBuilder.CreateButton(
                canvas.transform,
                "Back To Main Menu Button",
                "\u8fd4\u56de\u4e3b\u83dc\u5355",
                SceneLoader.LoadMainScene);
            CommonUiBuilder.AnchorTopRight(returnButton.GetComponent<RectTransform>(), new Vector2(260f, 76f), new Vector2(-32f, -32f));
        }
    }
}
