using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Script de Editor: coloca en una escena nueva todos los GameObjects del nivel.
// 1 unidad = 1 baldosa. "top" es la altura de la superficie que se pisa.
public static class CrearEscenaEntrega
{
    private const string ScenePath = "Assets/Scenes/EntregaFinal.unity";
    private const string ArtPath = "Assets/EntregaFinal/Art/";
    private const string CavePath = "Assets/Warped Caves/Artwork/Environment/";
    private const string ControlsPath = "Assets/Actions/ControlesJugador.inputactions";
    private const string MaterialPath = "Assets/EntregaFinal/SinRozamiento.physicsMaterial2D";

    private const float LevelEnd = 192f;
    private const float Bottom = -5f;
    private const float Thickness = 0.5f;   // grosor de las plataformas flotantes

    // ---------- DATOS DEL NIVEL ----------
    // Suelo: x inicial, x final, altura. Los huecos entre tramos son fosos.
    private static readonly float[,] Ground =
    {
        { 0f, 22f, 0f }, { 25f, 44f, 0f }, { 54f, 66f, 0f }, { 66f, 72f, 1.5f },
        { 72f, 146f, 0f }, { 156f, 178f, 0f }, { 178f, 192f, 1.5f }
    };

    // Plataformas: x izquierda, altura, anchura.
    private static readonly float[,] Platforms =
    {
        { 16f, 3.8f, 5f }, { 22.5f, 4.2f, 2f }, { 27f, 3f, 3f }, { 32f, 2.25f, 6f },
        { 73f, 3f, 4f }, { 84f, 4f, 4f }, { 94.5f, 3f, 3f }, { 103.5f, 3f, 4f }, { 108.5f, 2f, 3f },
        { 124.5f, 4f, 5f },
        { 170f, 2.25f, 3f }, { 174f, 3.5f, 3f }
    };

    private static readonly float[,] Intermittent =
    {
        { 46f, 0f, 2f }, { 50f, 0f, 2f }, { 90f, 3.4f, 3f }
    };

    private static readonly float[,] Collapsing =
    {
        { 79f, 3.5f, 3f }, { 99.5f, 3.5f, 2f }, { 148f, 0f, 2f }, { 152f, 0f, 2f }
    };

    private static readonly float[,] Trampolines = { { 12f, 0.5f, 2f }, { 121f, 0.5f, 2f } };

    // Trampas: x izquierda, altura del suelo, anchura.
    private static readonly float[,] Traps = { { 80f, 0f, 3f }, { 91f, 0f, 3f }, { 142f, 0f, 3f } };

    // Checkpoints: x, altura del suelo.
    private static readonly float[,] Checkpoints =
    {
        { 40f, 0f }, { 58f, 0f }, { 69f, 1.5f }, { 119f, 0f }, { 140f, 0f }, { 159f, 0f }
    };

    // Enemigos: x, altura del suelo, distancia máxima, tipo (0 cangrejo, 1 pulpo).
    private static readonly float[,] Enemies =
    {
        { 18f, 0f, 2.5f, 0f },      // cangrejo de la entrada
        { 35f, 2.25f, 10f, 0f },    // cangrejo de la cornisa: gira en los bordes
        { 63f, 0f, 3.5f, 1f },      // pulpo: gira al chocar con el escalón
        { 86f, 4f, 1.5f, 0f },      // cangrejo de la ruta superior
        { 115f, 0f, 2f, 1f },       // pulpo del reencuentro
        { 163f, 0f, 2f, 0f }        // cangrejo final
    };

    private static Sprite[] tiles;
    private static Sprite block;

    [MenuItem("Videojuegos 2D/Crear o actualizar escena final")]
    public static void Generate()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        PrepareSpriteImport(ArtPath + "Bloque.png", 16f);
        PrepareSpriteImport(ArtPath + "Jugador.png", 24f);
        PrepareSpriteImport(ArtPath + "Cangrejo.png", 24f);
        PrepareSpriteImport(ArtPath + "Pulpo.png", 24f);
        AssetDatabase.Refresh();

