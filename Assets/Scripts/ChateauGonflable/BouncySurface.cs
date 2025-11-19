using UnityEngine;

public class BouncySurface : MonoBehaviour
{
    [SerializeField] private float bounceMultiplier = 1.4f;
    //[SerializeField] private CharacterController playerController;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Vérifie si c'est le sol du gonflable
        if (hit.collider.CompareTag("BouncySurface"))
        {
            CharacterController cc = hit.controller;
            // On récupère la vitesse verticale actuelle du CharacterController
            float verticalVelocity = cc.velocity.y;

            Debug.Log(verticalVelocity);

            if (verticalVelocity < 0) // le joueur tombe
            {
                // Applique un rebond
                cc.Move(Vector3.up * (-verticalVelocity * (bounceMultiplier - 1)));
            }
        }
    }
}