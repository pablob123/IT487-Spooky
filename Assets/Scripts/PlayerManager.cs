using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    public bool hasAtticKey = false;
    public bool atticUnlocked = false;
    public bool mainGameStarted = false;

    public int bandageAmount = 0;
    public List<int> candleUses = new List<int>();

    public int candleAmount => candleUses.Count;

    public bool hasLighter = false;
    public bool hasCrowbar = false;
    public bool boardsRemoved = false;
    public bool endingStarted = false;

    public static string safeCode = "";
    public static string tvSymbols = "";

    public static int safeAttempts = 0;
    public static bool safeUnlocked = false;

    public GameObject candlePrefab;

    private class SavedCandle
    {
        public Vector3 position;
        public int remainingUses;
    }

    private Dictionary<string, List<SavedCandle>> savedCandles =
        new Dictionary<string, List<SavedCandle>>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void floorChange(string floor, int floorVal)
    {
        Vector3 position;

        if (floorVal == 0)
        {
            position = new Vector3(9.47f, -1.73f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
        else if (floorVal == 1)
        {
            position = new Vector3(28.26f, 11.05f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
        else if (floorVal == 2)
        {
            position = new Vector3(8.414998f, 6.985001f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
        else if (floorVal == 3)
        {
            position = new Vector3(0.25f, 12f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
        else if (floorVal == 4)
        {
            position = new Vector3(7.7f, 3f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
        else if (floorVal == 5)
        {
            position = new Vector3(12.3f, 0.17f, 0f);
            StartCoroutine(floorChange(floor, position));
        }
    }

    private IEnumerator floorChange(string floor, Vector3 position)
    {
        SaveCandles();

        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance.OnPlayerChangedFloor(floor);
        }

        AsyncOperation changefloor = SceneManager.LoadSceneAsync(floor);

        while (!changefloor.isDone)
        {
            yield return null;
        }

        GameObject currPlayer =
            GameObject.FindGameObjectWithTag("Player");

        currPlayer.transform.position = position;

        RestoreCandles(floor);

        yield return null;
    }

    private void SaveCandles()
    {
        string floor = SceneManager.GetActiveScene().name;

        List<SavedCandle> candles = new List<SavedCandle>();

        foreach (PlacedCandle candle in
            FindObjectsByType<PlacedCandle>())
        {
            if (candle.isLit)
            {
                candle.Extinguish();
            }

            if (candle.remainingUses <= 0)
                continue;

            candles.Add(new SavedCandle
            {
                position = candle.transform.position,
                remainingUses = candle.remainingUses
            });
        }

        savedCandles[floor] = candles;
    }

    private void RestoreCandles(string floor)
    {
        if (candlePrefab == null)
            return;

        if (!savedCandles.ContainsKey(floor))
            return;

        foreach (SavedCandle saved in savedCandles[floor])
        {
            GameObject candle = Instantiate(
                candlePrefab,
                saved.position,
                Quaternion.identity
            );

            candle.GetComponent<PlacedCandle>().remainingUses =
                saved.remainingUses;
        }

        savedCandles.Remove(floor);
    }
    public void GenerateSafePuzzle()
    {
        if (safeCode != "")
            return;

        string[] symbols =
        {
        "Square",
        "Cross",
        "Circle",
        "Diamond",
        "Triangle",
        "Star"
    };

        List<int> numbers = new List<int>()
    {
        1, 2, 3, 4, 5, 6
    };

        tvSymbols = "";

        for (int i = 0; i < 4; i++)
        {
            int index = Random.Range(0, numbers.Count);
            int number = numbers[index];

            safeCode += number.ToString();
            tvSymbols += symbols[number - 1];

            if (i < 3)
                tvSymbols += "... ";

            numbers.RemoveAt(index);
        }

        Debug.Log("TV Symbols: " + tvSymbols);
        Debug.Log("Safe Code: " + safeCode);
    }
    public static void ResetSafePuzzle()
    {
        safeCode = "";
        tvSymbols = "";
        safeAttempts = 0;
        safeUnlocked = false;
    }
    public void RegenerateSafePuzzle()
    {
        string oldCode = safeCode;

        do
        {
            safeCode = "";
            tvSymbols = "";

            GenerateSafePuzzle();
        }
        while (safeCode == oldCode);

        safeAttempts = 0;
    }
    public IEnumerator EnterHallway()
    {
        GameObject endingMusic = GameObject.Find("EndingMusic");

        if (endingMusic != null)
        {
            endingMusic.GetComponent<AudioSource>().Play();
        }
        AsyncOperation loading =
            SceneManager.LoadSceneAsync("EscapeHallway");

        while (!loading.isDone)
            yield return null;

        GameObject spawn = GameObject.Find("HallwaySpawn");

        if (spawn != null)
        {
            transform.position = spawn.transform.position;
        }

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }
    public IEnumerator ReturnToHouse()
    {
        endingStarted = true;
        GetComponent<PlayerMovement>().isMovementLocked = true;

        AsyncOperation loading =
            SceneManager.LoadSceneAsync("House");

        while (!loading.isDone)
            yield return null;

        GameObject spawn = GameObject.Find("EndingSpawn");

        if (spawn != null)
            transform.position = spawn.transform.position;

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        GameObject houseLight = GameObject.Find("HouseLight");

        if (houseLight != null)
        {
            Light2D light = houseLight.GetComponent<Light2D>();

            light.color = new Color32(194, 0, 0, 255);
            light.intensity = 1f;
        }

        foreach (Light2D light in GetComponentsInChildren<Light2D>(true))
        {
            light.gameObject.SetActive(false);
        }

        Debug.Log("The player is back inside the house.");
        HouseDialogueManager dialogue =
            FindFirstObjectByType<HouseDialogueManager>();

        if (dialogue != null)
        {
            dialogue.SetObjective("???");

            yield return new WaitForSeconds(2f);

            dialogue.StartEndingDialogue();
        }
    }
}