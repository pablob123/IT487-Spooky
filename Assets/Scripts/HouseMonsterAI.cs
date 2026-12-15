
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class HouseMonsterAI : MonoBehaviour
{
    [Header("Roaming")]

    public float moveSpeed = 3.5f;

    public float roamRadius = 10f;

    public float minWaitTime = 0.25f;
    public float maxWaitTime = 1.5f;

    [Header("Chase")]
    public float chaseSpeed = 4.5f;

    public float currentDetectionRange;
    public float sneakDetectionRange = 5f;
    public float detectionRange = 7f;

    public float catchDistance = 0.6f;
    public float attackRecoveryTime = 1.5f;
    private float recoveryTimer = 0f;
    public LayerMask wallLayer;

    [Range(0f, 360f)]

    public float visionAngle = 120f;

    public float loseSightTime = 3f;

    public bool isChasing = false;

    public bool resumeChaseOnSpawn = false;

    public GameObject chaseGlow;

    [Header("Vision Light")]
    public Transform visionLight;

    [Header("Floor Travel")]
    public Transform stairDestination;
    public float minRoamTime = 10f;
    public float maxRoamTime = 20f;
    public float stairReachDistance = 0.3f;
    public bool isGoingToStairs = false;

    private float floorTravelTimer;

    private HouseGameOver houseGameOver;
    private Transform player;

    private AIPath ai;

    private Vector2 facingDirection = Vector2.down;
    private Vector3 lastKnownPosition;

    private float lastSeenTime;
    private float waitTimer;
    private bool isWaiting;
    private bool hasDestination;

    private bool faceRight = false;
    private Animator _animator;

    void Awake()
    {
        ai = GetComponent<AIPath>();
    }

    void Start()
    {
        currentDetectionRange = detectionRange;
        _animator = GetComponent<Animator>();
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        houseGameOver =
            FindFirstObjectByType<HouseGameOver>();

        if (chaseGlow != null)
            chaseGlow.SetActive(false);

        ai.maxSpeed = moveSpeed;

        UpdateVisionLight();

        ResetFloorTravelTimer();

        PickRandomDestination();

        if (resumeChaseOnSpawn && player != null)
        {
            isChasing = true;

            lastSeenTime = Time.time;
            lastKnownPosition = player.position;

            ChasePlayer();

            if (chaseGlow != null)
                chaseGlow.SetActive(true);

            resumeChaseOnSpawn = false;
        }
    }

    void Update()
    {
        if (houseGameOver != null &&
            houseGameOver.isGameOver)
        {
            ai.isStopped = true;
            return;
        }

        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.deltaTime;
            ai.isStopped = true;
            return;
        }

        UpdateFacingDirection();
        UpdateVisionLight();

        bool canSeePlayer = CanSeePlayer();

        if (canSeePlayer)
        {
            isChasing = true;
            lastSeenTime = Time.time;
            lastKnownPosition = player.position;

            isGoingToStairs = false;
        }

        if (isChasing)
        {
            if (player == null ||
                (!canSeePlayer &&
                Vector2.Distance(
                    transform.position,
                    player.position
                ) > currentDetectionRange &&
                Time.time - lastSeenTime > loseSightTime))
            {
                isChasing = false;
                hasDestination = false;
                isWaiting = false;

                ResetFloorTravelTimer();

                PickRandomDestination();
            }
            else
            {
                ChasePlayer();

                if (canSeePlayer &&
                    houseGameOver != null &&
                    Vector2.Distance(
                        transform.position,
                        player.position
                    ) <= catchDistance)
                {
                    PlayerHealth playerHealth =
                        player.GetComponent<PlayerHealth>();

                    if (playerHealth != null)
                    {
                        if (playerHealth.isInvincible)
                            return;

                        if (!playerHealth.TakeDamage())
                        {
                            recoveryTimer = attackRecoveryTime;
                            ai.isStopped = true;
                            animationPlayer(Vector2.zero);
                            return;
                        }
                    }

                    isChasing = false;
                    ai.isStopped = true;

                    if (chaseGlow != null)
                        chaseGlow.SetActive(false);

                    houseGameOver.TriggerGameOver();
                    return;
                }
            }
        }
        else if (isGoingToStairs)
        {
            MoveToStairs();
        }
        else
        {
            floorTravelTimer -= Time.deltaTime;

            if (floorTravelTimer <= 0f &&
                stairDestination != null)
            {
                StartStairTravel();
            }
            else
            {
                Roam();
            }
        }

        if (chaseGlow != null)
            chaseGlow.SetActive(isChasing);
    }

    void ResetFloorTravelTimer()
    {
        floorTravelTimer = Random.Range(
            minRoamTime,
            maxRoamTime
        );
    }

    void StartStairTravel()
    {
        isGoingToStairs = true;
        isWaiting = false;
        hasDestination = false;

        ai.maxSpeed = moveSpeed;
        ai.isStopped = false;

        ai.destination = stairDestination.position;
        ai.SearchPath();

        Debug.Log("Monster is heading toward the stairs.");
    }

    void MoveToStairs()
    {
        float distance = Vector2.Distance(
            transform.position,
            stairDestination.position
        );

        if (!ai.pathPending &&
            distance <= stairReachDistance)
        {
            ai.isStopped = true;
            isGoingToStairs = false;

            Debug.Log("Monster reached the stairs.");

            if (HouseMonsterManager.Instance != null)
            {
                HouseMonsterManager.Instance.ChangeMonsterFloor();
            }
            else
            {
                gameObject.SetActive(false);
            }

            return;
        }

        if (!ai.pathPending &&
            (!ai.hasPath || ai.reachedEndOfPath))
        {
            isGoingToStairs = false;

            ResetFloorTravelTimer();
            PickRandomDestination();

            Debug.LogWarning(
                "Monster could not reach the stairs."
            );
        }
    }

    void UpdateFacingDirection()
    {
        Vector2 movement = ai.velocity;

        if (movement.sqrMagnitude > 0.01f)
        {
            facingDirection = movement.normalized;
        }
    }

    void UpdateVisionLight()
    {
        if (visionLight == null)
            return;

        float angle = Mathf.Atan2(
            facingDirection.y,
            facingDirection.x
        ) * Mathf.Rad2Deg - 90f;

        visionLight.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector2 directionToPlayer =
            player.position - transform.position;

        float distance = directionToPlayer.magnitude;

        if (distance > currentDetectionRange)
            return false;

        if (!isChasing)
        {
            float angle = Vector2.Angle(
                facingDirection,
                directionToPlayer
            );

            if (angle > visionAngle / 2f)
                return false;
        }

        RaycastHit2D hit = Physics2D.Linecast(
            transform.position,
            player.position,
            wallLayer
        );
        animationPlayer(directionToPlayer);
        return hit.collider == null;
    }

    void ChasePlayer()
    {
        ai.isStopped = false;
        ai.maxSpeed = chaseSpeed;
        if (player != null)
        {
            ai.destination = player.position;
        }
        else
        {
            ai.destination = lastKnownPosition;
        }

        isWaiting = false;
        hasDestination = false;
    }

    void Roam()
    {
        ai.maxSpeed = moveSpeed;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                isWaiting = false;
                PickRandomDestination();
            }

            return;
        }

        if (!hasDestination)
        {
            PickRandomDestination();
            return;
        }

        if (!ai.pathPending &&
            (ai.reachedEndOfPath || !ai.hasPath))
        {
            ai.isStopped = true;

            isWaiting = true;

            waitTimer = Random.Range(
                minWaitTime,
                maxWaitTime
            );
        }
    }

    void PickRandomDestination()
    {
        if (AstarPath.active == null)
            return;

        GraphNode currentNode = AstarPath.active
            .GetNearest(
                transform.position,
                NNConstraint.Default
            ).node;

        if (currentNode == null)
            return;

        List<GraphNode> validNodes =
            new List<GraphNode>();

        AstarPath.active.data.GetNodes(node =>
        {
            if (!node.Walkable)
                return;

            if (node.Area != currentNode.Area)
                return;

            Vector3 nodePosition =
                (Vector3)node.position;

            float distance = Vector2.Distance(
                transform.position,
                nodePosition
            );

            if (distance > 1f &&
                distance <= roamRadius)
            {
                validNodes.Add(node);
            }
        });

        if (validNodes.Count == 0)
        {
            ai.isStopped = true;
            isWaiting = true;
            waitTimer = 1f;
            return;
        }

        GraphNode randomNode = validNodes[
            Random.Range(0, validNodes.Count)
        ];

        ai.destination = (Vector3)randomNode.position;
        ai.isStopped = false;
        ai.SearchPath();

        hasDestination = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 origin = transform.position;
        Vector3 previousPoint = origin;

        int segments = 30;

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(
                -visionAngle / 2f,
                visionAngle / 2f,
                (float)i / segments
            );

            Vector3 direction =
                Quaternion.Euler(0f, 0f, angle)
                * facingDirection;

            Vector3 point =
                origin + direction * currentDetectionRange;

            Gizmos.DrawLine(previousPoint, point);

            previousPoint = point;
        }

        Gizmos.DrawLine(previousPoint, origin);

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            catchDistance
        );

        if (stairDestination != null)
        {
            Gizmos.color = Color.cyan;

            Gizmos.DrawWireSphere(
                stairDestination.position,
                stairReachDistance
            );
        }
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
