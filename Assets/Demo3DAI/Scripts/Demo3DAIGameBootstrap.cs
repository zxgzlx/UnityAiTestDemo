using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace TestDemo.Demo3DAI
{
    public sealed class Demo3DAIGameBootstrap : MonoBehaviour
    {
        private const float ArenaSize = 50f;
        private readonly List<Health> enemies = new();

        private Material playerMaterial;
        private Material enemyMaterial;
        private Material groundMaterial;
        private Material wallMaterial;
        private Material gunMaterial;
        private Material playerBulletMaterial;
        private Material enemyBulletMaterial;

        private Demo3DAIHud hud;
        private PlayerController3D playerController;
        private Shooter playerShooter;
        private Health playerHealth;
        private bool gameEnded;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            CreateMaterials();
            CreateArena();
            var player = CreatePlayer();
            CreateEnemies(player.transform);
            CreateMainCamera(player.transform);
            CreateHud();

            hud.BindPlayer(playerHealth);
            playerHealth.Died += OnPlayerDied;

            foreach (var enemy in enemies)
            {
                hud.CreateEnemyHealthBar(enemy);
                enemy.Died += OnEnemyDied;
            }
        }

        private void CreateMaterials()
        {
            playerMaterial = CreateMaterial("Demo3DAI Player Blue", new Color(0.1f, 0.35f, 1f));
            enemyMaterial = CreateMaterial("Demo3DAI Enemy Red", new Color(0.9f, 0.1f, 0.08f));
            groundMaterial = CreateMaterial("Demo3DAI Ground", new Color(0.18f, 0.38f, 0.22f));
            wallMaterial = CreateMaterial("Demo3DAI Wall", new Color(0.42f, 0.42f, 0.46f));
            gunMaterial = CreateMaterial("Demo3DAI Gun", new Color(0.08f, 0.08f, 0.09f));
            playerBulletMaterial = CreateMaterial("Demo3DAI Player Bullet", new Color(0.2f, 0.75f, 1f));
            enemyBulletMaterial = CreateMaterial("Demo3DAI Enemy Bullet", new Color(1f, 0.3f, 0.12f));
        }

        private static Material CreateMaterial(string name, Color color)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = name;
            material.color = color;
            return material;
        }

        private void CreateArena()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Demo3DAI Ground 50x50";
            ground.transform.position = new Vector3(0f, -0.05f, 0f);
            ground.transform.localScale = new Vector3(ArenaSize, 0.1f, ArenaSize);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;
            ground.AddComponent<NavMeshSurface>().BuildNavMesh();

            CreateWall("North Wall", new Vector3(0f, 1.5f, 25.5f), new Vector3(ArenaSize + 2f, 3f, 1f));
            CreateWall("South Wall", new Vector3(0f, 1.5f, -25.5f), new Vector3(ArenaSize + 2f, 3f, 1f));
            CreateWall("East Wall", new Vector3(25.5f, 1.5f, 0f), new Vector3(1f, 3f, ArenaSize + 2f));
            CreateWall("West Wall", new Vector3(-25.5f, 1.5f, 0f), new Vector3(1f, 3f, ArenaSize + 2f));
        }

        private void CreateWall(string name, Vector3 position, Vector3 scale)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = wallMaterial;
        }

        private GameObject CreatePlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, -16f);
            player.GetComponent<Renderer>().sharedMaterial = playerMaterial;

            Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.center = Vector3.zero;
            controller.height = 2f;
            controller.radius = 0.45f;

            playerHealth = player.AddComponent<Health>();
            playerHealth.Initialize(Team.Player, 100f);

            playerController = player.AddComponent<PlayerController3D>();
            playerShooter = player.AddComponent<Shooter>();

            var muzzle = CreateGun(player.transform, "Player Gun", new Vector3(0.45f, 0.45f, 0.58f));
            playerShooter.Initialize(Team.Player, muzzle, playerBulletMaterial, 18f, 0.22f, 14f);
            playerController.Initialize(playerShooter);

            return player;
        }

        private void CreateEnemies(Transform player)
        {
            CreateEnemy("Enemy 1", new Vector3(-16f, 1f, 10f), player, new[]
            {
                new Vector3(-18f, 0f, 8f),
                new Vector3(-8f, 0f, 8f),
                new Vector3(-8f, 0f, 18f),
                new Vector3(-18f, 0f, 18f)
            });

            CreateEnemy("Enemy 2", new Vector3(15f, 1f, 8f), player, new[]
            {
                new Vector3(10f, 0f, 5f),
                new Vector3(20f, 0f, 5f),
                new Vector3(20f, 0f, 15f),
                new Vector3(10f, 0f, 15f)
            });

            CreateEnemy("Enemy 3", new Vector3(0f, 1f, 17f), player, new[]
            {
                new Vector3(-6f, 0f, 15f),
                new Vector3(6f, 0f, 15f),
                new Vector3(6f, 0f, 22f),
                new Vector3(-6f, 0f, 22f)
            });
        }

        private void CreateEnemy(string name, Vector3 position, Transform player, Vector3[] patrolPoints)
        {
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = name;
            enemy.transform.position = position;
            enemy.GetComponent<Renderer>().sharedMaterial = enemyMaterial;

            var health = enemy.AddComponent<Health>();
            health.Initialize(Team.Enemy, 50f);
            enemies.Add(health);

            var agent = enemy.AddComponent<NavMeshAgent>();
            agent.speed = 3.2f;
            agent.angularSpeed = 420f;
            agent.acceleration = 12f;
            agent.stoppingDistance = 1.2f;

            var shooter = enemy.AddComponent<Shooter>();
            var muzzle = CreateGun(enemy.transform, name + " Gun", new Vector3(0.45f, 0.45f, 0.58f));
            shooter.Initialize(Team.Enemy, muzzle, enemyBulletMaterial, 13f, 1.2f, 10f);

            var ai = enemy.AddComponent<EnemyAIController>();
            ai.Initialize(player, health, shooter, patrolPoints);
        }

        private Transform CreateGun(Transform owner, string name, Vector3 localPosition)
        {
            var root = new GameObject(name);
            root.transform.SetParent(owner, false);
            root.transform.localPosition = localPosition;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Gun Body";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localScale = new Vector3(0.22f, 0.18f, 0.75f);
            body.GetComponent<Renderer>().sharedMaterial = gunMaterial;
            Destroy(body.GetComponent<BoxCollider>());

            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrel.name = "Gun Barrel";
            barrel.transform.SetParent(root.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 0.03f, 0.5f);
            barrel.transform.localScale = new Vector3(0.12f, 0.12f, 0.55f);
            barrel.GetComponent<Renderer>().sharedMaterial = gunMaterial;
            Destroy(barrel.GetComponent<BoxCollider>());

            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(root.transform, false);
            muzzle.transform.localPosition = new Vector3(0f, 0.03f, 0.86f);

            return muzzle.transform;
        }

        private void CreateMainCamera(Transform player)
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
                cameraObject.tag = "MainCamera";
            }

            playerController.SetCamera(mainCamera.transform);
        }

        private void CreateHud()
        {
            var hudObject = new GameObject("Demo3DAI HUD");
            hud = hudObject.AddComponent<Demo3DAIHud>();
            hud.Initialize();
        }

        private void OnPlayerDied(Health health)
        {
            if (gameEnded)
            {
                return;
            }

            gameEnded = true;
            EndGameplay();
            hud.ShowFailure();
        }

        private void OnEnemyDied(Health health)
        {
            if (gameEnded)
            {
                return;
            }

            enemies.Remove(health);
            health.gameObject.SetActive(false);

            if (enemies.Count == 0)
            {
                gameEnded = true;
                EndGameplay();
                hud.ShowVictory();
            }
        }

        private void EndGameplay()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (playerController != null)
            {
                playerController.enabled = false;
            }

            if (playerShooter != null)
            {
                playerShooter.enabled = false;
            }

            foreach (var enemy in FindObjectsByType<EnemyAIController>(FindObjectsSortMode.None))
            {
                enemy.enabled = false;
            }
        }
    }
}
