using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingFace
{
    Mesh Mesh;
    float Width;
    float Height;
    Vector3 LocalUp;
    Vector3 AxsiA;
    Vector3 AxsiB;

    public BuildingFace(Mesh mesh, Vector2 size, Vector3 localUp)
    {
        this.Mesh = mesh;
        this.Width = size.x;
        this.Height = size.y;
        this.LocalUp = localUp;

        AxsiA = new Vector3(localUp.y, localUp.z, localUp.x);
        AxsiB = Vector3.Cross(localUp, AxsiA);
    }

    public void Draw()
    {
        //vertices2D = new List<Vector2>();
        //var s = BaseWidth / 2;
        //vertices2D.Add(new Vector2(s * -1, s * -1));
        //vertices2D.Add(new Vector2(s * -1, s * 1));
        //vertices2D.Add(new Vector2(s * 1, s * 1));
        //vertices2D.Add(new Vector2(s * 1, s * -1));

        //tri = new List<int>();
        //Triangulator tr = new Triangulator(vertices2D.ToArray());
        //tri.AddRange(tr.Triangulate().ToList());
        //// Create the Vector3 vertices
        //for (int i = 0; i < vertices2D.Count; i++)
        //{
        //    vertices.Add(new Vector3(vertices2D.ToArray()[i].x, 0, vertices2D.ToArray()[i].y));
        //}
    }
}
