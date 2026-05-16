using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public static class PixelSpriteFactory2D
    {
        public const int TilePixels = 32;

        public static Sprite[] CreatePlayerIdleFrames()
        {
            return new[]
            {
                CreatePlayerFrame("Player Idle 1", new Color(0.17f, 0.42f, 1f), 0),
                CreatePlayerFrame("Player Idle 2", new Color(0.15f, 0.38f, 0.95f), 1)
            };
        }

        public static Sprite[] CreatePlayerRunFrames()
        {
            return new[]
            {
                CreatePlayerFrame("Player Run 1", new Color(0.17f, 0.42f, 1f), 2),
                CreatePlayerFrame("Player Run 2", new Color(0.12f, 0.35f, 0.9f), 3),
                CreatePlayerFrame("Player Run 3", new Color(0.2f, 0.48f, 1f), 4),
                CreatePlayerFrame("Player Run 4", new Color(0.12f, 0.35f, 0.9f), 5)
            };
        }

        public static Sprite CreatePlatformTile()
        {
            var colors = NewPixels(new Color(0.28f, 0.18f, 0.12f, 1f));
            FillRect(colors, 0, 0, TilePixels, 12, new Color(0.2f, 0.12f, 0.08f, 1f));
            FillRect(colors, 0, 12, TilePixels, 20, new Color(0.38f, 0.75f, 0.25f, 1f));
            FillRect(colors, 0, 26, TilePixels, 6, new Color(0.56f, 0.9f, 0.36f, 1f));
            DrawChecker(colors, new Color(0.24f, 0.14f, 0.09f, 1f), 4, 0, 12);
            return CreateSprite("Platform Tile", colors);
        }

        public static Sprite CreateCoin()
        {
            var colors = NewPixels(Color.clear);
            var center = new Vector2((TilePixels - 1) * 0.5f, (TilePixels - 1) * 0.5f);
            for (var y = 0; y < TilePixels; y++)
            {
                for (var x = 0; x < TilePixels; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance <= 12f)
                    {
                        colors[y * TilePixels + x] = distance < 8f
                            ? new Color(1f, 0.82f, 0.18f, 1f)
                            : new Color(0.92f, 0.55f, 0.08f, 1f);
                    }
                }
            }

            FillRect(colors, 14, 7, 4, 18, new Color(1f, 0.95f, 0.45f, 1f));
            return CreateSprite("Coin", colors);
        }

        public static Sprite CreateSpike()
        {
            var colors = NewPixels(Color.clear);
            for (var y = 0; y < TilePixels; y++)
            {
                for (var x = 0; x < TilePixels; x++)
                {
                    var leftEdge = 16 - y * 0.55f;
                    var rightEdge = 16 + y * 0.55f;
                    if (y <= 28 && x >= leftEdge && x <= rightEdge)
                    {
                        colors[y * TilePixels + x] = new Color(0.86f, 0.88f, 0.92f, 1f);
                    }
                }
            }

            FillRect(colors, 4, 0, 24, 5, new Color(0.48f, 0.5f, 0.56f, 1f));
            return CreateSprite("Spike", colors);
        }

        private static Sprite CreatePlayerFrame(string name, Color bodyColor, int pose)
        {
            var colors = NewPixels(Color.clear);
            FillRect(colors, 10, 16, 12, 12, new Color(1f, 0.76f, 0.5f, 1f));
            FillRect(colors, 9, 25, 14, 5, new Color(0.1f, 0.08f, 0.07f, 1f));
            FillRect(colors, 8, 7, 16, 12, bodyColor);
            FillRect(colors, 11, 4, 4, 5, new Color(0.08f, 0.1f, 0.16f, 1f));
            FillRect(colors, 18, 4, 4, 5, new Color(0.08f, 0.1f, 0.16f, 1f));
            FillRect(colors, 7, 11, 4, 8, bodyColor * 0.85f);
            FillRect(colors, 22, 11, 4, 8, bodyColor * 0.85f);
            FillRect(colors, 18, 20, 3, 3, Color.white);
            FillRect(colors, 19, 20, 1, 1, Color.black);

            if (pose % 2 == 0)
            {
                FillRect(colors, 7, 2, 5, 3, new Color(0.05f, 0.06f, 0.1f, 1f));
                FillRect(colors, 20, 2, 5, 3, new Color(0.05f, 0.06f, 0.1f, 1f));
            }
            else
            {
                FillRect(colors, 10, 2, 5, 3, new Color(0.05f, 0.06f, 0.1f, 1f));
                FillRect(colors, 17, 2, 5, 3, new Color(0.05f, 0.06f, 0.1f, 1f));
            }

            return CreateSprite(name, colors);
        }

        private static Color[] NewPixels(Color color)
        {
            var colors = new Color[TilePixels * TilePixels];
            for (var i = 0; i < colors.Length; i++)
            {
                colors[i] = color;
            }

            return colors;
        }

        private static void FillRect(Color[] colors, int startX, int startY, int width, int height, Color color)
        {
            for (var y = startY; y < startY + height; y++)
            {
                for (var x = startX; x < startX + width; x++)
                {
                    if (x >= 0 && x < TilePixels && y >= 0 && y < TilePixels)
                    {
                        colors[y * TilePixels + x] = color;
                    }
                }
            }
        }

        private static void DrawChecker(Color[] colors, Color color, int size, int minY, int maxY)
        {
            for (var y = minY; y < maxY; y++)
            {
                for (var x = 0; x < TilePixels; x++)
                {
                    if (((x / size) + (y / size)) % 2 == 0)
                    {
                        colors[y * TilePixels + x] = color;
                    }
                }
            }
        }

        private static Sprite CreateSprite(string name, Color[] colors)
        {
            var texture = new Texture2D(TilePixels, TilePixels, TextureFormat.RGBA32, false)
            {
                name = name + " Texture",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels(colors);
            texture.Apply();

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, TilePixels, TilePixels),
                new Vector2(0.5f, 0.5f),
                TilePixels);
            sprite.name = name;
            return sprite;
        }
    }
}
