using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Demo2DAIAssets
    {
        public Sprite[] PlayerIdle;
        public Sprite[] PlayerRun;
        public Sprite PlayerJump;
        public Sprite PlayerFall;
        public Sprite PlatformTop;
        public Sprite DirtCenter;
        public Sprite PlatformLeft;
        public Sprite PlatformRight;
        public Sprite[] CoinFrames;
        public Sprite Spike;
        public Sprite Saw;
        public Sprite[] SpringFrames;
        public Sprite[] MagnetFrames;
        public Sprite[] SparkleFrames;
    }

    public static class Demo2DAIAssetLoader
    {
        private const string SheetPath = "Sprites/Demo2DAI_AISpriteSheet";
        private const int Columns = 8;
        private const int Rows = 4;

        public static Demo2DAIAssets Load()
        {
            var texture = Resources.Load<Texture2D>(SheetPath);
            if (texture == null)
            {
                return CreateFallbackAssets();
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            var cells = Slice(texture);
            return new Demo2DAIAssets
            {
                PlayerIdle = new[] { cells[0], cells[1], cells[2], cells[3] },
                PlayerRun = new[] { cells[4], cells[5], cells[6], cells[7] },
                PlayerJump = cells[8],
                PlayerFall = cells[11],
                PlatformTop = cells[12],
                DirtCenter = cells[12],
                PlatformLeft = cells[12],
                PlatformRight = cells[12],
                CoinFrames = new[] { cells[16], cells[17], cells[18], cells[19], cells[20], cells[21] },
                Spike = cells[22],
                Saw = cells[22],
                SpringFrames = new[] { cells[16] },
                MagnetFrames = new[] { cells[16] },
                SparkleFrames = new[] { cells[16] }
            };
        }

        private static Sprite[] Slice(Texture2D texture)
        {
            var sprites = new Sprite[Columns * Rows];
            var cellWidth = texture.width / (float)Columns;
            var cellHeight = texture.height / (float)Rows;

            for (var row = 0; row < Rows; row++)
            {
                for (var column = 0; column < Columns; column++)
                {
                    var index = row * Columns + column;
                    var rect = TrimTransparentBorder(
                        texture,
                        Mathf.Round(column * cellWidth),
                        Mathf.Round(texture.height - (row + 1) * cellHeight),
                        Mathf.Round(cellWidth),
                        Mathf.Round(cellHeight));
                    sprites[index] = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), Mathf.Max(rect.width, rect.height));
                    sprites[index].name = "Demo2DAI AI Sprite " + index;
                }
            }

            return sprites;
        }

        private static Rect TrimTransparentBorder(Texture2D texture, float x, float y, float width, float height)
        {
            var minX = (int)(x + width);
            var maxX = (int)x;
            var minY = (int)(y + height);
            var maxY = (int)y;
            var found = false;

            var startX = Mathf.RoundToInt(x);
            var startY = Mathf.RoundToInt(y);
            var endX = Mathf.RoundToInt(x + width);
            var endY = Mathf.RoundToInt(y + height);

            for (var py = startY; py < endY; py++)
            {
                for (var px = startX; px < endX; px++)
                {
                    if (texture.GetPixel(px, py).a <= 0.08f)
                    {
                        continue;
                    }

                    found = true;
                    minX = Mathf.Min(minX, px);
                    maxX = Mathf.Max(maxX, px);
                    minY = Mathf.Min(minY, py);
                    maxY = Mathf.Max(maxY, py);
                }
            }

            if (!found)
            {
                return new Rect(x, y, width, height);
            }

            const int padding = 1;
            minX = Mathf.Max(startX, minX - padding);
            minY = Mathf.Max(startY, minY - padding);
            maxX = Mathf.Min(endX - 1, maxX + padding);
            maxY = Mathf.Min(endY - 1, maxY + padding);

            return new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        private static Demo2DAIAssets CreateFallbackAssets()
        {
            var idle = PixelSpriteFactory2D.CreatePlayerIdleFrames();
            var run = PixelSpriteFactory2D.CreatePlayerRunFrames();
            var platform = PixelSpriteFactory2D.CreatePlatformTile();
            var coin = PixelSpriteFactory2D.CreateCoin();
            var spike = PixelSpriteFactory2D.CreateSpike();

            return new Demo2DAIAssets
            {
                PlayerIdle = idle,
                PlayerRun = run,
                PlayerJump = run[0],
                PlayerFall = run[1],
                PlatformTop = platform,
                DirtCenter = platform,
                PlatformLeft = platform,
                PlatformRight = platform,
                CoinFrames = new[] { coin },
                Spike = spike,
                Saw = spike,
                SpringFrames = new[] { coin },
                MagnetFrames = new[] { coin },
                SparkleFrames = new[] { coin }
            };
        }
    }
}
