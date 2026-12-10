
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

    [Header("Offscreen Movement")]
    public float offscreenMoveSpeed = 2.5f;
    public float offscreenRoamRadius = 10f;

    private GameObject currentMonster;
    private string arrivalPoint;
    private float offscreenTimer;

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
        if (!monsterUnlocked)
            return;

        string playerFloor = SceneManager.GetActiveScene().name;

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
            lastMonsterPosition = currentMonster.transform.position;
            hasSavedPosition = true;
        }
    }

    public void UnlockMonster(GameObject monster)
    {
        monsterUnlocked = true;
        monsterFloor = "House Basement";
        arrivalPoint = "MonsterStairsToFirstFloor";

        currentMonster = monster;

        offscreenElapsedTime = 0f;
        hasSavedPosition = false;

        if (currentMonster != null)
            currentMonster.SetActive(true);

        ResetTimer();
    }

    public void ChangeMonsterFloor()
    {
        if (currentMonster != null)
        {
            currentMonster.SetActive(false);
            Destroy(currentMonster);
            currentMonster = null;
        }

        if (monsterFloor == "House Basement")
        {
            monsterFloor = "House";
            arrivalPoint = "MonsterStairsToBasement";
        }
        else if (monsterFloor == "House")
        {
            monsterFloor = "House Basement";
            arrivalPoint = "MonsterStairsToFirstFloor";
        }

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

        if (monsterUnlocked)
        {
            SpawnMonster();
        }
    }

    void SpawnMonster()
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
            Debug.LogWarning("Monster spawn point not found.");
            return;
        }

        Vector3 spawnPosition = hasSavedPosition
            ? lastMonsterPosition
            : spawnPoint.transform.position;

        spawnPosition = SimulateOffscreenMovement(spawnPosition);

        currentMonster = Instantiate(
            monsterPrefab,
            spawnPosition,
            Quaternion.identity
        );

        HouseMonsterAI monsterAI =
            currentMonster.GetComponent<HouseMonsterAI>();

        if (monsterAI != null)
        {
            monsterAI.stairDestination = spawnPoint.transform;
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

            List<GraphNode> validNodes = new List<GraphNode>();

            AstarPath.active.data.GetNodes(node =>
            {
                if (!node.Walkable)
                    return;

                if (node.Area != startNode.Area)
                    return;

                Vector3 nodePosition = (Vector3)node.position;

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

            Vector3 destination = (Vector3)randomNode.position;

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
        offscreenTimer = Random.Range(
            minOffscreenTime,
            maxOffscreenTime
        );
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
