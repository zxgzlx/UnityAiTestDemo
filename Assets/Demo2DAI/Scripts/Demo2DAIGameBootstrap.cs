using UnityEngine;

namespace TestDemo.Demo2DAI
{
    public sealed class Demo2DAIGameBootstrap : MonoBehaviour
    {
        private const int PlatformLayer = 0;
        private const float FallDeathY = -8f;

        private Demo2DAIHud hud;
        private PlayerController2D playerController;
        private Transform player;
        private Demo2DAIAssets assets;
        private int score;
        private bool gameEnded;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Physics2D.gravity = new Vector2(0f, -32f);

            assets = Demo2DAIAssetLoader.Load();

            CreateCamera();
            CreatePlayer();
            CreateHud();
            CreateGenerator();
        }

        private void Update()
        {
            if (player == null || gameEnded)
            {
                return;
            }

            hud.SetStats(score, player.position.x);
            if (player.position.y < FallDeathY)
            {
                KillPlayer();
            }
        }

        private void CreateCamera()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
                cameraObject.tag = "MainCamera";
            }

            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 6f;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.45f, 0.72f, 0.95f, 1f);
            mainCamera.transform.position = new Vector3(4f, 2f, -10f);
        }

        private void CreatePlayer()
        {
            var playerObject = new GameObject("Player");
            playerObject.tag = "Player";
            playerObject.layer = 2;
            playerObject.transform.position = new Vector3(0f, 2.2f, 0f);
            player = playerObject.transform;

            var renderer = playerObject.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 5;

            var body = playerObject.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;

            var collider = playerObject.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.72f, 0.92f);
            collider.offset = new Vector2(0f, -0.04f);

            playerController = playerObject.AddComponent<PlayerController2D>();
            playerController.Initialize(assets.PlayerIdle, assets.PlayerRun, assets.PlayerJump, assets.PlayerFall, 1 << PlatformLayer);

            var cameraFollow = Camera.main.gameObject.AddComponent<RunnerCamera2D>();
            cameraFollow.Initialize(player);
        }

        private void CreateGenerator()
        {
            var generatorObject = new GameObject("Procedural Level Generator");
            var generator = generatorObject.AddComponent<ProceduralLevelGenerator2D>();
            generator.Initialize(
                player,
                playerController,
                assets,
                PlatformLayer,
                AddCoin,
                KillPlayer);
        }

        private void CreateHud()
        {
            var hudObject = new GameObject("Demo2DAI HUD Controller");
            hud = hudObject.AddComponent<Demo2DAIHud>();
            hud.Initialize();
            hud.SetCoinIcon(assets.CoinFrames[0]);
            hud.SetStats(score, 0f);
        }

        private void AddCoin(Vector3 worldPosition)
        {
            if (gameEnded)
            {
                return;
            }

            hud.PlayCoinCollect(assets.CoinFrames[0], worldPosition, () =>
            {
                if (gameEnded)
                {
                    return;
                }

                score++;
                hud.SetStats(score, player.position.x);
            });
        }

        private void KillPlayer()
        {
            if (gameEnded)
            {
                return;
            }

            gameEnded = true;
            if (playerController != null)
            {
                playerController.StopInput();
            }

            hud.ShowFailure();
        }
    }
}
