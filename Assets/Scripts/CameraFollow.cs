using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    [Header("Camera Shake")]
    public bool Shaking = false;
    public float magnitude = 0.04f;

    public bool lightShaking = false;
    public float lightMagnitude = 0.0275f;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector2 offset = Vector2.zero;

        if (Shaking)
        {
            offset = Random.insideUnitCircle * magnitude;
        }
        else if (lightShaking)
        {
            offset = Random.insideUnitCircle * lightMagnitude;
        }

        transform.position = new Vector3(
            player.position.x + offset.x,
            player.position.y + offset.y,
            transform.position.z
        );
    }
}