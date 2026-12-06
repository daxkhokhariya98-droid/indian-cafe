using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Interpolation between points with a Catmull-Rom spline
//https://www.habrador.com/tutorials/interpolation/1-catmull-rom-splines/
public class CatmullRomSpline : MonoBehaviour
{
    //Has to be at least 4 points
    public Transform[] controlPointsList;
    //Are we making a line or a loop?
    public bool isLooping = true;
    [Range(0.1f,0.2f)]
    public float resolution = 0.2f;
    [Range(0f, 1.0f)] public float lerpValue = 1.0f;
    //Display without having to press play
    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        //Draw the Catmull-Rom spline between the points
        for (int i = 0; i < controlPointsList.Length; i++)
        {
            //Cant draw between the endpoints
            //Neither do we need to draw from the second to the last endpoint
            //...if we are not making a looping line
            if ((i == 0 || i == controlPointsList.Length - 2 || i == controlPointsList.Length - 1) && !isLooping)
            {
                continue;
            }

            DisplayCatmullRomSpline(i);
        }
            GetPointList();
    }

    public List<Vector3> GetPointList()
    {
        var pointList = new List<Vector3>();
        //Draw the Catmull-Rom spline between the points
        for (int pos = 0; pos < controlPointsList.Length; pos++)
        {
            //Cant draw between the endpoints
            //Neither do we need to draw from the second to the last endpoint
            //...if we are not making a looping line
            if ((pos == 0 || pos == controlPointsList.Length - 2 || pos == controlPointsList.Length - 1) && !isLooping)
            {
                continue;
            }

            //The 4 points we need to form a spline between p1 and p2
            Vector3 p0 = controlPointsList[ClampListPos(pos - 1)].position;
            Vector3 p1 = controlPointsList[pos].position;
            Vector3 p2 = controlPointsList[ClampListPos(pos + 1)].position;
            Vector3 p3 = controlPointsList[ClampListPos(pos + 2)].position;


            //The start position of the line
            Vector3 lastPos = p1;
            pointList.Add(lastPos);
            //How many times should we loop?
            int loops = Mathf.FloorToInt(1f / resolution);

            for (int i = 1; i <= loops; i++)
            {
                //Which t position are we at?
                float t = i * resolution;

                //Find the coordinate between the end points with a Catmull-Rom spline
                Vector3 newPos = GetCatmullRomPosition(t, p0, p1, p2, p3);

                pointList.Add(newPos);
            }
        }
        return pointList;
    }

    //Display a spline between 2 points derived with the Catmull-Rom spline algorithm
    void DisplayCatmullRomSpline(int pos)
    {
        var pointList = GetPointList();
        foreach (var point in pointList)
        {
            // Draw point
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(point, 0.01f);
            // Draw Y
            var c = point + new Vector3(0, 0.1f, 0);
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(c, 0.01f);
        }
        // Draw handle
        Gizmos.color = Color.blue;
        for (int i = 0; i < controlPointsList.Length-1; i= i+2)
        {
            Gizmos.DrawLine(controlPointsList[i].transform.position, controlPointsList[i + 1].transform.position);
        }
        // Draw Normal
        for (int i = 0; i < pointList.Count-1; i++)
        {

            var a = pointList[2] + new Vector3(0, 0.1f, 0);
            var b = pointList[1];
            var c = pointList[0];
            // Left
            Gizmos.color = Color.yellow;
            var res = GetNormal(a, b, c);
            Gizmos.DrawSphere(res, 0.01f);
            Gizmos.DrawLine(pointList[i], res);
            //// Right
            //Gizmos.color = Color.green;
            //Gizmos.DrawSphere(-res, 0.01f);
            //Gizmos.DrawLine(pointList[i], -res);

            //Draw Line
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointList[i], pointList[i + 1]);
        }
    }

    // Get the normal to a triangle from the three corner points, a, b, c.
    // https://answers.unity.com/questions/1468945/how-to-calculate-the-perpendicular-vector-to-a-dir.html
    private Vector3 GetNormal(Vector3 a, Vector3 b, Vector3 c, bool isLeft = true)
    {
        // A = 0.1.0, B = 0.0.0, C = 0.0.1
        var result = new Vector3();
        Vector3 thumb = b - a;
        Vector3 tail = Vector3.Lerp(a, b, lerpValue);
        Vector3 indexFinger = c - b;
        Vector3 middleFinger = Vector3.Cross(indexFinger, thumb);
        return result = isLeft ? -middleFinger : middleFinger;
    }

    //Clamp the list positions to allow looping
    int ClampListPos(int pos)
    {
        if (pos < 0)
        {
            pos = controlPointsList.Length - 1;
        }

        if (pos > controlPointsList.Length)
        {
            pos = 1;
        }
        else if (pos > controlPointsList.Length - 1)
        {
            pos = 0;
        }

        return pos;
    }

    //Returns a position between 4 Vector3 with Catmull-Rom spline algorithm
    //http://www.iquilezles.org/www/articles/minispline/minispline.htm
    Vector3 GetCatmullRomPosition(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        //The coefficients of the cubic polynomial (except the 0.5f * which I added later for performance)
        Vector3 a = 2f * p1;
        Vector3 b = p2 - p0;
        Vector3 c = 2f * p0 - 5f * p1 + 4f * p2 - p3;
        Vector3 d = -p0 + 3f * p1 - 3f * p2 + p3;

        //The cubic polynomial: a + b * t + c * t^2 + d * t^3
        Vector3 pos = 0.5f * (a + (b * t) + (c * t * t) + (d * t * t * t));

        return pos;
    }
}
