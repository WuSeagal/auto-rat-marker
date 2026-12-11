using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class CheckGlyph
    {
        public const int Width = 9;
        public const int Height = 7;

        private static readonly string[] Mark =
        {
            ".....##",
            "....##.",
            "##.##..",
            ".###...",
            "..#...."
        };

        private static Sprite sprite;

        public static Sprite Sprite
        {
            get
            {
                if (sprite == null)
                {
                    sprite = Build();
                }

                return sprite;
            }
        }

        private static Sprite Build()
        {
            var body = (Color32)RenderHandler.GetColorFromPalette(RenderHandler.ColorPalette.White);
            var outline = (Color32)RenderHandler.GetColorFromPalette(RenderHandler.ColorPalette.Black);
            var clear = new Color32(0, 0, 0, 0);
            var pixels = new Color32[Width * Height];
            for (var row = 0; row < Height; row++)
            {
                for (var column = 0; column < Width; column++)
                {
                    pixels[(Height - 1 - row) * Width + column] = PixelColor(row - 1, column - 1, body, outline, clear);
                }
            }

            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "AutoRatMarkerCheck"
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var built = Sprite.Create(texture, new Rect(0f, 0f, Width, Height), new Vector2(0.5f, 0.5f), 100f);
            built.name = texture.name;
            return built;
        }

        private static Color32 PixelColor(int row, int column, Color32 body, Color32 outline, Color32 clear)
        {
            if (IsMark(row, column))
            {
                return body;
            }

            return IsNextToMark(row, column) ? outline : clear;
        }

        private static bool IsMark(int row, int column)
        {
            return row >= 0 && row < Mark.Length && column >= 0 && column < Mark[row].Length && Mark[row][column] == '#';
        }

        private static bool IsNextToMark(int row, int column)
        {
            for (var rowOffset = -1; rowOffset <= 1; rowOffset++)
            {
                for (var columnOffset = -1; columnOffset <= 1; columnOffset++)
                {
                    if (IsMark(row + rowOffset, column + columnOffset))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
