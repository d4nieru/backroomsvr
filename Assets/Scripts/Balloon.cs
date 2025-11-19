using UnityEngine;

public class Balloon : MonoBehaviour
{
    public GameObject popEffect;
    public AudioClip popSound;
    public GameObject keyPrefab;

    private bool popped = false;
    private bool willSpawnKey = false;
    private static bool keyAssigned = false;

    void Start()
    {
        if (!keyAssigned)
        {
            var all = FindObjectsByType<Balloon>(FindObjectsSortMode.None);
            if (all != null && all.Length > 0)
            {
                var chosen = all[Random.Range(0, all.Length)];
                chosen.willSpawnKey = true;
                keyAssigned = true;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (popped) return;

        if (collision.gameObject.CompareTag("Pin"))
        {
            popped = true;
            Pop();
        }
    }

    void Pop()
    {
        if (popEffect)
            Instantiate(popEffect, transform.position, Quaternion.identity);

        if (popSound)
            AudioSource.PlayClipAtPoint(popSound, transform.position);

        if (willSpawnKey && keyPrefab)
            Instantiate(keyPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
