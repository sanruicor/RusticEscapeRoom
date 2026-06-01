using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DoorPanelButton : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private int index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HasBeenTouched(SelectEnterEventArgs args) {
        Debug.Log("[DoorPanelButton] HasBeenTouched");
        //TODO Cambiar a cor do botón, cambiando o material do MeshRenderer
        //Ademais debo levar conta do índice asociado ó material seleccionado
        //para poder cotexar o código do DoorPanel co código do PuzzleBoard
        Material material;

        GameManager.instance.NextMaterial(ref index, out material);

        if(meshRenderer == null) {
            meshRenderer = GetComponentInChildren<MeshRenderer>();
        }
        meshRenderer.material = material;

        GameManager.instance.TestColorKey();
    }

    internal int GetColorIndex()
    {
        return index;
    }
}
