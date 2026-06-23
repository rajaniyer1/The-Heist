using UnityEngine;

public class camera : MonoBehaviour
{
    public PanelsManager panelsManager;
    float rotation;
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
        rotation -= Input.GetAxis("Mouse Y") * 3;

            rotation = Mathf.Clamp(rotation, -90, 90);
            transform.localRotation = Quaternion.Euler(rotation, 0, 0);
        
    }
}
