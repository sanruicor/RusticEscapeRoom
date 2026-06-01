using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


public class Locker : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    private RigidbodyConstraints startConstraints;
    [SerializeField] private XRGrabInteractable grab;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public enum LockStatus { Lock, Unlock };

    //* creamos el EVENTO de Unity
    [Serializable]
    public class OnLockedStatusChangedEvent : UnityEvent<Locker, LockStatus>{};
    public OnLockedStatusChangedEvent onLockedStatusChanged;  //* esto es un objeto declarado pero no instanciado
    
    private bool firstUpdate = true;

    void Awake()
    {
        //* instanciamos el evento y ya queda todo listo para que otras clases se puedan suscribir a este evento
        onLockedStatusChanged = new OnLockedStatusChangedEvent();
    }

    void Start()
    {
        startConstraints = rb.constraints;
        startPosition = transform.position;
        startRotation = transform.rotation;
        Lock();
    }

    void Update()
    {
        // Necesitamos esta llamada a Lock() en el primer frame para 
        // que los objetos que están dentro del contenedor reciban el evento onLockedStatusChanged
        if (firstUpdate)
        {
            Lock();
            firstUpdate = false;
        }
    }

    public void Lock()
    {
        grab.enabled = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        transform.position = startPosition;
        transform.rotation = startRotation;

        //* invocamos el evento
        onLockedStatusChanged?.Invoke(this, LockStatus.Lock);
    }

    public void Unlock()
    {
        grab.enabled = true;
        rb.constraints = startConstraints;

        //* invocamos el evento
        onLockedStatusChanged?.Invoke(this, LockStatus.Unlock);
    }
}
