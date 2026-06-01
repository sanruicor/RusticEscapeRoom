using System;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LightSwitch : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;
    private RigidbodyConstraints startRbConstraints;
    public Transform onPose;
    public Transform offPose;
    public GameObject lightBulb;

    //* Creamos un evento que va a tener un stado del switch
    public enum SwitchStatus { On, Off };
    public UnityEvent<LightSwitch, SwitchStatus> lightSwitchStatusChanged;

    public SwitchStatus Status
    {
        get => lightBulb.activeSelf ? SwitchStatus.On : SwitchStatus.Off;
    }

    void Awake()
    {
        lightSwitchStatusChanged = new UnityEvent<LightSwitch, SwitchStatus>(); //* inicializamos el evento
    }

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        startRbConstraints = rb.constraints;

        grab.selectEntered.AddListener(SwitchGrabbed);
        grab.selectExited.AddListener(SwitchReleased);
    }

    void Update()
    {

    }

    private void SwitchGrabbed(SelectEnterEventArgs args)
    {
        rb.constraints = startRbConstraints;
    }

    private void SwitchReleased(SelectExitEventArgs args)
    {
        Debug.Log("[LightSwitch] SwitchReleased" + transform.parent.gameObject.name);

        if (transform.localEulerAngles.x >= 0 && transform.localEulerAngles.x < 180f)
        {
            transform.rotation = onPose.rotation;
            transform.position = onPose.position;
            lightBulb.SetActive(true);
            //* invocamos el evento pasándole el estado on del switch
            lightSwitchStatusChanged.Invoke(this, SwitchStatus.On);
        }
        else
        {
            transform.rotation = offPose.rotation;
            transform.position = offPose.position;
            lightBulb.SetActive(false);
            //* invocamos el evento pasándole el estado off del switch
            lightSwitchStatusChanged.Invoke(this, SwitchStatus.Off);
        }
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }
}
