using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float gravity = -15f;
    [SerializeField] private float smoothTime = 0.1f; // inercia del movimiento

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Head Bob")]
    [SerializeField] private float bobFrequency = 2.2f;      // que tan rapido bobea
    [SerializeField] private float bobAmplitudeY = 0.06f;    // cuanto sube/baja
    [SerializeField] private float bobAmplitudeX = 0.03f;    // cuanto se mueve lado a lado
    [SerializeField] private float bobSprintMultiplier = 1.5f; // mas rapido al correr
    [SerializeField] private float bobSmoothing = 10f;       // suavidad del bob

    // Privados - movimiento
    private CharacterController _cc;
    private PlayerInputActions _input;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool _isSprinting;
    private float _verticalVelocity;
    private float _cameraPitch;

    // Privados - inercia
    private Vector3 _currentVelocity;
    private Vector3 _smoothVelocity;

    // Privados - head bob
    private float _bobTimer;
    private Vector3 _bobOffset;
    private Vector3 _cameraInitialLocalPos;

    private void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _input = new PlayerInputActions();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            // Desactivar camara y audio listener en jugadores ajenos
            if (cameraHolder != null)
            {
                var cam = cameraHolder.GetComponentInChildren<Camera>();
                if (cam != null) cam.gameObject.SetActive(false);
                
                var audio = cameraHolder.GetComponentInChildren<AudioListener>();
                if (audio != null) audio.gameObject.SetActive(false);
            }
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _input.Player.Enable();

        _input.Player.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _input.Player.Move.canceled += ctx => _moveInput = Vector2.zero;

        _input.Player.Look.performed += ctx => _lookInput = ctx.ReadValue<Vector2>();
        _input.Player.Look.canceled += ctx => _lookInput = Vector2.zero;

        _input.Player.Sprint.performed += ctx => _isSprinting = true;
        _input.Player.Sprint.canceled += ctx => _isSprinting = false;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        _input.Player.Disable();
    }

    private void Start()
    {
        if (cameraHolder != null)
            _cameraInitialLocalPos = cameraHolder.localPosition;
    }

    private void Update()
    {
        if (!IsOwner) return;

        HandleMovement();
        HandleLook();
        HandleHeadBob();
    }

    private void HandleMovement()
    {
        float speed = (_isSprinting ? sprintSpeed : walkSpeed) * _speedMultiplier;

        // Direccion deseada
        Vector3 targetMove = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        targetMove *= speed;

        // Suavizar el movimiento con inercia (aceleracion/desaceleracion)
        _currentVelocity = Vector3.SmoothDamp(_currentVelocity, targetMove, ref _smoothVelocity, smoothTime);

        // Gravedad
        if (_cc.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;

        _verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = _currentVelocity;
        finalMove.y = _verticalVelocity;

        _cc.Move(finalMove * Time.deltaTime);
    }

    private void HandleLook()
    {
        // Rotar cuerpo horizontalmente
        transform.Rotate(Vector3.up * _lookInput.x * mouseSensitivity);

        // Rotar camara verticalmente con limite
        _cameraPitch -= _lookInput.y * mouseSensitivity;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -maxLookAngle, maxLookAngle);

        if (cameraHolder != null)
            cameraHolder.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
    }

    private void HandleHeadBob()
    {
        if (cameraHolder == null) return;

        bool isMoving = _moveInput.magnitude > 0.1f && _cc.isGrounded;

        if (isMoving)
        {
            // Avanzar el timer mas rapido al correr
            float frequency = bobFrequency * (_isSprinting ? bobSprintMultiplier : 1f);
            _bobTimer += Time.deltaTime * frequency;

            // Calcular offset senoidal (simula el paso humano)
            float bobY = Mathf.Sin(_bobTimer) * bobAmplitudeY;
            float bobX = Mathf.Cos(_bobTimer * 0.5f) * bobAmplitudeX; // la mitad de frecuencia en X

            _bobOffset = new Vector3(bobX, bobY, 0f);
        }
        else
        {
            // Volver suavemente a posicion neutral al detenerse
            _bobTimer = 0f;
            _bobOffset = Vector3.Lerp(_bobOffset, Vector3.zero, Time.deltaTime * bobSmoothing);
        }

        // Aplicar el offset a la posicion local del cameraHolder
        cameraHolder.localPosition = Vector3.Lerp(
            cameraHolder.localPosition,
            _cameraInitialLocalPos + _bobOffset,
            Time.deltaTime * bobSmoothing
        );
    }
    private float _speedMultiplier = 1f;

    public void SetSpeedMultiplier(float multiplier)
    {
        _speedMultiplier = Mathf.Clamp(multiplier, 0.2f, 1f);
    }
}