        block = Load(ArtPath + "Bloque.png");
        Sprite playerSprite = Load(ArtPath + "Jugador.png");
        Sprite[] enemySprites = { Load(ArtPath + "Cangrejo.png"), Load(ArtPath + "Pulpo.png") };
        InputActionAsset controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
        LoadTiles();

        if (block == null || playerSprite == null || enemySprites[0] == null || enemySprites[1] == null ||
            controls == null || tiles[0] == null)
        {
            Debug.LogError("Faltan sprites o acciones de entrada. Espera a que termine la importación y repite el menú.");
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Transform scenery = NewObject("Escenario", null, Vector2.zero).transform;
        Transform terrain = NewObject("Terreno y plataformas", null, Vector2.zero).transform;
        Transform mechanics = NewObject("Mecánicas", null, Vector2.zero).transform;
        Transform enemies = NewObject("Enemigos", null, Vector2.zero).transform;

        CreateScenery(scenery);
        CreateGlobalLight(scenery);
        CreateTerrain(terrain);
        CreateMechanics(mechanics);

        for (int i = 0; i < Enemies.GetLength(0); i++)
        {
            int type = (int)Enemies[i, 3];
            CreateEnemy((type == 0 ? "Cangrejo " : "Pulpo ") + (i + 1), enemies, enemySprites[type],
                Enemies[i, 0], Enemies[i, 1], Enemies[i, 2]);
        }

        GameObject player = CreatePlayer(playerSprite, controls);
        CreateCamera(player.transform);

        EditorSceneManager.SaveScene(scene, ScenePath);
        // Si existe la ampliación, conserva sus cuatro escenas en la configuración.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MenuPrincipal.unity") == null)
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Escena final creada en " + ScenePath + ". Pulsa Play para probarla.");
    }

    // ---------- JUGADOR Y CÁMARA ----------
    private static GameObject CreatePlayer(Sprite sprite, InputActionAsset controls)
    {
        GameObject player = NewObject("Jugador", null, new Vector2(3f, 0.9f));
        player.tag = "Player";
        player.layer = LayerMask.NameToLayer("Jugador");
        AddSprite(player, sprite, Color.white, 5);

        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;   // para que OnTriggerStay siga llegando

        BoxCollider2D box = player.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.6f, 1.55f);
        box.offset = new Vector2(0f, -0.06f);
        box.sharedMaterial = FrictionlessMaterial();        // no se queda pegado a las paredes

