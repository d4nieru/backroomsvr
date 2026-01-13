using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float moveDistance = -5f;      // Distance à avancer sur Z
    [SerializeField] private float moveDuration = 4f;      // Durée du déplacement

    [Header("Audio")]
    [SerializeField] private AudioClip doorOpenSound;

    private bool isOpen = false;
    private Vector3 initialPosition;
    private Vector3 targetPosition;
    private AudioSource audioSource;

    void Awake()
    {
        initialPosition = transform.localPosition;

        // Avancer dans l'axe Z local
        targetPosition = initialPosition + Vector3.forward * moveDistance;

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void OpenDoor()
    {
        if (isOpen) return;

        isOpen = true;

        if (doorOpenSound != null)
            audioSource.PlayOneShot(doorOpenSound);

        StartCoroutine(MoveWallRoutine());
    }

    private System.Collections.IEnumerator MoveWallRoutine()
    {
        float timer = 0f;

        while (timer < moveDuration)
        {
            timer += Time.deltaTime;
            float t = timer / moveDuration;

            // Déplacement progressif
            transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);

            yield return null;
        }

        transform.localPosition = targetPosition;
    }
}
