using UnityEngine;
using UnityEngine.Events;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float openDuration = 1.2f;

    [Header("Audio")]
    [SerializeField] private AudioClip doorOpenSound;

    //[Header("Events")]
    //[SerializeField] private UnityEvent OnDoorOpened;

    private bool isOpen = false;
    private Quaternion initialRotation;
    private Quaternion targetRotation;
    private AudioSource audioSource;

    void Awake()
    {
        initialRotation = transform.localRotation;
        targetRotation = Quaternion.Euler(0f, openAngle, 0f);

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void OpenDoor()
    {
        if (isOpen) return;

        isOpen = true;

        // Play sound
        if (doorOpenSound != null)
            audioSource.PlayOneShot(doorOpenSound);

        StartCoroutine(OpenDoorRoutine());
        //OnDoorOpened.Invoke();
    }

    private System.Collections.IEnumerator OpenDoorRoutine()
    {
        float timer = 0f;

        while (timer < openDuration)
        {
            timer += Time.deltaTime;
            float t = timer / openDuration;       // interpolation 0 → 1

            transform.localRotation = Quaternion.Slerp(initialRotation, targetRotation, t);

            yield return null;
        }

        transform.localRotation = targetRotation;
    }
}