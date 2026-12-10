using UnityEngine;

public class changeFloor : MonoBehaviour
{
    [SerializeField]
    private string floor;

    // 0 = floor1-floor2
    // 1 = floor2-floor1
    // 2 = floor1-basement
    // 3 = basement-floor1
    // 4 = floor2-attic
    // 5 = attic-floor2

    [SerializeField]
    private int floorChangeVal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        PlayerManager.Instance.floorChange(floor, floorChangeVal);
    }
}