using UnityEngine;

public class SlopeMovement : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    Vector3 moveDirection;
    public bool IsActive;
    [SerializeField] bool toggleOnOff = false;
    [SerializeField] float speed = 5f;
    [SerializeField] float gravity = 9.81f;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController playerController = other.GetComponent<CharacterController>();

        if (playerController != null)
        {
            // IMPORTANT : Assigner le controller trouvé
            controller = playerController;
            Debug.Log("Joueur entré - Activation du toboggan - Controller assigné");

            if (toggleOnOff)
            {
                IsActive = true;
            }
            else
            {
                IsActive = false;
            }
        }
        else
        {
            Debug.Log("Objet entré mais pas de CharacterController trouvé");
        }
    }

    void Update()
    {
        if (!IsActive || controller == null)
        {
            return;
        }

        Raycast();

        // CORRECTION : Déplacer si moveDirection N'EST PAS zéro
        if (moveDirection != Vector3.zero)
        {
            Vector3 movement = moveDirection * Time.deltaTime * speed;

            // Ajouter de la gravité pour mieux coller à la pente
            movement += Vector3.down * gravity * Time.deltaTime;

            controller.Move(movement);

            // Debug pour voir le mouvement
            Debug.Log($"Mouvement appliqué: {movement}, Direction: {moveDirection}");
            Debug.DrawRay(controller.transform.position, moveDirection * 2f, Color.green);
        }
        else
        {
            Debug.Log("moveDirection est zéro - pas de mouvement");
        }
    }

    private void Raycast()
    {
        if (controller == null)
        {
            Debug.LogWarning("Controller est null dans Raycast");
            return;
        }

        Vector3 rayOrigin = controller.transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hitInfo, 10f))
        {
            Debug.DrawRay(rayOrigin, Vector3.down * hitInfo.distance, Color.red);

            // Calculer la direction de la pente
            Vector3 slopeDirection = Vector3.ProjectOnPlane(Vector3.down, hitInfo.normal).normalized;

            // Alternative : utiliser Reflect (votre méthode originale)
            // moveDirection = Vector3.Reflect(Vector3.down, hitInfo.normal);

            // Je recommande ProjectOnPlane car c'est plus prévisible pour les pentes
            moveDirection = slopeDirection;

            // Debug de l'angle de la pente
            float slopeAngle = Vector3.Angle(hitInfo.normal, Vector3.up);
            Debug.Log($"Angle de la pente: {slopeAngle}°, Normal: {hitInfo.normal}, Direction: {moveDirection}");
        }
        //else
        //{
        //    moveDirection = Vector3.zero;
        //    Debug.LogWarning("Raycast n'a rien touché - pas de surface détectée");
        //}
    }
}