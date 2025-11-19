using UnityEngine;
using System.Collections;

public class MonsterBehaviour : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float minDistance = 4f;

    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerHead;

    [Header("Timing")]
    [SerializeField] private float scareDuration = 2f;
    [SerializeField] private float delayBetweenScares = 6f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string scareTrigger = "Scare";

    private int lastIndex = -1;
    private bool isActive = true;

    private void Start()
    {
        Debug.Log("<color=yellow>[Monster]</color> Système de jumpscare démarré.");
        StartCoroutine(ScareLoop());
    }

    private IEnumerator ScareLoop()
    {
        while (isActive)
        {
            if (animator != null)
            {
                Transform point = PickValidSpawnPoint();

                Debug.Log($"<color=cyan>[Monster]</color> Téléportation à : <b>{point.name}</b>");

                transform.position = point.position;
                transform.rotation = point.rotation;

                Debug.Log("<color=green>[Monster]</color> Animation de jumpscare déclenchée.");
                animator.SetTrigger(scareTrigger);

                yield return new WaitForSeconds(scareDuration);

                Debug.Log("<color=orange>[Monster]</color> Disparition du monstre.");
                gameObject.SetActive(false);

                yield return new WaitForSeconds(delayBetweenScares);

                Debug.Log("<color=grey>[Monster]</color> Réapparition possible… ");
                gameObject.SetActive(true);
            }
        }
    }

    private Transform PickValidSpawnPoint()
    {
        Transform finalPoint = null;
        int safety = 0;

        while (safety < 20)
        {
            safety++;
            Transform candidate = GetRandomSpawnPoint();

            Debug.Log($"[Monster] Test du point : {candidate.name}");

            // Vérification distance
            if (!PlayerIsFarEnough(candidate))
            {
                Debug.Log($"<color=red>[Monster]</color> REFUS → trop proche du joueur.");
                continue;
            }

            // Vérification regard
            if (!PlayerIsNotLookingAt(candidate))
            {
                Debug.Log($"<color=red>[Monster]</color> REFUS → le joueur regarde dans la direction.");
                continue;
            }

            Debug.Log($"<color=lime>[Monster]</color> ACCEPTÉ → {candidate.name}");
            finalPoint = candidate;
            break;
        }

        if (finalPoint == null)
        {
            Debug.LogWarning("<color=red>[Monster]</color> Aucun point valide trouvé, utilisation du dernier.");
            finalPoint = spawnPoints[Mathf.Max(0, lastIndex)];
        }

        return finalPoint;
    }

    private Transform GetRandomSpawnPoint()
    {
        int newIndex;

        do
        {
            newIndex = Random.Range(0, spawnPoints.Length);
        }
        while (newIndex == lastIndex && spawnPoints.Length > 1);

        lastIndex = newIndex;

        return spawnPoints[newIndex];
    }

    private bool PlayerIsFarEnough(Transform spawnPoint)
    {
        float dist = Vector3.Distance(player.position, spawnPoint.position);
        Debug.Log($"[Monster] Distance au joueur : {dist:F2}m");

        return dist >= minDistance;
    }

    private bool PlayerIsNotLookingAt(Transform spawnPoint)
    {
        Vector3 dir = (spawnPoint.position - playerHead.position).normalized;
        float dot = Vector3.Dot(playerHead.forward, dir);

        Debug.Log($"[Monster] Dot (regard) : {dot:F2}");

        return dot < 0.3f;
    }
}
