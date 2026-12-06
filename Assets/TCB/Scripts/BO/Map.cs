using Newtonsoft.Json;
using UnityEngine;

[System.Serializable]
public class Map
{
    public int Width = 10;
    public int High = 10;
    public int Blueprint = 1;
    public int[,] Matrix;

    #region Constructor

    public Map(int x, int y, int bluprint)
    {
        Width = x;
        High = y;
        Blueprint = bluprint;
        Matrix = new int[Width, High];
    }

    #endregion

    #region Event

    public delegate void OnLoadMapEvents(Map map);
    public static event OnLoadMapEvents OnLoadMap;

    #endregion

    #region Method

    public void Load(string filename)
    {
        if (string.IsNullOrEmpty(filename)) return;
        var json = File.Read(filename);
        Map m = JsonConvert.DeserializeObject<Map>(json);
        OnLoadMap?.Invoke(m);
    }

    public void Save(Map map, string filename = "BaseMap")
    {
        if (string.IsNullOrEmpty(filename)) filename = "BaseMap";
        string json = JsonConvert.SerializeObject(map, Formatting.Indented,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        });
        File.Write(filename, json);
    }

    public void Generate(string filename, GameObject parent)
    {
        if (string.IsNullOrEmpty(filename)) return;
        var json = File.Read(filename);
        Map map = JsonConvert.DeserializeObject<Map>(json);
        var Root = GameObject.Find("BaseCity") == null ? new GameObject("BaseCity") : GameObject.Find("BaseCity");
        Root.transform.SetParent(parent.transform);

        for (int h = 0; h < map.High; h++)
        {
            for (int w = 0; w < map.Width; w++)
            {
                var pos = new Vector3(w * map.Blueprint, 0, h * map.Blueprint);
                var inst = TCB.Helper.Instance.GetInstance(w, h, map);
                var obj = GameObject.Instantiate(inst, pos, inst.transform.rotation);
                obj.name = $"{w},{h}";
                obj.transform.SetParent(Root.transform);
            }
        }
    }
    
    #endregion
}
