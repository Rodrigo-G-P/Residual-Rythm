using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;
    [SerializeField] private InputActionAsset playerActions;
    public static PlayerController Instance;

    [Header("Ajustes de Movimiento")]
    [SerializeField] private float velocidad = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private int score;
    private Vector2 direccionMovimiento;
    private SpriteRenderer sprite;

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
    }

    void Start()
    {
    }
    public void OnMove(InputValue value)
    {
        direccionMovimiento = value.Get<Vector2>();
    }
    void FixedUpdate()
    {
        //mover al jugador
        rb.linearVelocity = direccionMovimiento * velocidad;
        //girar el sprite si es necesario
        if (direccionMovimiento.x < 0 && !sprite.flipX)
        {
            sprite.flipX = false; //derecha
        }
        else if (direccionMovimiento.x < 0 && !sprite.flipX)
        {
            sprite.flipX = true; //izquierda
        }
        if (rb.linearVelocity.magnitude < velocidad * 1.1f)
        {
            // mover el jugador
            rb.linearVelocity = direccionMovimiento * velocidad;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerInput.ActivateInput();
        rb.WakeUp();
    }
}