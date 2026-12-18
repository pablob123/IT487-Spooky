using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Pathfinding;

public class HouseMonsterManager : MonoBehaviour
{
    public static HouseMonsterManager Instance { get; private set; }

    [Header("References")]
    public GameObject monsterPrefab;

    [Header("Monster Status")]
    public bool monsterUnlocked = false;
    public string monsterFloor = "House Basement";

    [Header("Floor Travel")]
    public float minOffscreenTime = 15f;
    public float maxOffscreenTime = 30f;

    public float minBasementTime = 5f;
    public float maxBasementTime = 10f;

    [Header("Offscreen Movement")]
    public float offscreenMoveSpeed = 3.5f;
    public float offscreenRoamRadius = 10f;

    [Header("Stair Pursuit")]
    public float stairTransitionDelay = 1.5f;

    private bool isFollowingPlayer = false;
    private string pursuitFloor;
    private float pursuitTimer;

    private GameObject currentMonster;
    private string arrivalPoint;
    private float offscreenTimer;

    private string nextUpperOrLowerFloor = "House Floor 2";

    private Vector3 lastMonsterPosition;
    private bool hasSavedPosition;
    private float offscreenElapsedTime;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {
        // Pause offscreen monster behavior during dialogue
        if (HouseDialogueManager.ShouldPauseMonster)
            return;

        if (!monsterUnlocked)
            return;

        if (isFollowingPlayer)
        {
            pursuitTimer -= Time.deltaTime;

            if (pursuitTimer <= 0f)
            {
                string previousFloor = monsterFloor;

                if (currentMonster != null)
                {
                    currentMonster.SetActive(false);
                    Destroy(currentMonster);
                    currentMonster = null;
                }

                monsterFloor = pursuitFloor;

                if (monsterFloor == "House Basement")
                    nextUpperOrLowerFloor = "House Floor 2";

                else if (monsterFloor == "House Floor 2")
                    nextUpperOrLowerFloor = "House Basement";

                arrivalPoint = GetStairName(
                    monsterFloor,
                    previousFloor
                );

                hasSavedPosition = false;
                offscreenElapsedTime = 0f;

                isFollowingPlayer = false;

                ResetTimer();

                Debug.Log("Monster followed player to: "
                    + monsterFloor);

                SpawnMonster(true);
            }

            return;
        }

        string playerFloor =
            SceneManager.GetActiveScene().name;

        if (playerFloor == monsterFloor)
            return;

        offscreenElapsedTime += Time.deltaTime;

        offscreenTimer -= Time.deltaTime;

        if (offscreenTimer <= 0f)
        {
            ChangeMonsterFloor();
        }
    }

    void LateUpdate()
    {
        if (currentMonster != null &&
            currentMonster.activeInHierarchy)
        {
            lastMonsterPosition =
                currentMonster.transform.position;

            hasSavedPosition = true;
        }
    }

    public void DespawnMonster()
    {
        monsterUnlocked = false;

        // Cancel any active pursuit
        isFollowingPlayer = false;
        pursuitFloor = null;
        pursuitTimer = 0f;

        // Clear saved movement information
        hasSavedPosition = false;
        offscreenElapsedTime = 0f;
        offscreenTimer = 0f;

        // Remove the active monster
        if (currentMonster != null)
        {
            currentMonster.SetActive(false);
            Destroy(currentMonster);
            currentMonster = null;
        }

        Debug.Log("Monster despawned. Power restored.");
    }

    public void RespawnMonster()
    {
        monsterUnlocked = true;

        monsterFloor = "House Basement";
        arrivalPoint = "MonsterStairsToFirstFloor";

        nextUpperOrLowerFloor = "House Floor 2";

        if (currentMonster != null)
        {
            currentMonster.SetActive(false);
            Destroy(currentMonster);
            currentMonster = null;
        }

        hasSavedPosition = false;
        offscreenElapsedTime = 0f;

        isFollowingPlayer = false;
        pursuitFloor = null;
        pursuitTimer = 0f;

        ResetTimer();

        SpawnMonster();

        Debug.Log("Monster returned to the basement.");
    }

    public void UnlockMonster(GameObject monster)
    {
        monsterUnlocked = true;
        monsterFloor = "House Basement";
        arrivalPoint = "MonsterStairsToFirstFloor";

        nextUpperOrLowerFloor = "House Floor 2";

        currentMonster = monster;

        offscreenElapsedTime = 0f;
        hasSavedPosition = false;

        isFollowingPlayer = false;

        if (currentMonster != null)
        {
            HouseMonsterAI monsterAI =
                currentMonster.GetComponent<HouseMonsterAI>();

            if (monsterAI != null)
                AssignStairDestination(monsterAI);

            currentMonster.SetActive(true);
        }

        ResetTimer();
    }

