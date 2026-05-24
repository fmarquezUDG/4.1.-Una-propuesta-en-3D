using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject helixPlatformPrefab;
    public int platformCount = 50;
    public float ySpacing = 8.0f;
    [Range(0.1f, 0.5f)]
    public float dangerRatio = 0.25f;

    private float baseDangerRatio;
    private List<GameObject> platforms = new List<GameObject>();

    void Start()
    {
        AplicarDificultad();
        baseDangerRatio = dangerRatio;
        SpawnAll();
    }

    void AplicarDificultad()
    {
        switch (GameConfig.dificultad)
        {
            case 0:
                dangerRatio = 0.15f;
                ySpacing = 10.0f;
                break;
            case 1:
                dangerRatio = 0.30f;
                ySpacing = 8.0f;
                break;
            case 2:
                dangerRatio = 0.50f;
                ySpacing = 6.0f;
                break;
        }
    }

    public void SpawnAll()
    {
        ClearAll();
        dangerRatio = baseDangerRatio;
        for (int i = 0; i < platformCount; i++)
        {
            if (i > 0 && i % 10 == 0)
                dangerRatio = Mathf.Min(dangerRatio + 0.05f, 0.8f);

            GameObject p = Instantiate(helixPlatformPrefab,
                new Vector3(0, -i * ySpacing - 3f, 0),
                Quaternion.Euler(0, Random.Range(0, 360), 0),
                transform.parent);
            BuildPlatform(p);
            platforms.Add(p);
        }
    }

    void BuildPlatform(GameObject parent)
    {
        int totalSegments = 12;
        int gapSize = 3;
        int gapStart = Random.Range(0, totalSegments);

        List<int> gapIndices = new List<int>();
        for (int i = 0; i < gapSize; i++)
            gapIndices.Add((gapStart + i) % totalSegments);

        List<int> activeIndices = new List<int>();
        for (int i = 0; i < totalSegments; i++)
            if (!gapIndices.Contains(i)) activeIndices.Add(i);

        int dangerCount = Mathf.RoundToInt(activeIndices.Count * dangerRatio);
        List<int> dangerIndices = new List<int>();
        while (dangerIndices.Count < dangerCount)
        {
            int idx = activeIndices[Random.Range(0, activeIndices.Count)];
            if (!dangerIndices.Contains(idx)) dangerIndices.Add(idx);
        }

        CreateFullDisc(parent, totalSegments, gapIndices, dangerIndices);

        for (int i = 0; i < totalSegments; i++)
        {
            if (gapIndices.Contains(i)) continue;
            float angle = i * (360f / totalSegments);
            CreateColliderSegment(parent, angle, 360f / totalSegments, dangerIndices.Contains(i));
        }

        CreateGapTrigger(parent, gapIndices, totalSegments);
    }

    void CreateGapTrigger(GameObject parent, List<int> gapIndices, int totalSegments)
    {
        float segAngle = 360f / totalSegments;
        float startAngle = gapIndices[0] * segAngle;
        float arcSize = gapIndices.Count * segAngle;

        GameObject trigger = new GameObject("GapTrigger");
        trigger.transform.SetParent(parent.transform);
        trigger.transform.localPosition = Vector3.zero;
        trigger.transform.localRotation = Quaternion.Euler(0, startAngle, 0);
        trigger.transform.localScale = Vector3.one;

        MeshCollider mc = trigger.AddComponent<MeshCollider>();
        mc.sharedMesh = CreateArcMesh(arcSize, 0.5f, 3.0f, 1.5f);
        mc.convex = true;
        mc.isTrigger = true;

        trigger.AddComponent<GapTrigger>();
    }

    void CreateFullDisc(GameObject parent, int totalSegments, List<int> gapIndices, List<int> dangerIndices)
    {
        GameObject disc = new GameObject("Disc");
        disc.transform.SetParent(parent.transform);
        disc.transform.localPosition = Vector3.zero;
        disc.transform.localRotation = Quaternion.identity;
        disc.transform.localScale = Vector3.one;

        MeshFilter mf = disc.AddComponent<MeshFilter>();
        MeshRenderer mr = disc.AddComponent<MeshRenderer>();

        float inner = 0.5f;
        float outer = 3.0f;
        float thickness = 0.12f;
        int steps = 8;
        float segAngle = 360f / totalSegments;

        List<Vector3> verts = new List<Vector3>();
        List<int> safeTris = new List<int>();
        List<int> dangerTris = new List<int>();

        for (int i = 0; i < totalSegments; i++)
        {
            if (gapIndices.Contains(i)) continue;

            bool dangerous = dangerIndices.Contains(i);
            float startAngle = i * segAngle;
            float endAngle = startAngle + segAngle;
            List<int> target = dangerous ? dangerTris : safeTris;

            for (int s = 0; s < steps; s++)
            {
                float a0 = Mathf.Lerp(startAngle, endAngle, (float)s / steps) * Mathf.Deg2Rad;
                float a1 = Mathf.Lerp(startAngle, endAngle, (float)(s + 1) / steps) * Mathf.Deg2Rad;
                float halfH = thickness / 2f;

                int b = verts.Count;
                verts.Add(new Vector3(Mathf.Sin(a0) * inner,  halfH, Mathf.Cos(a0) * inner));
                verts.Add(new Vector3(Mathf.Sin(a0) * outer,  halfH, Mathf.Cos(a0) * outer));
                verts.Add(new Vector3(Mathf.Sin(a1) * inner,  halfH, Mathf.Cos(a1) * inner));
                verts.Add(new Vector3(Mathf.Sin(a1) * outer,  halfH, Mathf.Cos(a1) * outer));
                verts.Add(new Vector3(Mathf.Sin(a0) * inner, -halfH, Mathf.Cos(a0) * inner));
                verts.Add(new Vector3(Mathf.Sin(a0) * outer, -halfH, Mathf.Cos(a0) * outer));
                verts.Add(new Vector3(Mathf.Sin(a1) * inner, -halfH, Mathf.Cos(a1) * inner));
                verts.Add(new Vector3(Mathf.Sin(a1) * outer, -halfH, Mathf.Cos(a1) * outer));

                target.AddRange(new[] { b, b+2, b+1, b+1, b+2, b+3 });
                target.AddRange(new[] { b+4, b+5, b+6, b+5, b+7, b+6 });
            }
        }

        Mesh mesh = new Mesh();
        mesh.vertices = verts.ToArray();
        mesh.subMeshCount = 2;
        mesh.SetTriangles(safeTris, 0);
        mesh.SetTriangles(dangerTris, 1);
        mesh.RecalculateNormals();
        mf.mesh = mesh;

        Material matSafe = new Material(Resources.Load<Material>("Materials/Mat_Safe"));
        matSafe.color = GameConfig.GetSafeColor();

        mr.materials = new Material[]
        {
            matSafe,
            Resources.Load<Material>("Materials/Mat_Danger")
        };
    }

    void CreateColliderSegment(GameObject parent, float startAngle, float arcSize, bool dangerous)
    {
        GameObject seg = new GameObject("Col");
        seg.transform.SetParent(parent.transform);
        seg.transform.localPosition = Vector3.zero;
        seg.transform.localRotation = Quaternion.Euler(0, startAngle, 0);
        seg.transform.localScale = Vector3.one;

        MeshCollider mc = seg.AddComponent<MeshCollider>();
        mc.sharedMesh = CreateArcMesh(arcSize, 0.5f, 3.0f, 0.12f);
        mc.convex = true;

        seg.AddComponent<PlatformSegment>().isDangerous = dangerous;
    }

    Mesh CreateArcMesh(float arcDegrees, float innerRadius, float outerRadius, float height)
    {
        Mesh mesh = new Mesh();
        int steps = 8;
        float arcRad = arcDegrees * Mathf.Deg2Rad;
        float halfH = height / 2f;

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float angle = t * arcRad;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            verts.Add(new Vector3(sin * innerRadius,  halfH, cos * innerRadius));
            verts.Add(new Vector3(sin * outerRadius,  halfH, cos * outerRadius));
            verts.Add(new Vector3(sin * innerRadius, -halfH, cos * innerRadius));
            verts.Add(new Vector3(sin * outerRadius, -halfH, cos * outerRadius));
        }

        for (int i = 0; i < steps; i++)
        {
            int b = i * 4;
            tris.AddRange(new[] { b, b+5, b+1, b, b+4, b+5 });
            tris.AddRange(new[] { b+2, b+3, b+6, b+3, b+7, b+6 });
            tris.AddRange(new[] { b, b+2, b+4, b+2, b+6, b+4 });
            tris.AddRange(new[] { b+1, b+5, b+3, b+3, b+5, b+7 });
        }

        int last = steps * 4;
        tris.AddRange(new[] { 0, 1, 2, 1, 3, 2 });
        tris.AddRange(new[] { last, last+2, last+1, last+1, last+2, last+3 });

        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        return mesh;
    }

    void ClearAll()
    {
        foreach (var p in platforms) Destroy(p);
        platforms.Clear();
    }
}