using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BuildingType)), CanEditMultipleObjects]
public class BuildingTypeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        BuildingType myScript = (BuildingType)target;
        if (GUILayout.Button("Rotate -90"))
        {
            myScript.RotateAntiClockWise();
        }
        if (GUILayout.Button("Rotate +90"))
        {
            myScript.RotateClockWise();
        }
    }
}
