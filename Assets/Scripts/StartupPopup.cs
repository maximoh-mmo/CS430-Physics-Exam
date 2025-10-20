
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
    public class StartupPopup
    {
         private const string ShowAtStartupKey = "VehiclePopup_ShowAtStartup";

    static StartupPopup()
    {
        // Open only if preference allows it
        if (EditorPrefs.GetBool(ShowAtStartupKey, true))
        {
            EditorApplication.update += OpenOnStartup;
        }
    }

    private static void OpenOnStartup()
    {
        EditorApplication.update -= OpenOnStartup;
        VehicleStartupWindow.ShowWindow();
    }
}

public class VehicleStartupWindow : EditorWindow
{
    private static bool _showAtStartup = true;

    [MenuItem("Window/Vehicle/Startup Info")]
    public static void ShowWindow()
    {
        var window = GetWindow<VehicleStartupWindow>(true, "Vehicle Controls & Setup", true);
        window.minSize = new Vector2(400, 300);
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("Vehicle Controls", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Forward = W or Up Arrow\n" +
            "Backward = S or Down Arrow\n" +
            "Left / Right = A / D or Left / Right Arrows\n" +
            "Cycle Vehicles = TAB", 
            MessageType.Info);

        GUILayout.Space(10);
        GUILayout.Label("Creating a New Vehicle", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "1. Create a new empty GameObject in your scene.\n" +
            "2. Attach the Vehicle script to it.\n" +
            "3. Assign a VehicleConfig (ScriptableObject).\n\n" +
            "That’s it! The system will automatically set up suspension, wheels, and locomotion.",
            MessageType.None);

        GUILayout.Space(20);
        GUILayout.BeginHorizontal();
        _showAtStartup = EditorGUILayout.Toggle("Show at Startup", _showAtStartup);
        if (GUILayout.Button("Close", GUILayout.Width(100)))
        {
            Close();
        }
        GUILayout.EndHorizontal();

        // Save preference when closed
        if (GUI.changed)
        {
            EditorPrefs.SetBool("VehiclePopup_ShowAtStartup", _showAtStartup);
        }
    }
    }