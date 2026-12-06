using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClockwiseVector3Comparer : IComparer<Vector3>
{
    private Vector2 _Origin;
    public Vector2 Origin { get { return _Origin; } set { _Origin = value; } }

    public ClockwiseVector3Comparer(Vector3 origin)
    {
        _Origin = origin;
    }

    public int Compare(Vector3 v1, Vector3 v2)
    {
        return Mathf.Atan2(v1.x, v1.z).CompareTo(Mathf.Atan2(v2.x, v2.z));
    }

    public int CompareByOrigin(Vector3 first, Vector3 second)
    {
        return IsClockwise(first, second, _Origin);
    }

    public static int IsClockwise(Vector2 first, Vector2 second, Vector2 origin)
    {
        if (first == second)
            return 0;

        Vector2 firstOffset = first - origin;
        Vector2 secondOffset = second - origin;

        float angle1 = Mathf.Atan2(firstOffset.x, firstOffset.y);
        float angle2 = Mathf.Atan2(secondOffset.x, secondOffset.y);

        if (angle1 < angle2)
            return -1;

        if (angle1 > angle2)
            return 1;

        // Check to see which point is closest
        return (firstOffset.sqrMagnitude < secondOffset.sqrMagnitude) ? -1 : 1;
    }
}
