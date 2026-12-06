using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class BuildingEditor_Old : MonoBehaviour
{
    public bool HasBase = true;
    public float BaseWidth = 5;

    private Mesh mesh;
    private MeshFilter mf;
    private MeshRenderer mr;
    private MeshCollider mc;

    public List<GameObject> Points;
    public List<Vector2> vertices2D;

    public float High = 1;

    public List<Vector3> vertices = new List<Vector3>();
    public List<int> tri = new List<int>();
    List<Vector3> normals = new List<Vector3>();
    List<Vector2> uv = new List<Vector2>();

    void Awake()
    {
        Material mat = Resources.Load("Material/BaseMat") as Material;
        mf = this.gameObject.AddComponent<MeshFilter>();
        mesh = new Mesh();
        mesh.name = "Cube";
        mf.sharedMesh = mesh;
        mr = this.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = new Material(Shader.Find("Standard"));
        mr.sharedMaterial.color = Color.white;
        mc = this.gameObject.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;

        if (vertices == null || vertices.Count == 0)
        {

            vertices = new List<Vector3>();
            var s = BaseWidth / 2;
            vertices.Add(new Vector3(s * -1, 0, s * -1));
            vertices.Add(new Vector3(s * -1, 0, s * 1));
            vertices.Add(new Vector3(s * 1, 0, s * 1));
            vertices.Add(new Vector3(s * 1, 0, s * -1));
        }
    }

    private void Update() => Generate();

    public void Generate()
    {
        vertices = new List<Vector3>();
        vertices2D = new List<Vector2>();
        tri = new List<int>();
        mf = this.gameObject.GetComponent<MeshFilter>();

        if(HasBase)DrawBase();
        DrawFloor();
        //DrawTop(High);

        // Create the mesh
        mf.sharedMesh.Clear();
        mf.sharedMesh.Optimize();
        mf.sharedMesh.vertices = vertices.ToArray();
        mf.sharedMesh.triangles = tri.ToArray();
        mf.sharedMesh.RecalculateNormals();
        mf.sharedMesh.RecalculateBounds();

        mf.mesh = mesh;
    }

    public void DrawBase()
    {
        var baseTile = this.gameObject.transform.Find("Building_BaseTile").gameObject;
        MeshFilter bs_mf = baseTile.AddComponent<MeshFilter>();
        MeshRenderer bs_mr;
        if(baseTile == null)
        {
            baseTile = new GameObject("Building_BaseTile");
            baseTile.transform.SetParent(this.gameObject.transform);
            bs_mf = baseTile.AddComponent<MeshFilter>();
            bs_mr = baseTile.AddComponent<MeshRenderer>();
        }
        var verts = new List<Vector2>();
        var s = BaseWidth / 2;
        verts.Add(new Vector2(s * -1, s * -1));
        verts.Add(new Vector2(s * -1, s * 1));
        verts.Add(new Vector2(s * 1,  s * 1));
        verts.Add(new Vector2(s * 1,  s * -1));

        var tris = new List<int>();
        Triangulator tr = new Triangulator(verts.ToArray());
        tris.AddRange(tr.Triangulate().ToList());
        // Create the Vector3 vertices
        for (int i = 0; i < vertices2D.Count; i++)
        {
            vertices.Add(new Vector3(vertices2D.ToArray()[i].x, 0, vertices2D.ToArray()[i].y));
        }

        bs_mf.sharedMesh.Clear();
        bs_mf.sharedMesh.Optimize();
        bs_mf.sharedMesh.vertices = vertices.ToArray();
        bs_mf.sharedMesh.triangles = tri.ToArray();
        bs_mf.sharedMesh.normals = normals.ToArray();
        bs_mf.sharedMesh.RecalculateNormals();
        bs_mf.sharedMesh.RecalculateBounds();
        bs_mf.sharedMesh.uv = uv.ToArray();
    }

    public void DrawFloor()
    {
        var offsetvert = vertices2D.Count;
        Points.ForEach(w => vertices2D.Add(new Vector2(w.transform.position.x, w.transform.position.z)));
        var tr = new Triangulator(vertices2D.ToArray());
        tri.AddRange(tr.Triangulate().ToList());
        for (int i = 0; i < vertices2D.Count; i++)
        {
            vertices.Add(new Vector3(vertices2D.ToArray()[i].x, 0, vertices2D.ToArray()[i].y));
        }
    }

    public void DrawTop(float high)
    {
        Points.ForEach(w => vertices2D.Add(new Vector2(w.transform.position.x, w.transform.position.z)));
        // Use the triangulator to get indices for creating triangles
        Triangulator tr = new Triangulator(vertices2D.ToArray());
        tri = tr.Triangulate().ToList();
        // Create the Vector3 vertices
        for (int i = 0; i < vertices2D.Count; i++)
        {
            vertices.Add(new Vector3(Points[i].transform.position.x, high, Points[i].transform.position.z));
        }
    }

    public void GeneratePrefab()
    {
        var go = this.gameObject;

        var path = $"Assets/Resources/Buildings/Building_{Guid.NewGuid()}.prefab";
        PrefabUtility.CreatePrefab(path, go, ReplacePrefabOptions.ReplaceNameBased);
    }
}