using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal sealed class MarkNodes
    {
        private const int DotSize = 5;
        private const int Inset = 2;
        private const int DotGap = 1;
        private const int Outline = 1;

        private readonly Dot red;
        private readonly Dot green;
        private readonly Dot yellow;
        private readonly TreeNodeRender check;

        private MarkNodes(TreeNodeRender parent)
        {
            red = new Dot(parent, RenderHandler.ColorPalette.Red, slotFromRight: 2);
            green = new Dot(parent, RenderHandler.ColorPalette.Green, slotFromRight: 1);
            yellow = new Dot(parent, RenderHandler.ColorPalette.LightYellow, slotFromRight: 0);
            check = CreateNode(parent, "RatMarkerWeightCheck", new Vector2(1f, 0f));
            check.image.sprite = CheckGlyph.Sprite;
            check.image.color = Color.white;
        }

        public bool IsAlive => red.IsAlive && green.IsAlive && yellow.IsAlive && check != null;

        public static MarkNodes Place(MarkNodes nodes, TreeNodeRender parent, MarkResult result, int unit, bool visible)
        {
            if (nodes == null && (!IsAnyLit(result) || parent == null))
            {
                return null;
            }

            nodes = nodes ?? new MarkNodes(parent);
            if (!nodes.IsAlive)
            {
                return null;
            }

            nodes.red.Place(unit, visible && result.Red);
            nodes.green.Place(unit, visible && result.Green);
            nodes.yellow.Place(unit, visible && result.Yellow);
            PlaceCheck(nodes.check, unit, visible && result.WeightCheck);
            return nodes;
        }

        public void Hide()
        {
            if (!IsAlive)
            {
                return;
            }

            red.Place(1, false);
            green.Place(1, false);
            yellow.Place(1, false);
            check.image.enabled = false;
        }

        private static bool IsAnyLit(MarkResult result)
        {
            return result.Red || result.Green || result.Yellow || result.WeightCheck;
        }

        private static TreeNodeRender CreateNode(TreeNodeRender parent, string name, Vector2 corner)
        {
            var node = TreeNodeRender.Instantiate().SetParent(parent);
            node.gameObject.name = name;
            node.rectTransform.anchorMin = corner;
            node.rectTransform.anchorMax = corner;
            node.rectTransform.pivot = corner;
            node.image.raycastTarget = false;
            node.image.enabled = false;
            return node;
        }

        private static void PlaceCheck(TreeNodeRender node, int unit, bool lit)
        {
            node.rectTransform.SetAsLastSibling();
            node.rectTransform.sizeDelta = new Vector2(CheckGlyph.Width * unit, CheckGlyph.Height * unit);
            var outlineInset = Inset - Outline;
            node.rectTransform.anchoredPosition = new Vector2(-outlineInset * unit, outlineInset * unit);
            node.image.enabled = lit;
        }

        private sealed class Dot
        {
            private readonly TreeNodeRender outline;
            private readonly TreeNodeRender fill;
            private readonly int right;

            public Dot(TreeNodeRender parent, RenderHandler.ColorPalette color, int slotFromRight)
            {
                outline = CreateNode(parent, "RatMarkerDotOutline", new Vector2(1f, 1f));
                outline.image.sprite = null;
                outline.image.color = RenderHandler.GetColorFromPalette(RenderHandler.ColorPalette.Black);
                fill = CreateNode(parent, "RatMarkerDot", new Vector2(1f, 1f));
                fill.image.sprite = null;
                fill.image.color = RenderHandler.GetColorFromPalette(color);
                right = Inset + slotFromRight * (DotSize + DotGap);
            }

            public bool IsAlive => outline != null && fill != null;

            public void Place(int unit, bool lit)
            {
                outline.rectTransform.SetAsLastSibling();
                outline.rectTransform.sizeDelta = new Vector2((DotSize + 2 * Outline) * unit, (DotSize + 2 * Outline) * unit);
                outline.rectTransform.anchoredPosition = new Vector2(-(right - Outline) * unit, -(Inset - Outline) * unit);
                outline.image.enabled = lit;
                fill.rectTransform.SetAsLastSibling();
                fill.rectTransform.sizeDelta = new Vector2(DotSize * unit, DotSize * unit);
                fill.rectTransform.anchoredPosition = new Vector2(-right * unit, -Inset * unit);
                fill.image.enabled = lit;
            }
        }
    }
}
