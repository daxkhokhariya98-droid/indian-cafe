using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class TileCityBuilderEditor : EditorWindow
{
    [HideInInspector]
    public int MapWidth = 10;
    public int MapHigh = 10;

    [SerializeField]
    private List<List<TileGrid>> TileGridList;

    [HideInInspector]
    public int Lanes;
    private Vector2 offset;
    private Vector2 drag;

    private float menuBarHeight = 20f;
    private Rect menuBar;

    GameObject TheMap;

    [MenuItem("Window/Tile City Builder/City Builder")]
    private static void OpenWindow()
    {
        TileCityBuilderEditor window = GetWindow<TileCityBuilderEditor>();
        window.titleContent = new GUIContent("City Builder");
    }

    private void OnEnable()
    {
        CreateTileGridList(MapWidth, MapHigh);
    }

    private void OnGUI()
    {

        for (int R = 0; R < MapWidth; R++)
        {
                GUILayout.BeginHorizontal();

            for (int C = 0; C < MapHigh; C++)
            {
                //Texture button_tex = Resources.Load("Texture/Cross") as Texture2D;
                //GUIContent button_tex_con = new GUIContent(button_tex);
                //if (GUILayout.Button(button_tex_con, GUILayout.Width(32), GUILayout.Height(32)))
                //{
                //    Debug.Log($"{R}-{C}");
                //}

            }
                GUILayout.EndHorizontal();
        }

        DrawGrid(30, 0.2f, Color.gray);
        DrawGrid(150, 0.6f, Color.gray);
        DrawTileGridList();
        DrawMenuBar();
        //ProcessGridBoxesEvents(Event.current);
        ProcessEvents(Event.current);

        if (GUI.changed) Repaint();
    }

    private void DrawGrid(float gridSpacing, float gridOpacity, Color gridColor)
    {
        int widthDivs = Mathf.CeilToInt(position.width / gridSpacing);
        int heightDivs = Mathf.CeilToInt(position.height / gridSpacing);

        Handles.BeginGUI();
        Handles.color = new Color(gridColor.r, gridColor.g, gridColor.b, gridOpacity);

        offset += drag * 0.5f;
        Vector3 newOffset = new Vector3(offset.x % gridSpacing, offset.y % gridSpacing, 0);

        for (int i = 0; i < widthDivs; i++)
        {
            Handles.DrawLine(new Vector3(gridSpacing * i, -gridSpacing, 0) + newOffset, new Vector3(gridSpacing * i, position.height, 0f) + newOffset);
        }

        for (int j = 0; j < heightDivs; j++)
        {
            Handles.DrawLine(new Vector3(-gridSpacing, gridSpacing * j, 0) + newOffset, new Vector3(position.width, gridSpacing * j, 0f) + newOffset);
        }

        Handles.color = Color.white;
        Handles.EndGUI();
    }

    private void CreateTileGridList(int Col, int Ro)
    {
        if (TileGridList == null)
        {
            TileGridList = new List<List<TileGrid>>();
            for (int R = 0; R < Ro; R++)
            {

                for (int C = 0; C < Col; C++)
                {
                    TileGridList.Add(new List<TileGrid>());
                    var size = 32;
                    TileGridList[C].Add(new TileGrid(new Vector2(C * size + 1, R * size + 1), Resources.Load("Texture/Cross") as Texture2D, 0, C, R, size));
                    
                }
            }
            //mapscript.updateColumns(Col, Ro);
        }
    }

    private void DrawTileGridList()
    {
        if (TileGridList != null)
        {
            for (int C = 0; C < TileGridList.Count; C++)
            {
                GUILayout.BeginHorizontal();
                for (int R = 0; R < TileGridList[C].Count; R++)
                {
                    TileGridList[C][R].Draw();
                }
                GUILayout.EndHorizontal();
            }
        }
    }

    private void ProcessEvents(Event e)
    {
        drag = Vector2.zero;
        switch (e.type)
        {
            case EventType.MouseDown:
                if (e.button == 1)
                {
                    OpenContextMenu(e.mousePosition);
                }
                break;
            case EventType.MouseUp:
                //Save("TileGridList" + mapscript.name, "mapdata" + mapscript.name);
                //CurrentGridBox.Set(-100, -100);
                Debug.Log(e.delta);
                break;
            case EventType.MouseDrag:
                if (e.button == 2)
                {
                    OnDrag(e.delta);
                }
                break;
            case EventType.ScrollWheel:
                if (e.button == 2)
                {
                    OnDrag(e.delta);
                }
                break;
        }
    }

    private void OpenContextMenu(Vector2 mousePosition)
    {
        GenericMenu genericMenu = new GenericMenu();
        //if (!IsInsideDrawingArea(mousePosition))
        //{
        //    genericMenu.AddItem(new GUIContent("Expand to here"), false, () => ExpandTo(mousePosition));
        //    genericMenu.AddSeparator("");
        //}
        genericMenu.AddItem(new GUIContent("One Lane"), false, () => SetDepth(0));
        genericMenu.AddItem(new GUIContent("Two Lanes"), false, () => SetDepth(1));
        genericMenu.AddItem(new GUIContent("Three Lanes"), false, () => SetDepth(2));
        genericMenu.AddSeparator("");
        genericMenu.AddItem(new GUIContent("New City"), false, () => FakeMethods());
        genericMenu.AddItem(new GUIContent("Reset City"), false, () => FakeMethods());
        genericMenu.ShowAsContext();
    }

    private void SetDepth(int depth)
    {
        Lanes = depth;
    }

    private void FakeMethods() { }


    private bool IsInsideDrawingArea(Vector2 mousePosition)
    {
        if (mousePosition.y < TileGridList[0][0].rect.y)
        {
            return false;
        }
        if (mousePosition.y > TileGridList[MapWidth - 1][MapHigh - 1].rect.y + 30)
        {
            return false;
        }
        if (mousePosition.x < TileGridList[0][0].rect.x)
        {
            return false;
        }
        if (mousePosition.x > TileGridList[MapWidth - 1][MapHigh - 1].rect.x + 30)
        {
            return false;
        }
        return true; ;

    }

    private void DrawMenuBar()
    {
        menuBar = new Rect(0, 0, position.width, menuBarHeight);

        GUILayout.BeginArea(menuBar, EditorStyles.toolbar);
        GUILayout.BeginHorizontal();
        if (Lanes != 3)
        {
            EditorGUILayout.LabelField(("lanes:" + (Lanes + 1)), GUILayout.Width(50));
        }
        else
        {
            EditorGUILayout.LabelField(("Customized Pieces"), GUILayout.Width(120));
        }

        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    //private void ProcessGridBoxesEvents(Event e)
    //{
    //    if (TileGridList != null)
    //    {
    //        for (int C = 0; C < TileGridList.Count; C++)
    //        {
    //            for (int R = 0; R < TileGridList[C].Count; R++)
    //            {
    //                bool guiChanged = TileGridList[C][R].ProcessEvent(e);
    //                if (guiChanged)

    //                {
    //                    bool specialCase = mapscript.getpartname(C, R) == "4_fourway" || mapscript.getpartname(C, R) == "3_fourway" || mapscript.getpartname(C, R) == "2_fourway" || mapscript.getpartname(C, R) == "1_fourway" || mapscript.getpartname(C, R) == "1_bridge1" || mapscript.getpartname(C, R) == "2_bridge1" || mapscript.getpartname(C, R) == "3_bridge1" || mapscript.getpartname(C, R) == "4_bridge1";
    //                    if (CurrentGridBox.x != C || CurrentGridBox.y != R)
    //                    {
    //                        CurrentGridBox.Set(C, R);
    //                        if (TileGridList[C][R].HelperInt == 1)
    //                        {
    //                            TileGridList[C][R].HelperInt = 0;
    //                            InitialDraggingBool = !TileGridList[C][R].IsOn;
    //                        }
    //                        GUI.changed = true;
    //                        int id = 0;
    //                        if (!specialCase)
    //                        {
    //                            TileGridList[C][R].IsOn = InitialDraggingBool;
    //                            id = GetID(C, R, true);
    //                            TileGridList[C][R].UpdateTexture(TM.GetTextureByID(id), id);

    //                            try
    //                            {
    //                                id = GetID(C + 1, R, false);
    //                                TileGridList[(C + 1)][R].UpdateTexture(TM.GetTextureByID(id), id);
    //                            }
    //                            catch (System.Exception exe) { };

    //                            try
    //                            {
    //                                id = GetID(C - 1, R, false);
    //                                TileGridList[(C - 1)][R].UpdateTexture(TM.GetTextureByID(id), id);
    //                            }
    //                            catch (Exception exe) { };

    //                            try
    //                            {
    //                                id = GetID(C, R + 1, false);
    //                                TileGridList[C][R + 1].UpdateTexture(TM.GetTextureByID(id), id);
    //                            }
    //                            catch (Exception exe) { };

    //                            try
    //                            {
    //                                id = GetID(C, R - 1, false);
    //                                TileGridList[C][R - 1].UpdateTexture(TM.GetTextureByID(id), id);
    //                            }
    //                            catch (Exception exe) { };
    //                        }

    //                        if (InitialDraggingBool)
    //                        {
    //                            mapscript.setpartexist(C, R, true);
    //                            BuildPart(C, R, true);

    //                            if (C > 0 && mapscript.Getpartexist(C - 1, R))
    //                            {
    //                                BuildPart(C - 1, R, false);
    //                            }
    //                            if (C < columns && mapscript.Getpartexist(C + 1, R))
    //                            {
    //                                BuildPart(C + 1, R, false);
    //                            }
    //                            if (R > 0 && mapscript.Getpartexist(C, R - 1))
    //                            {
    //                                BuildPart(C, R - 1, false);
    //                            }
    //                            if (R < rows && mapscript.Getpartexist(C, R + 1))
    //                            {
    //                                BuildPart(C, R + 1, false);
    //                            }
    //                        }
    //                        else
    //                        {
    //                            if (specialCase)
    //                            {
    //                                BuildPart(C, R, true);
    //                                BuildGridBoxBridgeScript(C, R);
    //                            }
    //                            else
    //                            {
    //                                mapscript.setpartexist(C, R, false);
    //                                mapscript.Setpartname(C, R, "");
    //                                mapscript.Destroypart(C, R);
    //                            }
    //                            if (C > 0 && mapscript.Getpartexist(C - 1, R))
    //                            {
    //                                BuildPart(C - 1, R, false);
    //                            }
    //                            if (C < columns && mapscript.Getpartexist(C + 1, R))
    //                            {
    //                                BuildPart(C + 1, R, false);
    //                            }
    //                            if (R > 0 && mapscript.Getpartexist(C, R - 1))
    //                            {
    //                                BuildPart(C, R - 1, false);
    //                            }
    //                            if (R < rows && mapscript.Getpartexist(C, R + 1))
    //                            {
    //                                BuildPart(C, R + 1, false);
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }
    //}

    private void OnDrag(Vector2 delta)
    {
        drag = delta;

        if (TileGridList != null)
        {
            for (int C = 0; C < TileGridList.Count; C++)
            {
                for (int R = 0; R < TileGridList[C].Count; R++)
                {
                    TileGridList[C][R].Drag(delta);
                }
            }
        }
        GUI.changed = true;
    }
}
