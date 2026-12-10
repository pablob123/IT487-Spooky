using UnityEngine;
using System.Collections;

public class BreakerScare : MonoBehaviour
{
    public GameObject monster;
    public GameObject houseMonster;
    public Transform startPoint;
    public Transform endPoint;

    public float moveDuration = 0.8f;
    public float minDelay = 0.5f;
    public float maxDelay = 2f;

    public static bool hasPlayed = false;

    public void PlayScare()
    {
        if (hasPlayed)
            return;

        hasPlayed = true;

        StartCoroutine(ScareSequence());
    }

    IEnumerator ScareSequence()
    {
        yield return new WaitForSeconds(
            Random.Range(minDelay, maxDelay)
        );

        monster.transform.position = startPoint.position;
        monster.SetActive(true);

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            monster.transform.position = Vector3.Lerp(
                startPoint.position,
                endPoint.position,
                elapsed / moveDuration
            );

            yield return null;
        }

        monster.SetActive(false);

        if (HouseMonsterManager.Instance != null)
        {
            HouseMonsterManager.Instance.UnlockMonster(
                houseMonster
            );
        }
        else if (houseMonster != null)
        {
            houseMonster.SetActive(true);
        }
    }
}