    public void RestoreCheckpointMonster()
    {
        monsterUnlocked = true;

        monsterFloor = "House";
        arrivalPoint = "MonsterStairsToBasement";

        nextUpperOrLowerFloor = "House Floor 2";

        if (currentMonster != null)
        {
            currentMonster.SetActive(false);
            Destroy(currentMonster);
        }

        currentMonster = null;

        hasSavedPosition = false;
        offscreenElapsedTime = 0f;

        isFollowingPlayer = false;
        pursuitFloor = null;
        pursuitTimer = 0f;

        ResetTimer();

        SpawnMonster();

        Debug.Log("Checkpoint restored: Monster on first floor.");
    }

    // Find the staircase connecting two floors
    string GetStairName(string fromFloor, string toFloor)
    {
        if (fromFloor == "House Basement" &&
            toFloor == "House")
        {
            return "MonsterStairsToFirstFloor";
        }

        if (fromFloor == "House" &&
            toFloor == "House Basement")
        {
            return "MonsterStairsToBasement";
        }

        if (fromFloor == "House" &&
            toFloor == "House Floor 2")
        {
            return "MonsterStairToSecondFloor";
        }

        if (fromFloor == "House Floor 2" &&
            toFloor == "House")
        {
            return "MonsterStairsToFirstFloor";
        }

        return null;
    }

    string GetNextFloor()
    {
        if (monsterFloor == "House Basement")
            return "House";

        if (monsterFloor == "House Floor 2")
            return "House";

        if (monsterFloor == "House")
        {
            return Random.Range(0, 2) == 0
                ? "House Basement"
                : "House Floor 2";
        }

        return monsterFloor;
    }

    void AssignStairDestination(HouseMonsterAI monsterAI)
    {
        string nextFloor = GetNextFloor();

        string stairName = GetStairName(
            monsterFloor,
            nextFloor
        );

        if (stairName == null)
            return;

        GameObject stairs = GameObject.Find(stairName);

        if (stairs != null)
        {
            monsterAI.stairDestination = stairs.transform;
        }
        else
        {
            Debug.LogWarning(
                "Monster staircase not found: " + stairName
            );
        }
    }

    public void OnPlayerChangedFloor(string destinationFloor)
    {
        if (HouseDialogueManager.ShouldPauseMonster)
            return;

        if (!monsterUnlocked || currentMonster == null)
            return;

        HouseMonsterAI monsterAI =
            currentMonster.GetComponent<HouseMonsterAI>();

        if (monsterAI == null || !monsterAI.isChasing)
            return;

        string stairName = GetStairName(
            monsterFloor,
            destinationFloor
        );

        if (stairName == null)
            return;

        GameObject stairs = GameObject.Find(stairName);

        if (stairs == null || AstarPath.active == null)
            return;

        ABPath path = ABPath.Construct(
            currentMonster.transform.position,
            stairs.transform.position,
            null
        );

        AstarPath.StartPath(path);
        path.BlockUntilCalculated();

        if (path.error || path.vectorPath == null)
            return;

        float distance = 0f;

        for (int i = 1; i < path.vectorPath.Count; i++)
        {
            distance += Vector3.Distance(
                path.vectorPath[i - 1],
                path.vectorPath[i]
            );
        }

        pursuitTimer =
            distance / Mathf.Max(monsterAI.chaseSpeed, 0.1f)
            + stairTransitionDelay;

        pursuitFloor = destinationFloor;
        isFollowingPlayer = true;

        Debug.Log("Monster is following player to: "
            + pursuitFloor);

        Debug.Log("Monster arrival in: "
            + pursuitTimer + " seconds");
    }

