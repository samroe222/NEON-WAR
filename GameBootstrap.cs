using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameBootstrap : MonoBehaviour
{
    Material robotMat, darkMat, neonMat, enemyMat, groundMat;
    PlayerController player;
    PlayerHealth health;
    CombatSystem combat;
    TransformSystem transformSystem;
    EnergyWallet wallet;
    TextMeshProUGUI hud, modeLabel;
    readonly List<EnemyAI> enemies = new List<EnemyAI>();

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        CreateMaterials();
        CreateArena();
        CreatePlayer();
        CreateCamera();
        CreateUI();
        SpawnEnemy(new Vector3(4, 0, 7));
        SpawnEnemy(new Vector3(-5, 0, 10));
        SpawnEnemy(new Vector3(0, 0, 15));
        UpdateHud();
    }

    void CreateMaterials()
    {
        robotMat = MakeMat(new Color(0.08f, 0.55f, 0.95f));
        darkMat = MakeMat(new Color(0.045f, 0.07f, 0.13f));
        neonMat = MakeMat(new Color(0.05f, 0.95f, 1f), true);
        enemyMat = MakeMat(new Color(1f, 0.22f, 0.32f));
        groundMat = MakeMat(new Color(0.12f, 0.14f, 0.22f));
    }

    Material MakeMat(Color c, bool emission = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var m = new Material(shader);
        m.color = c;
        if (emission && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * 1.8f);
        }
        return m;
    }

    void CreateArena()
    {
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Neon Arena";
        floor.transform.localScale = new Vector3(5, 1, 5);
        floor.GetComponent<Renderer>().material = groundMat;

        for (int i = 0; i < 12; i++)
        {
            float x = (i % 2 == 0 ? -1 : 1) * Random.Range(12f, 18f);
            float z = Random.Range(-2f, 30f);
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Neon City Block";
            block.transform.position = new Vector3(x, Random.Range(2f, 5f), z);
            block.transform.localScale = new Vector3(Random.Range(2f, 4f), Random.Range(4f, 10f), 3f);
            block.GetComponent<Renderer>().material = (i % 2 == 0) ? darkMat : neonMat;
        }

        var lightObj = new GameObject("Arena Light");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    GameObject MakePart(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var p = GameObject.CreatePrimitive(type);
        p.name = name;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = scale;
        p.GetComponent<Renderer>().material = mat;
        var col = p.GetComponent<Collider>();
        if (col) Destroy(col);
        return p;
    }

    void CreatePlayer()
    {
        var root = new GameObject("Player");
        root.tag = "Player";
        root.transform.position = new Vector3(0, 0.1f, 0);
        var cc = root.AddComponent<CharacterController>();
        cc.height = 2.2f; cc.radius = 0.48f; cc.center = new Vector3(0, 1.1f, 0);
        player = root.AddComponent<PlayerController>();
        health = root.AddComponent<PlayerHealth>();
        wallet = root.AddComponent<EnergyWallet>();
        combat = root.AddComponent<CombatSystem>();
        transformSystem = root.AddComponent<TransformSystem>();

        var robot = new GameObject("RobotModel");
        robot.transform.SetParent(root.transform, false);
        MakePart(robot.transform, PrimitiveType.Cube, "Torso", new Vector3(0,1.25f,0), new Vector3(.8f,.9f,.42f), robotMat);
        MakePart(robot.transform, PrimitiveType.Sphere, "Head", new Vector3(0,1.9f,0), new Vector3(.48f,.42f,.42f), neonMat);
        MakePart(robot.transform, PrimitiveType.Cube, "Left Arm", new Vector3(-.58f,1.25f,0), new Vector3(.28f,.8f,.3f), darkMat);
        MakePart(robot.transform, PrimitiveType.Cube, "Right Arm", new Vector3(.58f,1.25f,0), new Vector3(.28f,.8f,.3f), darkMat);
        MakePart(robot.transform, PrimitiveType.Cube, "Left Leg", new Vector3(-.23f,.42f,0), new Vector3(.3f,.75f,.34f), darkMat);
        MakePart(robot.transform, PrimitiveType.Cube, "Right Leg", new Vector3(.23f,.42f,0), new Vector3(.3f,.75f,.34f), darkMat);

        var car = new GameObject("CarModel");
        car.transform.SetParent(root.transform, false);
        MakePart(car.transform, PrimitiveType.Cube, "Car Body", new Vector3(0,.55f,0), new Vector3(1.45f,.48f,2.1f), robotMat);
        MakePart(car.transform, PrimitiveType.Cube, "Cabin", new Vector3(0,.95f,-.15f), new Vector3(1.05f,.45f,.9f), neonMat);
        foreach (float x in new float[]{-.72f,.72f})
            foreach (float z in new float[]{-.65f,.65f})
                MakePart(car.transform, PrimitiveType.Cylinder, "Wheel", new Vector3(x,.3f,z), new Vector3(.24f,.16f,.24f), darkMat).transform.localRotation = Quaternion.Euler(0,0,90);

        transformSystem.robotModel = robot;
        transformSystem.carModel = car;
        transformSystem.player = player;
        combat.owner = root.transform;
        combat.fireOrigin = new Vector3(0, 1.45f, .8f);
    }

    void CreateCamera()
    {
        var cam = Camera.main;
        if (!cam)
        {
            var c = new GameObject("Main Camera");
            c.tag = "MainCamera";
            cam = c.AddComponent<Camera>();
        }
        var follow = cam.gameObject.AddComponent<FollowCamera>();
        follow.target = player.transform;
    }

    void SpawnEnemy(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Neon Drone";
        go.transform.position = pos + Vector3.up;
        go.GetComponent<Renderer>().material = enemyMat;
        var e = go.AddComponent<EnemyAI>();
        e.player = player.transform;
        e.wallet = wallet;
        enemies.Add(e);
    }

    void CreateUI()
    {
        var canvasGo = new GameObject("Mobile HUD");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280,720);
        canvasGo.AddComponent<GraphicRaycaster>();
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        hud = MakeText(canvas.transform, "HP 100   ENERGY 0", new Vector2(0,1), new Vector2(25,-25), 30, TextAlignmentOptions.TopLeft);
        modeLabel = MakeText(canvas.transform, "ROBOT MODE", new Vector2(1,1), new Vector2(-25,-25), 26, TextAlignmentOptions.TopRight);

        var stick = MakeButton(canvas.transform, "MOVE", new Vector2(0,0), new Vector2(125,115), new Vector2(180,180), null);
        var joystick = stick.gameObject.AddComponent<MobileJoystick>();
        joystick.player = player;

        MakeButton(canvas.transform, "JUMP", new Vector2(1,0), new Vector2(-115,105), new Vector2(115,75), player.Jump);
        MakeButton(canvas.transform, "HIT", new Vector2(1,0), new Vector2(-250,105), new Vector2(115,75), combat.Attack);
        MakeButton(canvas.transform, "BLAST", new Vector2(1,0), new Vector2(-115,195), new Vector2(115,75), combat.Shoot);
        MakeButton(canvas.transform, "TRANSFORM", new Vector2(1,0), new Vector2(-250,195), new Vector2(145,75), transformSystem.ToggleTransform);
        MakeButton(canvas.transform, "UPGRADE", new Vector2(1,1), new Vector2(-110,-90), new Vector2(160,60), BuyUpgrade);
    }

    TextMeshProUGUI MakeText(Transform parent, string value, Vector2 anchor, Vector2 offset, int size, TextAlignmentOptions align)
    {
        var go = new GameObject("HUD Text");
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor; rt.anchoredPosition = offset; rt.sizeDelta = new Vector2(600,60);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = value; t.fontSize = size; t.color = Color.white; t.alignment = align;
        return t;
    }

    Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 offset, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label + " Button");
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor; rt.anchoredPosition = offset; rt.sizeDelta = size;
        var image = go.AddComponent<Image>(); image.color = new Color(.02f,.35f,.48f,.82f);
        var button = go.AddComponent<Button>();
        if (action != null) button.onClick.AddListener(action);
        var textGo = new GameObject("Label"); textGo.transform.SetParent(go.transform,false);
        var tr = textGo.AddComponent<RectTransform>(); tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=Vector2.zero; tr.offsetMax=Vector2.zero;
        var tx = textGo.AddComponent<TextMeshProUGUI>(); tx.text=label; tx.fontSize=22; tx.alignment=TextAlignmentOptions.Center; tx.color=Color.white;
        return button;
    }

    void BuyUpgrade()
    {
        if (wallet.Spend(30)) combat.meleeDamage += 10;
        UpdateHud();
    }

    void Update()
    {
        UpdateHud();
        modeLabel.text = transformSystem != null && transformSystem.IsCar ? "VEHICLE MODE" : "ROBOT MODE";
    }

    void UpdateHud()
    {
        if (hud && health && wallet) hud.text = "HP " + health.Current + "   ENERGY " + wallet.Energy;
    }
}
