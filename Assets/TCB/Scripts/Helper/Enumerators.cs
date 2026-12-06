using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enumerators : MonoBehaviour
{
    // Start is called before the first frame update
    public enum RoadType
    {
        Road_Base, Cross_Base, Cross_TJoin, Road_Curb, Road_End, Road_Stop
    }

    public enum BuildingType
    {
        House,
        Building
    }

    public enum BuildingShape
    {
        Shape_B,// 1

        Shape_D,// 11

        Shape_L,// 10
                // 11

        Shape_O,// 11
                // 11

        Shape_T,// 11
                // 01

        Shape_j// 01
               // 11
    }
    public enum BuildingLevel
    {
        Empty,
        Level_1,
        Level_2,
        Level_3,
        Level_4,
        Level_5,
        Level_6,
        Level_7,
        Level_8,
        Level_9,
        Level_10,
        Level_11
    }
}
