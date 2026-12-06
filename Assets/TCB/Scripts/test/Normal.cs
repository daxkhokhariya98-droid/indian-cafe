using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal : MonoBehaviour
{
    // points A, B and C
    public Transform[] points;
    // Lerp Value slider used to set the tail of the perpendicular vector
    [Range(0f, 1.0f)] public float lerpValue = 1.0f;
    // radius of each wire sphere
    public float radius = 0.1f;

    private void OnDrawGizmos()
    {
        if (points == null || points.Length < 3) return;
        // I assigned each gameobject position to appropriate point
        Vector3 A = points[0].position;
        Vector3 B = points[1].position;
        Vector3 C = points[2].position;

        // This draws wire spheres for debugging purpose
        //Gizmos.DrawWireSphere(A, radius);
        //Gizmos.DrawWireSphere(B, radius);
        //Gizmos.DrawWireSphere(C, radius);

        // this is the direction between A and B vectors. Thumb finger. It is the Vector3.Cross second parameter.
        Vector3 thumb = B - A;

        // this is the tail of the perpendicular vector. You can manipulate the position of the tail as you wish, using Lerp Value slider in the inspector.
        Vector3 tail = Vector3.Lerp(A, B, lerpValue);

        // this is the first parameter of Vector3.Cross. Direction vector. Index finger.
        Vector3 indexFinger = C - B;
        // middleFinger is your perpendicular vector. It's the direction.
        Vector3 middleFinger = GetNormal(A, B, C);

        // This draws blue line from point A to point B. In other words from point A in the direction of point B.
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(A, thumb);

        // This draws green line from point B to point C. In other words from point B in the direction of point C.
        Gizmos.color = Color.green;
        Gizmos.DrawRay(B, indexFinger);

        // This draws red line from where the tail is in the direction of perpendicular vector. This is your vector.
        Gizmos.color = Color.red;
        Gizmos.DrawRay(tail, middleFinger*2);
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(tail, -middleFinger*2);
    }
    // https://answers.unity.com/questions/1468945/how-to-calculate-the-perpendicular-vector-to-a-dir.html
    private Vector3 GetNormal(Vector3 a, Vector3 b, Vector3 c,bool isLeft=true)
    {
        // A = 0.1.0, B = 0.0.0, C = 0.0.1
        var result = new Vector3();
        Vector3 thumb = b - a;
        Vector3 tail = Vector3.Lerp(a, b, lerpValue);
        Vector3 indexFinger = c - b;
        Vector3 middleFinger = Vector3.Cross(indexFinger, thumb);
        return result= isLeft ? - middleFinger : middleFinger;
    }
}
