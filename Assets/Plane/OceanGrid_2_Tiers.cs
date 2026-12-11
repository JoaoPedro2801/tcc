using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class OceanGrid_2_Tiers : MonoBehaviour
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

        Transform[] tierParents = new Transform[4];
        for (int t = 0; t < 4; t++)
        {
            GameObject tierObj = new GameObject($"Tier_{t}_Combined");
            tierObj.transform.SetParent(this.transform);
            tierObj.transform.localPosition = Vector3.zero;
            tierParents[t] = tierObj.transform;
        }

        for (int z = 0; z < totalWidth; z++)
        {
            for (int x = 0; x < totalWidth; x++)
            {
                int blockX = x / gridSize;
                int blockZ = z / gridSize;
                int dist = Mathf.Max(Mathf.Abs(blockX - 3), Mathf.Abs(blockZ - 3));

                if (dist > 3) continue;

                float posX = (x - (totalWidth - 1) * 0.5f) * planeSize;
                float posZ = (z - (totalWidth - 1) * 0.5f) * planeSize;

                GameObject planeObj = new GameObject("Temp");
                planeObj.transform.SetParent(tierParents[dist]);
                planeObj.transform.localPosition = new Vector3(posX, 0f, posZ);

                ProceduralPlane procPlane = planeObj.AddComponent<ProceduralPlane>();
                procPlane.SetSize(planeSize);
                procPlane.UpdateResolution(GetRes(dist));
            }
        }

        for (int t = 0; t < 4; t++)
        {
            MeshFilter[] mfs = tierParents[t].GetComponentsInChildren<MeshFilter>();
            if (mfs.Length == 0) continue;

            CombineInstance[] combine = new CombineInstance[mfs.Length];
            for (int i = 0; i < mfs.Length; i++)
            {
                combine[i].mesh = mfs[i].sharedMesh;
                combine[i].transform = tierParents[t].worldToLocalMatrix * mfs[i].transform.localToWorldMatrix;
                DestroyImmediate(mfs[i].gameObject);
            }

            Mesh combinedMesh = new Mesh();
            combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            combinedMesh.CombineMeshes(combine, true, true);

            tierParents[t].gameObject.AddComponent<MeshFilter>().sharedMesh = combinedMesh;
            MeshRenderer mr = tierParents[t].gameObject.AddComponent<MeshRenderer>();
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
[CustomEditor(typeof(OceanGrid_2_Tiers))]
public class OceanGrid_2_Editor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        OceanGrid_2_Tiers grid = (OceanGrid_2_Tiers)target;
        if (GUILayout.Button("Gerar (Tiers)")) grid.GenerateGrid();
        if (GUILayout.Button("Limpar")) grid.ClearGrid();
    }
}
#endif