using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Stats
    public float moveSpeed = 3f;
    public int attackDamage = 30;
    public float timeBetweenAttacks = 2f;
    public bool facesRightByDefault = false;

    // Point in the punch animation (0 - 1) where the damage is dealt
    public float punchHitPoint = 0.5f;

    // Where the enemy walks to: this far to the left / right of the player, on the same height
    public float standDistance = 1f;

    // Closer than this to its spot = arrived, stop moving
    public float arriveDistance = 0.01f;

    // Don't flip when the player is almost exactly above / below (prevents flickering)
    public float flipDeadZone = 0.05f;

    // Animation state names
    public string idleAnimName = "Enemy_Idle";
    public string punchAnimName = "Enemy_Punch";
    public string hurtAnimName = "Enemy_Hurt";
    public string dieAnimName = "Enemy_Die";

    // Bonus - after dying, blink and disappear.
    // Turn off to see the base requirement: the dead enemy stays on the ground.
    public bool blinkAndDisappearAfterDeath = true;
    public float blinkDuration = 1f;
    public int blinkCount = 5;

    // References
    public Animator animator;
    public Health health;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;

    private Transform playerTransform;
    private PlayerController playerController;
    private GameManager gameManager;

    private bool isPlayerInRange = false;
    private bool isHurt = false;
    private bool isAttacking = false;
    private bool shouldChase = false;
    private float lastAttackEndTime = -100f; // "long ago", so the first attack doesn't wait
    private Coroutine attackCoroutine;

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (health == null) health = GetComponent<Health>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // Keep values in a valid range
        punchHitPoint = Mathf.Clamp01(punchHitPoint);
        if (blinkCount < 1) blinkCount = 1;
    }

    public void Initialize(PlayerController player, GameManager manager)
    {
        playerController = player;
        if (player != null) playerTransform = player.transform;
        gameManager = manager;
    }

    private void Update()
    {
        shouldChase = false;
        if (health == null || health.IsDead()) return;
        if (playerTransform == null) return;

        if (isHurt)
        {
            if (IsAnimationFinished(hurtAnimName))
            {
                isHurt = false;
                PlayAnimation(idleAnimName);
                // The attack timer was reset by the hit: wait the full time again before punching
                if (isPlayerInRange) StartAttackRoutine(true);
            }
            return;
        }

        // Always look at the player, also while attacking
        FacePlayer();

        if (!isPlayerInRange && !isAttacking)
        {
            shouldChase = true;
            PlayAnimation(idleAnimName);
        }
    }

    // Movement is done in FixedUpdate with MovePosition so physics and the script don't fight each other
    private void FixedUpdate()
    {
        if (!shouldChase || playerTransform == null || rb == null) return;

        // Walk to a spot beside the player (on the side the enemy is on), lined up on the same height,
        // so it punches the player from the front and not from above / below
        Vector2 playerPosition = playerTransform.position;
        float side = (rb.position.x >= playerPosition.x) ? 1f : -1f;
        Vector2 target = playerPosition + new Vector2(side * standDistance, 0f);

        Vector2 toTarget = target - rb.position;
        float distance = toTarget.magnitude;
        if (distance < arriveDistance) return;

        // Don't step past the target
        float step = Mathf.Min(moveSpeed * Time.fixedDeltaTime, distance);
        rb.MovePosition(rb.position + toTarget.normalized * step);
    }

    private void FacePlayer()
    {
        float deltaX = playerTransform.position.x - transform.position.x;
        if (Mathf.Abs(deltaX) < flipDeadZone) return;

        bool playerOnRight = deltaX > 0;
        float sign = (playerOnRight == facesRightByDefault) ? 1f : -1f;
        Vector3 scale = transform.localScale;
        transform.localScale = new Vector3(Mathf.Abs(scale.x) * sign, scale.y, scale.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (health != null && health.IsDead()) return;

        isPlayerInRange = true;
        if (!isHurt)
        {
            StartAttackRoutine(false);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        StopAttackRoutine();
    }

    private void StartAttackRoutine(bool waitBeforeFirstAttack)
    {
        if (attackCoroutine == null)
        {
            attackCoroutine = StartCoroutine(AttackRoutine(waitBeforeFirstAttack));
        }
    }

    private bool CanAttack()
    {
        bool playerAlive = playerController != null && !playerController.IsDead();
        return isPlayerInRange && playerAlive && !health.IsDead() && !isHurt;
    }

    private void StopAttackRoutine()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
        isAttacking = false;
    }

    private IEnumerator AttackRoutine(bool waitBeforeFirstAttack)
    {
        if (waitBeforeFirstAttack)
        {
            // After getting hurt: the timer was reset, wait the full time
            yield return new WaitForSeconds(timeBetweenAttacks);
        }
        else
        {
            // Player came back into range: still keep the 2 seconds since the last attack
            float timeLeft = timeBetweenAttacks - (Time.time - lastAttackEndTime);
            if (timeLeft > 0f)
            {
                yield return new WaitForSeconds(timeLeft);
            }
        }

        while (CanAttack())
        {
            isAttacking = true;
            PlayAnimation(punchAnimName);
            yield return null; // wait one frame so the animator switches to the punch state

            // Deal damage when the fist lands, not on the first frame
            while (!HasAnimationReached(punchAnimName, punchHitPoint))
            {
                yield return null;
            }
            if (playerController != null && isPlayerInRange)
            {
                playerController.TakeHit(attackDamage);
            }

            while (!IsAnimationFinished(punchAnimName))
            {
                yield return null;
            }

            isAttacking = false;
            lastAttackEndTime = Time.time;
            PlayAnimation(idleAnimName);

            yield return new WaitForSeconds(timeBetweenAttacks);
        }

        attackCoroutine = null;
    }

    public void OnHit(int damage)
    {
        if (health == null || health.IsDead()) return;

        // Getting hurt cancels the attack coroutine and resets its timer
        StopAttackRoutine();
        health.TakeDamage(damage);

        if (health.IsDead())
        {
            isHurt = false;
            StartCoroutine(DieRoutine());
        }
        else
        {
            isHurt = true;
            PlayAnimation(hurtAnimName);
        }
    }

    private IEnumerator DieRoutine()
    {
        PlayAnimation(dieAnimName);
        if (gameManager != null)
        {
            gameManager.OnEnemyDied();
        }

        yield return null;
        while (!IsAnimationFinished(dieAnimName))
        {
            yield return null;
        }

        // Without the bonus the enemy just stays on the ground (last frame of the die animation)
        if (!blinkAndDisappearAfterDeath) yield break;

        // Bonus - blink a few times for 1 second, then disappear
        float singleBlinkTime = blinkDuration / (blinkCount * 2f);
        for (int i = 0; i < blinkCount; i++)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = false;
            yield return new WaitForSeconds(singleBlinkTime);
            if (spriteRenderer != null) spriteRenderer.enabled = true;
            yield return new WaitForSeconds(singleBlinkTime);
        }

        Destroy(gameObject);
    }

    private void PlayAnimation(string stateName)
    {
        if (animator == null) return;
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
        {
            animator.Play(stateName);
        }
    }

    // IsAnimationFinished as shown in class
    private bool IsAnimationFinished(string stateName)
    {
        return HasAnimationReached(stateName, 1f);
    }

    private bool HasAnimationReached(string stateName, float normalizedPoint)
    {
        if (animator == null) return true;
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.IsName(stateName) && stateInfo.normalizedTime >= normalizedPoint;
    }
}
