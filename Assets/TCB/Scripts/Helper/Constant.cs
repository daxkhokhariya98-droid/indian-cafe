using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TCB
{
    public class Constant
    {
        public const string BaseCity = "BaseCity";

        public const string BaseTile = "BaseTile";
        public const string BaseTilePrefabPath = "Prefab/Tile";


        public static string BaseResourcePath = "Assets/TCB/Resources/";
        private readonly static string date = DateTime.Now.ToString("ddMMyyyyHHmmss");
        public static string NewCityPrefabPath = $"{BaseResourcePath}City/City_{date}.prefab";

        public static string BuildingRoofModelPath = $"Models/Buildings/_Roof/";
        public static string BuildingMiddleFloorModelPath = $"Models/Buildings/_MiddleFloor/";
        public static string BuildingFirstFloorModelPath = $"Models/Buildings/_FirstFloor/";
        public static string BuildingGroundModelPath = $"Models/Buildings/_Ground/";

        public static string GetBuildingName(string level)
        {
            var guid = Guid.NewGuid();
            return $"Assets/TCB/Resources/Buildings/Building_{level}_{guid}.prefab";
        }
    }
}
