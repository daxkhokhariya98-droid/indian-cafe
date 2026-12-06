using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileGrid : MonoBehaviour
{
    public int co, ro;
    public int HelperInt;
    public bool IsOn;
    public Rect rect;
    GUIStyle style;
    public int textID;
    public Texture2D texture;

    public TileGrid()
    {
    }

    public TileGrid(Vector2 Pos, Texture2D texxx, int TextureId, int Co, int Ro, int size = 16)
    {
        rect = new Rect(Pos.x, Pos.y, size, size);
        texture = Resources.Load("EditorIcons/Road_Base") as Texture2D;
        style = new GUIStyle();
        style.normal.background = texxx;
        textID = TextureId;
        IsOn = (TextureId != 0);
        co = Co;
        ro = Ro;
    }

    public void Drag(Vector2 Delta)
    {
        rect.position += Delta;
    }

    public void Draw()
    {
        GUILayout.BeginArea(new Rect(rect.x, rect.y, Screen.width, Screen.height));
        GUIContent button_tex_con = new GUIContent(texture);
        if (GUILayout.Button(button_tex_con, GUILayout.Width(32), GUILayout.Height(32)))
        {
            Debug.Log($"{ro}-{co}");
        }
        GUILayout.EndArea();
        //GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit);
    }

    public bool ProcessEvent(Event E)
    {
        switch (E.type)
        {
            case EventType.MouseDown:
                if (E.button == 0)
                {
                    if (rect.Contains(E.mousePosition))
                    {
                        HelperInt = 1;
                        GUI.changed = true;
                        return true;
                    }
                }
                return false;
            case EventType.MouseDrag:
                if (E.button == 0)
                {
                    if (rect.Contains(E.mousePosition))
                    {
                        GUI.changed = true;
                        E.Use();
                        return true;
                    }
                }
                return false;
            case EventType.MouseUp:
                HelperInt = 0;
                break;
        }
        return false;
    }

    public void UpdateTexture(Texture2D Tex, int Id)
    {
        style.normal.background = Tex;
        textID = Id;
    }
}
