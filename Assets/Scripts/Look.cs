using UnityEngine;

public class Look : MonoBehaviour
{
    public PanelsManager panelsManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0)
        {
            return;
        }
        transform.Rotate(0, Input.GetAxis("Mouse X") * 3, 0);
    }
}
