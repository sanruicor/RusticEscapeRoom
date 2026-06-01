using UnityEngine;

public class Bubble : MonoBehaviour {
    private float speed = 1f;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()  {
        transform.position += transform.forward * speed * Time.deltaTime; 
    }

    void OnCollisionEnter(Collision collision)  {
        Debug.Log("[Bubble] colision detectada");
        Destroy(gameObject);
    }
}