    public void ChangeMonsterFloor()
    {
        if (!monsterUnlocked)
            return;

        if (HouseDialogueManager.ShouldPauseMonster)
            return;

        string previousFloor = monsterFloor;
        string nextFloor = GetNextFloor();

        if (currentMonster != null)
        {
            HouseMonsterAI monsterAI =
                currentMonster.GetComponent<HouseMonsterAI>();

            if (monsterAI != null &&
                monsterAI.stairDestination != null)
            {
                string stairName =
                    monsterAI.stairDestination.name;

                if (monsterFloor == "House")
                {
                    if (stairName == "MonsterStairsToBasement")
                        nextFloor = "House Basement";

                    else if (stairName == "MonsterStairToSecondFloor")
                        nextFloor = "House Floor 2";
                }
            }

            currentMonster.SetActive(false);
            Destroy(currentMonster);
            currentMonster = null;
        }

        monsterFloor = nextFloor;

        if (monsterFloor == "House Basement")
            nextUpperOrLowerFloor = "House Floor 2";

        else if (monsterFloor == "House Floor 2")
            nextUpperOrLowerFloor = "House Basement";

        arrivalPoint = GetStairName(
            monsterFloor,
            previousFloor
        );

        hasSavedPosition = false;
        offscreenElapsedTime = 0f;

        Debug.Log("Monster traveled to: " + monsterFloor);

        ResetTimer();
        SpawnMonster();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu" ||
            scene.name == "StartingScene")
        {
            Destroy(gameObject);
            return;
        }

        currentMonster = null;

        if (monsterUnlocked && !isFollowingPlayer)
        {
            SpawnMonster();
        }
    }

    void SpawnMonster(bool resumeChase = false)
    {
        if (!monsterUnlocked || currentMonster != null)
            return;

        if (SceneManager.GetActiveScene().name != monsterFloor)
            return;

        if (monsterPrefab == null)
            return;

        GameObject spawnPoint = GameObject.Find(arrivalPoint);

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                "Monster spawn point not found: " + arrivalPoint
            );

            return;
        }

        Vector3 spawnPosition = hasSavedPosition
            ? lastMonsterPosition
            : spawnPoint.transform.position;

        spawnPosition =
            SimulateOffscreenMovement(spawnPosition);

        currentMonster = Instantiate(
            monsterPrefab,
            spawnPosition,
            Quaternion.identity
        );

        HouseMonsterAI monsterAI =
            currentMonster.GetComponent<HouseMonsterAI>();

        if (monsterAI != null)
        {
            AssignStairDestination(monsterAI);

            monsterAI.resumeChaseOnSpawn = resumeChase;
        }

        currentMonster.SetActive(true);

        offscreenElapsedTime = 0f;
        lastMonsterPosition = spawnPosition;
        hasSavedPosition = true;

        ResetTimer();

        Debug.Log("Monster spawned on: " + monsterFloor);
    }

    Vector3 SimulateOffscreenMovement(Vector3 startPosition)
    {
        if (AstarPath.active == null ||
            offscreenElapsedTime <= 0f)
        {
            return startPosition;
        }

        GraphNode startNode = AstarPath.active
            .GetNearest(startPosition, NNConstraint.Default).node;

        if (startNode == null || !startNode.Walkable)
            return startPosition;

        float remainingDistance =
            offscreenElapsedTime * offscreenMoveSpeed;

        Vector3 position = (Vector3)startNode.position;

        for (int attempt = 0; attempt < 10; attempt++)
        {
            if (remainingDistance <= 0f)
                break;

            List<GraphNode> validNodes =
                new List<GraphNode>();

            AstarPath.active.data.GetNodes(node =>
            {
                if (!node.Walkable)
                    return;

                if (node.Area != startNode.Area)
                    return;

                Vector3 nodePosition =
                    (Vector3)node.position;

                float distance = Vector2.Distance(
                    position,
                    nodePosition
                );

                if (distance > 2f &&
                    distance <= offscreenRoamRadius)
                {
                    validNodes.Add(node);
                }
            });

            if (validNodes.Count == 0)
                break;

            GraphNode randomNode = validNodes[
                Random.Range(0, validNodes.Count)
            ];

            Vector3 destination =
                (Vector3)randomNode.position;

            ABPath path = ABPath.Construct(
                position,
                destination,
                null
            );

            AstarPath.StartPath(path);
            path.BlockUntilCalculated();

            if (path.error || path.vectorPath == null)
                break;

            foreach (Vector3 point in path.vectorPath)
            {
                float distance = Vector3.Distance(
                    position,
                    point
                );

                if (distance > remainingDistance)
                {
                    position = Vector3.MoveTowards(
                        position,
                        point,
                        remainingDistance
                    );

                    return position;
                }

                position = point;
                remainingDistance -= distance;
            }
        }

        return position;
    }

    void ResetTimer()
    {
        if (monsterFloor == "House Basement")
        {
            offscreenTimer = Random.Range(
                minBasementTime,
                maxBasementTime
            );
        }
        else
        {
            offscreenTimer = Random.Range(
                minOffscreenTime,
                maxOffscreenTime
            );
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }
}