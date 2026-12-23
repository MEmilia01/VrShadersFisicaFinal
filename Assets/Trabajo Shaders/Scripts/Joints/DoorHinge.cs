using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(HingeJoint))]
public class DoorHinge : MonoBehaviour
{
    [Header("Límites")]
    [SerializeField, Range(30f, 170f)] private float maxOpenAngle = 110f;
    [Tooltip("Actívalo si la puerta se abre hacia el lado contrario.")]
    [SerializeField] private bool invertDirection = false;

    [Header("Física")]
    [SerializeField] private float mass = 10f;
    [SerializeField] private float angularDamping = 1.5f;

    [Header("Detección de estado")]
    [SerializeField] private float openThreshold = 15f;
    [SerializeField] private float closedThreshold = 5f;

    [Header("Bloqueo")]
    [SerializeField] private bool startLocked = false;
    [Tooltip("Se desbloquea cuando el GameManager marque el texto como revelado.")]
    [SerializeField] private bool unlockOnTextRevealed = false;

    [Header("Seguridad")]
    [SerializeField] private float maxDisplacement = 0.15f;

    public bool IsOpen { get; private set; }
    public bool IsLocked { get; private set; }
    public bool HasBeenOpened { get; private set; }

    public float Angle => joint.angle;
    public float Openness => Mathf.Clamp01(Mathf.Abs(joint.angle) / maxOpenAngle);
    public float AngularSpeed => body.angularVelocity.magnitude;

    public event Action Opened;
    public event Action Closed;
    public event Action<bool> LockChanged;

    private HingeJoint joint;
    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        joint = GetComponent<HingeJoint>();
        body = GetComponent<Rigidbody>();

        startPosition = transform.position;
        startRotation = transform.rotation;

        body.isKinematic = false;
        body.useGravity = false;                       // eje vertical: la gravedad sobra
        body.constraints = RigidbodyConstraints.None;  // sin congelar ejes
        body.mass = mass;
        body.linearDamping = 2f;
        body.angularDamping = angularDamping;
        body.maxAngularVelocity = 6f;
        body.maxDepenetrationVelocity = 1f;
        body.solverIterations = 12;
        body.solverVelocityIterations = 4;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;

        joint.connectedBody = null;
        joint.anchor = Vector3.zero;
        joint.axis = Vector3.up;
        joint.autoConfigureConnectedAnchor = true;
        joint.breakForce = Mathf.Infinity;
        joint.breakTorque = Mathf.Infinity;
        joint.enableCollision = false;

        IsLocked = startLocked;
        ApplyLimits();
    }

    private void Start()
    {
        if (!unlockOnTextRevealed || GameManager.Instance == null) return;

        if (GameManager.Instance.IsTextRevealed)
            SetLocked(false);
        else
            GameManager.Instance.TextRevealed += Unlock;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.TextRevealed -= Unlock;
    }

    private void FixedUpdate()
    {
        Vector3 p = body.position;
        bool broken = float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z)
                      || (p - startPosition).sqrMagnitude > maxDisplacement * maxDisplacement
                      || Mathf.Abs(joint.angle) > maxOpenAngle + 15f;

        if (!broken) return;

        Debug.LogWarning("[Puerta] salió de su sitio: restaurada.");
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = startPosition;
        body.rotation = startRotation;
    }

    private void Update()
    {
        float angle = Mathf.Abs(joint.angle);

        if (!IsOpen && angle > openThreshold)
        {
            IsOpen = true;
            Opened?.Invoke();

            if (!HasBeenOpened)
            {
                HasBeenOpened = true;
                if (GameManager.Instance != null)
                    GameManager.Instance.NotifyDoorOpened();
            }
        }
        else if (IsOpen && angle < closedThreshold)
        {
            IsOpen = false;
            Closed?.Invoke();
        }
    }

    public void Unlock() => SetLocked(false);
    public void Lock() => SetLocked(true);

    public void SetLocked(bool locked)
    {
        if (IsLocked == locked) return;
        IsLocked = locked;
        ApplyLimits();
        body.WakeUp();
        LockChanged?.Invoke(locked);
    }

    private void ApplyLimits()
    {
        JointLimits limits = joint.limits;

        if (IsLocked)
        {
            limits.min = 0f;
            limits.max = 0f;
        }
        else if (invertDirection)
        {
            limits.min = -maxOpenAngle;
            limits.max = 0f;
        }
        else
        {
            limits.min = 0f;
            limits.max = maxOpenAngle;
        }

        joint.limits = limits;
        joint.useLimits = true;
    }
}