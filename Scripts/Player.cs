using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float acceleration = 10f;
    public float deceleration = 10f;

    [Header("Ground Detection")]
    public LayerMask groundLayerMask = 1;

    [Header("Combat")]
    public float attackRange = 2f;
    public int attack1Damage = 10;
    public int attack2Damage = 15;
    public int attack3Damage = 20;
    public float attackCooldown = 0.5f;
    public LayerMask monkLayer;

    [Header("References")]
    public Animator animator;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    private float horizontalInput;
    private bool isGrounded;
    private bool isMoving;
    private bool isAttacking;
    private float lastAttackTime;
    private int clickCount = 0;
    private float clickTimer = 0f;
    private float clickWindow = 0.5f;
    private int currentAttackDamage;

    private const int IDLE_STATE = 0;
    private const int WALK_STATE = 1;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        HandleInput();
        CheckGrounded();
        HandleMovement();
        HandleSpriteFlipping();
        HandleAttacks();
        UpdateAnimation();
    }

    void HandleInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
    }

    void CheckGrounded()
    {
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider != null)
        {
            ContactFilter2D contactFilter = new ContactFilter2D();
            contactFilter.SetLayerMask(groundLayerMask);
            contactFilter.useTriggers = false;

            Collider2D[] results = new Collider2D[10];
            int count = playerCollider.Overlap(contactFilter, results);

            isGrounded = count > 0;
        }
        else
        {
            isGrounded = false;
        }
    }

    void HandleMovement()
    {
        if (isAttacking) return; // Don't move while attacking

        float targetVelocity = horizontalInput * moveSpeed;
        float currentVelocity = rb.linearVelocity.x;
        float velocityDifference = targetVelocity - currentVelocity;

        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            float force = velocityDifference * acceleration;
            rb.AddForce(Vector2.right * force);
            isMoving = true;
        }
        else
        {
            float force = -currentVelocity * deceleration;
            rb.AddForce(Vector2.right * force);
            isMoving = false;
        }

        if (Mathf.Abs(rb.linearVelocity.x) > moveSpeed)
        {
            rb.linearVelocity = new Vector2(Mathf.Sign(rb.linearVelocity.x) * moveSpeed, rb.linearVelocity.y);
        }
    }

    void HandleSpriteFlipping()
    {
        if (spriteRenderer == null) return;

        if (horizontalInput > 0.1f)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
    }

    void HandleAttacks()
    {
        if (Time.time - lastAttackTime < attackCooldown || isAttacking)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (clickCount == 0)
            {
                PerformAttack(1, attack1Damage);
                clickCount = 1;
                clickTimer = 0f;
            }
            else if (clickCount == 1 && clickTimer <= clickWindow)
            {
                PerformAttack(2, attack2Damage);
                clickCount = 0;
                clickTimer = 0f;
            }
        }

        if (clickCount > 0)
        {
            clickTimer += Time.deltaTime;
            if (clickTimer > clickWindow)
            {
                clickCount = 0;
                clickTimer = 0f;
            }
        }
    }

    void PerformAttack(int attackType, int damage)
    {
        if (animator == null) return;

        switch (attackType)
        {
            case 1:
                animator.SetTrigger("Attack1");
                break;
            case 2:
                animator.SetTrigger("Attack2");
                break;
            case 3:
                animator.SetTrigger("Attack3");
                break;
        }

        isAttacking = true;
        lastAttackTime = Time.time;
        currentAttackDamage = damage;

        Invoke(nameof(DealDamageToMonk), 0.2f);
        Invoke(nameof(ResetAttackState), 0.3f);
    }

    void DealDamageToMonk()
    {
        Vector2 attackDirection = spriteRenderer.flipX ? Vector2.left : Vector2.right;

        Collider2D[] monks = Physics2D.OverlapCircleAll(transform.position, attackRange, monkLayer);

        foreach (Collider2D monk in monks)
        {
            Vector2 directionToMonk = (monk.transform.position - transform.position).normalized;
            float dotProduct = Vector2.Dot(attackDirection, directionToMonk);

            if (dotProduct > 0)
            {
                Monk monkComponent = monk.GetComponent<Monk>();
                if (monkComponent != null)
                {
                    monkComponent.TakeDamage(currentAttackDamage);
                }
            }
        }
    }

    void ResetAttackState()
    {
        isAttacking = false;
    }

    void UpdateAnimation()
    {
        if (animator == null) return;

        animator.SetBool("Grounded", isGrounded);

        if (isAttacking)
        {
            return;
        }

        if (isMoving)
        {
            animator.SetInteger("AnimState", WALK_STATE);
        }
        else
        {
            animator.SetInteger("AnimState", IDLE_STATE);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Trigger hurt animation
        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
