using UnityEngine;

public class TrailCamera : MonoBehaviour
{
    [Header("References")]
    public Transform boatTransform;
    public Camera trailCamera;
    public Material oceanMaterial;
    
    [Header("Settings")]
    public string centerPropertyName = "_TrailAreaCenter";
    public float cameraHeight = 70f;

    void LateUpdate()
    {
        if (boatTransform == null || trailCamera == null || oceanMaterial == null) return;
        Vector3 newPos = boatTransform.position;
        newPos.y = cameraHeight;
        trailCamera.transform.position = newPos;
        oceanMaterial.SetVector(centerPropertyName, newPos);
    }
}