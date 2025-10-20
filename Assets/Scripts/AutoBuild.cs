using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class AutoBuild
{
    static AutoBuild()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            TriggerBuildVehicleButtons();
        }
    }

    private static void TriggerBuildVehicleButtons()
    {
        Vehicle[] vehicles = Object.FindObjectsOfType<Vehicle>();
        foreach (var vehicle in vehicles)
        {
            VehicleEditor editor = Editor.CreateEditor(vehicle) as VehicleEditor;
            if (editor != null)
            {
                editor.BuildVehicle(vehicle);
                Object.DestroyImmediate(editor);
            }
        }
    }
}