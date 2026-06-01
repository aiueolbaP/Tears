using UnityEngine;

public enum EnemyState { Patrolling, Chasing, Attacking }

public class EnemyAI2D : MonoBehaviour
{
    [Header("Movement & Vision")]
    public float speed = 2f;
    public float chaseSpeed = 4f;
    public float visionAngle = 60f;
    public float visionDistance = 5f;
    public Transform[] waypoints;

    [Header("Patrol Settings")]
    public float waitTimeAtWaypoint = 2f; 

    [Header("Attack Settings")]
    public float attackRange = 1.2f; 
    public float attackCooldown = 1.5f; 
    public Transform attackPoint; 
    public LayerMask playerLayer; 

    [Header("Platform Safety")]
    public Transform edgeCheck; 
    public LayerMask groundLayer;

    // Variables Privadas
    private int waypointActual = 0;
    private EnemyState currentState = EnemyState.Patrolling;
    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;

    private float waitTimer;
    private float attackTimer;
    private bool isWaiting = false;
    private bool isAttacking = false;
    private bool facingRight = true;
    private bool deathExecuted = false;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;

    void Start()
    {
       
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        
        if (rb != null) rb.freezeRotation = true;
    }

    void Update()
    {
        if (deathExecuted) return; 

        if (BossHealth.Instance.IsBossDefeated())
        {
            Die();
            return;
        }


        if (attackTimer > 0) attackTimer -= Time.deltaTime;

        switch (currentState)
        {
            case EnemyState.Patrolling:
                Patrol();
                CheckForPlayer();
                break;
            case EnemyState.Chasing:
                Chase();
                break;
            case EnemyState.Attacking:
                break;
        }
    }

    void Die()
    {
        deathExecuted = true;
        this.enabled = false;
        animator.SetTrigger("Death");
        if (audioSource != null && deathSound != null) audioSource.PlayOneShot(deathSound);

        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (TryGetComponent(out Collider2D col))
        {
            col.enabled = false;
        }

        StartCoroutine(FijarCadaverEnElSuelo());
        Destroy(gameObject, 6f);
    }

    
    System.Collections.IEnumerator FijarCadaverEnElSuelo()
    {
        yield return new WaitForSeconds(0.8f);
        animator.enabled = false;

        if (TryGetComponent(out Rigidbody2D rb)) Destroy(rb);
        if (TryGetComponent(out Collider2D col)) Destroy(col);

        transform.position = new Vector3(transform.position.x, transform.position.y - 0.49f, transform.position.z);
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            animator.SetBool("isWalking", false);

            if (waitTimer <= 0)
            {
                isWaiting = false;
 
                waypointActual = (waypointActual + 1) % waypoints.Length;
            }
            return;
        }

        Transform target = waypoints[waypointActual];
        FlipTowards(target.position.x);


        animator.SetBool("isWalking", true);
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(target.position.x, transform.position.y), speed * Time.deltaTime);


        if (Mathf.Abs(transform.position.x - target.position.x) < 0.2f)
        {
            isWaiting = true;
            waitTimer = waitTimeAtWaypoint;
        }
    }

    void Chase()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);


        if (distanceToPlayer <= attackRange)
        {
            TryAttack();
            return;
        }


        if (IsNearEdge())
        {
            animator.SetBool("isWalking", false);
     
            FlipTowards(player.position.x);

            if (distanceToPlayer > visionDistance) currentState = EnemyState.Patrolling;
            return;
        }


        FlipTowards(player.position.x);
        animator.SetBool("isWalking", true);

     
        float targetX = Vector2.MoveTowards(transform.position, new Vector2(player.position.x, transform.position.y), chaseSpeed * Time.deltaTime).x;
        transform.position = new Vector2(targetX, transform.position.y);


        if (distanceToPlayer > visionDistance)
        {
            currentState = EnemyState.Patrolling;
        }
    }

    void TryAttack()
    {
        animator.SetBool("isWalking", false);

        if (attackTimer <= 0 && !isAttacking)
        {
            isAttacking = true;
            currentState = EnemyState.Attacking;
            animator.SetTrigger("Attack");
            attackTimer = attackCooldown;
        }
    }

    
    public void HitDetectionEnemy()
    {
        Vector2 checkPosition = attackPoint != null ? (Vector2)attackPoint.position : (Vector2)transform.position;
        Collider2D hitPlayer = Physics2D.OverlapCircle(checkPosition, attackRange, playerLayer);

        if (hitPlayer != null)
        {
            
            GameManager.Instance.TakeDamage(20);
           
        }
    }

    
    public void EndAttackEnemy()
    {
        isAttacking = false;
        currentState = EnemyState.Chasing; // Regresa a perseguir o patrullar
    }

    void CheckForPlayer()
    {
        if (player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, player.position);
      

        if (distance < visionDistance)
        {
  
            Vector2 forwardDirection = facingRight ? Vector2.right : Vector2.left;

          
            float angle = Vector2.Angle(forwardDirection, direction);

            if (angle < visionAngle / 2f)
            {

                int enemyLayerMask = LayerMask.GetMask("Enemy");
                int layerMaskToHit = ~enemyLayerMask;

                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, visionDistance, layerMaskToHit);
                if (hit.collider != null)
                {
                    Debug.DrawLine(transform.position, hit.point, Color.red);
                    if (hit.collider.CompareTag("Player"))
                    {
                        currentState = EnemyState.Chasing;
                    }
                }
                else
                {
                    Debug.DrawRay(transform.position, direction * visionDistance, Color.green);
                }
            }
        }
    }

    private bool IsNearEdge()
    {
        if (edgeCheck == null) return false;

   
        RaycastHit2D hit = Physics2D.Raycast(edgeCheck.position, Vector2.down, 0.5f, groundLayer);
        return hit.collider == null; 
    }

    void FlipTowards(float targetX)
    {
        if (targetX > transform.position.x && !facingRight)
        {
            Flip();
        }
        else if (targetX < transform.position.x && facingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

  

    void OnDrawGizmos()
    {
   
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionDistance);

        Vector3 forward = facingRight ? transform.right : -transform.right;
        Vector3 leftBoundary = Quaternion.AngleAxis(-visionAngle / 2, Vector3.forward) * forward;
        Vector3 rightBoundary = Quaternion.AngleAxis(visionAngle / 2, Vector3.forward) * forward;

        Gizmos.DrawRay(transform.position, leftBoundary * visionDistance);
        Gizmos.DrawRay(transform.position, rightBoundary * visionDistance);

  
        Gizmos.color = Color.red;
        Vector3 checkPos = attackPoint != null ? attackPoint.position : transform.position;
        Gizmos.DrawWireSphere(checkPos, attackRange);

      
        if (edgeCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(edgeCheck.position, Vector2.down * 0.5f);
        }
    }
}