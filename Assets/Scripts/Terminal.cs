using UnityEngine;

public class Terminal : MonoBehaviour
{
    public GameManager gameManager;
    public string specificOrb;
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

        if (other.CompareTag("Player"))
        {
            if (gameManager.orbTag == specificOrb) {
                gameManager.returnOrb();

            }

        }
    }
}
