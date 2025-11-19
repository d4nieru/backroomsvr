using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Jump;

public class BouncingJumpController : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private JumpProvider jumpProvider;
    [SerializeField] private CharacterController characterController;

    [Header("Paramètres de rebond")]
    [SerializeField] private float initialJumpForce = 5f;
    [SerializeField] private float bounceMultiplier = 0.6f; // Réduction de la force à chaque rebond
    [SerializeField] private float minBounceForce = 0.5f; // Force minimale pour arrêter les rebonds
    [SerializeField] private float gravity = 9.81f;

    [Header("Zone de rebond")]
    [SerializeField] private string bounceZoneTag = "BounceZone";

    //private bool isJumping = false;
    private bool isBouncing = false;
    private float currentVerticalVelocity = 0f;
    private float currentBounceForce;

    private void Start()
    {
        if (jumpProvider == null)
            jumpProvider = GetComponent<JumpProvider>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        currentBounceForce = initialJumpForce;

        // S'abonner aux événements du Jump Provider si disponible
        if (jumpProvider != null)
        {
            // Note: XR Toolkit 3.2 peut avoir des événements différents
            // Adaptez selon votre version exacte
        }
    }

    private void Update()
    {
        if (isBouncing)
        {
            HandleBouncing();
        }
    }

    // Appelez cette méthode quand le joueur entre dans une zone de rebond
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(bounceZoneTag) && !isBouncing)
        {
            StartBouncing();
        }
    }

    public void StartBouncing()
    {
        isBouncing = true;
        currentBounceForce = initialJumpForce;
        currentVerticalVelocity = currentBounceForce;
    }

    private void HandleBouncing()
    {
        // Appliquer la gravité
        currentVerticalVelocity -= gravity * Time.deltaTime;

        // Déplacer le personnage
        Vector3 movement = new Vector3(0, currentVerticalVelocity, 0) * Time.deltaTime;

        if (characterController != null)
        {
            characterController.Move(movement);

            // Vérifier si on touche le sol
            if (characterController.isGrounded && currentVerticalVelocity < 0)
            {
                // Rebondir
                currentBounceForce *= bounceMultiplier;

                if (currentBounceForce < minBounceForce)
                {
                    // Arrêter les rebonds
                    StopBouncing();
                }
                else
                {
                    // Continuer à rebondir
                    currentVerticalVelocity = currentBounceForce;
                }
            }
        }
    }

    private void StopBouncing()
    {
        isBouncing = false;
        currentVerticalVelocity = 0f;
        currentBounceForce = initialJumpForce;
    }

    // Méthode alternative pour déclencher le rebond depuis un événement
    public void TriggerBounce()
    {
        if (!isBouncing)
        {
            StartBouncing();
        }
    }
}