using UnityEngine;

public class DamageObject : MonoBehaviour
{
    [SerializeField] private float damageAmount = 20f;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(damageAmount);


        }

        if (collision.CompareTag("Boss")){

            BossHealth.Instance.TakeDamage(damageAmount, DeathSource.Environment);

        }
    }


}