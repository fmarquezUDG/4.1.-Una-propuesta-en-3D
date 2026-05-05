using UnityEngine;
using UnityEngine.InputSystem;

public class HelixRotator : MonoBehaviour
{
    public float rotationSpeed = 0.1f;
    private bool isDragging;
    private float lastMouseX;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = true;
            lastMouseX = mouse.position.x.ReadValue();
        }

        if (mouse.leftButton.wasReleasedThisFrame)
            isDragging = false;

        if (isDragging)
        {
            float currentX = mouse.position.x.ReadValue();
            float delta = currentX - lastMouseX;
            lastMouseX = currentX;
            transform.Rotate(0, -delta * rotationSpeed, 0);
        }
    }
}