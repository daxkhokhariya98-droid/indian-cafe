using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class File : MonoBehaviour
{
    public static void Write(string filename, string text)
    {
        string path = $"Assets/TCB/Maps/{filename}.json";

        //Write some text to the test.txt file
        StreamWriter writer = new StreamWriter(path, false);
        writer.WriteLine(text);
        writer.Close();

        //Re-import the file to update the reference in the editor
        AssetDatabase.ImportAsset(path);

        //Print the text from the file
        Debug.Log($"{filename} Saved!");
    }

    public static string Read(string filename)
    {
        string path = $"Assets/TCB/Maps/{filename}.json";

        //Read the text from directly from the test.txt file
        StreamReader reader = new StreamReader(path);
        var json = reader.ReadToEnd();
        reader.Close();
        Debug.Log($"{filename} Loaded!");
        return json;
    }
}
