using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float moveSpeed = 2f;

    public Transform player;
    public float currentDetectionRange;
    public float sneakDetectionRange = 2f;
    public float detectionRange = 4f;
    public float chaseSpeed = 4f;

    public float warningRange = 8f;

    public float catchDistance = 0.6f;
    public float attackRecoveryTime = 1.5f;
    private float recoveryTimer = 0f;
    private bool playerCaught = false;

    private Transform targetPoint;
    private Rigidbody2D rb;

    public GameObject gameOverPanel;
    private PlayerMovement playerMovement;

    public AudioSource chaseMusic;
    public AudioSource gameOverMusic;

    public Shake cameraShake;

    public bool isChasing = false;

    public bool forcedChase = false;

    private bool faceRight = false;
    private Animator _animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        _animator = GetComponent<Animator>();
        playerMovement = player.GetComponent<PlayerMovement>();
        gameOverPanel.SetActive(false);
        currentDetectionRange = detectionRange;

        ChooseRandomPoint();
    }

    void ChooseRandomPoint()
    {
        if (patrolPoints.Length > 0)
        {
            targetPoint = patrolPoints[
                Random.Range(0, patrolPoints.Length)
            ];
        }
    }

    void FixedUpdate()
    {
        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (player != null &&
            Vector2.Distance(rb.position, player.position) <= catchDistance)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                if (playerHealth.isInvincible)
                    return;

                if (!playerHealth.TakeDamage())
                {
                    recoveryTimer = attackRecoveryTime;
                    rb.linearVelocity = Vector2.zero;
                    animationPlayer(Vector2.zero);
                    return;
                }
            }

            playerCaught = true;

            Debug.Log("GAME OVER! PLAYER GOT TOUCHED!");

            isChasing = false;
            forcedChase = false;

            if (cameraShake != null)
            {
                cameraShake.Shaking = false;
                cameraShake.lightShaking = false;
            }

            if (chaseMusic != null)
                chaseMusic.Stop();

            if (gameOverMusic != null)
                gameOverMusic.Play();

            gameOverPanel.SetActive(true);

            playerMovement.isMovementLocked = true;

            return;
        }

        if (targetPoint == null)
            return;

        float distance = Vector2.Distance(rb.position, player.position);

        Vector2 newPosition;

        if (distance <= currentDetectionRange || forcedChase)
        {
            isChasing = true;

            if (cameraShake != null)
            {
                cameraShake.Shaking = true;
                cameraShake.lightShaking = false;
            }

            if (chaseMusic != null && !chaseMusic.isPlaying)
                chaseMusic.Play();

            newPosition = Vector2.MoveTowards(
                rb.position,
                player.position,
                chaseSpeed * Time.fixedDeltaTime
            );
            animationPlayer(newPosition);
        }
        else
        {
            isChasing = false;

            if (cameraShake != null)
            {
                cameraShake.Shaking = false;
                cameraShake.lightShaking = distance <= warningRange;
            }

            if (chaseMusic != null && chaseMusic.isPlaying)
                chaseMusic.Stop();

            newPosition = Vector2.MoveTowards(
                rb.position,
                targetPoint.position,
                moveSpeed * Time.fixedDeltaTime
            );

            if (Vector2.Distance(newPosition, targetPoint.position) < 0.1f)
            {
                ChooseRandomPoint();
            }
            animationPlayer(newPosition);
        }

        rb.MovePosition(newPosition);
    }

    public void StartAmbush(Vector2 spawnPosition)
    {
        if (playerCaught)
            return;

        rb.position = spawnPosition;
        transform.position = spawnPosition;

        forcedChase = true;
        isChasing = true;

        if (cameraShake != null)
        {
            cameraShake.Shaking = true;
            cameraShake.lightShaking = false;
        }

        if (chaseMusic != null && !chaseMusic.isPlaying)
            chaseMusic.Play();

        Debug.Log("MONSTER AMBUSH ACTIVATED!");
    }

    public void animationPlayer(Vector2 enemyMove)
    {
        if (enemyMove.x > 0)
        {
            faceRight = true;
            _animator.Play("EnemyWalkRight");
        }

        else if (enemyMove.x < 0)
        {
            faceRight = false;
            _animator.Play("EnemyWalkLeft");
        }

        else if (enemyMove.y != 0 && enemyMove.x == 0)
        {
            if (faceRight == false)
            {
                _animator.Play("EnemyWalkLeft");
            }
            else if (faceRight == true)
            {
                _animator.Play("EnemyWalkRight");
            }
        }

        else if (enemyMove.x == 0 && faceRight == true)
        {
            _animator.Play("EnemyIdleRight");
        }

        else if (enemyMove.x == 0 && faceRight == false)
        {
            _animator.Play("EnemyIdleLeft");
        }
    }
}