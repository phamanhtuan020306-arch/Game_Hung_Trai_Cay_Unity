using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FruitCatcherGame : MonoBehaviour
{
    public static FruitCatcherGame Instance { get; private set; }

    [Header("Gameplay")]
    public int startingLives = 3;
    public float initialSpawnInterval = 1.25f;
    public float minimumSpawnInterval = 0.45f;
    public float initialFallSpeed = 3.2f;
    public float speedIncreasePerPoint = 0.012f;

    private int score;
    private int lives;
    private bool playing;
    private float spawnTimer;
    private float spawnInterval;
    private Camera mainCamera;

    private Text scoreText;
    private Text livesText;
    private Text messageText;
    private Button startButton;
    private Button restartButton;
    private GameObject menuPanel;
    private GameObject gameOverPanel;
    private BasketPlayer basket;
    private Sprite fruitSprite;
    private Sprite bombSprite;
    private Sprite basketSprite;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetupCamera();
        CreateSprites();
        CreateWorld();
        CreateUI();
        ShowStartScreen();
    }

    private void Update()
    {
        if (!playing) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnFallingItem();
            spawnInterval = Mathf.Max(
                minimumSpawnInterval,
                initialSpawnInterval - score * 0.008f
            );
        }
    }

    private void SetupCamera()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            mainCamera = cameraObject.AddComponent<Camera>();
        }

        mainCamera.orthographic = true;
        mainCamera.orthographicSize = 5f;
        mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        mainCamera.backgroundColor = new Color(0.72f, 0.88f, 0.98f);
    }

    private void CreateSprites()
    {
        basketSprite = MakeSprite(new Color(0.55f, 0.28f, 0.10f), 64, 40);
        fruitSprite = MakeSprite(new Color(0.95f, 0.18f, 0.16f), 48, 48);
        bombSprite = MakeSprite(new Color(0.12f, 0.12f, 0.16f), 48, 48);
    }

    private Sprite MakeSprite(Color color, int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[width * height];

        float cx = (width - 1) / 2f;
        float cy = (height - 1) / 2f;
        float rx = width * 0.46f;
        float ry = height * 0.46f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = (x - cx) / rx;
                float dy = (y - cy) / ry;
                bool inside = dx * dx + dy * dy <= 1f;
                pixels[y * width + x] = inside ? color : Color.clear;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 64f);
    }

    private void CreateWorld()
    {
        GameObject basketObject = new GameObject("Basket - Player");
        basketObject.transform.position = new Vector3(0f, -3.75f, 0f);
        basketObject.transform.localScale = new Vector3(1.5f, 0.7f, 1f);

        SpriteRenderer renderer = basketObject.AddComponent<SpriteRenderer>();
        renderer.sprite = basketSprite;
        renderer.sortingOrder = 2;

        BoxCollider2D collider = basketObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;

        basket = basketObject.AddComponent<BasketPlayer>();
        basket.moveSpeed = 8f;
    }

    private void CreateUI()
    {
        GameObject canvasObject = new GameObject("Game Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1280, 720);
        canvasObject.AddComponent<GraphicRaycaster>();

        CreateEventSystem();

        scoreText = CreateText(canvasObject.transform, "Score", "Điểm: 0",
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(25f, -25f), new Vector2(350f, 60f), 30, TextAnchor.MiddleLeft);

        livesText = CreateText(canvasObject.transform, "Lives", "Mạng: 3",
            new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-25f, -25f), new Vector2(250f, 60f), 30, TextAnchor.MiddleRight);

        menuPanel = CreatePanel(canvasObject.transform, "Start Panel");
        CreateText(menuPanel.transform, "Title", "GAME HỨNG TRÁI CÂY",
            new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f),
            Vector2.zero, new Vector2(700f, 100f), 44, TextAnchor.MiddleCenter);
        CreateText(menuPanel.transform, "Instruction", "Dùng phím A/D hoặc ←/→ để di chuyển\nHứng trái cây, tránh bom!",
            new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.48f),
            Vector2.zero, new Vector2(700f, 100f), 25, TextAnchor.MiddleCenter);
        startButton = CreateButton(menuPanel.transform, "Start Button", "BẮT ĐẦU",
            new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f));
        startButton.onClick.AddListener(StartGame);

        gameOverPanel = CreatePanel(canvasObject.transform, "Game Over Panel");
        CreateText(gameOverPanel.transform, "Game Over Title", "GAME OVER",
            new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.65f),
            Vector2.zero, new Vector2(700f, 100f), 48, TextAnchor.MiddleCenter);
        messageText = CreateText(gameOverPanel.transform, "Final Score", "Điểm của bạn: 0",
            new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.48f),
            Vector2.zero, new Vector2(600f, 70f), 30, TextAnchor.MiddleCenter);
        restartButton = CreateButton(gameOverPanel.transform, "Restart Button", "CHƠI LẠI",
            new Vector2(0.5f, 0.30f), new Vector2(0.5f, 0.30f));
        restartButton.onClick.AddListener(StartGame);
    }

    private void CreateEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    private GameObject CreatePanel(Transform parent, string objectName)
    {
        GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.05f, 0.12f, 0.18f, 0.78f);
        return panel;
    }

    private Text CreateText(Transform parent, string objectName, string content,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition,
        Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = textObject.GetComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private Button CreateButton(Transform parent, string objectName, string label,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(260f, 75f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.55f, 0.28f, 1f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;

        CreateText(buttonObject.transform, "Button Label", label,
            Vector2.zero, Vector2.one, Vector2.zero,
            Vector2.zero, 28, TextAnchor.MiddleCenter);

        return button;
    }

    private void ShowStartScreen()
    {
        playing = false;
        menuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        UpdateHUD();
    }

    public void StartGame()
    {
        ClearFallingItems();
        score = 0;
        lives = startingLives;
        spawnTimer = 0f;
        spawnInterval = initialSpawnInterval;
        playing = true;

        menuPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        if (basket != null)
            basket.ResetPosition();

        UpdateHUD();
    }

    private void SpawnFallingItem()
    {
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        float x = Random.Range(-halfWidth + 0.5f, halfWidth - 0.5f);
        Vector3 position = new Vector3(x, mainCamera.orthographicSize + 0.8f, 0f);

        bool isBomb = Random.value < 0.22f;
        GameObject item = new GameObject(isBomb ? "Bomb" : "Fruit");

        item.transform.position = position;
        item.transform.localScale = isBomb ? Vector3.one * 0.65f : Vector3.one * 0.7f;

        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = isBomb ? bombSprite : fruitSprite;
        renderer.sortingOrder = 1;

        CircleCollider2D collider = item.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;

        Rigidbody2D body = item.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;

        FallingItem falling = item.AddComponent<FallingItem>();
        falling.isBomb = isBomb;
        falling.points = Random.Range(10, 31);
        falling.fallSpeed = initialFallSpeed + score * speedIncreasePerPoint;
    }

    public void AddScore(int points)
    {
        if (!playing) return;
        score += points;
        UpdateHUD();
    }

    public void LoseLife()
    {
        if (!playing) return;
        lives--;
        UpdateHUD();

        if (lives <= 0)
            EndGame();
    }

    private void EndGame()
    {
        playing = false;
        ClearFallingItems();
        messageText.text = "Điểm của bạn: " + score;
        gameOverPanel.SetActive(true);
    }

    private void UpdateHUD()
    {
        if (scoreText != null) scoreText.text = "Điểm: " + score;
        if (livesText != null) livesText.text = "Mạng: " + lives;
    }

    private void ClearFallingItems()
    {
        FallingItem[] items = FindObjectsOfType<FallingItem>();
        foreach (FallingItem item in items)
            Destroy(item.gameObject);
    }

    public bool IsPlaying()
    {
        return playing;
    }
}
