using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(VRGrabbable))]
public class FlashlightController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Light spotLight;
    [Tooltip("Punta de la linterna. Su eje Z (azul) debe apuntar hacia delante.")]
    [SerializeField] private Transform beamOrigin;

    [Header("Haz")]
    [SerializeField] private float range = 6f;
    [SerializeField] private float lightIntensity = 3f;
    [SerializeField, Range(10f, 120f)] private float wideAngle = 60f;
    [SerializeField, Range(5f, 120f)] private float narrowAngle = 20f;
    [SerializeField, Range(0f, 0.9f)] private float edgeSoftness = 0.35f;
    [SerializeField] private float angleSmoothing = 10f;

    [Header("Encendido")]
    [SerializeField] private bool startOn = false;
    [Tooltip("Se enciende al agarrarla. Funciona con manos y con mandos.")]
    [SerializeField] private bool turnOnWhenGrabbed = true;
    [SerializeField] private bool turnOffWhenReleased = false;
    [Tooltip("Botón primario (A/X) de la mano que la sostiene. Solo con mandos.")]
    [SerializeField] private bool toggleWithPrimaryButton = true;
    [Tooltip("Tecla de apoyo para probar con el simulador. None para desactivarla.")]
    [SerializeField] private Key debugToggleKey = Key.F;

    [Header("Gatillo (solo mandos)")]
    [SerializeField] private bool triggerNarrowsBeam = true;

    public bool IsOn { get; private set; }

    private static readonly int FlashlightPosId = Shader.PropertyToID("_FlashlightPos");
    private static readonly int FlashlightDirId = Shader.PropertyToID("_FlashlightDir");
    private static readonly int FlashlightConeId = Shader.PropertyToID("_FlashlightCone");

    private VRGrabbable grabbable;
    private ControllerInputReader input;
    private float currentAngle;

    private void Awake()
    {
        grabbable = GetComponent<VRGrabbable>();
        input = FindFirstObjectByType<ControllerInputReader>();
        if (beamOrigin == null) beamOrigin = transform;

        if (spotLight == null)
            Debug.LogWarning("[Linterna] No hay Spot Light asignada en FlashlightController.", this);

        IsOn = startOn;
        currentAngle = wideAngle;
    }

    private void OnEnable()
    {
        grabbable.selectEntered.AddListener(OnSelectEntered);
        grabbable.selectExited.AddListener(OnSelectExited);
        if (input != null) input.PrimaryButtonPressed += OnPrimaryButton;
    }

    private void OnDisable()
    {
        grabbable.selectEntered.RemoveListener(OnSelectEntered);
        grabbable.selectExited.RemoveListener(OnSelectExited);
        if (input != null) input.PrimaryButtonPressed -= OnPrimaryButton;

        Shader.SetGlobalVector(FlashlightDirId, Vector4.zero);
    }

    // Estos dos eventos de XRI se disparan siempre, aunque no sepamos qué mano es
    private void OnSelectEntered(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        if (turnOnWhenGrabbed) SetOn(true);
    }

    private void OnSelectExited(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args)
    {
        if (turnOffWhenReleased) SetOn(false);
    }

    private void OnPrimaryButton(VRHand hand)
    {
        if (toggleWithPrimaryButton && grabbable.IsHeld && grabbable.HeldBy == hand)
            Toggle();
    }

    public void Toggle() => SetOn(!IsOn);

    public void SetOn(bool on)
    {
        if (IsOn == on) return;
        IsOn = on;
        Debug.Log($"[Linterna] {(IsOn ? "ENCENDIDA" : "APAGADA")}");

        if (grabbable.HeldBy.HasValue)
            HapticFeedback.Send(grabbable.HeldBy.Value, 0.3f, 0.05f);
    }

    private void Update()
    {
        if (debugToggleKey != Key.None && grabbable.IsHeld &&
            Keyboard.current != null && Keyboard.current[debugToggleKey].wasPressedThisFrame)
        {
            Toggle();
        }
    }

    private void LateUpdate()
    {
        UpdateAngle();
        UpdateLight();
        PushToShader();
    }

    private void UpdateAngle()
    {
        if (!triggerNarrowsBeam || input == null || !grabbable.HeldBy.HasValue) return;

        float trigger = input.GetTrigger(grabbable.HeldBy.Value);
        float target = Mathf.Lerp(wideAngle, narrowAngle, trigger);
        currentAngle = Mathf.Lerp(currentAngle, target, Time.deltaTime * angleSmoothing);
    }

    private void UpdateLight()
    {
        if (spotLight == null) return;

        spotLight.enabled = IsOn;
        spotLight.type = LightType.Spot;
        spotLight.range = range;
        spotLight.intensity = lightIntensity;
        spotLight.spotAngle = currentAngle;
        spotLight.innerSpotAngle = currentAngle * (1f - edgeSoftness);
    }

    private void PushToShader()
    {
        float outerCos = Mathf.Cos(currentAngle * 0.5f * Mathf.Deg2Rad);
        float innerCos = Mathf.Cos(currentAngle * (1f - edgeSoftness) * 0.5f * Mathf.Deg2Rad);

        Shader.SetGlobalVector(FlashlightPosId, new Vector4(beamOrigin.position.x, beamOrigin.position.y, beamOrigin.position.z, range));
        Shader.SetGlobalVector(FlashlightDirId, new Vector4(beamOrigin.forward.x, beamOrigin.forward.y, beamOrigin.forward.z, IsOn ? 1f : 0f));
        Shader.SetGlobalVector(FlashlightConeId, new Vector4(outerCos, innerCos, 0f, 0f));
    }
}