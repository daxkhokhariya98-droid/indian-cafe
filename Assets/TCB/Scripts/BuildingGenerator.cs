using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TCB;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(BuildingType))]
public class BuildingGenerator : MonoBehaviour
{
    public float FloorSize = 3.0f;
    public int FloorCount = 3;
    private List<GameObject> TopRoofList;
    private List<GameObject> MiddleFloorList;
    private List<GameObject> FirstFloorList;
    private List<GameObject> GroundList;

    private System.Random rand;

    public void CreateRandomBundle()
    {
        for (int i = 0; i < 10; i++)
        {
            try
            {
                GenerateBuilding(i);
                SavePrefab();
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }
    }
    public void GetModelList()
    {
        TopRoofList = TCB.Helper.Instance.GetBuildingsRoofList();
        MiddleFloorList = TCB.Helper.Instance.GetBuildingsMiddleFloorList();
        FirstFloorList = TCB.Helper.Instance.GetBuildingsFirstFloorList();
        GroundList = TCB.Helper.Instance.GetBuildingsGroundList();
    }

    // Update is called once per frame
    public void GenerateBuilding(int floorCount = 0, bool isRandom = false)
    {
        DeleteBuilding();

        rand = new System.Random();
        FloorCount = isRandom ? rand.Next(0, 10) : floorCount;

        this.gameObject.GetComponent<BuildingType>().Level = (Enumerators.BuildingLevel)FloorCount + 1;

        //Get Random Model
        var randtopRoof = new System.Random().Next(TopRoofList.Count);
        var topRoof = TopRoofList[randtopRoof];

        var randmiddleFloor = new System.Random().Next(MiddleFloorList.Count);
        var middleFloor = MiddleFloorList[randmiddleFloor];

        var randfirstFloor = new System.Random().Next(FirstFloorList.Count);
        var firstFloor = FirstFloorList[randfirstFloor];

        var randGround = new System.Random().Next(GroundList.Count);
        var ground = GroundList[randGround];

        var groundOffset = (FloorSize / 30);
        var firstFloorOffset = FloorSize;

        // Instantiate
        ground = Instantiate(ground, new Vector3(0, 0, 0), Quaternion.identity, this.gameObject.transform);
        ground.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));

        firstFloor = Instantiate(firstFloor, new Vector3(0, groundOffset, 0), Quaternion.identity, this.gameObject.transform);
        firstFloor.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));

        for (int i = 0; i < FloorCount; i++)
        {
            new System.Random().Next(MiddleFloorList.Count);
            middleFloor = MiddleFloorList[randmiddleFloor];

            middleFloor = Instantiate(middleFloor, new Vector3(0, FloorSize*i + firstFloorOffset, 0), Quaternion.identity, this.gameObject.transform);
            middleFloor.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));
        }

        topRoof = Instantiate(topRoof, new Vector3(0, FloorSize* FloorCount + firstFloorOffset, 0), Quaternion.identity, this.gameObject.transform);
        topRoof.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));

        // Add Random rotation
        //var nextRand = rand.Next(0, 4);
        //var randInt = new List<int> { 0, 90, 180, 270 };
        //this.gameObject.transform.Rotate(new Vector3(0, randInt[nextRand], 0));
    }

    public void GenerateHouse(int floorCount = 0, bool isRandom = false)
    {
        DeleteBuilding();

        rand = new System.Random();
        FloorCount = isRandom ? rand.Next(0, 1) : floorCount;

        //Get Random Model
        var randtopRoof = new System.Random().Next(TopRoofList.Count);
        var topRoof = TopRoofList[randtopRoof];

        var randmiddleFloor = new System.Random().Next(MiddleFloorList.Count);
        var middleFloor = MiddleFloorList[randmiddleFloor];

        var randfirstFloor = new System.Random().Next(FirstFloorList.Count);
        var firstFloor = FirstFloorList[randfirstFloor];

        var randGround = new System.Random().Next(GroundList.Count);
        var ground = GroundList[randGround];

        var groundOffset = (FloorSize / 30);
        var firstFloorOffset = FloorSize;

        // Instantiate
        ground = Instantiate(ground, new Vector3(0, 0, 0), Quaternion.identity, this.gameObject.transform);
        ground.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));

        topRoof = Instantiate(topRoof, new Vector3(0, FloorSize * FloorCount + firstFloorOffset, 0), Quaternion.identity, this.gameObject.transform);
        topRoof.transform.Translate(new Vector3(this.gameObject.transform.position.x, 0, this.gameObject.transform.position.z));

    }

    public void DeleteBuilding()
    {
        var childCount = this.gameObject.transform.childCount;
        if (childCount == 0) return;
        for (int i = childCount - 1; i >= 0; i--)
        {
            var chl = this.gameObject.transform.GetChild(i);
            DestroyImmediate(chl.gameObject);
        }
    }

    public void SavePrefab()
    {
        try
        {
            var go = this.gameObject;
            var levellabel = $"Level_{FloorCount + 1}";
            go.GetComponent<BuildingType>().Level = (Enumerators.BuildingLevel)FloorCount+1;

            if (go)
            {
                var name = Constant.GetBuildingName(levellabel);
                var pref = PrefabUtility.SaveAsPrefabAsset(go, name);
                if(pref)
                    Debug.Log($"Saved : {pref.name}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
        }
    }
}