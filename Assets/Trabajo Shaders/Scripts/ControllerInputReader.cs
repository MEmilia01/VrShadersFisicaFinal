using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerInputReader : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f)] private float pressThreshold = 0.6f;

    // Eventos
    public event Action<VRHand> PrimaryButtonPressed;

    // Acciones creadas por código
    private InputAction leftTrigger, rightTrigger;
    private InputAction leftGrip, rightGrip;
    private InputAction leftPrimary, rightPrimary;
    private InputAction leftStick, rightStick;

    private void Awake()
    {
        leftTrigger = new InputAction("LeftTrigger", InputActionType.Value, "<XRController>{LeftHand}/trigger");
        rightTrigger = new InputAction("RightTrigger", InputActionType.Value, "<XRController>{RightHand}/trigger");

        leftGrip = new InputAction("LeftGrip", InputActionType.Value, "<XRController>{LeftHand}/grip");
        rightGrip = new InputAction("RightGrip", InputActionType.Value, "<XRController>{RightHand}/grip");

        leftPrimary = new InputAction("LeftPrimary", InputActionType.Button, "<XRController>{LeftHand}/primaryButton");
        rightPrimary = new InputAction("RightPrimary", InputActionType.Button, "<XRController>{RightHand}/primaryButton");

        leftStick = new InputAction("LeftStick", InputActionType.Value, "<XRController>{LeftHand}/thumbstick");
        rightStick = new InputAction("RightStick", InputActionType.Value, "<XRController>{RightHand}/thumbstick");
    }

    private void OnEnable()
    {
        leftTrigger.Enable(); rightTrigger.Enable();
        leftGrip.Enable(); rightGrip.Enable();
        leftPrimary.Enable(); rightPrimary.Enable();
        leftStick.Enable(); rightStick.Enable();

        leftPrimary.performed += OnLeftPrimary;
        rightPrimary.performed += OnRightPrimary;
    }

    private void OnDisable()
    {
        leftPrimary.performed -= OnLeftPrimary;
        rightPrimary.performed -= OnRightPrimary;

        leftTrigger.Disable(); rightTrigger.Disable();
        leftGrip.Disable(); rightGrip.Disable();
        leftPrimary.Disable(); rightPrimary.Disable();
        leftStick.Disable(); rightStick.Disable();
    }

    private void OnLeftPrimary(InputAction.CallbackContext ctx) => PrimaryButtonPressed?.Invoke(VRHand.Left);
    private void OnRightPrimary(InputAction.CallbackContext ctx) => PrimaryButtonPressed?.Invoke(VRHand.Right);

    // Lecturas analógicas (0 a 1)
    public float GetTrigger(VRHand hand) =>
        (hand == VRHand.Left ? leftTrigger : rightTrigger).ReadValue<float>();

    public float GetGrip(VRHand hand) =>
        (hand == VRHand.Left ? leftGrip : rightGrip).ReadValue<float>();

    public Vector2 GetThumbstick(VRHand hand) =>
        (hand == VRHand.Left ? leftStick : rightStick).ReadValue<Vector2>();

    // Lecturas digitales
    public bool IsTriggerPressed(VRHand hand) => GetTrigger(hand) >= pressThreshold;
    public bool IsGripPressed(VRHand hand) => GetGrip(hand) >= pressThreshold;
}