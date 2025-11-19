using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit;

public class Door : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;

    public Vector3 openPosition = new Vector3(-2.5071f, 0.02370448f, -0.8591f);
    public float openDuration = 1.5f;

    private bool isOpening = false;

    void Start()
    {
        socket = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();
        socket.selectEntered.AddListener(OnKeyInserted);
        socket.interactionLayers = InteractionLayerMask.GetMask("KeyLayer");
    }

    void OnKeyInserted(SelectEnterEventArgs args)
    {
        var interactable = args.interactableObject;
        GameObject selectedGO = interactable.transform.gameObject;

        if (selectedGO.CompareTag("Key") && !isOpening)
        {
            StartCoroutine(OpenDoor());
        }
    }

    IEnumerator OpenDoor()
    {
        isOpening = true;

        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / openDuration;

            transform.position = Vector3.Lerp(startPos, openPosition, t);

            yield return null;
        }

        transform.position = openPosition;
    }
}
