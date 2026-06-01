using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{


    [SerializeField]
    float moveSpeed = 5f;

    [SerializeField]
    InputActionReference move;


    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private Animator animator;
    private bool isAttacking;
    [SerializeField] float jumpingPower;

    [Header("Grounding")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheck;


    [Header("Attack Settings")]
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRange = 0.5f;
    [SerializeField] float attackDamage = 15f;
    [SerializeField] LayerMask destructibleLayer;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip attackSFX;

    [Header("VFX Settings")]
    [SerializeField] private GameObject impactVFXPrefab;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region Attacks
    public void OnAttack(InputAction.CallbackContext context)
    {

        if (context.performed)
        {
          
            animator.SetTrigger("Attack");

           
            if (audioSource != null && attackSFX != null)
            {
                audioSource.PlayOneShot(attackSFX);
 
            }
            else
            {
                Debug.LogWarning("Ojo: AudioSource o AudioClip nulos en el script.");
            }

            // Frenado del personaje
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.3f, rb.linearVelocity.y);
            animator.SetBool("isMoving", false);
        }
    }


    public void HitDetection()
    {
      
        Collider2D[] objectsToHit = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, destructibleLayer);
        foreach (Collider2D col in objectsToHit)
        {
            if (col.TryGetComponent(out DestructibleBox box))
            {
                box.takeDamage();
            }
        }

     
        Collider2D enemyHit = Physics2D.OverlapCircle(attackPoint.position, attackRange, LayerMask.GetMask("Enemy"));
        if (enemyHit != null)
        {
            float finalDamage = GameManager.Instance.GetCurrentAttackDamage(attackDamage);
            BossHealth.Instance.TakeDamage(finalDamage, DeathSource.PlayerAttack);
            Debug.Log($"Damage dealt: {finalDamage}");
            if (impactVFXPrefab != null)
            {
                
                Vector3 impactPosition = enemyHit.bounds.ClosestPoint(attackPoint.position);

           
                Instantiate(impactVFXPrefab, impactPosition, Quaternion.identity);
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
    }
    #endregion

    public void OnMove(InputAction.CallbackContext context)
    {
        moveDirection = context.ReadValue<Vector2>(); //lee el valor del input cada vez que se llama a la funcion OnMove
    }

    #region Jump_Mechanics
    private bool isGrounded()
    {
        animator.SetBool("isFalling", false);
        return Physics2D.OverlapCapsule(groundCheck.position, new Vector2(0.22f, 0.03f), CapsuleDirection2D.Horizontal, 0, groundLayer) != null;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(context.started && isGrounded())
        {
            animator.SetTrigger("Jump");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            animator.SetBool("isFalling", true);
        }
    }
    #endregion

    private void FixedUpdate()
    {
        if (!isAttacking)
        {
            rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rb.linearVelocity.y);

            if(!isGrounded())
            {
                animator.SetBool("isFalling", true);
            }
            else
            {
                animator.SetBool("isMoving", moveDirection.magnitude > 0);
            }

            

            // Voltea el personaje
            if (moveDirection.x != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(moveDirection.x), 1, 1);
            }
        }
        

    }


}
