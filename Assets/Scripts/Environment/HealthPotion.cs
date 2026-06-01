using UnityEngine;

public class HealthPotion : MonoBehaviour
{


    [SerializeField] private float healAmount = 30f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip healSFX;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.Heal(healAmount);

     
            if (healSFX != null)
            {
                AudioSource.PlayClipAtPoint(healSFX, transform.position);
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    if (player.TryGetComponent(out Animator playerAnim))
                    {
                        playerAnim.SetTrigger("Heal");
                    }
                }
            }

            Destroy(gameObject);
        }
    }
}
