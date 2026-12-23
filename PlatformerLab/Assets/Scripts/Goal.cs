using UnityEngine;

public class Goal : MonoBehaviour
{
    [Header("Level end")]
    [Tooltip("World2: finishing the level. World1: the pole only signals the goal, the door moves on.")]
    [SerializeField] private bool completesLevel = false;
    [SerializeField] private AudioClip reachClip;

    private bool reached;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player")) return;
        reached = true;

        if (reachClip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(reachClip);
        }

        if (completesLevel)
        {
            GameManager.Instance.LevelComplete();
        }
    }
}
