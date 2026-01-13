using UnityEngine;
using UnityEngine.Audio;

public class MonsterPatrol : MonoBehaviour
{
    [Header("Path Settings")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool lookToDirection = true;

    [SerializeField] private AudioClip monsterFootstep;

    private int currentIndex = 0;
    private int direction = 1; // 1 = forward, -1 = backward

    private float footstepTimer = 0f;
    [SerializeField] private float footstepInterval = 0.6f;

    private Animator animator;
    private AudioSource audioSource;

    private void Start()
    {
        animator = GetComponent<Animator>();

        audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.maxDistance = 35f;
        audioSource.minDistance = 1f;

        if (animator != null)
        {
            animator.Play("Walking");
        }
    }

    private void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];

        // Avancer vers le point cible
        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        // Gestion des pieds
        footstepTimer += Time.deltaTime;
        if (footstepTimer >= footstepInterval)
        {
            footstepTimer = 0f;

            if (monsterFootstep != null)
            {
                audioSource.transform.position = transform.position;

                audioSource.PlayOneShot(monsterFootstep);
            }
        }

        // Tourner vers la direction du mouvement
        if (lookToDirection)
        {
            Vector3 dir = target.position - transform.position;
            dir.y = 0;
            if (dir.magnitude > 0.1f)
            {
                transform.rotation = Quaternion.Lerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    10f * Time.deltaTime
                );
            }
        }

        // Si le point est atteint → on passe au suivant
        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentIndex += direction;

            // Si on atteint un bout → on inverse le sens
            if (currentIndex >= waypoints.Length - 1 || currentIndex <= 0)
            {
                direction *= -1;
            }
        }
    }
}
