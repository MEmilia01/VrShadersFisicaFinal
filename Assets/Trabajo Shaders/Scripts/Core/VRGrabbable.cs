using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class VRGrabbable : XRGrabInteractable
{
    [Header("Feedback háptico")]
    [SerializeField] private float hoverAmplitude = 0.15f;
    [SerializeField] private float hoverDuration = 0.05f;
    [SerializeField] private float grabAmplitude = 0.5f;
    [SerializeField] private float grabDuration = 0.1f;

    [Header("Volver a su sitio")]
    [SerializeField] private bool returnToStartOnRelease = true;
    [SerializeField] private float returnDelay = 8f;

    public bool IsHeld => isSelected;
    public VRHand? HeldBy { get; private set; }

    public event Action<VRHand> Grabbed;
    public event Action<VRHand> Released;

    private VRRigSetup rig;
    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Coroutine returnRoutine;

    protected override void Awake()
    {
        base.Awake();
        rig = FindFirstObjectByType<VRRigSetup>();
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        if (!isSelected && TryGetHand(args.interactorObject, out VRHand hand))
            HapticFeedback.Send(hand, hoverAmplitude, hoverDuration);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        if (returnRoutine != null)
        {
            StopCoroutine(returnRoutine);
            returnRoutine = null;
        }

        if (TryGetHand(args.interactorObject, out VRHand hand))
        {
            HeldBy = hand;
            HapticFeedback.Send(hand, grabAmplitude, grabDuration);
            Grabbed?.Invoke(hand);
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        if (HeldBy.HasValue)
        {
            VRHand hand = HeldBy.Value;
            HeldBy = null;
            Released?.Invoke(hand);
        }

        if (returnToStartOnRelease && !isSelected)
            returnRoutine = StartCoroutine(ReturnToStart());
    }

    private IEnumerator ReturnToStart()
    {
        yield return new WaitForSeconds(returnDelay);
        if (isSelected) yield break;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        transform.SetPositionAndRotation(startPosition, startRotation);
        returnRoutine = null;
    }

    private bool TryGetHand(IXRInteractor interactor, out VRHand hand)
    {
        hand = VRHand.Left;
        if (interactor == null) return false;

        // Primero, la lateralidad que declara el propio interactor (vale para manos y mandos)
        switch (interactor.handedness)
        {
            case InteractorHandedness.Left:
                hand = VRHand.Left;
                return true;
            case InteractorHandedness.Right:
                hand = VRHand.Right;
                return true;
        }

        // Si no la declara, buscamos por jerarquía como antes
        return rig != null && rig.TryGetHand(interactor.transform, out hand);
    }
}