        PlayerController2D controller = player.AddComponent<PlayerController2D>();
        controller.inputActions = controls;
        controller.groundMask = GroundMask();
        controller.groundCheck = NewObject("Comprobacion del suelo", player.transform, new Vector2(3f, 0.03f)).transform;
        return player;
    }

    private static void CreateCamera(Transform target)
    {
        GameObject cameraObject = NewObject("Main Camera", null, Vector2.zero);
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(10f, 2f, -10f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.04f, 0.18f);
        cameraObject.AddComponent<AudioListener>();
        CameraFollow2D follow = cameraObject.AddComponent<CameraFollow2D>();
        follow.target = target;
        follow.offset = new Vector2(2f, 1f);
        follow.levelMin = new Vector2(-8f, -5f);
        follow.levelMax = new Vector2(LevelEnd, 12f);
    }

    private static void CreateGlobalLight(Transform parent)
    {
        GameObject lightObject = NewObject("Global Light 2D", parent, Vector2.zero);
        Light2D light = lightObject.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 1f;
        light.color = Color.white;
    }

    // ---------- TERRENO ----------
    private static void CreateTerrain(Transform parent)
    {
        for (int i = 0; i < Ground.GetLength(0); i++)
        {
            float x0 = Ground[i, 0], x1 = Ground[i, 1], top = Ground[i, 2];
            GameObject segment = SolidBox("Suelo " + (i + 1), parent, x0, x1, Bottom, top);
            PinkRow(segment.transform, x0, x1 - x0, top, 1f, 0);
            RockFill(segment.transform, x0, x1, Bottom, top - 1f);
        }

        for (int i = 0; i < Platforms.GetLength(0); i++)
            FloatingPlatform("Plataforma rosa " + (i + 1), parent, Platforms, i);

        // Paredes de los extremos.
        RockFill(SolidBox("Pared inicial", parent, -2f, 0f, Bottom, 14f).transform, -2f, 0f, Bottom, 14f);
        RockFill(SolidBox("Pared final", parent, LevelEnd, LevelEnd + 2f, Bottom, 14f).transform, LevelEnd, LevelEnd + 2f, Bottom, 14f);
    }

    // ---------- MECÁNICAS ----------
    private static void CreateMechanics(Transform parent)
    {
        for (int i = 0; i < Intermittent.GetLength(0); i++)
        {
            GameObject platform = FloatingPlatform("Plataforma intermitente " + (i + 1), parent, Intermittent, i);
            // Marcas turquesa para reconocer la plataforma que desaparece.
            for (float x = Intermittent[i, 0] + 0.5f; x < Intermittent[i, 0] + Intermittent[i, 2]; x++)
                Box("Luz de aviso", platform.transform, new Vector2(x, Intermittent[i, 1] - 0.3f), new Vector2(0.35f, 0.14f), Color.cyan, 3);
            platform.AddComponent<IntermittentPlatform>();
        }

        for (int i = 0; i < Collapsing.GetLength(0); i++)
        {
            GameObject platform = FloatingPlatform("Plataforma que se derrumba " + (i + 1), parent, Collapsing, i);
            // Grietas oscuras que identifican la plataforma frágil.
            for (float x = Collapsing[i, 0] + 0.35f; x < Collapsing[i, 0] + Collapsing[i, 2]; x += 0.6f)
            {
                GameObject crack = Box("Grieta", platform.transform, new Vector2(x, Collapsing[i, 1] - 0.22f),
                    new Vector2(0.09f, 0.45f), new Color(0.1f, 0f, 0.12f), 3);
                crack.transform.rotation = Quaternion.Euler(0f, 0f, 30f);
            }
            platform.AddComponent<CollapsingPlatform>();
        }

        for (int i = 0; i < Trampolines.GetLength(0); i++)
        {
            float x = Trampolines[i, 0], top = Trampolines[i, 1], width = Trampolines[i, 2];
            GameObject trampoline = SolidBox("Trampolín " + (i + 1), parent, x, x + width, top - Thickness, top);
            for (int t = 0; t < width; t++)
                Tile(trampoline.transform, 6, x + t + 0.5f, top - 0.25f, Thickness, 2);
            // Franja turquesa para distinguirlo de una plataforma normal.
            Box("Franja", trampoline.transform, new Vector2(x + width * 0.5f, top - 0.06f), new Vector2(width, 0.12f), Color.cyan, 3);
            trampoline.AddComponent<Trampoline>();
        }

        for (int i = 0; i < Traps.GetLength(0); i++)
            CreateTrap(parent, "Trampa temporizada " + (i + 1), Traps[i, 0], Traps[i, 1], Traps[i, 2]);

        for (int i = 0; i < Checkpoints.GetLength(0); i++)
            CreateCheckpoint(parent, "Checkpoint " + (i + 1), Checkpoints[i, 0], Checkpoints[i, 1]);

        CreateSwitchAndDoor(parent);
        CreateGoal(parent);
    }

    private static void CreateSwitchAndDoor(Transform parent)
    {
        // Puerta en el suelo y muro de roca encima hasta el techo: no se puede saltar.
        GameObject door = NewObject("Puerta de la gruta", parent, new Vector2(136f, 1.5f));
        door.layer = LayerMask.NameToLayer("Suelo");
        door.AddComponent<BoxCollider2D>().size = new Vector2(2.6f, 3f);
        Prop(door.transform, "Props/gate-01.png", new Vector2(136f, 1.5f), 1f, 3, Color.white);

        GameObject wall = SolidBox("Muro sobre la puerta", parent, 135f, 137f, 3f, 14f);
        RockFill(wall.transform, 135f, 137f, 3f, 14f);

        // El interruptor está en la repisa alta: hay que usar el trampolín.
        GameObject button = NewObject("Interruptor (pulsa E)", parent, new Vector2(128f, 4.4f));
        button.transform.localScale = new Vector3(0.6f, 0.8f, 1f);
        AddSprite(button, block, new Color(1f, 0.85f, 0.2f), 4);
        BoxCollider2D area = button.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(2.5f, 1.6f);
        button.AddComponent<SwitchDoor>().door = door;
    }

    private static void CreateTrap(Transform parent, string name, float x, float top, float width)
    {
        GameObject trap = NewObject(name, parent, new Vector2(x + width * 0.5f, top));
        BoxCollider2D area = trap.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(width - 0.2f, 0.7f);
        area.offset = new Vector2(0f, 0.35f);

        Box("Base", trap.transform, new Vector2(x + width * 0.5f, top + 0.05f), new Vector2(width, 0.14f), new Color(0.12f, 0.02f, 0.1f), 2);
        Transform crystals = NewObject("Pinchos", trap.transform, new Vector2(x + width * 0.5f, top)).transform;
        for (float px = x + 0.3f; px < x + width; px += 0.48f)
        {
            Box("Pincho", crystals, new Vector2(px, top + 0.28f), new Vector2(0.16f, 0.56f), Color.white, 3);
            GameObject tip = Box("Punta", crystals, new Vector2(px, top + 0.58f), new Vector2(0.2f, 0.2f), Color.white, 3);
            tip.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
        }
        trap.AddComponent<TimedTrap>().crystals = crystals;
    }

    private static void CreateCheckpoint(Transform parent, string name, float x, float top)
    {
        GameObject checkpoint = NewObject(name, parent, new Vector2(x, top + 1f));
        BoxCollider2D area = checkpoint.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(1.5f, 2f);

        Box("Mástil", checkpoint.transform, new Vector2(x, top + 1f), new Vector2(0.14f, 2f), new Color(1f, 0.85f, 0.95f), 3);
        GameObject flag = Box("Bandera", checkpoint.transform, new Vector2(x + 0.5f, top + 1.7f), new Vector2(0.85f, 0.55f), new Color(0.45f, 0.45f, 0.55f), 3);
        checkpoint.AddComponent<CheckpointFlag>().flag = flag.GetComponent<SpriteRenderer>();
    }

    private static void CreateGoal(Transform parent)
    {
        GameObject goal = NewObject("Portal final (meta)", parent, new Vector2(187f, 3f));
        BoxCollider2D area = goal.AddComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(1.5f, 3f);
        Prop(goal.transform, "Props/gate-03.png", new Vector2(187f, 3.7f), 1.5f, 3, Color.white);

        GameObject lights = NewObject("Cristales de victoria", parent, new Vector2(187f, 1.5f));
        Prop(lights.transform, "Props/plant-big.png", new Vector2(184f, 3.3f), 1.2f, 4, Color.white);
        Prop(lights.transform, "Props/plant-big.png", new Vector2(190f, 3.3f), 1.2f, 4, Color.white);
        Prop(lights.transform, "Props/plant-small.png", new Vector2(187f, 6.8f), 1.5f, 4, Color.white);
        lights.SetActive(false);
        goal.AddComponent<LevelGoal>().victoryDecoration = lights;
    }

    private static void CreateEnemy(string name, Transform parent, Sprite sprite, float x, float top, float distance)
    {
        float halfHeight = sprite.bounds.extents.y;
        GameObject enemy = NewObject(name, parent, new Vector2(x, top + halfHeight));
        AddSprite(enemy, sprite, Color.white, 4);

        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D box = enemy.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.9f, 0.9f);
        box.offset = new Vector2(0f, 0.45f - halfHeight);

        PatrolEnemy patrol = enemy.AddComponent<PatrolEnemy>();
        patrol.patrolDistance = distance;
        patrol.groundMask = GroundMask();
    }

    // ---------- DECORACIÓN ----------
    private static void CreateScenery(Transform parent)
    {
        for (int i = -1; i < 7; i++)
        {
            GameObject background = Prop(parent, "background.png", new Vector2(14f + i * 30f, 3f), 2f, -20, new Color(0.5f, 0.36f, 0.62f));
            background.GetComponent<SpriteRenderer>().flipX = i % 2 == 1;
        }

        // Techo de roca y estalactitas.
        for (int x = 0; x < LevelEnd; x++)
        {
            Tile(parent, 65 + x % 2, x + 0.5f, 10.5f, 1f, -4);
            Tile(parent, 94 + x % 2, x + 0.5f, 9.5f, 1f, -4);
        }
        for (float x = 5f; x < LevelEnd; x += 8.5f)
            Prop(parent, "Props/stalactite.png", new Vector2(x, 8f), x % 2f < 1f ? 1f : 0.7f, -3, Color.white);

        // Puntos de referencia: una cabeza de piedra gigante marca cada zona.
        float[,] heads = { { 7f, 0f }, { 42f, 0f }, { 69f, 1.5f }, { 113f, 0f }, { 138f, 0f }, { 181f, 1.5f } };
        for (int i = 0; i < heads.GetLength(0); i++)
            Prop(parent, "Props/stone-head.png", new Vector2(heads[i, 0], heads[i, 1] + 2f), 1.3f, -5, new Color(0.75f, 0.7f, 0.9f));

        // Vegetación y rocas apoyadas en el suelo (x, altura del suelo).
        float[,] plants = { { 1.5f, 0f }, { 27f, 0f }, { 38f, 0f }, { 55f, 0f }, { 71f, 1.5f }, { 76f, 0f },
            { 101f, 0f }, { 124f, 0f }, { 157f, 0f }, { 175f, 0f }, { 179f, 1.5f } };
        for (int i = 0; i < plants.GetLength(0); i++)
        {
            bool big = i % 2 == 0;
            Prop(parent, big ? "Props/plant-big.png" : "Props/plant-small.png",
                new Vector2(plants[i, 0], plants[i, 1] + (big ? 1.5f : 1f)), 1f, 1, Color.white);
        }
        float[,] stones = { { 10f, 0f }, { 30f, 0f }, { 61f, 0f }, { 87f, 0f }, { 108f, 0f }, { 132f, 0f }, { 172f, 0f } };
        for (int i = 0; i < stones.GetLength(0); i++)
            Prop(parent, "Props/stone.png", new Vector2(stones[i, 0], stones[i, 1] + 0.7f), 0.6f, -2, Color.white);

        // Agua al fondo de los fosos.
        float[,] pits = { { 22f, 25f }, { 44f, 54f }, { 146f, 156f } };
        for (int i = 0; i < pits.GetLength(0); i++)
            for (float x = pits[i, 0]; x < pits[i, 1]; x++)
            {
                Tile(parent, 25, x + 0.5f, -3.5f, 1f, -1);
                Tile(parent, 36, x + 0.5f, -4.5f, 1f, -1);
            }
    }

    // ---------- FUNCIONES AUXILIARES ----------
    private static GameObject FloatingPlatform(string name, Transform parent, float[,] data, int i)
    {
        float x = data[i, 0], top = data[i, 1], width = data[i, 2];
        GameObject platform = SolidBox(name, parent, x, x + width, top - Thickness, top);
        PinkRow(platform.transform, x, width, top, Thickness, 2);
        return platform;
    }

    // GameObject en la capa Suelo con un BoxCollider2D que coincide con el dibujo.
    private static GameObject SolidBox(string name, Transform parent, float x0, float x1, float y0, float y1)
    {
        GameObject solid = NewObject(name, parent, new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f));
        solid.layer = LayerMask.NameToLayer("Suelo");
        solid.AddComponent<BoxCollider2D>().size = new Vector2(x1 - x0, y1 - y0);
        return solid;
    }

    private static void PinkRow(Transform parent, float x, float width, float top, float height, int order)
    {
        int count = Mathf.RoundToInt(width);
        for (int i = 0; i < count; i++)
        {
            int index = i == 0 ? 0 : (i == count - 1 ? 4 : (i % 5 == 2 ? 2 : (i % 2 == 0 ? 3 : 1)));
            Tile(parent, index, x + i + 0.5f, top - height * 0.5f, height, order);
        }
    }

    private static void RockFill(Transform parent, float x0, float x1, float y0, float y1)
    {
        int[] rocks = { 65, 66, 80, 81 };
        for (float x = x0; x < x1 - 0.01f; x++)
            for (float y = y1; y > y0 + 0.01f; y--)
            {
                float height = Mathf.Min(1f, y - y0);
                int index = rocks[Mathf.Abs((int)(x * 3f + y * 7f)) % rocks.Length];
                Tile(parent, index, x + 0.5f, y - height * 0.5f, height, 0);
            }
    }

    private static void Tile(Transform parent, int index, float x, float y, float height, int order)
    {
        // Los sprites del atlas tienen el pivote en la esquina inferior izquierda.
        // Los datos del nivel se expresan usando el centro del tile.
        GameObject tile = NewObject("Baldosa", parent, new Vector2(x - 0.5f, y - height * 0.5f));
        tile.transform.localScale = new Vector3(1f, height, 1f);
        AddSprite(tile, tiles[index], Color.white, order);
    }

    // Rectángulo de color hecho con el sprite blanco de 1x1.
    private static GameObject Box(string name, Transform parent, Vector2 position, Vector2 size, Color color, int order)
    {
        GameObject box = NewObject(name, parent, position);
        box.transform.localScale = new Vector3(size.x, size.y, 1f);
        AddSprite(box, block, color, order);
        return box;
    }

    // Los adornos se escalan para que sus píxeles midan lo mismo que los del suelo (16 px = 1 unidad).
    private static GameObject Prop(Transform parent, string file, Vector2 position, float size, int order, Color color)
    {
        Sprite sprite = Load(CavePath + file);
        GameObject prop = NewObject(sprite.name, parent, position);
        float scale = size * sprite.pixelsPerUnit / 16f;
        prop.transform.localScale = new Vector3(scale, scale, 1f);
        AddSprite(prop, sprite, color, order);
        return prop;
    }

    // La posición se da en coordenadas del mundo.
    private static GameObject NewObject(string name, Transform parent, Vector2 position)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        if (parent != null) item.transform.SetParent(parent, true);
        return item;
    }

    private static void AddSprite(GameObject item, Sprite sprite, Color color, int order)
    {
        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private static LayerMask GroundMask()
    {
        return LayerMask.GetMask("Suelo");
    }

    private static PhysicsMaterial2D FrictionlessMaterial()
    {
        PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
        if (material == null)
        {
            material = new PhysicsMaterial2D("SinRozamiento");
            material.friction = 0f;
            AssetDatabase.CreateAsset(material, MaterialPath);
        }
        return material;
    }

    private static Sprite Load(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void LoadTiles()
    {
        tiles = new Sprite[103];
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(CavePath + "tileset-sliced.png"))
        {
            Sprite sprite = asset as Sprite;
            if (sprite == null) continue;
            int index = int.Parse(sprite.name.Substring(sprite.name.LastIndexOf('_') + 1));
            if (index < tiles.Length) tiles[index] = sprite;
        }
    }

    private static void PrepareSpriteImport(string assetPath, float pixelsPerUnit)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
