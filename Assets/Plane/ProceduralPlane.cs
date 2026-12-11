using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralPlane : MonoBehaviour
{
    [Min(1)]
    [SerializeField] private int size = 1;

    [Min(1)]
    [SerializeField] private int resolution = 1;

    private MeshFilter meshFilter;
    private Mesh mesh;

    private int currentSize;
    private int currentResolution;

    private void Awake()
    {
        InitializeMesh();
        GenerateMesh();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        InitializeMesh();
        if (size != currentSize || resolution != currentResolution)
            GenerateMesh();
    }
#endif

    // Método seguro para garantir que a malha exista tanto em Play Mode quanto em Edit Mode
    private void InitializeMesh()
    {
        if (meshFilter == null)
            meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null) return;

        mesh = meshFilter.sharedMesh;

        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Procedural Plane";
            meshFilter.sharedMesh = mesh;
        }
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(1000, 100, 1000));
    }

    private void GenerateMesh()
    {
        InitializeMesh();

        if (mesh == null) return;

        currentSize = size;
        currentResolution = resolution;

        mesh.Clear();

        int verticesPerRow = resolution + 1;
        int vertexCount = verticesPerRow * verticesPerRow;

        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uvs = new Vector2[vertexCount];
        int[] triangles = new int[resolution * resolution * 6];

        float spacing = (float)size / resolution;
        float halfSize = size * 0.5f;

        // Vertices + UVs
        for (int z = 0; z < verticesPerRow; z++)
        {
            for (int x = 0; x < verticesPerRow; x++)
            {
                int index = z * verticesPerRow + x;

                vertices[index] = new Vector3(
                    x * spacing - halfSize,
                    0f,
                    z * spacing - halfSize
                );

                uvs[index] = new Vector2(
                    (float)x / resolution,
                    (float)z / resolution
                );
            }
        }

        // Triangles
        int t = 0;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int i = z * verticesPerRow + x;

                triangles[t++] = i;
                triangles[t++] = i + verticesPerRow;
                triangles[t++] = i + 1;

                triangles[t++] = i + 1;
                triangles[t++] = i + verticesPerRow;
                triangles[t++] = i + verticesPerRow + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
    }

    public void SetSize(int newSize)
    {
        size = Mathf.Max(1, newSize);
    }

    public void UpdateResolution(int targetResolution)
    {
        targetResolution = Mathf.Max(1, targetResolution);
        if (resolution != targetResolution)
        {
            resolution = targetResolution;
            GenerateMesh();
        }
    }
}