using UnityEngine;

public class AbyssTeleport : MonoBehaviour
{
    [Header("Điểm đến tại đấu trường Boss")]
    public Transform bossArenaPoint; 
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TeleportWithFade(bossArenaPoint);
            }
            
            Invoke(nameof(ResetTrigger), 3f);
        }
    }

    private void ResetTrigger() => hasTriggered = false;
}