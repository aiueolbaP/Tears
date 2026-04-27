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
    [SerializeField] LayerMask destructibleLayer;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(isGrounded());
    }

    #region Attacks
    public void OnAttack(InputAction.CallbackContext context)
    {
   
        if (context.started && !isAttacking)
        {
            animator.SetTrigger("Attack");
            isAttacking = true;

            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.3f, rb.linearVelocity.y); //Quita velocidad y frena al prota
            animator.SetBool("isMoving", false); 
        }
    }
    

    public void HitDetection()
    {
        // Detecta objetos dentro del rango de ataque usando OverlapCircleAll
        Collider2D[] objectsToHit = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, destructibleLayer);

        
        foreach(Collider2D col in objectsToHit)
        {
            // Si el objeto tiene un componente DestructibleBox, llama a su método takeDamage
            if (col.TryGetComponent(out DestructibleBox box))
            {
                box.takeDamage();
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
