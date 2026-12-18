using UnityEngine;

public class ItemPickupAudio : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public float PlayPickupSound()
    {
        if (audioSource == null || audioSource.clip == null)
            return 0f;

        audioSource.Play();

        return audioSource.clip.length /
            Mathf.Max(0.01f, Mathf.Abs(audioSource.pitch));
    }
}