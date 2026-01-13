using UnityEngine;

public class TeleportTrigger : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private Transform destination;   // Où téléporter le joueur

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>())
        {
            Debug.Log("Player entered teleport trigger.");

            // Téléportation
            other.transform.position = destination.position;
            other.transform.rotation = destination.rotation;
        }
    }
}