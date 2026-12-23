using UnityEngine;

public class DoorIgnoreStatic : MonoBehaviour
{
    private void Start()
    {
        Collider[] mine = GetComponentsInChildren<Collider>(false);
        Collider[] all = FindObjectsByType<Collider>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int pairs = 0;

        foreach (Collider other in all)
        {
            if (other == null || !other.enabled || other.isTrigger) continue;
            if (other is CharacterController) continue;      // tu cuerpo sí choca con la puerta
            if (other.attachedRigidbody != null) continue;   // solo geometría estática

            foreach (Collider m in mine)
            {
                if (m == null || !m.enabled) continue;
                Physics.IgnoreCollision(m, other, true);
                pairs++;
            }
        }

        Debug.Log($"[PuertaIgnora] {pairs} pares de colliders ignorados (geometría estática)");
    }
}