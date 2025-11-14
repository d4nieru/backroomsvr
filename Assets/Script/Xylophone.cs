using UnityEngine;

public class Xylophone : MonoBehaviour
{
    public AudioClip PlaySound;

    void Start()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Baton"))
        {
            Song();
        }
    }

    void Song()
    {
        if (PlaySound)
            AudioSource.PlayClipAtPoint(PlaySound, transform.position);
    }
}
