using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DoorCheck : MonoBehaviour
{
    [SerializeField] private DoorHinge door;
    [SerializeField] private float interval = 2f;

    private float next;
    private Vector3 startPos;

    private void Start()
    {
        startPos = door.transform.position;
        Debug.Log($"[PuertaCheck] XRInteractionManager en escena: {FindObjectsByType<XRInteractionManager>(FindObjectsSortMode.None).Length}");
        Report();
    }

    private void Update()
    {
        if (Time.time < next) return;
        next = Time.time + interval;
        Report();
    }

    private void Report()
    {
        Transform t = door.transform;
        var body = door.GetComponent<Rigidbody>();
        var joint = door.GetComponent<HingeJoint>();

        string s = $"[PuertaCheck] pos: {t.position} | rot: {t.eulerAngles} | escala: {t.lossyScale}\n" +
                   $"desplazada del inicio: {Vector3.Distance(startPos, t.position):F3} m (debe ser ~0)\n";

        s += body == null
            ? "SIN RIGIDBODY\n"
            : $"Rigidbody -> kinematic: {body.isKinematic} | gravedad: {body.useGravity} | masa: {body.mass}\n";

        if (joint == null)
        {
            s += "SIN HINGE JOINT\n";
        }
        else
        {
            string conectado = joint.connectedBody != null ? joint.connectedBody.name : "ninguno";
            s += $"Joint -> conectado a: {conectado} | anchor: {joint.anchor} | eje local: {joint.axis} | eje en mundo: {t.TransformDirection(joint.axis)}\n" +
                 $"autoConfigure: {joint.autoConfigureConnectedAnchor} | breakForce: {joint.breakForce} | breakTorque: {joint.breakTorque} | ángulo: {joint.angle:F1}\n";
        }

        // ¿Hay otros Rigidbody en los padres?
        foreach (var rb in door.GetComponentsInParent<Rigidbody>())
            if (rb != body) s += $"OJO: hay un Rigidbody en el padre '{rb.name}'\n";

        // Pomos
        foreach (var h in door.GetComponentsInChildren<DoorHandle>(true))
        {
            s += $"Pomo '{h.name}' -> activo: {h.isActiveAndEnabled} | capa: {LayerMask.LayerToName(h.gameObject.layer)} | " +
                 $"capas de interacción: {h.interactionLayers.value} | colliders: {h.colliders.Count} | " +
                 $"hover: {h.isHovered} | agarrado: {h.isSelected}\n";

            foreach (var c in h.colliders)
                s += $"    collider '{c.name}' -> trigger: {c.isTrigger} | activo: {c.enabled}\n";
        }

        Debug.Log(s);
    }
}