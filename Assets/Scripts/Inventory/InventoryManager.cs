using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    [SerializeField] private GameObject inventoryRig;
    [SerializeField] private Transform rigAttach;
    [SerializeField] InputActionReference toggleInventoryActionReference;
    [SerializeField] InputActionReference shiftInventotyActionReference;
    [SerializeField] InputActionReference releaseObjectActionReference;
    [Tooltip("Lista de componentes que se deshabilitan al habilitar el inventario y viceversa")]
    [SerializeField] MonoBehaviour[] componentsToDisable;
    private bool isInventoryActive = false;
    public bool IsInventoryActive => isInventoryActive;
    private List<InventoryObject> inventory;
    private int currentInventoryIndex;
    private bool shiftEnabled = true;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        toggleInventoryActionReference.action.performed += ToggleInventory;
        releaseObjectActionReference.action.performed += ReleaseObject;
        inventory = new List<InventoryObject>();
        currentInventoryIndex = -1;         // Vale -1 porque el inventario está vacío
    }

    private void ReleaseObject(InputAction.CallbackContext context)
    {
        if (inventory.Count == 0)
        {
            return;
        }
        if (currentInventoryIndex < 0)
        {
            return;
        }

        inventory[currentInventoryIndex].transform.parent = null;
        inventory[currentInventoryIndex].PutIntoWorld();
        inventory.RemoveAt(currentInventoryIndex);
        if (currentInventoryIndex >= inventory.Count)
        {
            currentInventoryIndex = inventory.Count - 1;
        }
    }

    private void ToggleInventory(InputAction.CallbackContext context)
    {
        isInventoryActive = !isInventoryActive;
        inventoryRig.SetActive(isInventoryActive);

        foreach (MonoBehaviour mb in componentsToDisable)
        {
            mb.enabled = !isInventoryActive;
        }
    }

    void Update()
    {
        if (inventory.Count == 0)
        {
            return;
        }

        float shiftValue = shiftInventotyActionReference.action.ReadValue<float>();
        if (shiftEnabled && shiftValue > 0.3f)
        {
            currentInventoryIndex++;
            shiftEnabled = false;
            if (currentInventoryIndex >= inventory.Count)
            {
                currentInventoryIndex = inventory.Count - 1;
            }
            UpdateInventoryView();
        }
        else if (shiftEnabled && shiftValue < -0.3)
        {
            currentInventoryIndex--;
            shiftEnabled = false;
            if (currentInventoryIndex < 0)
            {
                currentInventoryIndex = 0;
            }
            UpdateInventoryView();
        }
        else if (Mathf.Abs(shiftValue) < 0.3)
        {
            // Una vez que el minijoystick se va lo suficientemente cerca del centro,
            // volvemos a habilitar su funcionamiento para poder ordenar el siguiente desplazamiento
            shiftEnabled = true;
        }

        //! otra opción sería que el inventario fuera en circular
        /*
            if (shiftEnabled && (shiftValue > 0.3f || shiftValue < -0.3))
            {
               shiftEnabled = false;
                // Definimos si sumamos 1 o restamos 1
                int paso = shiftValue > 0 ? 1 : -1;

                // Aplicamos la fórmula matemática para que el negativo también funcione
                currentInventoryIndex = (currentInventoryIndex + paso + inventory.Count) % inventory.Count;
                UpdateInventoryView();
            }
            else if (Mathf.Abs(shiftValue) < 0.3)
            {
                shiftEnabled = true;
            }
        */
    }

    public void AddToInventory(InventoryObject newInventoryObject)
    {
        newInventoryObject.transform.parent = inventoryRig.transform;
        newInventoryObject.transform.localPosition = rigAttach.localPosition;
        newInventoryObject.transform.localRotation = rigAttach.localRotation;
        inventory.Add(newInventoryObject);
        currentInventoryIndex = inventory.Count - 1;
        UpdateInventoryView();
    }

    private void UpdateInventoryView()
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (i == currentInventoryIndex)
            {
                inventory[i].Show();
            }
            else
            {
                inventory[i].Hide();
            }
        }
    }
}
