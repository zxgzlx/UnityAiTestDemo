using System;
using System.Collections.Generic;
using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class ProceduralLevelGenerator2D : MonoBehaviour
    {
        private const int Seed = 20260516;
        private const int ChunkWidth = 18;
        private const float CleanupDistance = 34f;

        private readonly List<GameObject> spawnedObjects = new();
        private System.Random random;
        private Transform player;
        private Demo2DAIAssets assets;
        private Action<Vector3> coinCollected;
        private Action playerKilled;
        private int platformLayer;
        private int nextChunkIndex;
        private float lastPlatformEndX;
        private int lastPlatformY = 0;

        public void Initialize(
            Transform playerTransform,
            PlayerController2D controller,
            Demo2DAIAssets loadedAssets,
            int platformLayerIndex,
            Action<Vector3> onCoinCollected,
            Action onPlayerKilled)
        {
            player = playerTransform;
            assets = loadedAssets;
            platformLayer = platformLayerIndex;
            coinCollected = onCoinCollected;
            playerKilled = onPlayerKilled;
            random = new System.Random(Seed);

            CreatePlatform(-5, 0, 25, false);
            CreateCoinLine(4, 2, 5);
            lastPlatformEndX = 20f;
            lastPlatformY = 0;

            for (var i = 0; i < 5; i++)
            {
                GenerateNextChunk();
            }
        }

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            while (player.position.x + 38f > nextChunkIndex * ChunkWidth)
            {
                GenerateNextChunk();
            }

            CleanupBehindPlayer();
        }

        private void GenerateNextChunk()
        {
            var chunkStartX = nextChunkIndex * ChunkWidth;
            var chunkEndX = chunkStartX + ChunkWidth;

            while (lastPlatformEndX < chunkEndX)
            {
                int yDiff = RandomRange(-2, 3); // Height diff: -2 to +2
                
                // Add constraint to ensure the jump is solvable:
                // If the next platform is higher, the max horizontal gap must be smaller.
                int maxGap = Mathf.Clamp(4 - yDiff, 1, 5); 
                int gap = RandomRange(1, maxGap + 1);
                
                int nextStartX = Mathf.RoundToInt(lastPlatformEndX) + gap;
                int nextY = Mathf.Clamp(lastPlatformY + yDiff, -3, 5); // Avoid going too high or too low
                int nextWidth = RandomRange(4, 10); // 4 to 9 width

                CreatePlatform(nextStartX, nextY, nextWidth, true);

                lastPlatformEndX = nextStartX + nextWidth;
                lastPlatformY = nextY;
            }

            nextChunkIndex++;
        }

        private void CreatePlatform(int startX, int y, int width, bool withGameplayItems)
        {
            var platformRoot = new GameObject("Platform " + startX);
            platformRoot.transform.SetParent(transform, false);
            platformRoot.transform.position = new Vector3(startX + (width - 1) * 0.5f, y, 0f);
            platformRoot.layer = platformLayer;
            spawnedObjects.Add(platformRoot);

            var collider = platformRoot.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(width, 1f);

            for (var column = 0; column < width; column++)
            {
                CreateTile(platformRoot.transform, new Vector3(startX + column, y, 0f), assets.PlatformTop);
            }

            if (!withGameplayItems)
            {
                return;
            }

            var topY = y + 1;
            if (random.NextDouble() < 0.72f)
            {
                var coinStart = startX + RandomRange(1, Mathf.Max(2, width - 4));
                var maxCoins = Mathf.Min(5, startX + width - 1 - coinStart);
                CreateCoinLine(coinStart, topY + 1, Mathf.Max(1, maxCoins));
            }

            if (width >= 6 && random.NextDouble() < 0.36f)
            {
                CreateHazard(new Vector2(startX + RandomRange(2, width - 2), topY));
            }
        }

        private void CreateTile(Transform parent, Vector3 position, Sprite sprite)
        {
            var tile = new GameObject("Tile");
            tile.transform.SetParent(parent, false);
            tile.transform.position = position;
            tile.layer = platformLayer;

            var renderer = tile.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 0;
        }

        private void CreateCoinLine(int startX, int y, int width)
        {
            var count = Mathf.Clamp(width, 1, 5);
            for (var i = 0; i < count; i++)
            {
                CreatePickup(PickupType2D.Coin, new Vector2(startX + i, y));
            }
        }

        private void CreatePickup(PickupType2D type, Vector2 position)
        {
            var pickup = new GameObject(type.ToString());
            pickup.transform.SetParent(transform, false);
            pickup.transform.position = position;
            pickup.layer = 2;
            spawnedObjects.Add(pickup);

            var renderer = pickup.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = type == PickupType2D.Coin ? 4 : 3;
            renderer.sprite = GetPickupSprite(type);

            var collider = type == PickupType2D.Coin
                ? (Collider2D)pickup.AddComponent<CircleCollider2D>()
                : pickup.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            if (collider is CircleCollider2D circle)
            {
                circle.radius = 0.36f;
            }
            else if (collider is BoxCollider2D box)
            {
                box.size = new Vector2(0.82f, 0.82f);
            }

            pickup.AddComponent<PickupAnimator2D>().Initialize(GetPickupFrames(type), type != PickupType2D.Spring, true);
            pickup.AddComponent<Pickup2D>().Initialize(
                type,
                player,
                () => false,
                () => 0f,
                OnPickupCollected);
        }

        private void CreateHazard(Vector2 position)
        {
            var hazard = new GameObject("Spike Hazard");
            hazard.transform.SetParent(transform, false);
            hazard.transform.position = position;
            hazard.layer = 2;
            spawnedObjects.Add(hazard);

            var renderer = hazard.AddComponent<SpriteRenderer>();
            renderer.sprite = assets.Spike;
            renderer.sortingOrder = 3;

            var collider = hazard.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(0.76f, 0.68f);
            collider.offset = new Vector2(0f, -0.12f);

            hazard.AddComponent<Hazard2D>().Initialize(playerKilled, false);
        }

        private void OnPickupCollected(Pickup2D pickup)
        {
            if (pickup.Type == PickupType2D.Coin)
            {
                var position = pickup.transform.position;
                coinCollected?.Invoke(position);
                Destroy(pickup.gameObject);
                return;
            }
        }

        private Sprite GetPickupSprite(PickupType2D type)
        {
            var frames = GetPickupFrames(type);
            return frames != null && frames.Length > 0 ? frames[0] : assets.CoinFrames[0];
        }

        private Sprite[] GetPickupFrames(PickupType2D type)
        {
            return type switch
            {
                PickupType2D.Spring => assets.SpringFrames,
                PickupType2D.Magnet => assets.MagnetFrames,
                _ => assets.CoinFrames
            };
        }

        private void CleanupBehindPlayer()
        {
            for (var i = spawnedObjects.Count - 1; i >= 0; i--)
            {
                var item = spawnedObjects[i];
                if (item == null)
                {
                    spawnedObjects.RemoveAt(i);
                    continue;
                }

                if (item.transform.position.x < player.position.x - CleanupDistance)
                {
                    spawnedObjects.RemoveAt(i);
                    Destroy(item);
                }
            }
        }

        private int RandomRange(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }
    }
}
