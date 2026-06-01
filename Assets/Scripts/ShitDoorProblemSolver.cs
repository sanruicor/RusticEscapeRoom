using UnityEngine;

public class ShitDoorProblemSolver : MonoBehaviour
{
    public BoxCollider fullSizeCollider;
    public BoxCollider smallCollider;

    public void DoorGrabbedStatusChanged (bool isGrabbed)
    {
        fullSizeCollider.enabled = !isGrabbed;
        smallCollider.enabled = isGrabbed;
    }
}
