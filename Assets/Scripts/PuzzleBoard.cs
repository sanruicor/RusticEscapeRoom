using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class PuzzleBoard : MonoBehaviour {
    private XRSocketInteractor[] sockets;
    private bool isOnHand;
    public bool IsOnHand => isOnHand;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        sockets = GetComponentsInChildren<XRSocketInteractor>();
        if(sockets == null || sockets.Length == 0) {
            Debug.Log("[PuzzleBoard] Start non se atoparon os sockets");
        }
        isOnHand = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    public void Selected() {
        foreach(XRSocketInteractor xrsi in sockets) {
            List<IXRSelectInteractable> things = xrsi.interactablesSelected;
            if(things != null && things.Count != 0) {
                PuzzlePiece pp = ((XRBaseInteractable)things[0]).GetComponent<PuzzlePiece>();
                pp.SetHandInteraction(true);
            }
        }
        isOnHand = true;
    }
     
    public void Unselected() {
        foreach(XRSocketInteractor xrsi in sockets) {
            List<IXRSelectInteractable> things = xrsi.interactablesSelected;
            if(things != null && things.Count != 0) {
                PuzzlePiece pp = ((XRBaseInteractable)things[0]).GetComponent<PuzzlePiece>();
                pp.SetHandInteraction(false);
            }
        }
        isOnHand = false;
    }
}

