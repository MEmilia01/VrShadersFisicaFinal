using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlashlightLightCheck : MonoBehaviour
{
    [SerializeField] private Light spotLight;
    [SerializeField] private Transform beamOrigin;
    [SerializeField] private float interval = 1.5f;

    private float next;

    private void Start()
    {
        var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp == null)
            Debug.Log($"[LuzCheck] No hay URP activo. Pipeline actual: {GraphicsSettings.currentRenderPipeline}");
        else
            Debug.Log($"[LuzCheck] URP '{urp.name}' | Luces adicionales: {urp.additionalLightsRenderingMode} | Máx. por objeto: {urp.maxAdditionalLightsCount}");
    }

    private void Update()
    {
        if (spotLight == null || beamOrigin == null) return;

        // Mira estas líneas en la vista Scene mientras juegas
        Debug.DrawRay(spotLight.transform.position, spotLight.transform.forward * 3f, Color.yellow);
        Debug.DrawRay(beamOrigin.position, beamOrigin.forward * 3f, Color.cyan);

        if (Time.time < next) return;
        next = Time.time + interval;

        float alineacion = Vector3.Dot(spotLight.transform.forward, beamOrigin.forward);
        string sombras = spotLight.shadows.ToString();

        Debug.Log($"[LuzCheck] activa: {spotLight.enabled} | tipo: {spotLight.type} | intensidad: {spotLight.intensity} | rango: {spotLight.range} | sombras: {sombras}\n" +
                  $"alineación Luz/Luzholder: {alineacion:F2} (debe ser ~1.00) | culling mask: {spotLight.cullingMask}");
    }
}