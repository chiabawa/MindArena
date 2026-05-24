using UnityEngine;
using UnityEditor;
using System.IO;

public class ThesisScreenshot
{
    [MenuItem("MindArena/Thesis Screenshot _F12")]
    public static void Capture()
    {
        string dir = "Assets/Screenshots/Thesis";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        string name = "Thesis_GameView_" + System.DateTime.Now.ToString("HHmmss") + ".png";
        string path = dir + "/" + name;

        ScreenCapture.CaptureScreenshot(path, 2);
        Debug.Log("[Thesis] Screenshot saved: " + path);
    }
}
