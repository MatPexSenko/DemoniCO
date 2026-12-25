using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class FreeFlyCamera : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 8f;
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;

    private Camera controlledCamera;
    private float yaw;
    private float pitch;
    private bool captured;

    private void OnEnable()
    {
        controlledCamera = GetComponent<Camera>();
        if (controlledCamera.enabled)
            Capture();
    }

    private void Capture()
    {
        yaw = transform.eulerAngles.y;
        pitch = Mathf.DeltaAngle(0f, transform.eulerAngles.x);
        Cursor.lockState = CursorLockMode.Locked;
        captured = true;
    }

    private void OnDisable() => ReleaseCursor();

    private void ReleaseCursor()
    {
        if (captured)
            Cursor.lockState = CursorLockMode.None;
        captured = false;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (!controlledCamera.enabled || !Application.isFocused ||
            (keyboard != null && keyboard.escapeKey.wasPressedThisFrame))
        {
            ReleaseCursor();
            return;
        }

        if (!captured || Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                Capture();
            return;
        }

        if (mouse != null)
        {
            Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, -89f, 89f);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        if (keyboard == null) return;

        float x = keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue();
        float z = keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue();
        Vector3 direction = transform.right * x + transform.forward * z;
        transform.position += direction.normalized * moveSpeed * Time.unscaledDeltaTime;
    }
}

