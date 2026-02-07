using UnityEngine;

public class PushObject : MonoBehaviour
{
    Rigidbody rb;
    public float forcePower = 300f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * forcePower, ForceMode.Impulse);
        }
    }
}
