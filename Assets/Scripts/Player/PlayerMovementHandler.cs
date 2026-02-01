using UnityEngine;

public class PlayerMovementHandler : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 5.0f;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float verticalLookLimit = 80f;
    [SerializeField] private InputReader _inputReader;

    private Vector3 _moveDirection;
    private Vector2 _lookDirection;
    [SerializeField] private CharacterController characterController;
    private float xRotation = 0f;

    void Start()
    {
       _inputReader.MoveEvent += OnMove;
       _inputReader.LookEvent += OnLook;
    }

    private void OnLook(Vector2 obj)
    {
        HandleLook(obj);
        _lookDirection = obj;
    }

    private void OnMove(Vector3 obj)
    {
        _moveDirection = obj;
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        Vector3 moveDirection = (forward * _moveDirection.z + right * _moveDirection.x);
        
        moveDirection.y = _moveDirection.y;
        
        characterController.Move(moveDirection * playerSpeed * Time.deltaTime);
    }
    
    private void HandleLook(Vector2 lookInput)
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

       
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLookLimit, verticalLookLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        
        transform.Rotate(Vector3.up * mouseX);
    }

    
}