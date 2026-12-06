using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class Tile : MonoBehaviour
{    
    private Mesh mesh;
    private MeshFilter mf;
    private MeshRenderer mr;
    private MeshCollider mc;

    public List<Vector3> Points;

    public float High = 1;

    public List<Vector3> vertices = new List<Vector3>();
    public List<int> tri = new List<int>();
    List<Vector3> normals = new List<Vector3>();
    List<Vector2> uv = new List<Vector2>();

    private void Awake()
    {
        Material mat = Resources.Load("Material/BaseMat") as Material;
        mf = this.gameObject.AddComponent<MeshFilter>();
        mesh = new Mesh();
        mesh.name = "Tile";
        mf.sharedMesh = mesh;
        mr = this.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = new Material(Shader.Find("Standard"));
        mr.sharedMaterial.color = Color.white;
        mc = this.gameObject.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;

    }

    private void Update() => Generate();
    
    public void Generate()
    {
        vertices = new List<Vector3>();//3
        tri = new List<int>();//3
        normals = new List<Vector3>();//3
        uv = new List<Vector2>();//3
        mf = this.gameObject.GetComponent<MeshFilter>();

        //Base(false);
        if (High == 0)
        {
            Base(true, 0);
        }
        else
        {
            Base(false, 0);
            Base(true, High);
            Wall();
        }
        
        mf.sharedMesh.Optimize();
        mf.sharedMesh.vertices = vertices.ToArray();
        mf.sharedMesh.triangles = tri.ToArray();
        mf.sharedMesh.normals = normals.ToArray();
        mf.sharedMesh.RecalculateNormals();
        mf.sharedMesh.RecalculateBounds();
        mf.sharedMesh.uv = uv.ToArray();

        //DestroyImmediate(this);
    }

    public void OrderPoints()
    {
        // Show obj
        var count = 0;
        vertices.ForEach(w =>
        {
            var obj = new GameObject($"{count}");
            obj.transform.position = w;
            obj.transform.SetParent(this.transform);
            ++count;
        });
    }

    public void Reset()
    {
        Points = new List<Vector3>();
        Points.Add(new Vector3(-1, 0, -1));
        Points.Add(new Vector3(-1, 0, 1));
        Points.Add(new Vector3(1, 0, 1));
        Points.Add(new Vector3(1, 0, -1));

        vertices = new List<Vector3>();
        tri = new List<int>();
        normals = new List<Vector3>();
        uv = new List<Vector2>();
    }

    private void Base(bool isUp, float high)
    {
        var trisOffset = tri.Count/3;
        // Add Points
        for (int i = 0; i < Points.Count; i++)
        {
            // vertices
            vertices.Add(new Vector3(Points[i].x, Points[i].y + high, Points[i].z));

            // tris
            if(i > 0 && i < Points.Count-1)
            {
                var offset = high > 0 ? 2 : 0;
                if (isUp)
                {
                    tri.Add(0 + trisOffset + offset);
                    tri.Add(i + trisOffset + offset);
                    tri.Add(i + 1 + trisOffset + offset);
                }
                else
                {
                    tri.Add(i + 1 + trisOffset + offset);
                    tri.Add(i + trisOffset + offset);
                    tri.Add(0 + trisOffset + offset);
                }
            }

            // normals
            if (isUp)
                normals.Add(-Vector3.down);
            else
                normals.Add(-Vector3.up);


            // uv
            uv.Add(new Vector2(Points[i].x, Points[i].z));
        }
        //Drawverttex(Color.red);
    }

    private void Wall()
    {
        var trisOffset = vertices.Count;// tri.Count / 3;
        for (int i = 0; i <= Points.Count-1; i++)
        {
            var currPos = new Vector3(Points[i].x, 0, Points[i].z);
            var nexPos = i == Points.Count - 1 ?
                new Vector3(Points[0].x, 0, Points[0].z)
                : new Vector3(Points[i + 1].x, 0, Points[i + 1].z);
            var nexPosUp = i == Points.Count - 1 ?
                new Vector3(Points[0].x, High, Points[0].z)
                : new Vector3(Points[i + 1].x, High, Points[i + 1].z);
            var currPosUp = new Vector3(Points[i].x, High, Points[i].z);

            // vertices
            vertices.Add(currPos);
            vertices.Add(nexPos);
            vertices.Add(nexPosUp);
            vertices.Add(currPosUp);

            var dev = 4 * i;
            // tris
            tri.Add(0 + dev + trisOffset);
            tri.Add(1 + dev + trisOffset);
            tri.Add(2 + dev + trisOffset);

            tri.Add(2 + dev + trisOffset);
            tri.Add(3 + dev + trisOffset);
            tri.Add(0 + dev + trisOffset);

            Debug.Log($"i = {i} tris({0 + dev + trisOffset}-{1 + dev + trisOffset}-{2 + dev + trisOffset} | {2 + dev + trisOffset}-{3 + dev + trisOffset}-{0 + dev + trisOffset})");

            // normals
            normals.Add(-Vector3.right);
            normals.Add(-Vector3.right);
            normals.Add(-Vector3.right);
            normals.Add(-Vector3.right);

            // uv
            uv.Add(new Vector2(1, 0));
            uv.Add(new Vector2(0, 0));
            uv.Add(new Vector2(0, 1 * High));
            uv.Add(new Vector2(1, 1 * High));
        }
    }

    private void Drawverttex(Color color)
    {
        vertices.ForEach(w=> {
            Gizmos.color = color;
            Gizmos.DrawSphere(w, 0.025f);
        });
    }

    private Color RandomColor()
    {
        var rnd = UnityEngine.Random.Range(0, 255f);
        return new Color(rnd, rnd , rnd , 255f);
    }

    public void GeneratePrefab()
    {
        var go = this.gameObject;

        var path = $"Assets/Resources/Buildings/Building_{Guid.NewGuid()}.prefab";
        PrefabUtility.CreatePrefab(path, go, ReplacePrefabOptions.ReplaceNameBased);
    }
}
