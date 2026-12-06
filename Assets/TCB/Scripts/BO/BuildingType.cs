using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingType : MonoBehaviour
{
    public Enumerators.BuildingType Type;
    public Enumerators.BuildingShape Shape;
    public Enumerators.BuildingLevel Level;

    void Start()
    {
        var bg = this.gameObject.GetComponent<BuildingGenerator>();
        if (bg)
            DestroyImmediate(bg);
    } 
    
    public void RotateClockWise()
    {
        this.gameObject.transform.Rotate(new Vector3(0, 90, 0));
    }

    public void RotateAntiClockWise()
    {
        this.gameObject.transform.Rotate(new Vector3(0, -90, 0));
    }
}
