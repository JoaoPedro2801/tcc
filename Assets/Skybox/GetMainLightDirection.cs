using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class GetMainLightDirection : MonoBehaviour
{
    [SerializeField] private Material skyboxMaterial;

    void Update()
    {
        skyboxMaterial.SetVector("_MainLightDirection", transform.forward);
    }
}
