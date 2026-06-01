using UnityEngine;

public class EinsteinPortrait : MonoBehaviour {
    [SerializeField] Rigidbody rb;
    private int bubbleHits = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)  {
        Debug.Log("[EinsteinPortrait] colision detectada");
        if(collision.collider.CompareTag("Bubble")) {
            Debug.Log("[EinsteinPortrait] burbulla detectada");
            bubbleHits++;
            if(bubbleHits == 2)  {
                //Avisamos ó GameManager de que o segundo problema está resolto
                GameManager.instance.EinsteinPortaitSolved();
                //Facemos que o retrato caia
                rb.useGravity = true;
                rb.constraints = RigidbodyConstraints.None;
            } 

        }
    }
}
