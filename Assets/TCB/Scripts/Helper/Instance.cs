using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TCB.BO;
using UnityEngine;

namespace TCB.Helper
{
    public class Instance : MonoBehaviour
    {
        public static System.Random rand = new System.Random();
        private static List<GameObject> roadList = Resources.LoadAll<GameObject>("_Roads").ToList();
        private static List<GameObject> emptyList = Resources.LoadAll<GameObject>("_Buildings").Where(w => w.GetComponent<BuildingType>().Level == Enumerators.BuildingLevel.Empty).ToList();
        private static List<GameObject> buildingList = Resources.LoadAll<GameObject>("_Buildings").Where(w => w.GetComponent<BuildingType>().Level != Enumerators.BuildingLevel.Empty).ToList();

        public static GameObject GetInstance(int x, int y, Map map)
        {
            var res = map.Matrix[x, y];
            var emptyList = Resources.LoadAll<GameObject>("_Buildings").Where(w => w.GetComponent<BuildingType>().Level == Enumerators.BuildingLevel.Empty).ToList();

            switch (res)
            {
                // Empty
                case 0:
                    return emptyList[rand.Next(emptyList.Count)];
                // Road
                case 1:
                    return GetRoad(x, y, map);
                // Building
                case 2:
                    return GetBuilding(x, y, map);
                case 3:
                    return GetBuilding(x, y, map);
                case 4:
                    return GetBuilding(x, y, map);
                default:
                    return null;
            }
        }

        public static List<GameObject> GetBuildingsRoofList() => GetGameObjectFromResourceByFolderName(TCB.Constant.BuildingRoofModelPath);
        public static List<GameObject> GetBuildingsMiddleFloorList() => GetGameObjectFromResourceByFolderName(TCB.Constant.BuildingMiddleFloorModelPath);
        public static List<GameObject> GetBuildingsFirstFloorList() => GetGameObjectFromResourceByFolderName(TCB.Constant.BuildingFirstFloorModelPath);
        public static List<GameObject> GetBuildingsGroundList() => GetGameObjectFromResourceByFolderName(TCB.Constant.BuildingGroundModelPath);

