using UnityEngine;

public class DetectCollisionTrigger : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("COLLISION with: " + collision.gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER with: " + other.gameObject.name);
    }
}
