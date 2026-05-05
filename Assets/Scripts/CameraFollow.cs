using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = new Vector3(0, target.position.y + 4f, -6f);
        transform.rotation = Quaternion.Euler(15, 0, 0);
    }
}