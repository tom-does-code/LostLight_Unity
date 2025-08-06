using UnityEngine;
using UnityEngine.InputSystem;

public class CharMovement : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float jumpHeight = 3f;

    private Transform _playerTransform;
    private Rigidbody2D _rb;

    private float _horizontalMovement;

    private InputSystem_Actions _controls;

    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    
    private bool _isGrounded;
    

    
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>(); 
    }

    private void Awake()
    {
        _controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _controls.Enable();
        _controls.Player.Move.performed += Move;
        _controls.Player.Move.canceled += Move;
        _controls.Player.Jump.performed += Jump;
    }

    private void OnDisable()
    {
        _controls.Disable();
    }

    private void Update()
    {
        _rb.linearVelocity = new Vector2(_horizontalMovement * moveSpeed, _rb.linearVelocity.y);
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundDistance, groundMask);
    }

    private void Move(InputAction.CallbackContext context)
    {
        _horizontalMovement = context.ReadValue<Vector2>().x;
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && _isGrounded && _rb.linearVelocity.y < 0f)
        {
            _rb.AddForce(new Vector2(0f, jumpHeight), ForceMode2D.Impulse);
        }
    }
} 