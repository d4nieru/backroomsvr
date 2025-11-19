using UnityEngine;

public class Door : MonoBehaviour
{

    private bool open = false;
    void OnCollisionEnter(Collision collision)
    {
        if (open) return;

        if (collision.gameObject.CompareTag("Key"))
        {
            open = true;
            Opened();
        }
    }

    void Opened()
    {
        Destroy(gameObject);
    }

}
