using UnityEngine;

public class BubbleGun : MonoBehaviour {

    [SerializeField] GameObject bubblePrefab;
    [SerializeField] Transform bubbleSpawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Shot() {
        Instantiate(bubblePrefab, bubbleSpawnPoint.position, bubbleSpawnPoint.rotation);
    }
}
