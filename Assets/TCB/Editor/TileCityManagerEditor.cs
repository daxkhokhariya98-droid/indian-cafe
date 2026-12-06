using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CanEditMultipleObjects]
[CustomEditor(typeof(TileCityManager))]
public class TileCityManagerEditor : Editor
{

    public override void OnInspectorGUI()
    {
        var t = (target as TileCityManager);

        GUILayout.MinWidth(400);

        var img = Resources.Load("Icons/banner") as Texture;
        GUI.DrawTexture(new Rect(10, 10, 380, 140), img, ScaleMode.StretchToFill);
        GUILayout.Space(150);

        GUILayout.BeginHorizontal();
        var size = EditorGUILayout.Vector2IntField("Map Size", new Vector2Int(t.Map.Width, t.Map.High), GUILayout.ExpandWidth(true));
        t.Map.Width = size.x;
        t.Map.High = size.y;
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        t.Map.Blueprint = EditorGUILayout.IntField("Blueprint", t.Map.Blueprint);
        GUILayout.EndHorizontal();
    }
}
