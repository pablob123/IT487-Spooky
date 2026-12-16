using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool hasAtticKey = false;
    public bool atticUnlocked = false;
    public bool mainGameStarted = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Awake()
    {
        if(Instance != null)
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
                StartCoroutine(floorChange(floor,position));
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
        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance.OnPlayerChangedFloor(floor);
        }

        AsyncOperation changefloor = SceneManager.LoadSceneAsync(floor);

        while (!changefloor.isDone)
        {
            yield return null;
        }

        GameObject currPlayer = GameObject.FindGameObjectWithTag("Player");

        currPlayer.transform.position = position;

        yield return null;
    }
}
