using UnityEngine;

public class DoorPanel : MonoBehaviour
{
    [SerializeField] private GameObject[] redLights;
    [SerializeField] private GameObject[] greenLights;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        //Poñer en bermello as tres luces do panel
        foreach(GameObject light in redLights) {
            light.SetActive(true);
        }
        foreach(GameObject light in greenLights) {
            light.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetRedLight(int index) {
        //Poñer en bermello a luz indicada por index
        if(index >= 0 && index <= redLights.Length && index <= greenLights.Length) {
            redLights[index].SetActive(true);
            greenLights[index].SetActive(false);
        }       
    }

    
    public void SetGreenLight(int index)
    {
        //Poñer en verde a luz indicada por index
        if(index >= 0 && index <= redLights.Length && index <= greenLights.Length) {
            redLights[index].SetActive(false);
            greenLights[index].SetActive(true);
        }   
    }
}
