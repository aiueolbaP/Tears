using UnityEngine;

public class HealthPotion : MonoBehaviour
{


    [SerializeField] private float healAmount = 30f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
