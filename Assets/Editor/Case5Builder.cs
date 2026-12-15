using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinRunner.Editor
{
    /// <summary>
    /// Автоматическая сборка сцены кейс-задачи № 5:
    /// Cinemachine-камера, бонус с Animator, монеты и кошелёк, взрывные бочки,
    /// подвижные препятствия с HP, системы частиц, HUD и панель поражения.
    /// </summary>
    public static class Case5Builder
    {
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";
        private const string MaterialsFolder = "Assets/Materials";
        private const string AnimationsFolder = "Assets/Animations";
        private const string BuildFolder = "Build/Win64";
        private const string BuildExePath = "Build/Win64/CoinRunner.exe";
        private const float BonusBaseScale = 1.2f;

        public static void BuildWindowsPlayer()
        {
            BuildScene();

            PlayerSettings.productName = "Coin Runner";
            PlayerSettings.companyName = "MightyRacoon74";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;

            Directory.CreateDirectory(BuildFolder);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = BuildExePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"CASE5_BUILD_RESULT: {report.summary.result}, errors={report.summary.totalErrors}, size={report.summary.totalSize}");
        }

        public static void BuildScene()
        {
            Debug.Log("CASE5: start building scene");

            Scene activeScene = SceneManager.GetActiveScene();

            if (activeScene.path != ScenePath)
            {
                throw new System.InvalidOperationException(
                    $"CASE5: active scene must be {ScenePath}, but it is {activeScene.path}");
            }

            foreach (GameObject root in activeScene.GetRootGameObjects())
            {
                UnityEngine.Object.DestroyImmediate(root);
            }

            EnsureFolder("Assets/Scenes");
            EnsureFolder(MaterialsFolder);
            EnsureFolder(AnimationsFolder);

            DeleteIfExists($"{MaterialsFolder}/Ground.mat");
            DeleteIfExists($"{MaterialsFolder}/Wall.mat");
            DeleteIfExists($"{MaterialsFolder}/Player.mat");
            DeleteIfExists($"{MaterialsFolder}/Coin.mat");
            DeleteIfExists($"{MaterialsFolder}/Barrel.mat");
            DeleteIfExists($"{MaterialsFolder}/Hazard.mat");
            DeleteIfExists($"{MaterialsFolder}/Bonus.mat");
            DeleteIfExists($"{MaterialsFolder}/MovementParticles.mat");
            DeleteIfExists($"{MaterialsFolder}/ExplosionParticles.mat");
            DeleteIfExists($"{AnimationsFolder}/BonusIdle.anim");
            DeleteIfExists($"{AnimationsFolder}/BonusActive.anim");
            DeleteIfExists($"{AnimationsFolder}/Bonus.controller");

            Material groundMaterial = CreateLitMaterial("Ground", new Color(0.10f, 0.13f, 0.19f), 0f, 0.25f);
            Material wallMaterial = CreateLitMaterial("Wall", new Color(0.22f, 0.24f, 0.30f), 0f, 0.2f);
            Material playerMaterial = CreateLitMaterial("Player", new Color(0.15f, 0.72f, 0.92f), 0.1f, 0.4f, new Color(0.05f, 0.35f, 0.5f));
            Material coinMaterial = CreateLitMaterial("Coin", new Color(1f, 0.78f, 0.15f), 0.8f, 0.85f, new Color(0.45f, 0.3f, 0.02f));
            Material barrelMaterial = CreateLitMaterial("Barrel", new Color(0.65f, 0.10f, 0.08f), 0.25f, 0.4f, new Color(0.25f, 0.02f, 0.02f));
            Material hazardMaterial = CreateLitMaterial("Hazard", new Color(0.9f, 0.12f, 0.45f), 0.1f, 0.5f, new Color(0.5f, 0.02f, 0.18f));
            Material bonusMaterial = CreateLitMaterial("Bonus", new Color(0.15f, 0.9f, 0.65f), 0.2f, 0.5f, new Color(0.05f, 0.5f, 0.3f));
            Material movementParticleMaterial = CreateParticleMaterial("MovementParticles", new Color(0.45f, 0.9f, 1f, 0.8f));
            Material explosionParticleMaterial = CreateParticleMaterial("ExplosionParticles", new Color(1f, 0.55f, 0.12f, 1f));

            RuntimeAnimatorController bonusController = CreateBonusAnimator();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.18f, 0.2f, 0.28f);
            RenderSettings.skybox = null;

            CreateEnvironment(groundMaterial, wallMaterial);

            PlayerController playerController;
            PlayerHealth playerHealth;
            GameObject player = CreatePlayer(playerMaterial, movementParticleMaterial, out playerController, out playerHealth);

            Wallet wallet;
            GameManager gameManager;
            HudController hudController;
            GameObject gameOverPanel;
            CreateSystems(out wallet, out gameManager, out hudController, out gameOverPanel, playerController, playerHealth);

            CreateCamera(player);
            CreateCoins(wallet, coinMaterial);
            CreateBonus(wallet, bonusController, bonusMaterial);
            CreateBarrel(new Vector3(-5f, 0.6f, 6f), barrelMaterial, explosionParticleMaterial);
            CreateBarrel(new Vector3(5f, 0.6f, 6f), barrelMaterial, explosionParticleMaterial);
            CreateHazard("Hazard_X", new Vector3(-6f, 1f, 8f), true, 12f, 2f, hazardMaterial);
            CreateHazard("Hazard_Z", new Vector3(-4f, 1f, 2f), false, 8f, 1.5f, hazardMaterial);

            gameManager.playerHealth = playerHealth;
            gameManager.playerController = playerController;

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("CASE5: scene built successfully");
        }

        private static void CreateEnvironment(Material groundMaterial, Material wallMaterial)
        {
            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.5f;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            lightObject.AddComponent<UniversalAdditionalLightData>();

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(3f, 1f, 3f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

            CreateWall("Wall_North", new Vector3(0f, 1f, 15f), new Vector3(30f, 2f, 0.5f), wallMaterial);
            CreateWall("Wall_South", new Vector3(0f, 1f, -15f), new Vector3(30f, 2f, 0.5f), wallMaterial);
            CreateWall("Wall_East", new Vector3(15f, 1f, 0f), new Vector3(0.5f, 2f, 30f), wallMaterial);
            CreateWall("Wall_West", new Vector3(-15f, 1f, 0f), new Vector3(0.5f, 2f, 30f), wallMaterial);
        }

        private static void CreateWall(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static GameObject CreatePlayer(Material material, Material particleMaterial, out PlayerController playerController, out PlayerHealth playerHealth)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);

            UnityEngine.Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            player.GetComponent<Renderer>().sharedMaterial = material;

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            ParticleSystem movementParticles = CreateParticleSystem(
                "MovementParticles",
                player.transform,
                new Vector3(0f, -0.9f, 0f),
                particleMaterial,
                new Color(0.45f, 0.9f, 1f, 0.8f),
                lifetime: 0.45f,
                speed: 0.5f,
                size: 0.12f,
                rate: 0f,
                shapeRadius: 0.18f,
                playOnAwake: true,
                looping: true);

            playerHealth = player.AddComponent<PlayerHealth>();
            playerHealth.maxHealth = 100;
            playerHealth.destroyOnDeath = true;

            playerController = player.AddComponent<PlayerController>();
            playerController.walkSpeed = 4f;
            playerController.sprintSpeed = 7f;
            playerController.moveParticles = movementParticles;

            return player;
        }

        private static void CreateCamera(GameObject player)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 8f, -9f);
            cameraObject.transform.rotation = Quaternion.Euler(25f, 0f, 0f);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.06f, 0.12f);
            camera.fieldOfView = 55f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 200f;

            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraObject.AddComponent<CinemachineBrain>();

            GameObject vcamObject = new GameObject("VirtualCamera");
            vcamObject.transform.position = new Vector3(0f, 8f, -9f);

            CinemachineCamera vcam = vcamObject.AddComponent<CinemachineCamera>();
            vcam.Follow = player.transform;
            vcam.LookAt = player.transform;
            vcam.Lens.FieldOfView = 55f;

            CinemachineFollow follow = vcamObject.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0f, 7f, -9f);
            follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;

            CinemachineRotationComposer composer = vcamObject.AddComponent<CinemachineRotationComposer>();
            composer.TargetOffset = new Vector3(0f, 0.8f, 0f);
            composer.Damping = new Vector2(0.35f, 0.35f);
        }

        private static void CreateCoins(Wallet wallet, Material material)
        {
            var positions = new[]
            {
                new Vector3(-3f, 1.2f, 3f),
                new Vector3(-1.5f, 1.2f, 4.5f),
                new Vector3(0f, 1.2f, 5f),
                new Vector3(1.5f, 1.2f, 4.5f),
                new Vector3(3f, 1.2f, 3f),
                new Vector3(-3f, 1.2f, 7f),
                new Vector3(-1f, 1.2f, 8f),
                new Vector3(1f, 1.2f, 8f),
                new Vector3(3f, 1.2f, 7f),
                new Vector3(0f, 1.2f, 10f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject coin = new GameObject($"Coin_{i + 1}");
                coin.transform.position = positions[i];

                SphereCollider trigger = coin.AddComponent<SphereCollider>();
                trigger.isTrigger = true;
                trigger.radius = 0.55f;

                Rigidbody body = coin.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;

                Coin coinScript = coin.AddComponent<Coin>();
                coinScript.wallet = wallet;
                coinScript.value = 1;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "Visual";
                visual.transform.SetParent(coin.transform, false);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                visual.transform.localScale = new Vector3(0.5f, 0.06f, 0.5f);
                UnityEngine.Object.DestroyImmediate(visual.GetComponent<CapsuleCollider>());
                visual.GetComponent<Renderer>().sharedMaterial = material;
            }
        }

        private static void CreateBonus(Wallet wallet, RuntimeAnimatorController animatorController, Material material)
        {
            GameObject bonus = new GameObject("Bonus");
            bonus.transform.position = new Vector3(0f, 0f, 11f);

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "BonusVisual";
            visual.transform.SetParent(bonus.transform, false);
            visual.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            visual.transform.localScale = new Vector3(BonusBaseScale, BonusBaseScale, BonusBaseScale);
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<SphereCollider>());
            visual.GetComponent<Renderer>().sharedMaterial = material;

            Animator animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = animatorController;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            GameObject triggerObject = new GameObject("BonusTrigger");
            triggerObject.transform.SetParent(bonus.transform, false);
            triggerObject.transform.localPosition = new Vector3(0f, 1f, 0f);

            SphereCollider trigger = triggerObject.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 2f;

            Rigidbody body = triggerObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            BonusTrigger bonusTrigger = triggerObject.AddComponent<BonusTrigger>();
            bonusTrigger.wallet = wallet;
            bonusTrigger.bonusAnimator = animator;
            bonusTrigger.bonusCoins = 5;

            var lightObject = new GameObject("BonusLight");
            lightObject.transform.SetParent(bonus.transform, false);
            lightObject.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.15f, 0.95f, 0.7f);
            light.range = 8f;
            light.intensity = 2.5f;
            lightObject.AddComponent<UniversalAdditionalLightData>();
        }

        private static void CreateBarrel(Vector3 position, Material material, Material particleMaterial)
        {
            GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "ExplosiveBarrel";
            barrel.transform.position = position;
            barrel.transform.localScale = new Vector3(0.7f, 0.6f, 0.7f);
            barrel.GetComponent<Renderer>().sharedMaterial = material;

            ExplosiveBarrel barrelScript = barrel.AddComponent<ExplosiveBarrel>();
            barrelScript.minImpactSpeed = 5f;
            barrelScript.explosionDamage = 999;

            ParticleSystem explosion = CreateParticleSystem(
                "Explosion",
                barrel.transform,
                new Vector3(0f, 0.4f, 0f),
                particleMaterial,
                new Color(1f, 0.55f, 0.12f, 1f),
                lifetime: 0.6f,
                speed: 4.5f,
                size: 0.25f,
                rate: 0f,
                shapeRadius: 0.2f,
                playOnAwake: false,
                looping: false);

            ParticleSystem.MainModule main = explosion.main;
            main.gravityModifier = 0.4f;
            main.maxParticles = 100;

            ParticleSystem.EmissionModule emission = explosion.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)30) });

            barrelScript.explosionEffect = explosion;
        }

        private static void CreateHazard(string name, Vector3 position, bool moveAlongX, float distance, float speed, Material material)
        {
            GameObject hazard = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hazard.name = name;
            hazard.transform.position = position;
            hazard.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            hazard.GetComponent<Renderer>().sharedMaterial = material;

            SphereCollider collider = hazard.GetComponent<SphereCollider>();
            collider.isTrigger = true;

            Rigidbody body = hazard.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            Hazard hazardScript = hazard.AddComponent<Hazard>();
            hazardScript.moveAlongX = moveAlongX;
            hazardScript.moveDistance = distance;
            hazardScript.moveSpeed = speed;
            hazardScript.damage = 25;
            hazardScript.damageInterval = 0.6f;
        }

        private static void CreateSystems(
            out Wallet wallet,
            out GameManager gameManager,
            out HudController hudController,
            out GameObject gameOverPanel,
            PlayerController playerController,
            PlayerHealth playerHealth)
        {
            GameObject canvasObject = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            if (font == null)
            {
                font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }

            Debug.Log($"CASE5: UI font = {(font != null ? font.name : "<null>")}");

            Text titleText = CreateUiText(
                canvasObject.transform,
                "TitleText",
                "СОБЕРИ МОНЕТЫ",
                44,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -28f),
                new Vector2(900f, 70f),
                font,
                Color.white);

            titleText.fontStyle = FontStyle.Bold;

            Text coinsText = CreateUiText(
                canvasObject.transform,
                "CoinsText",
                "Монеты: 0",
                34,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(36f, -110f),
                new Vector2(520f, 60f),
                font,
                new Color(1f, 0.86f, 0.3f));

            Text healthText = CreateUiText(
                canvasObject.transform,
                "HealthText",
                "HP: 100/100",
                34,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(36f, -170f),
                new Vector2(520f, 60f),
                font,
                new Color(1f, 0.45f, 0.45f));

            GameObject panel = new GameObject("GameOverPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasObject.transform, false);
            Image panelImage = panel.GetComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.78f);
            panelImage.raycastTarget = false;
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            CreateUiText(
                panel.transform,
                "GameOverText",
                "ИГРА ОКОНЧЕНА\nНажмите R, чтобы начать заново",
                60,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                font,
                Color.white);

            panel.SetActive(false);
            gameOverPanel = panel;

            GameObject systemsObject = new GameObject("GameManager");
            wallet = systemsObject.AddComponent<Wallet>();
            gameManager = systemsObject.AddComponent<GameManager>();
            gameManager.playerHealth = playerHealth;
            gameManager.playerController = playerController;
            gameManager.gameOverPanel = gameOverPanel;

            hudController = canvasObject.AddComponent<HudController>();
            hudController.wallet = wallet;
            hudController.playerHealth = playerHealth;
            hudController.coinsText = coinsText;
            hudController.healthText = healthText;
        }

        private static Text CreateUiText(
            Transform parent,
            string name,
            string content,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            Font font,
            Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.text = content;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            return text;
        }

        private static Material CreateLitMaterial(string fileName, Color baseColor, float metallic, float smoothness, Color? emission = null)
        {
            EnsureFolder(MaterialsFolder);
            string path = $"{MaterialsFolder}/{fileName}.mat";
            DeleteIfExists(path);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material material = new Material(shader) { name = fileName };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", baseColor);
            }
            else
            {
                material.color = baseColor;
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");

                if (material.HasProperty("_EmissionColor"))
                {
                    material.SetColor("_EmissionColor", emission.Value);
                }

                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Material CreateParticleMaterial(string fileName, Color color)
        {
            EnsureFolder(MaterialsFolder);
            string path = $"{MaterialsFolder}/{fileName}.mat";
            DeleteIfExists(path);

            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            Material material = new Material(shader) { name = fileName };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else
            {
                material.color = color;
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static RuntimeAnimatorController CreateBonusAnimator()
        {
            EnsureFolder(AnimationsFolder);

            string idlePath = $"{AnimationsFolder}/BonusIdle.anim";
            string activePath = $"{AnimationsFolder}/BonusActive.anim";
            string controllerPath = $"{AnimationsFolder}/Bonus.controller";

            DeleteIfExists(idlePath);
            DeleteIfExists(activePath);
            DeleteIfExists(controllerPath);

            var idle = new AnimationClip { name = "BonusIdle", frameRate = 60f, wrapMode = WrapMode.Loop };
            var idleScale = new AnimationCurve(
                new Keyframe(0f, BonusBaseScale),
                new Keyframe(1.5f, BonusBaseScale * 1.07f),
                new Keyframe(3f, BonusBaseScale),
                new Keyframe(4.5f, BonusBaseScale * 1.07f),
                new Keyframe(6f, BonusBaseScale));
            idle.SetCurve("", typeof(Transform), "localScale.x", idleScale);
            idle.SetCurve("", typeof(Transform), "localScale.y", idleScale);
            idle.SetCurve("", typeof(Transform), "localScale.z", idleScale);
            idle.SetCurve("", typeof(Transform), "localEulerAnglesRaw.y", new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(6f, 360f)));
            SetLooping(idle);
            AssetDatabase.CreateAsset(idle, idlePath);

            var active = new AnimationClip { name = "BonusActive", frameRate = 60f, wrapMode = WrapMode.Loop };
            var activeScale = new AnimationCurve(
                new Keyframe(0f, BonusBaseScale),
                new Keyframe(0.4f, BonusBaseScale * 1.3f),
                new Keyframe(0.8f, BonusBaseScale));
            active.SetCurve("", typeof(Transform), "localScale.x", activeScale);
            active.SetCurve("", typeof(Transform), "localScale.y", activeScale);
            active.SetCurve("", typeof(Transform), "localScale.z", activeScale);
            active.SetCurve("", typeof(Transform), "localEulerAnglesRaw.y", new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.8f, 720f)));
            SetLooping(active);
            AssetDatabase.CreateAsset(active, activePath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("PlayerInside", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = idle;
            AnimatorState activeState = stateMachine.AddState("Active");
            activeState.motion = active;
            stateMachine.defaultState = idleState;

            AnimatorStateTransition toActive = idleState.AddTransition(activeState);
            toActive.hasExitTime = false;
            toActive.hasFixedDuration = true;
            toActive.duration = 0.15f;
            toActive.AddCondition(AnimatorConditionMode.If, 0f, "PlayerInside");

            AnimatorStateTransition toIdle = activeState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.hasFixedDuration = true;
            toIdle.duration = 0.15f;
            toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "PlayerInside");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static void SetLooping(AnimationClip clip)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        private static ParticleSystem CreateParticleSystem(
            string name,
            Transform parent,
            Vector3 localPosition,
            Material material,
            Color color,
            float lifetime,
            float speed,
            float size,
            float rate,
            float shapeRadius,
            bool playOnAwake,
            bool looping)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;

            ParticleSystem particles = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = new ParticleSystem.MinMaxGradient(color);
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = playOnAwake;
            main.loop = looping;
            main.gravityModifier = 0f;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = true;
            emission.rateOverTime = rate;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = shapeRadius;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();

            if (renderer == null)
            {
                renderer = go.AddComponent<ParticleSystemRenderer>();
            }

            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            return particles;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            string name = Path.GetFileName(folder);

            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, name);
        }

        private static void DeleteIfExists(string path)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }
        }
    }
}
