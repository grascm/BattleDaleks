using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount;
    void OnTriggerEnter2D(Collider2D other)
    {
        var aliveObject = other.GetComponentInParent<AliveObject>();
        if (aliveObject == null)
            return;

        aliveObject.Heal(healAmount);
        Destroy(gameObject);
    }
}
