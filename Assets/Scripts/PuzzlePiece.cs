using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


public class PuzzlePiece : MonoBehaviour {
    private MeshRenderer meshRenderer;
    private XRGrabInteractable xrgi;
    private InteractionLayerMask handsEnabledLayerMask;
    [SerializeField]private InteractionLayerMask handsDisabledLayerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        xrgi = GetComponent<XRGrabInteractable>();
        handsEnabledLayerMask = xrgi.interactionLayers;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetMaterial(Material material) {
        if(meshRenderer == null) {
            meshRenderer = GetComponent<MeshRenderer>();
        }
        meshRenderer.material = material;
    }

    public void SelectEntered(SelectEnterEventArgs args) {
        //Teño que comprobar se a interacción é con un socket. 
        // So nese caso se fai o cambio na interacción coa man
        if(args.interactorObject is XRSocketInteractor) {
            //Buscamos o compoñente PuzzleSocket
            PuzzleSocket ps = ((XRSocketInteractor)args.interactorObject).GetComponent<PuzzleSocket>();
            if( ! ps.puzzleBoard.IsOnHand) {
                 SetHandInteraction(false);
            }
        }
    }

    public void SetHandInteraction(bool interactionAllowed) {
        if(interactionAllowed) {
            xrgi.interactionLayers = handsEnabledLayerMask; 
        } else {            
            xrgi.interactionLayers = handsDisabledLayerMask;
        }
    }
}
