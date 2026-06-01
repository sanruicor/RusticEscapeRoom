using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SmartObject : MonoBehaviour
{
    private XRGrabInteractable grab;
    private MeshRenderer meshRenderer;
    private MeshRenderer[] childrenMeshRendererArray;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        meshRenderer = GetComponent<MeshRenderer>();
        childrenMeshRendererArray = GetComponentsInChildren<MeshRenderer>();
    }

    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("[SmartObject] OnTriggerEnter " + other.gameObject.name);
        LockerReference lr = other.GetComponent<LockerReference>();
        if (lr == null) return;

        //* nos suscribimos al evento al meter el objeto
        lr.locker.onLockedStatusChanged.AddListener(ChangeLockStatus);
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("[SmartObject] OnTriggerExit " + other.gameObject.name);
        LockerReference lr = other.GetComponent<LockerReference>();
        if (lr == null) return;

        //* dejamos de estar suscritos al evento cuando sacamos el objeto
        lr.locker.onLockedStatusChanged.RemoveListener(ChangeLockStatus);
    }

    private void ChangeLockStatus(Locker locker, Locker.LockStatus status)
    {
        Debug.Log("[SmartObject] ChangeLockStatus " + status);
        
        // Habilitamos o desabilitamos el XRGabInteractable y elos MeshRenderer, según corresponda
        if (status == Locker.LockStatus.Lock)
        {
            grab.enabled = false;
            ChangeMeshRendererEnabled(false);
        }
        else
        {
            grab.enabled = true;
            ChangeMeshRendererEnabled(true);
        }
    }

    private void ChangeMeshRendererEnabled(bool enabled)
    {
        if (meshRenderer != null)
        {
            meshRenderer.enabled = enabled;
        }
        foreach (MeshRenderer mr in childrenMeshRendererArray)
        {
            mr.enabled = enabled;
        }
    }
}
