using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DoorHandle : XRSimpleInteractable
{
    [Header("Puerta")]
    [SerializeField] private DoorHinge door;
    [SerializeField] private Rigidbody doorBody;

    [Header("Arrastre")]
    [SerializeField] private float pullStrength = 300f;
    [SerializeField] private float pullDamping = 60f;
    [SerializeField] private float maxForce = 200f;
    [Tooltip("Distancia a la que se suelta el pomo automáticamente.")]
    [SerializeField] private float releaseDistance = 0.6f;

    [Header("Háptica")]
    [SerializeField] private float hoverAmplitude = 0.15f;
    [SerializeField] private float dragHapticScale = 0.15f;
    [SerializeField] private float lockedAmplitude = 0.3f;
    [SerializeField] private float hapticInterval = 0.05f;

    private VRRigSetup rig;
    private IXRSelectInteractor holder;
    private Transform handAttach;
    private VRHand hand;
    private bool hasHand;
    private float nextHapticTime;

    protected override void Awake()
    {
        base.Awake();

        rig = FindFirstObjectByType<VRRigSetup>();
        if (door == null) door = GetComponentInParent<DoorHinge>();
        if (doorBody == null && door != null) doorBody = door.GetComponent<Rigidbody>();

        if (doorBody == null)
            Debug.LogError("DoorHandle: no encuentro el Rigidbody de la puerta.", this);
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);

        if (!isSelected && rig != null && rig.TryGetHand(args.interactorObject.transform, out VRHand h))
            HapticFeedback.Send(h, hoverAmplitude, 0.05f);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        holder = args.interactorObject;
        handAttach = holder.GetAttachTransform(this);
        hasHand = rig != null && rig.TryGetHand(holder.transform, out hand);

        if (doorBody != null) doorBody.WakeUp();
        if (hasHand) HapticFeedback.Send(hand, 0.5f, 0.1f);
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        holder = null;
        handAttach = null;
        hasHand = false;
    }

    private void FixedUpdate()
    {
        if (holder == null || handAttach == null || doorBody == null) return;

        Vector3 point = transform.position;
        Vector3 error = handAttach.position - point;

        if (error.magnitude > releaseDistance)
        {
            interactionManager.SelectExit(holder, this);
            return;
        }

        // Fuerza tipo muelle amortiguado hacia la mano
        Vector3 pointVelocity = doorBody.GetPointVelocity(point);
        Vector3 force = error * pullStrength - pointVelocity * pullDamping;
        force = Vector3.ClampMagnitude(force, maxForce);
        doorBody.AddForceAtPosition(force, point, ForceMode.Force);

        SendDragHaptics();
    }

    private void SendDragHaptics()
    {
        if (!hasHand || Time.time < nextHapticTime) return;

        float amplitude = (door != null && door.IsLocked)
            ? lockedAmplitude
            : Mathf.Clamp01(doorBody.angularVelocity.magnitude * dragHapticScale);

        if (amplitude > 0.02f)
        {
            HapticFeedback.Send(hand, amplitude, hapticInterval);
            nextHapticTime = Time.time + hapticInterval;
        }
    }
}