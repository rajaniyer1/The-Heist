 using UnityEngine;

public class Drone : MonoBehaviour
{
    public float offset = 90f;
    public Transform player;
    public GameManager gameManager;
    public float speed = 3f;

    public bool active;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!active) return;

        Vector3 playerposition = player.position;
    

        transform.position += (playerposition - transform.position).normalized * speed * Time.deltaTime;

        transform.eulerAngles = new Vector3(0, player.eulerAngles.y + offset, 0);

    }
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        gameManager.loseLife();
    }
}
}
