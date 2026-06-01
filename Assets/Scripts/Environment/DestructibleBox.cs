using NUnit.Framework;
using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private BoxCollider2D col;

    [SerializeField] private GameObject potionPrefab;
    [UnityEngine.Range(0, 100)]
    [SerializeField] private float spawnChance = 40f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
    }

    //Se llama al recibir daño, destruye la caja con una animacion y luego destruye el objeto
    public void takeDamage()
    {
        animator.SetTrigger("Destroy");
        col.enabled = false;
        rb.simulated = false;

        TrySpawnPotion();

        Destroy(gameObject, 0.5f);
    }

    public void TrySpawnPotion()
    {
        float chance = Random.Range(0, 100);
        if(chance <= spawnChance)
        {
            Instantiate(potionPrefab, transform.position, Quaternion.identity);
        }
    }
}
