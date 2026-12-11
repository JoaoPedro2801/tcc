using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class OceanGrid_3_Chunks : MonoBehaviour
{
    public int planeSize = 50;
    public int gridSize = 20;

    public int resolutionTier0 = 32;
    public int resolutionTier1 = 16;
    public int resolutionTier2 = 8;
    public int resolutionTier3 = 4;

    public Material oceanMaterial;

    public void ClearGrid()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    public void GenerateGrid()
    {
        ClearGrid();
        int totalWidth = gridSize * 7;

        Transform[,] chunkParents = new Transform[7, 7];
        for (int bz = 0; bz < 7; bz++)
        {
            for (int bx = 0; bx < 7; bx++)
            {
                int dist = Mathf.Max(Mathf.Abs(bx - 3), Mathf.Abs(bz - 3));
                GameObject chunkObj = new GameObject($"Chunk_{bx}_{bz}_Tier_{dist}");
                chunkObj.transform.SetParent(this.transform);
                chunkObj.transform.localPosition = Vector3.zero;
                chunkParents[bx, bz] = chunkObj.transform;
            }
        }

        for (int z = 0; z < totalWidth; z++)
        {
            for (int x = 0; x < totalWidth; x++)
            {
                int chunkX = x / gridSize;
                int chunkZ = z / gridSize;
                int dist = Mathf.Max(Mathf.Abs(chunkX - 3), Mathf.Abs(chunkZ - 3));

                float posX = (x - (totalWidth - 1) * 0.5f) * planeSize;
                float posZ = (z - (totalWidth - 1) * 0.5f) * planeSize;

                GameObject planeObj = new GameObject("Temp");
                planeObj.transform.SetParent(chunkParents[chunkX, chunkZ]);
                planeObj.transform.localPosition = new Vector3(posX, 0f, posZ);

                ProceduralPlane procPlane = planeObj.AddComponent<ProceduralPlane>();
                procPlane.SetSize(planeSize);
                procPlane.UpdateResolution(GetRes(dist));
            }
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform chunk = transform.GetChild(i);
            MeshFilter[] mfs = chunk.GetComponentsInChildren<MeshFilter>();
            if (mfs.Length == 0) continue;

            CombineInstance[] combine = new CombineInstance[mfs.Length];
            for (int j = 0; j < mfs.Length; j++)
            {
                combine[j].mesh = mfs[j].sharedMesh;
                combine[j].transform = chunk.worldToLocalMatrix * mfs[j].transform.localToWorldMatrix;
                DestroyImmediate(mfs[j].gameObject);
            }

            Mesh combinedMesh = new Mesh();
            combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            combinedMesh.CombineMeshes(combine, true, true);

            chunk.gameObject.AddComponent<MeshFilter>().sharedMesh = combinedMesh;
            MeshRenderer mr = chunk.gameObject.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (oceanMaterial != null) mr.sharedMaterial = oceanMaterial;
        }
    }

    private int GetRes(int tier)
    {
        if (tier == 0) return resolutionTier0;
        if (tier == 1) return resolutionTier1;
        if (tier == 2) return resolutionTier2;
        return resolutionTier3;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(OceanGrid_3_Chunks))]
public class OceanGrid_3_Editor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        OceanGrid_3_Chunks grid = (OceanGrid_3_Chunks)target;
        if (GUILayout.Button("Gerar (Chunks)")) grid.GenerateGrid();
        if (GUILayout.Button("Limpar")) grid.ClearGrid();
    }
}
#endif