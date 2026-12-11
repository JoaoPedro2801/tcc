using UnityEngine;

public class OceanGridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [Min(1)] public int gridSizeX = 5;
    [Min(1)] public int gridSizeZ = 5;
    public int planeSize = 10;
    public Material oceanMaterial;

    [Header("LOD (Tessellation) Settings")]
    public Transform viewerCamera;
    public int maxResolution = 255; // Perto da câmera
    public int minResolution = 16;  // Longe da câmera
    
    [Tooltip("Distância onde a resolução começa a cair")]
    public float highResDistance = 20f;
    [Tooltip("Distância onde a resolução atinge o mínimo")]
    public float lowResDistance = 80f;

    private ProceduralPlane[,] oceanPlanes;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        oceanPlanes = new ProceduralPlane[gridSizeX, gridSizeZ];

        // Calcula o offset para centralizar a matriz no ponto zero do GameObject
        float startX = -gridSizeX * planeSize / 2f + planeSize / 2f;
        float startZ = -gridSizeZ * planeSize / 2f + planeSize / 2f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int z = 0; z < gridSizeZ; z++)
            {
                // Cria o GameObject e posiciona
                GameObject planeObj = new GameObject($"OceanPlane_{x}_{z}");
                planeObj.transform.parent = this.transform;
                planeObj.transform.localPosition = new Vector3(startX + x * planeSize, 0, startZ + z * planeSize);

                // Adiciona e configura o seu script
                ProceduralPlane pPlane = planeObj.AddComponent<ProceduralPlane>();
                pPlane.SetSize(planeSize);
                
                // Aplica o material com o Shader das Gerstner Waves
                if (oceanMaterial != null)
                {
                    planeObj.GetComponent<MeshRenderer>().sharedMaterial = oceanMaterial;
                }

                oceanPlanes[x, z] = pPlane;
            }
        }
    }

    void Update()
    {
        if (viewerCamera == null) return;

        Vector3 viewerPos = viewerCamera.position;
        // Ignora a altura da câmera para não diminuir a resolução só de olhar para baixo
        viewerPos.y = 0; 

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int z = 0; z < gridSizeZ; z++)
            {
                ProceduralPlane plane = oceanPlanes[x, z];
                Vector3 planePos = plane.transform.position;
                planePos.y = 0;

                // Distância entre a câmera e o centro deste plano
                float distance = Vector3.Distance(viewerPos, planePos);

                int targetRes = minResolution;

                if (distance <= highResDistance)
                {
                    targetRes = maxResolution;
                }
                else if (distance < lowResDistance)
                {
                    // Interpolação linear da resolução baseada na distância
                    float t = (distance - highResDistance) / (lowResDistance - highResDistance);
                    targetRes = (int)Mathf.Lerp(maxResolution, minResolution, t);
                }

                plane.UpdateResolution(targetRes);
            }
        }
    }
}