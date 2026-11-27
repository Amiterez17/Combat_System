using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator;
    public Health health;
    public GameManager gameManager;

    // Animator parameter names
    public string walkParameter = "IsWalking";
    public string punchParameter = "Punch";
    public string punchStateName = "Punch";
    public string hurtParameter = "Hurt";
    public string hurtStateName = "Hurt";

    // Punch helpers
    public bool faceEnemyWhenPunching = true;
    public string enemyTag = "Enemy";

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (health == null) health = GetComponent<Health>();
        if (animator == null) animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (health == null || health.IsDead())
        {
            moveDirection = Vector2.zero;
            return;
        }

        // While the hurt animation plays the player can't punch or walk (it's reacting to the hit)
        bool isHurt = IsInAnimatorState(hurtStateName);

        // Attack first, so a punch that starts this frame also locks movement this frame
        bool punchStarted = !isHurt && HandleAttackInput();
        bool isBusy = isHurt || punchStarted || IsPunching();
        HandleMovementInput(isBusy);
    }

    private bool IsPunching()
    {
        return IsInAnimatorState(punchStateName);
    }

    private bool IsInAnimatorState(string stateName)
    {
        if (animator == null) return false;
        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }

    // Physics movement is done in FixedUpdate with MovePosition
    private void FixedUpdate()
    {
        if (rb == null) return;

        rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    private void HandleMovementInput(bool isBusy)
    {
        Keyboard keyboard = Keyboard.current;

        // While punching (or hurt) the player stands still and keeps facing the same way,
        // so the arrow keys can't turn a swing away from the enemy
        if (keyboard == null || isBusy)
        {
            moveDirection = Vector2.zero;
            if (animator != null) animator.SetBool(walkParameter, false);
            return;
        }

        // Arrow keys input (new Input System, as shown in class)
        float h = keyboard.rightArrowKey.value - keyboard.leftArrowKey.value;
        float v = keyboard.upArrowKey.value - keyboard.downArrowKey.value;
        moveDirection = new Vector2(h, v).normalized;

        if (h != 0) FaceDirection(h);

        if (animator != null)
        {
            animator.SetBool(walkParameter, moveDirection.magnitude > 0);
        }
    }

    // Returns true if a punch started this frame
    private bool HandleAttackInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || animator == null) return false;

        // Left mouse click = punch (ignored while a punch is already playing, so every swing finishes and can hit)
        if (mouse.leftButton.wasPressedThisFrame && !IsPunching())
        {
            if (faceEnemyWhenPunching) FaceEnemy();
            animator.SetTrigger(punchParameter);
            return true;
        }
        return false;
    }

    // Turn toward the enemy so the punch swings at it, even if it is behind the player.
    // Searched only when the player clicks (not every frame).
    private void FaceEnemy()
    {
        GameObject enemy = GameObject.FindGameObjectWithTag(enemyTag);
        if (enemy == null) return;

        float deltaX = enemy.transform.position.x - transform.position.x;
        if (deltaX != 0) FaceDirection(deltaX);
    }

    // Flip by sign only, keeping the scale set in the Inspector (positive = face right)
    private void FaceDirection(float directionX)
    {
        Vector3 scale = transform.localScale;
        float sign = directionX > 0 ? 1f : -1f;
        transform.localScale = new Vector3(Mathf.Abs(scale.x) * sign, scale.y, scale.z);
    }

    public bool IsDead()
    {
        return health == null || health.IsDead();
    }

    public void TakeHit(int damage)
    {
        if (health == null || health.IsDead()) return;

        health.TakeDamage(damage);

        // Show the hit (flash + flinch). Optional - the assignment doesn't require a player hurt animation.
        if (animator != null)
        {
            animator.SetTrigger(hurtParameter);
        }

        if (health.IsDead() && gameManager != null)
        {
            gameManager.OnPlayerDied();
        }
    }
}
