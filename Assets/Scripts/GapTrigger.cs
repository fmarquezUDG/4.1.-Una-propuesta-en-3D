using UnityEngine;

public class GapTrigger : MonoBehaviour
{
    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Ball")) return;
        triggered = true;
        GameManager.Instance.OnPassedPlatform();
    }
}