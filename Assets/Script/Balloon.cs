using UnityEngine;

public class Balloon : MonoBehaviour
{
    public GameObject popEffect;
    public AudioClip popSound;  
    private bool popped = false;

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

        Destroy(gameObject);
    }
}
