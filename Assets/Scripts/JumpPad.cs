using UnityEngine;

public class JumpPad : MonoBehaviour
{

    public float forceUp = 15f;
    public float forceForward = 15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
       
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if(rb != null)
            {
                rb.linearVelocity = Vector3.zero;

                rb.AddForce(transform.up * forceUp + transform.forward * forceForward, ForceMode.Impulse);
            }
        
    }
}
