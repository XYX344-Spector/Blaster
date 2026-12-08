using UnityEngine;

public class DustSpawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject DustGameObject;
    public Transform feet;
    public float speedThreshold = 3f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent <Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocity.magnitude > speedThreshold){
            Instantiate (DustGameObject, feet.position, Quaternion.identity);
        }
    }
}
