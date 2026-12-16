using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class HouseMonsterAI : MonoBehaviour
{
    [Header("Roaming")]
    public float moveSpeed = 3.5f;
    public float roamRadius = 10f;
    public float minRoamDistance = 5f;
    public float minWaitTime = 3f;
    public float maxWaitTime = 5f;

    [Header("Chase")]
    public float chaseSpeed = 4.5f;
    public float currentDetectionRange;
    public float sneakDetectionRange = 5f;
    public float detectionRange = 7f;

    // Walking proximity detection
    public float walkingDetectionRadius = 2f;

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

    [Header("Monster Effects")]
    public float warningRange = 8f;
    public AudioSource chaseMusic;
    private CameraFollow cameraShake;

    [Header("Vision Light")]
    public Transform visionLight;

    [Header("Floor Travel")]
    public Transform stairDestination;
    public float minRoamTime = 10f;
    public float maxRoamTime = 20f;
    public float stairReachDistance = 0.3f;
    public bool isGoingToStairs = false;

    private float floorTravelTimer;

    [Header("Investigation")]
    public float searchRadius = 5f;
    public int searchLocations = 3;
    public float searchWaitTime = 1.5f;
    public bool isInvestigating = false;

    private Vector3 searchOrigin;
    private int searchesRemaining;
    private float searchTimer;
    private bool isLookingAround;

    private WardrobeInteraction witnessedWardrobe;

    [Header("Wardrobe Inspection")]
    [Range(0f, 1f)]
    public float wardrobeCheckChance = 0.2f;
    public float wardrobeCheckTime = 2f;
    public float wardrobeSearchRadius = 10f;
    public float wardrobeReachDistance = 1.5f;

    public bool isCheckingWardrobe = false;

    private WardrobeInteraction targetWardrobe;
    private float wardrobeTimer;

    private HouseGameOver houseGameOver;
    private Transform player;
    private AIPath ai;

    private bool pausedForDialogue = false;
    private bool wasStopped = false;
    private float dialoguePauseStart;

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

        cameraShake = FindFirstObjectByType<CameraFollow>();

        if (chaseMusic == null)
            chaseMusic = GetComponent<AudioSource>();

        if (chaseGlow != null)
            chaseGlow.SetActive(false);

        ai.maxSpeed = moveSpeed;

        UpdateVisionLight();
        ResetFloorTravelTimer();

        if (resumeChaseOnSpawn)
        {
            resumeChaseOnSpawn = false;
            StartInvestigation(transform.position);
        }
        else
        {
            PickRandomDestination();
        }
    }

    void Update()
    {
        if (HouseDialogueManager.IsDialogueActive)
        {
            if (!pausedForDialogue)
            {
                wasStopped = ai.isStopped;
                pausedForDialogue = true;
                dialoguePauseStart = Time.time;
            }

            ai.isStopped = true;
            animationPlayer(Vector2.zero);

            return;
        }

        if (pausedForDialogue)
        {
            ai.isStopped = wasStopped;

            // Prevent chase timer from expiring during dialogue
            lastSeenTime += Time.time - dialoguePauseStart;

            pausedForDialogue = false;
        }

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
            isInvestigating = false;
            isLookingAround = false;

            isCheckingWardrobe = false;
            targetWardrobe = null;
            witnessedWardrobe = null;
        }

        if (isChasing)
        {
            if (player == null ||
                (!canSeePlayer &&
                Time.time - lastSeenTime > loseSightTime &&
                !ai.pathPending &&
                (ai.reachedEndOfPath || !ai.hasPath)))
            {
                StartInvestigation(lastKnownPosition);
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
        else if (isInvestigating)
        {
            Investigate();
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

    public void WitnessWardrobeEntry(WardrobeInteraction wardrobe)
    {
        if (HouseDialogueManager.IsDialogueActive)
            return;

        if (!CanSeePlayer())
            return;

        witnessedWardrobe = wardrobe;

        Debug.Log("Monster witnessed player hiding in: " + wardrobe.name);
    }

    // NEW: Update audio and camera shake
    void UpdateMonsterEffects()
    {
        if (player == null ||
            HouseDialogueManager.IsDialogueActive ||
            (houseGameOver != null && houseGameOver.isGameOver))
        {
            StopMonsterEffects();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (cameraShake != null)
        {
            cameraShake.Shaking = isChasing;

            cameraShake.lightShaking =
                !isChasing && distance <= warningRange;
        }

        if (chaseMusic != null)
        {
            if (isChasing && !chaseMusic.isPlaying)
                chaseMusic.Play();

            else if (!isChasing && chaseMusic.isPlaying)
                chaseMusic.Stop();
        }
    }

    void StopMonsterEffects()
    {
        if (cameraShake != null)
        {
            cameraShake.Shaking = false;
            cameraShake.lightShaking = false;
        }

        if (chaseMusic != null)
            chaseMusic.Stop();
    }

    void LateUpdate()
    {
        UpdateMonsterEffects();
    }

    void OnDisable()
    {
        StopMonsterEffects();
    }

    void StartInvestigation(Vector3 position)
    {
        isChasing = false;
        isInvestigating = true;
        isGoingToStairs = false;
        isLookingAround = false;

        isWaiting = false;
        hasDestination = false;

        searchOrigin = position;
        searchesRemaining = searchLocations;

        ai.maxSpeed = moveSpeed;

        if (witnessedWardrobe != null)
        {
            StartWardrobeCheck(witnessedWardrobe);
            witnessedWardrobe = null;
            return;
        }

        if (Random.value < wardrobeCheckChance)
        {
            WardrobeInteraction nearestWardrobe =
                FindNearestWardrobe();

            if (nearestWardrobe != null)
            {
                StartWardrobeCheck(nearestWardrobe);
                return;
            }
        }

        PickSearchDestination();

        Debug.Log("Monster started investigating.");
    }

    WardrobeInteraction FindNearestWardrobe()
    {
        WardrobeInteraction[] wardrobes =
            FindObjectsByType<WardrobeInteraction>(
                FindObjectsSortMode.None
            );

        WardrobeInteraction nearest = null;
        float nearestDistance = wardrobeSearchRadius;

        foreach (WardrobeInteraction wardrobe in wardrobes)
        {
            float distance = Vector2.Distance(
                searchOrigin,
                wardrobe.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearest = wardrobe;
            }
        }

        return nearest;
    }

    void StartWardrobeCheck(WardrobeInteraction wardrobe)
    {
        targetWardrobe = wardrobe;
        isCheckingWardrobe = true;
        wardrobeTimer = wardrobeCheckTime;

        ai.maxSpeed = moveSpeed;
        ai.isStopped = false;
        ai.destination = wardrobe.transform.position;
        ai.SearchPath();

        Debug.Log("Monster checking wardrobe: " + wardrobe.name);
    }

    void CheckWardrobe()
    {
        if (targetWardrobe == null)
        {
            isCheckingWardrobe = false;
            PickSearchDestination();
            return;
        }

        if (ai.pathPending)
            return;

        if (!ai.reachedEndOfPath && ai.hasPath)
            return;

        float distance = Vector2.Distance(
            transform.position,
            targetWardrobe.transform.position
        );

        if (distance > wardrobeReachDistance)
        {
            Debug.Log("Monster could not reach wardrobe.");

            isCheckingWardrobe = false;
            targetWardrobe = null;

            PickSearchDestination();
            return;
        }

        ai.isStopped = true;

        Vector2 direction =
            targetWardrobe.transform.position - transform.position;

        if (direction.sqrMagnitude > 0.01f)
            facingDirection = direction.normalized;

        UpdateVisionLight();
        animationPlayer(Vector2.zero);

        wardrobeTimer -= Time.deltaTime;

        if (wardrobeTimer <= 0f)
        {
            PlayerMovement foundPlayer =
                targetWardrobe.ForcePlayerOut();

            isCheckingWardrobe = false;
            targetWardrobe = null;

            if (foundPlayer != null)
            {
                AttackHiddenPlayer(foundPlayer);
                return;
            }

            Debug.Log("Monster checked an empty wardrobe.");

            PickSearchDestination();
        }
    }

    void AttackHiddenPlayer(PlayerMovement foundPlayer)
    {
        player = foundPlayer.transform;

        isInvestigating = false;
        isLookingAround = false;
        isGoingToStairs = false;

        isChasing = true;
        lastKnownPosition = player.position;
        lastSeenTime = Time.time;

        PlayerHealth playerHealth =
            foundPlayer.GetComponent<PlayerHealth>();

        if (playerHealth != null && !playerHealth.isInvincible)
        {
            if (playerHealth.TakeDamage())
            {
                isChasing = false;
                ai.isStopped = true;

                if (chaseGlow != null)
                    chaseGlow.SetActive(false);

                if (houseGameOver != null)
                    houseGameOver.TriggerGameOver();

                return;
            }
        }

        recoveryTimer = attackRecoveryTime;
        ai.isStopped = true;

        animationPlayer(Vector2.zero);

        if (chaseGlow != null)
            chaseGlow.SetActive(true);
    }

    void PickSearchDestination()
    {
        if (searchesRemaining <= 0 || AstarPath.active == null)
        {
            EndInvestigation();
            return;
        }

        GraphNode currentNode = AstarPath.active
            .GetNearest(
                transform.position,
                NNConstraint.Default
            ).node;

        List<GraphNode> validNodes = new List<GraphNode>();

        if (currentNode != null)
        {
            AstarPath.active.data.GetNodes(node =>
            {
                if (!node.Walkable ||
                    node.Area != currentNode.Area)
                    return;

                Vector3 position = (Vector3)node.position;

                if (Vector2.Distance(position, searchOrigin)
                    <= searchRadius &&
                    Vector2.Distance(position, transform.position)
                    > 1f)
                {
                    validNodes.Add(node);
                }
            });
        }

        if (validNodes.Count == 0)
        {
            EndInvestigation();
            return;
        }

        GraphNode randomNode = validNodes[
            Random.Range(0, validNodes.Count)
        ];

        searchesRemaining--;

        ai.destination = (Vector3)randomNode.position;
        ai.isStopped = false;
        ai.SearchPath();

        isLookingAround = false;
    }

    void Investigate()
    {
        if (isCheckingWardrobe)
        {
            CheckWardrobe();
            return;
        }

        if (isLookingAround)
        {
            searchTimer -= Time.deltaTime;

            facingDirection = Quaternion.Euler(
                0f,
                0f,
                180f * Time.deltaTime
            ) * facingDirection;

            UpdateVisionLight();
            animationPlayer(Vector2.zero);

            if (searchTimer <= 0f)
            {
                isLookingAround = false;
                PickSearchDestination();
            }

            return;
        }

        if (!ai.pathPending &&
            (ai.reachedEndOfPath || !ai.hasPath))
        {
            ai.isStopped = true;

            isLookingAround = true;
            searchTimer = searchWaitTime;
        }
    }

    void EndInvestigation()
    {
        isInvestigating = false;
        isLookingAround = false;
        isWaiting = false;
        hasDestination = false;

        ResetFloorTravelTimer();
        PickRandomDestination();

        Debug.Log("Monster finished investigating.");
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

        PlayerMovement playerMovement =
            player.GetComponent<PlayerMovement>();

        if (playerMovement.isHidden)
            return false;

        Vector2 directionToPlayer =
            player.position - transform.position;

        float distance = directionToPlayer.magnitude;

        // Walls block both vision and proximity detection
        RaycastHit2D hit = Physics2D.Linecast(
            transform.position,
            player.position,
            wallLayer
        );

        if (hit.collider != null)
            return false;

        // Detect nearby players walking normally
        if (distance <= walkingDetectionRadius &&
            playerMovement.isMoving &&
            !playerMovement.isSneaking)
        {
            animationPlayer(directionToPlayer);
            return true;
        }

        // Normal vision detection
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

        animationPlayer(directionToPlayer);

        return true;
    }

    void ChasePlayer()
    {
        ai.isStopped = false;
        ai.maxSpeed = chaseSpeed;

        ai.destination = lastKnownPosition;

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

            if (distance >= minRoamDistance &&
                distance <= roamRadius)
            {
                validNodes.Add(node);
            }
        });

        if (validNodes.Count == 0)
        {
            AstarPath.active.data.GetNodes(node =>
            {
                if (!node.Walkable ||
                    node.Area != currentNode.Area)
                    return;

                float distance = Vector2.Distance(
                    transform.position,
                    (Vector3)node.position
                );

                if (distance > 1f && distance <= roamRadius)
                    validNodes.Add(node);
            });
        }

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

        // Walking proximity detection radius
        Gizmos.color = new Color(1f, 0.5f, 0f);

        Gizmos.DrawWireSphere(
            transform.position,
            walkingDetectionRadius
        );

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