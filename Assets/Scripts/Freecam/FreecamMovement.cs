using UnityEngine;
using UnityEngine.InputSystem;

public class FreecamMovement : MonoBehaviour
{
    public Transform cameraT;
    public float speed = 1.0f;
    private bool shifted = false;
    [SerializeField] private float speedStep = 2f;
    [SerializeField] private float minSpeed = 1f;
    [SerializeField] private float maxSpeed = 30f;
    private Vector3 currentVelocity;
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float deceleration = 12f;
    [Header("PovMovement")]
    private float xRot;
    private float yRot;
    private float smoothMouseX;
    private float smoothMouseY;
    private bool isVectorAccurate = false;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float mouseSmooth = 10f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Update()
    {
        FreeMovement();
        PovMovement();

        Mouse mouse = Mouse.current;
        float scroll = mouse != null ? mouse.scroll.ReadValue().y / 120f : 0f;
        if (scroll != 0f)
        {
            speed = Mathf.Clamp(speed + scroll * speedStep, minSpeed, maxSpeed);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.vKey.wasPressedThisFrame)
        {
            isVectorAccurate = !isVectorAccurate;
        }
        if (keyboard != null && keyboard.shiftKey.wasPressedThisFrame && !shifted)
        {
            shifted = true;
            speed *= 10;
        }
        if (keyboard != null && keyboard.shiftKey.wasReleasedThisFrame && shifted)
        {
            shifted = false;
            speed /= 10;
        }
    }

    private void PovMovement()
    {
        Mouse mouse = Mouse.current;
        Vector2 mouseDelta = mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        smoothMouseX = Mathf.Lerp(smoothMouseX, mouseX, mouseSmooth * Time.deltaTime);
        smoothMouseY = Mathf.Lerp(smoothMouseY, mouseY, mouseSmooth * Time.deltaTime);

        yRot += smoothMouseX;
        xRot -= smoothMouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRot, yRot, 0f);
    }

    private void FreeMovement()
    {
        Keyboard keyboard = Keyboard.current;
        float moveX = keyboard == null ? 0f :
            (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f) -
            (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float moveZ = keyboard == null ? 0f :
            (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f) -
            (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        float moveY = 0f;
        if (keyboard != null && keyboard.eKey.isPressed)
            moveY = 1f;
        else if (keyboard != null && keyboard.qKey.isPressed)
            moveY = -1f;

        Vector3 forward = isVectorAccurate ? Vector3.forward : cameraT.forward;
        forward.y = 0;
        forward.Normalize();
        
        Vector3 right = isVectorAccurate ? Vector3.right : cameraT.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDirection = forward * moveZ + right * moveX + Vector3.up * moveY;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);
        Vector3 targetVelocity = moveDirection * speed;

        float smoothSpeed = moveDirection.sqrMagnitude > 0.01f ? acceleration : deceleration;
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, smoothSpeed * Time.deltaTime);
        transform.Translate(currentVelocity * Time.deltaTime, Space.World);
    }
}
