using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BuildingEditor))]
public class CubeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        BuildingEditor myScript = (BuildingEditor)target;
        if (GUILayout.Button("Generate"))
        {
            myScript.Generate();
        }
        if (GUILayout.Button("Save Prefab"))
        {
            myScript.GeneratePrefab();
        }
    }
}

[CustomEditor(typeof(Tile))]
public class TileEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Tile myScript = (Tile)target;
        if (GUILayout.Button("Generate"))
        {
            myScript.Generate();
        }
        if (GUILayout.Button("Order"))
        {
            myScript.OrderPoints();
        }
        if (GUILayout.Button("Reset"))
        {
            myScript.Reset();
        }
        if (GUILayout.Button("Save Prefab"))
        {
            myScript.GeneratePrefab();
        }
    }
}
