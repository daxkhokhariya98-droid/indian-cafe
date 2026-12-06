using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BuildingGenerator)), CanEditMultipleObjects]
public class BuildingGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();


        BuildingGenerator myScript = (BuildingGenerator)target;
        var oldColor = GUI.backgroundColor;
        GUILayout.BeginHorizontal();
        GUILayout.Label("Generate");
        //
        GUI.backgroundColor = new Color(29f / 255f, 209f / 255f, 97f / 255f);
        if (GUILayout.Button("House"))
        {
            myScript.GenerateHouse(0, true);
        }
        if (GUILayout.Button("Building"))
        {
            myScript.GenerateBuilding(0, true);
        }
        GUILayout.EndHorizontal();
        //
        GUI.backgroundColor = new Color(221f / 255f, 230f / 255f, 74f / 255f);
        if (GUILayout.Button("Generate Bundle"))
        {
            myScript.CreateRandomBundle();
        }
        // 
        GUI.backgroundColor = new Color(255f / 255f, 55f / 255f, 55f / 255f);
        if (GUILayout.Button("Delete"))
        {
            myScript.DeleteBuilding();
        }
        // 
        GUI.backgroundColor = new Color(54f / 255f, 118f / 255f, 235f / 255f);
        if (GUILayout.Button("Save Prefab"))
        {
            myScript.SavePrefab();
        }
        //

        if (GUILayout.Button("Refresh Model List"))
        {
            myScript.GetModelList();
        }



        GUI.backgroundColor = oldColor;
    }
}
