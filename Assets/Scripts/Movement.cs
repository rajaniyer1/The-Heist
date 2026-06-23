using UnityEngine;

public class Movement : MonoBehaviour
{
    public bool canJump;
    Rigidbody rb;
    private float speed;
    public GameManager gameManager;
   
    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }
    private float jumpSpeed;

    public float JumpSpeed
    {
        get { return jumpSpeed; }
        set { jumpSpeed = value; }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Speed = 600;
        JumpSpeed = 5;
        canJump = true;
       
    }

    // Update is called once per frame
    void Update()
    {
        
        if (canJump && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * JumpSpeed, ForceMode.Impulse);
            canJump = false;
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        float verticalVelocity = collision.relativeVelocity.magnitude;
        if (verticalVelocity > 18f)
        {
            gameManager.loseLife();
        }
            canJump = true;
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Health"))
        {
            gameManager.lives++;
            Destroy(other.gameObject);
        }  
    }

    private void FixedUpdate()
    {

        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(transform.forward * Speed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(-transform.right * Speed);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(-transform.forward * Speed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(transform.right * Speed);
        }

       
    }
    

    
}
