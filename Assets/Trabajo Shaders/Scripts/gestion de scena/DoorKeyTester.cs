using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DoorKeyTester : MonoBehaviour
{
    [SerializeField] private float impulse = 1.5f;   // rad/s
    private Rigidbody body;

    private void Awake() => body = GetComponent<Rigidbody>();

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.oKey.wasPressedThisFrame) Push(+1f);
        if (kb.cKey.wasPressedThisFrame) Push(-1f);
    }

    private void Push(float dir)
    {
        body.WakeUp();
        body.AddTorque(Vector3.up * dir * impulse, ForceMode.VelocityChange);
        Debug.Log($"[PuertaTest] empujón para {(dir > 0 ? "abrir" : "cerrar")}");
    }
}