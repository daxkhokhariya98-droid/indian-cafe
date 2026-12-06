using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

public class GizmoGrid : MonoBehaviour
{
    [Header("Base Building 15x15")]
    [Tooltip("if 'true' will start the grid at Gameobject position")]
    public bool FromOrigin = false;
    [Tooltip("A regular building in average is 15 m².")]
    public int GridWidth = 20;
    [Tooltip("A regular building in average is 15 m².")]
    public int GridHeight = 20;
    public Color GridColor = Color.grey;
    public int footprint = 10;
    
    void OnDrawGizmos()
    {
        //DrawGrid();
        //DrawPoint();
        Gizmos.color = Color.blue;
        for (int h = 0; h <= GridHeight; h++)
        {
            for (int w = 0; w <= GridWidth; w++)
            {
                var newW = w * footprint;
                var newH = h * footprint;
                //var parentPos = this.gameObject.transform.position;
                //var pos = parentPos + (FromOrigin ? new Vector3(w, 0, h) : new Vector3(w - (GridWidth / 2), 0, h - (GridHeight / 2)));
                //Gizmos.DrawSphere(pos, 1f);


                //DrawPoint(newW, newH);
                DrawHorizontalLine(newW, newH);
                DrawVerticalLine(newW, newH);
            }
        }
    }
    void OnSceneGUI()
    {
        Event e = Event.current;
        Handles.BeginGUI();
        Rect r = new Rect(0, 0, 500, 500);
        GUI.Box(r, "");
        Handles.EndGUI();
    }

    private void DrawHorizontalLine(int newW, int newH)
    {
        var parentPos = this.gameObject.transform.position;
        var offsetW = footprint / 2;
        var offsetH = footprint / 2;
        // Draw Horizontal Line
        Gizmos.color = GridColor;
        var startPos = parentPos + new Vector3(newW      - offsetW, 0, newH - offsetH);
        var endPos   = parentPos + new Vector3(GridWidth + offsetW, 0, newH - offsetH);
        Gizmos.DrawLine(startPos, endPos);
    }

    private void DrawVerticalLine(int newW, int newH)
    {
        var parentPos = this.gameObject.transform.position;
        var offsetW = footprint / 2;
        var offsetH = footprint / 2;
        // Draw Vertical Line
        Gizmos.color = GridColor;
        var startPos = parentPos + new Vector3(newW - offsetW, 0, newH       - offsetH);
        var endPos   = parentPos + new Vector3(newW - offsetW, 0, GridHeight + offsetH);
        Gizmos.DrawLine(startPos, endPos);
    }

    // Draw Grid Point
    void DrawPoint(int w, int h)
    {
        var parentPos = this.gameObject.transform.position;
        var offsetW = footprint / 2;
        var offsetH = footprint / 2;
        // Draws a blue line from this transform to the target
        Gizmos.color = Color.blue;
        var pos = parentPos + new Vector3(w - offsetW, 0, h - offsetW);
        Gizmos.DrawSphere(pos, 1f);
    }

    //// Draw Grid Line
    //void DrawGrid()
    //{
    //    var parentPos = this.gameObject.transform.position;
    //    var offsetW = footprint / 2;
    //    var offsetH = footprint / 2;
    //    // Draw Horizontal Line
    //    Gizmos.color = Color.yellow;
    //    for (int y = 0; y <= GridHeight; y++)
    //    {
    //        var startPos = parentPos + new Vector3(0 - offsetW * footprint, 0, y * footprint - offsetH );
    //        var endPos = parentPos + new Vector3(GridWidth - offsetW* footprint, 0, y - offsetH* footprint);
    //        Gizmos.DrawLine(startPos, endPos);
    //    }
    //    // Draw Vertical Line
    //    Gizmos.color = Color.red;
    //    for (int x = 0; x <= GridWidth; x++)
    //    {
    //        var startPos = parentPos + new Vector3(x - offsetW, 0, 0 - offsetH);
    //        var endPos = parentPos + new Vector3(x - offsetW, 0, GridHeight - offsetH);
    //        Gizmos.DrawLine(startPos, endPos);
    //    }
    //}
}
