using UnityEngine;

public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //GameManager.Instance.PlayerDied();
            GameManager.Instance.TakeDamage();
        }
    }
}
