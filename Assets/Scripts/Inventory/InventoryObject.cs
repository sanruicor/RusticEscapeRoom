using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class InventoryObject : MonoBehaviour
{
    [SerializeField] private GameObject worldMesh;
    [SerializeField] private GameObject inventoryMesh;
    [SerializeField] Collider[] colliders;
    private XRGrabInteractable grab;
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(CheckForInventory);  //? es un evento de Unity
    }

    private void CheckForInventory(SelectEnterEventArgs arg0)
    {
        if (InventoryManager.instance.IsInventoryActive)
        {
            PutIntoInventory();
        }
    }

    public void PutIntoInventory()
    {
        worldMesh.SetActive(false);
        inventoryMesh.SetActive(true);
        grab.enabled = false;
        foreach (Collider c in colliders)
        {
            c.enabled = false;
        }
        rb.isKinematic = true;
        InventoryManager.instance.AddToInventory(this);
    }

    public void PutIntoWorld()
    {
        worldMesh.SetActive(true);
        inventoryMesh.SetActive(false);
        grab.enabled = true;
        foreach (Collider c in colliders)
        {
            c.enabled = true;
        }
        rb.isKinematic = false;
    }

    public void Show()
    {
        inventoryMesh.SetActive(true);
    }

    public void Hide()
    {
        inventoryMesh.SetActive(false);
    }
}
