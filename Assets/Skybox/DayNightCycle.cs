using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class DayNightCycle : MonoBehaviour
{
    [Header("Configuração do Tempo")]
    public float timeScale = 0.05f;
    [Header("Luz Direcional")]
    public Light directionalLight;
    [SerializeField] private float rotationAngle = 0f;
    [Header("UI")]
    public TextMeshProUGUI clockText;
    public LensFlareComponentSRP lensFlare;

    void Update()
    {
        rotationAngle = Mathf.Repeat(rotationAngle + Time.deltaTime * 360f * timeScale, 360f);
        if (directionalLight != null)
        {
            directionalLight.transform.rotation = Quaternion.Euler(rotationAngle, -30f, 0f);
        }
        if (lensFlare != null)
        {
            bool isSunVisible = rotationAngle >= 0f && rotationAngle <= 180f;
            lensFlare.intensity = isSunVisible ? 1f : 0f;
        }
    }
}