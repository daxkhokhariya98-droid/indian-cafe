using System;
using System.Linq;
using TCB;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TileCityManager : MonoBehaviour
{
    [SerializeField]
    public Map Map;

    private GameObject Tile;
    private GameObject Root;
    private Color paintingColor = Color.black;
    private int paintingDepth = 0;
    private int previousX = 0;
    private int previousY = 0;
    private Text file;
    System.Random rnd;
    private void Start()
    {
        // UI
        var ui = Resources.Load<GameObject>("Prefab/UI");
        Instantiate(ui);
        SetColorPaintToDepth(1);
        // Events
        WireEvents();
        // Map
        Map = new Map(Map.Width, Map.High, Map.Blueprint);
        // Filename
        file = GameObject.Find("txtFilename").GetComponent<Text>();
        // Camera
        Camera.main.transform.position = new Vector3(Map.Width * Map.Blueprint / 2 - (Map.Blueprint / 2f), 100, Map.High * Map.Blueprint / 2 - (Map.Blueprint / 2f));
        // Instantiate Root
        Root = new GameObject(Constant.BaseTile);
        Root.transform.SetParent(this.transform);
        // Instantiate Tile
        Tile = Resources.Load<GameObject>(Constant.BaseTilePrefabPath);
        Tile.transform.localScale = new Vector3(Map.Blueprint, 1, Map.Blueprint);
        for (int h = 0; h < Map.High; h++)
        {
            for (int w = 0; w < Map.Width; w++)
            {
                var pos = new Vector3(w * Map.Blueprint, 0, h * Map.Blueprint);
                var obj = Instantiate(Tile, pos, Quaternion.identity);
                obj.name = $"{w},{h}";
                obj.transform.SetParent(Root.transform);
            }
        }
    }

    private void WireEvents()
    {
        LinkUI();
        Map.OnLoadMap += Map_OnLoadMap;
    }

    private void Map_OnLoadMap(Map map)
    {
        // Map
        Map = new Map(map.Width, map.High, map.Blueprint);
        Map.Matrix = map.Matrix;
        // Camera
        Camera.main.transform.position = new Vector3(Map.Width * Map.Blueprint / 2 - (Map.Blueprint / 2f), 100, Map.High * Map.Blueprint / 2 - (Map.Blueprint / 2f));
        // Instantiate Root
        DestroyImmediate(Root);
        Root = new GameObject(Constant.BaseTile);
        Root.transform.SetParent(this.transform);
        // Instantiate Tile
        Tile = Resources.Load<GameObject>(Constant.BaseTilePrefabPath);
        Tile.transform.localScale = new Vector3(Map.Blueprint, 1, Map.Blueprint);
        for (int h = 0; h < map.High; h++)
        {
            for (int w = 0; w < map.Width; w++)
            {
                var pos = new Vector3(w * map.Blueprint, 0, h * map.Blueprint);
                var obj = Instantiate(Tile, pos, Quaternion.identity);
                obj.name = $"{w},{h}";
                obj.transform.SetParent(this.Root.transform);
                var depth = map.Matrix[w, h];
                SetColorPaintToDepth(depth);
                SetTile(w, h, depth);
            }
        }
        //Destroy(Tile);
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit) && Camera.main.GetComponent<CameraController>().IsTwoD)
        {
            // Tile Info
            Transform obj = hit.transform;
            var x = Convert.ToInt32(obj.transform.position.x / Map.Blueprint);
            var y = Convert.ToInt32(obj.transform.position.z / Map.Blueprint);
            var previousColor = obj.GetComponent<Renderer>().material.color;

            var leftMouseOn = Input.GetMouseButton(0);
            var rightMouseOn = Input.GetMouseButton(1);
            var ctrlKeyOn = Input.GetKeyDown(KeyCode.LeftControl);

            // Remove Value
            if (rightMouseOn)
            {
                var prevPaintingDepth = paintingDepth;
                SetColorPaintToDepth(0);
                SetTile(x, y, 0);
                //Debug.Log($"Paint Tile :{x}, {y} [depth {0}]");
                SetColorPaintToDepth(prevPaintingDepth);
            }        
            // Add Value 
            if (leftMouseOn)
            {
                var isSameX = x == previousX;
                var isSameY = y == previousY;
                var isSameTile = isSameX && isSameY;
                // Draw a Tile
                if(paintingDepth == 3)
                {
                    SetColorPaintToDepth(paintingDepth);
                    SetTile(x, y, paintingDepth);
                    SetTile(x+1, y, paintingDepth);
                    SetTile(x+1, y+1, paintingDepth);
                    SetTile(x, y+1, paintingDepth);
                }
                else
                {
                    SetColorPaintToDepth(paintingDepth);
                    SetTile(x, y, paintingDepth);
                }
                // Draw a line
                //if (Input.GetKey(KeyCode.LeftControl))
                //{
                //    if (isSameY)
                //    {
                //        rnd = new System.Random();
                //        var min = Math.Min(x, previousY);
                //        var max = Math.Max(x, previousY);
                //        var numbers = Enumerable.Range(min, max).OrderBy(w => w).ToList();
                //        Debug.Log($"Number series :{string.Join(", ", numbers)}");
                //        foreach (var num in numbers)
                //        {
                //            SetColorPaintToDepth(paintingDepth);
                //            SetTile(num, y, paintingDepth);

                //            // Set last Clicked tile
                //            previousX = num;
                //            previousY = y;
                //        }
                //    }
                //    if (isSameX)
                //    {
                //        rnd = new System.Random();
                //        var min = Math.Min(y, previousX);
                //        var max = Math.Max(y, previousX);
                //        var numbers = Enumerable.Range(min, max).OrderBy(w => w).ToList();
                //        Debug.Log($"Number series :{string.Join(", ", numbers)}");
                //        foreach (var num in numbers)
                //        {
                //            SetColorPaintToDepth(paintingDepth);
                //            SetTile(x, num, paintingDepth);

                //            // Set last Clicked tile
                //            previousX = x;
                //            previousY = num;
                //        }
                //    }
                //}
            }
            // LoadMaps
            if (Input.GetKey(KeyCode.Return))
                LoadFile();
        }
    }

    public void SaveFile()
    {
        Map.Save(Map, file.text);
    }

    public void LoadFile()
    {
        Map.Load(file.text);
    }

    public void GenerateMap()
    {
        if (string.IsNullOrEmpty(file.text)) return;
        DeleteCity();
        Map.Generate(file.text, this.gameObject);
    }

    public void MakePrefab()
    {
        var go = GameObject.Find(Constant.BaseCity);
        if (go)
            PrefabUtility.SaveAsPrefabAsset(go, Constant.NewCityPrefabPath);

    }

    #region UI

    private void LinkUI()
    {
        // Show/Hide Tile
        var btnShow = GameObject.Find("btnShow").GetComponent<Button>();
        btnShow.onClick.AddListener(ShowTileMap);

        // Paint Road
        var btnRoad = GameObject.Find("btnRoad").GetComponent<Button>();
        btnRoad.onClick.AddListener(() => SetColorPaintToDepth(1));
        // Paint Building 10x10
        var btnBuilding10 = GameObject.Find("btnBuilding10").GetComponent<Button>();
        btnBuilding10.onClick.AddListener(() => SetColorPaintToDepth(2));
        // Paint Building 20x20
        var btnBuilding20 = GameObject.Find("btnBuilding20").GetComponent<Button>();
        btnBuilding20.onClick.AddListener(() => SetColorPaintToDepth(3));
        // Paint Green 10
        var btnGreen10 = GameObject.Find("btnGreen10").GetComponent<Button>();
        btnGreen10.onClick.AddListener(() => SetColorPaintToDepth(4));

        // Load
        var btnLoad = GameObject.Find("btnLoad").GetComponent<Button>();
        btnLoad.onClick.AddListener(LoadFile);
        // Save
        var btnSave = GameObject.Find("btnSave").GetComponent<Button>();
        btnSave.onClick.AddListener(SaveFile);
        // Prefab
        var btnPrefab = GameObject.Find("btnPrefab").GetComponent<Button>();
        btnPrefab.onClick.AddListener(MakePrefab);

        // Delete
        var btnDelete = GameObject.Find("btnDelete").GetComponent<Button>();
        btnDelete.onClick.AddListener(DeleteCity);
        // Generate
        var btnGenerate = GameObject.Find("btnGenerate").GetComponent<Button>();
        btnGenerate.onClick.AddListener(GenerateMap);


        // Switch Camera
        var btnCamera = GameObject.Find("btnCamera").GetComponent<Button>();
        btnCamera.onClick.AddListener(SwitchCamera);
    }

    private void SetTile(int x, int y, int value)
    {
        try
        {
            if (x > Map.Width || y > Map.High) 
                return;
            //Debug.Log($"Set Tile :{previousX},{previousY} [depth {value}]");
            // Assigne value to GameObject
            var obj = GameObject.Find($"{x},{y}");
            Map.Matrix[x, y] = value;
            var rend = obj.GetComponent<MeshRenderer>();
            rend.material.SetColor("_BaseColor", paintingColor);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error saving Tile :{x},{y}[depth {value}]{Environment.NewLine}{ex.Message.ToString()}");
        }
    }

    private void SetColorPaintToDepth(int depth)
    {
        paintingDepth = depth;
        ColorUtility.TryParseHtmlString("#CFAC3F", out Color colorYellow);
        ColorUtility.TryParseHtmlString("#2EB55D", out Color colorGreen);
        switch (depth)
        {
            case 0:
                paintingColor = Color.white;
                break;
            case 1:
                paintingColor = Color.black;
                break;
            case 2:
                paintingColor = Color.gray;
                break;
            case 3:
                paintingColor = colorYellow;
                break;
            case 4:
                paintingColor = colorGreen;
                break;
            default:
                paintingColor = Color.white;
                break;
        }

    }

    //private Color GetColorPaintFromDepth(int depth)
    //{
    //    switch (depth)
    //    {
    //        case 1:
    //            return Color.black;
    //        case 2:
    //            return Color.gray;
    //        case 3:
    //            return Color.green;
    //        default:
    //            return Color.white;
    //    }

    //}

    private void DeleteCity()
    {
        if (GameObject.Find("BaseCity")) DestroyImmediate(GameObject.Find("BaseCity"));
    }

    private void ShowTileMap()
    {
        Root.SetActive(!Root.activeSelf);

        var icn = GameObject.Find("IconShow").GetComponent<Image>();
        var img = Resources.Load($"Icons/pic_visibility_{Root.activeSelf.ToString()}") as Texture2D;
        icn.sprite = Sprite.Create(img, new Rect(0.0f, 0.0f, img.width, img.height), new Vector2(0.5f, 0.5f), 100.0f);
    }

    private void SwitchCamera()
    {
        var cam = Camera.main.GetComponent<CameraController>();
        cam.IsTwoD = !cam.IsTwoD;

        var icn = GameObject.Find("IconView").GetComponent<Image>();
        var img = Resources.Load($"Icons/pic_cameraType_{cam.IsTwoD.ToString()}") as Texture2D;
        icn.sprite = Sprite.Create(img, new Rect(0.0f, 0.0f, img.width, img.height), new Vector2(0.5f, 0.5f), 100.0f);
    }

    #endregion
}