        private static List<GameObject> GetGameObjectFromResourceByFolderName(string folderName)
        {
            var golist = new List<GameObject>();
            try
            {
                var fileList = System.IO.Directory.GetFiles(TCB.Constant.BaseResourcePath + folderName)
                    .Where(s => s.EndsWith(".obj") || s.EndsWith(".fbx")).ToList();
                foreach (var go in fileList)
                {
                    var filename = go.Replace(TCB.Constant.BaseResourcePath, "").Replace(".obj", "").Replace(".fbx", "");
                    var emptyList = Resources.Load(filename, typeof(GameObject)) as GameObject;
                    golist.Add(emptyList);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError(ex);
            }
            return golist;
        }

        private static GameObject GetRoad(int x, int y, Map map)
        {
            GameObject go = null;
            try
            {
                var ngb = new Neighbour(x, y, map);
                switch (ngb.Count)
                {
                    case 1:
                        // Road End
                        if (ngb.HasBottom)
                            return GetRoadModel(Enumerators.RoadType.Road_End, 0);
                        if (ngb.HasLeft)
                            return GetRoadModel(Enumerators.RoadType.Road_End, 90);
                        if (ngb.HasTop)
                            return GetRoadModel(Enumerators.RoadType.Road_End, 180);
                        if (ngb.HasRight)
                            return GetRoadModel(Enumerators.RoadType.Road_End, -90);
                        break;
                    case 2:
                        // Road
                        if (ngb.Has2Vertical && !ngb.HasStop)
                            return GetRoadModel(Enumerators.RoadType.Road_Base, 0);
                        if (ngb.Has2Horizontal && !ngb.HasStop)
                            return GetRoadModel(Enumerators.RoadType.Road_Base, 90);
                        // Stop
                        if (ngb.HasStopBottom)
                            return GetRoadModel(Enumerators.RoadType.Road_Stop, 0);
                        if (ngb.HasStopLeft)
                            return GetRoadModel(Enumerators.RoadType.Road_Stop, 90);
                        if (ngb.HasStopTop)
                            return GetRoadModel(Enumerators.RoadType.Road_Stop, 180);
                        if (ngb.HasStopRight)
                            return GetRoadModel(Enumerators.RoadType.Road_Stop, -90);
                        // Curb
                        if (ngb.Has2Bottom)
                            return GetRoadModel(Enumerators.RoadType.Road_Curb, 0);
                        if (ngb.Has2Left)
                            return GetRoadModel(Enumerators.RoadType.Road_Curb, 90);
                        if (ngb.Has2Top)
                            return GetRoadModel(Enumerators.RoadType.Road_Curb, 180);
                        if (ngb.Has2Right)
                            return GetRoadModel(Enumerators.RoadType.Road_Curb, -90);
                        break;
                    case 3:
                        // T-join
                        if (ngb.Has3Bottom)
                            return GetRoadModel(Enumerators.RoadType.Cross_TJoin, 0);
                        if (ngb.Has3Left)
                            return GetRoadModel(Enumerators.RoadType.Cross_TJoin, 90);
                        if (ngb.Has3Top)
                            return GetRoadModel(Enumerators.RoadType.Cross_TJoin, 180);
                        if (ngb.Has3Right)
                            return GetRoadModel(Enumerators.RoadType.Cross_TJoin, -90);
                        break;
                    case 4:
                        // Cross
                        return GetRoadModel(Enumerators.RoadType.Cross_Base, 0);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("GetRoad error! \n"+ ex.Message.ToString());
            }
            return go;
        }

        private static GameObject GetRoadModel(Enumerators.RoadType type, float rotationY = 0)
        {
            GameObject go = null;
            go = roadList.Where(w => w.GetComponent<RoadType>().Road == type).ToArray().First();
            var rot = new Vector3(0, 0, 0);
            go.transform.rotation = Quaternion.Euler(rot.x, rotationY, rot.z);
            return go;
        }

        private static GameObject GetBuilding(int x, int y, Map map)
        {
            GameObject go = null;
            try
            {
                var urban = 1;

                urban = GetMapUrban(x, y, map);
                if (urban == 0) urban = UnityEngine.Random.Range(1, 2);
                if (urban == 1) urban = UnityEngine.Random.Range(1, 2);
                if (urban == 2) urban = UnityEngine.Random.Range(1, 3);
                if (urban == 3) urban = UnityEngine.Random.Range(3, 6);
                if (urban == 4) urban = UnityEngine.Random.Range(3, 6);
                if (urban == 5) urban = UnityEngine.Random.Range(4, 7);
                if (urban == 6) urban = UnityEngine.Random.Range(4, 7);
                if (urban == 7) urban = UnityEngine.Random.Range(6, 8);
                if (urban == 8) urban = UnityEngine.Random.Range(6, 8);
                if (urban == 9) urban = UnityEngine.Random.Range(8, 10);
                if (urban == 10) urban = UnityEngine.Random.Range(8, 11);
                // Get ice By urban
                var list = buildingList.Where(w => w.GetComponent<BuildingType>().Level == (Enumerators.BuildingLevel)urban).ToArray();
                go = list[rand.Next(list.Count())];
            }
            catch (Exception ex)
            {
                Debug.LogError("GetBuilding error! \n" + ex.Message.ToString());
            }
            return go;
        }

        private static int GetMapUrban(int x, int y, Map map)
        {
            var urban = 1;

            var resX = 0;
            var resY = 0;
            var width = map.Width;
            var height = map.High;
            var widthHalf = width / 2;
            var heightHalf = height / 2;
            // Get X
            if (x <= widthHalf)
            {
                var XrangeMin = 0;
                var XrangeMax = widthHalf;
                resX = InverseLerp(XrangeMin, XrangeMax, x);
            }
            else
            {
                var XrangeMin = widthHalf;
                var XrangeMax = width;
                resX = InverseLerp(XrangeMax, XrangeMin, x);
            }
            // Get Y
            if (y <= heightHalf)
            {
                var YrangeMin = 0;
                var YrangeMax = heightHalf;
                resY = InverseLerp(YrangeMin, YrangeMax, y);
            }
            else
            {
                var YrangeMin = heightHalf;
                var YrangeMax = height;
                resY = InverseLerp(YrangeMax, YrangeMin, y);
            }
            //Console.WriteLine($"res ({x}, {y})= [{resX}], [{resY}]");
            urban = Math.Min(resX, resY);
            return urban == 0 ? 1 : urban;

        }
        public static int InverseLerp(int min, int max, int value)
        {
            var floatRes = (Convert.ToDouble(value) - Convert.ToDouble(min)) / (Convert.ToDouble(max) - Convert.ToDouble(min));
            var intRes = Convert.ToInt32(floatRes * 100f);
            return (Convert.ToInt32(Math.Round(intRes / 10.0)));
        }

    }
}
