using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public partial class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;
    [SerializeField] private InputActionAsset playerActions;
    public static PlayerController Instance;

    [Header("Ajustes de Movimiento")]
    [SerializeField] private float velocidad = 5f;

    [Header("Ajustes de Juego")]
    [SerializeField] private float rangoAtaque = 90f;
    [SerializeField] private LayerMask enemigoLayer;
    [SerializeField] private float tiempoRestante = 30f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    private float score;
    private bool juegoTerminado = false;

    [Header("UI Toolkit")]
    [SerializeField] private UIDocument uIDocument;
    private Label scoreLabel; // Asegurada la declaración aquí para evitar el error CS0103
    private Label timerLabel;

    // Contenedores del Game Over
    private VisualElement gameOverPanel;
    private Label finalScoreLabel;
    private Button replayButton;
    private Button menuButton;

    private Vector2 direccionMovimiento;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        playerInput = GetComponent<PlayerInput>();
        playerInput.actions = playerActions;
        playerInput.defaultActionMap = "PlayerActionMap";
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        ConfigurarUI();
    }

    void ConfigurarUI()
    {
        var root = uIDocument.rootVisualElement;

        // UI de juego normal 
        scoreLabel = root.Q<Label>("ScoreLabel");
        timerLabel = root.Q<Label>("timerLabel");

        // UI de Game Over 
        gameOverPanel = root.Q<VisualElement>("GameOverPanel");
        finalScoreLabel = root.Q<Label>("FinalScoreLabel");
        replayButton = root.Q<Button>("ReplayButton");
        menuButton = root.Q<Button>("MenuButton");

        // Vincular los métodos a tus botones
        if (replayButton != null) replayButton.clicked += () => ReplayGame();
        if (menuButton != null) menuButton.clicked += () => GoToMainMenu();

        // Forzar por código que empiece oculto
        if (gameOverPanel != null)
            gameOverPanel.style.display = DisplayStyle.None;
    }

    void Start()
    {
        score = 0;
        DisplayScore();
    }

    void Update()
    {
        if (juegoTerminado) return;

        ControlarTiempo();
        ActualizarAnimacionesYGiro();
        DisplayScore();
    }

    void ControlarTiempo()
    {
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante < 0) tiempoRestante = 0;

            if (timerLabel != null)
            {
                timerLabel.text = "Time: " + Mathf.CeilToInt(tiempoRestante);
            }
        }
        else
        {
            FinDePartida();
        }
    }

    void ActualizarAnimacionesYGiro()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(direccionMovimiento.x * velocidad));
        }

        if (direccionMovimiento.x > 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (direccionMovimiento.x < 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }

    private void IntentarDerrotarEnemigo(int tipoPulsado)
    {
        if (juegoTerminado) return;

        Collider2D[] enemigosCercanos = Physics2D.OverlapCircleAll(transform.position, rangoAtaque, enemigoLayer);

        foreach (Collider2D col in enemigosCercanos)
        {
            BotController enemigo = col.GetComponent<BotController>();
            if (enemigo != null && enemigo.ObtenerTipo() == tipoPulsado)
            {
                score += 100;
                Destroy(enemigo.gameObject);
                return;
            }
        }
        score -= 50;
    }

    void DisplayScore()
    {
        if (scoreLabel != null)
        {
            scoreLabel.text = "Score: " + Mathf.FloorToInt(score);
        }
    }

    void FinDePartida()
    {
        juegoTerminado = true;
        tiempoRestante = 0;

        rb.linearVelocity = Vector2.zero;
        playerInput.DeactivateInput();

        // Congelar juego 
        Time.timeScale = 0f;

        // Mostrar puntuación y hacer visible el panel
        if (finalScoreLabel != null)
        {
            finalScoreLabel.text = "Score: " + Mathf.FloorToInt(score);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.style.display = DisplayStyle.Flex;
        }

        // CORREGIDO EL ERROR CS0104: Forzamos el uso del Cursor global de UnityEngine
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void OnMove(InputValue value)
    {
        if (!juegoTerminado)
        {
            direccionMovimiento = value.Get<Vector2>();
        }
    }

    void FixedUpdate()
    {
        if (juegoTerminado) return;
        rb.linearVelocity = direccionMovimiento * velocidad;
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerInput.ActivateInput();
        rb.WakeUp();
    }

    public void OnAccionEnemigo0(InputValue value) { if (value.isPressed) IntentarDerrotarEnemigo(0); }
    public void OnAccionEnemigo1(InputValue value) { if (value.isPressed) IntentarDerrotarEnemigo(1); }
    public void OnAccionEnemigo2(InputValue value) { if (value.isPressed) IntentarDerrotarEnemigo(2); }
    public void OnAccionEnemigo3(InputValue value) { if (value.isPressed) IntentarDerrotarEnemigo(3); }
}