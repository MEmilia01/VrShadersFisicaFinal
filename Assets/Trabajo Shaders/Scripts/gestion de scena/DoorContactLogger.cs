using System.Collections.Generic;
using UnityEngine;

public class DoorContactLogger : MonoBehaviour
{
    private readonly HashSet<string> seen = new HashSet<string>();
    private float clearAt;

    private void OnCollisionEnter(Collision c) => Log(c);
    private void OnCollisionStay(Collision c) => Log(c);

    private void Log(Collision c)
    {
        if (Time.time > clearAt)
        {
            seen.Clear();
            clearAt = Time.time + 2f;
        }

        string key = $"{c.collider.name} (de {c.collider.transform.root.name})";
        if (seen.Add(key))
            Debug.Log($"[PuertaContacto] toca: {key} | capa: {LayerMask.LayerToName(c.collider.gameObject.layer)} | impulso: {c.impulse.magnitude:F2}");
    }
}