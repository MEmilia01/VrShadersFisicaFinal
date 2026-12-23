using Unity.XR.CoreUtils;
using UnityEngine;

[RequireComponent(typeof(XROrigin))]
public class VRRigSetup : MonoBehaviour
{
    [Header("Seguimiento")]
    [Tooltip("Floor: la altura la da el suelo real. Device: la altura se fija con la altura de cámara.")]
    [SerializeField] private XROrigin.TrackingOriginMode trackingMode = XROrigin.TrackingOriginMode.Floor;
    [Tooltip("Solo se usa en modo Device.")]
    [SerializeField] private float cameraHeight = 1.36f;

    [Header("Posición inicial")]
    [SerializeField] private Transform spawnPoint;

    [Header("Referencias")]
    [SerializeField] private Transform leftHand;
    [SerializeField] private Transform rightHand;

    public XROrigin Origin { get; private set; }
    public Transform Head => Origin.Camera.transform;
    public Transform LeftHand => leftHand;
    public Transform RightHand => rightHand;

    public Transform GetHand(VRHand hand) => hand == VRHand.Left ? leftHand : rightHand;

    private void Awake()
    {
        Origin = GetComponent<XROrigin>();
        Origin.RequestedTrackingOriginMode = trackingMode;
        Origin.CameraYOffset = cameraHeight;
    }

    private void Start()
    {
        MoveToSpawn();
    }

    public void MoveToSpawn()
    {
        if (spawnPoint != null)
            transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
    }

    public bool TryGetHand(Transform t, out VRHand hand)
    {
        hand = VRHand.Left;
        if (t == null) return false;

        if (leftHand != null && t.IsChildOf(leftHand))
        {
            hand = VRHand.Left;
            return true;
        }
        if (rightHand != null && t.IsChildOf(rightHand))
        {
            hand = VRHand.Right;
            return true;
        }
        return false;
    }
}