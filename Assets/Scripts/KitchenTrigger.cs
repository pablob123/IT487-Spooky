using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class KitchenTrigger : MonoBehaviour
{
    public static bool powerOut = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (!BedInteraction.hasSlept)
            return;

        if (powerOut)
            return;

        powerOut = true;

        Light2D houseLight = GameObject.Find("HouseLight")
            .GetComponent<Light2D>();

        GameObject playerLight = collision.transform
            .Find("PlayerLight").gameObject;

        StartCoroutine(PowerOutage(houseLight, playerLight));
    }

    IEnumerator PowerOutage(Light2D houseLight, GameObject playerLight)
    {
        houseLight.intensity = 0.125f;
        yield return new WaitForSeconds(0.2f);

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.3f);

        houseLight.intensity = 0.125f;
        yield return new WaitForSeconds(0.2f);

        houseLight.intensity = 1f;
        yield return new WaitForSeconds(0.4f);

        houseLight.intensity = 0.125f;
        playerLight.SetActive(true);
    }
}