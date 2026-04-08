using UnityEngine;

public class pokeball : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public float breakForce = 5f; 
    public GameObject inside;


    void OnCollisionEnter(Collision collision)
    {
        float impactForce = collision.impulse.magnitude;
        Debug.Log(impactForce);

        if (impactForce > breakForce)
        {
            Vector3 pos = transform.position + new Vector3(0, 3f, 0);
            Instantiate(inside, pos, Quaternion.identity);
            Destroy(gameObject);
            
        }
    }
}
