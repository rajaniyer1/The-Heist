using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject portal;
    bool flash = false;
    public Transform spawn;
    public GameObject health;
    public Transform[] healthSpawnPoints;
    public GameObject finalTerminal;
    public Transform player;
    public Drone drone1;
    public Drone drone2;
    public Drone drone3;
    public Transform holdingPoint;
    public Transform drone1spawn;
    public Transform drone2spawn;
    public Transform drone3spawn;
    float timer = 0;

    public bool hasOrb;
    public int orbsReturned;
    public GameObject currentOrb;
    public PanelsManager panelsManager;
    public string orbTag;
    public int alertLevel = 0;
    public int lives = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        portal.SetActive(false);
        finalTerminal.SetActive(false);
        InvokeRepeating("SpawnHealth", 30f, 20f);
    }

    // Update is called once per frame
    void Update()
    {
        if(flash == true)
        {
            timer += Time.deltaTime;
            if(timer >= 0.5f)
            {
                timer = 0;

                if(RenderSettings.ambientLight == Color.red)
                {
                    RenderSettings.ambientLight = Color.black;
                }
                else
                {
                    RenderSettings.ambientLight = Color.red;
                }
            }
        }
    }
    public void SpawnHealth()
    {
        int spawn = Random.Range(0, healthSpawnPoints.Length);
        Instantiate(health, healthSpawnPoints[spawn].position, Quaternion.identity);
    }
    public void PickupOrb(GameObject orb)
    {
        ParticleSystem particles = orb.GetComponentInChildren<ParticleSystem>();
        if(particles != null)
        {
            particles.Stop();
        }        
        Rigidbody rb = orb.GetComponent<Rigidbody>();
        Collider collider = orb.GetComponent<Collider>();
        if (rb != null)
            rb.isKinematic = true;
        if (hasOrb)
        {
            return;
        }
        if(collider != null)
        {
            collider.enabled = false;
        }

        hasOrb = true;
        currentOrb = orb;
        orbTag = orb.tag;
        orb.transform.SetParent(holdingPoint);
        orb.transform.localPosition = Vector3.zero;
        orb.transform.localScale = Vector3.one * 0.5f;
    }
    public void returnOrb()
    {
        if(!hasOrb)
            { return; }
        Destroy(currentOrb);
        currentOrb = null;
        hasOrb = false;
        orbsReturned++;
        alertLevel++;
        

        if (orbsReturned >= 5)
        {
            
            finalTerminal.SetActive(true);
        }
        if(alertLevel == 1)
        {
            //RenderSettings.ambientLight = Color.white;
            

        }
        if(alertLevel == 2)
        {
            drone1.active = true;
            drone1.speed = 6.5f;
        }
        if(alertLevel == 3)
        {
            
            drone2.active = true;
            drone2.speed = 7.5f;
            drone1.speed = 7.5f;
            RenderSettings.ambientLight = Color.gray;
            panelsManager.alertText.color = Color.yellow;
            


        }
        if(alertLevel == 4)
        {
            
            drone3.active = true;
            drone3.speed = 9f;
            drone1.speed = 9f;
            drone2.speed = 9f;
            panelsManager.alertText.color = Color.yellow;


        }
        if(alertLevel == 5)
        {
            
            
            flash = true;
            panelsManager.alertText.color = Color.red;

        }

        
        
    }

    public void loseLife()
    {
        lives--;
        player.position = spawn.position;
        drone1.transform.position = drone1spawn.position;
        drone2.transform.position = drone2spawn.position;
        drone3.transform.position = drone3spawn.position;       
        if(lives <= 0)
        {
            lives = 0;
            panelsManager.lose();
        }
    }

    
}
