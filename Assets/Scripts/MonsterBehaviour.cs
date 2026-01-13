using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class MonsterBehaviour : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Timing")]
    [SerializeField] private float delayBetweenSpawns = 5f;

    [Header("Visual")]
    [SerializeField] private GameObject visualModel;

    [SerializeField] private VisualEffect teleportVFX;

    [SerializeField] private Transform player;

    [Header("Audio")]
    [SerializeField] private AudioClip scareSound;
    [SerializeField] private AudioSource audioSource; // doit être sur le monstre

    private Animator animator;

    private int lastIndex = -1;

    private void Start()
    {
        animator = GetComponent<Animator>();
        Debug.Log("<color=yellow>[Monster]</color> TP system started.");
        StartCoroutine(TpLoop());
    }

    private void FixedUpdate()
    {
        // Regarder le joueur (seulement en Y)
        Vector3 lookPos = player.position;
        lookPos.y = visualModel.transform.position.y;
        visualModel.transform.LookAt(lookPos);
    }

    private IEnumerator TpLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayBetweenSpawns);

            Transform point = GetNextSpawnPoint();

            Debug.Log($"<color=cyan>[Monster]</color> TP to <b>{point.name}</b>");

            // Déplacement
            visualModel.transform.position = point.position;
            visualModel.transform.rotation = point.rotation;

            // Rendre visible
            if (visualModel != null)
            {
                visualModel.SetActive(true);
            }

            if (animator != null)
            {
                Debug.Log("CA JOUUUUUUUUUUUEEE BIIIEEENG");
                animator.Play("MonsterScaringMode");
            }

            if (teleportVFX != null)
            {
                teleportVFX.transform.position = visualModel.transform.position;
                teleportVFX.Play();
            }

            // Jouer le son
            if (scareSound != null && audioSource != null)
            {
                audioSource.clip = scareSound;
                audioSource.Play();
                Debug.Log("<color=green>[Monster]</color> Sound played.");
            }
        }
    }

    private Transform GetNextSpawnPoint()
    {
        int index;

        // éviter répétition du même point
        do
        {
            index = Random.Range(0, spawnPoints.Length);
        }
        while (index == lastIndex && spawnPoints.Length > 1);

        lastIndex = index;
        return spawnPoints[index];
    }
}
