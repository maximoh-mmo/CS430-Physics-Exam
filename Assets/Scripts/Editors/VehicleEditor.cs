#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Vehicle))]
public class VehicleEditor : Editor
{
    private Editor _configEditor;
    private bool _showConfig = true;
    private SerializedProperty _configProp;

    void OnEnable()
    {
        _configProp = serializedObject.FindProperty("config");
        var vehicle = (Vehicle)target;
        if (vehicle.rb != null) return;
        var rb = vehicle.GetComponent<Rigidbody>();
        if (rb) vehicle.rb = rb;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        var vehicle = (Vehicle)target;

        EditorGUILayout.PropertyField(_configProp);
        EditorGUILayout.Space();

        serializedObject.ApplyModifiedProperties();

        _showConfig = EditorGUILayout.Foldout(_showConfig, "Vehicle Config", true, EditorStyles.foldoutHeader);
        if (_showConfig)
        {
            if (_configEditor && _configEditor.target != vehicle.Config)
            {
                DestroyImmediate(_configEditor);
                _configEditor = null;
            }

            if (vehicle.Config && !_configEditor)
            {
                _configEditor = CreateEditor((Object)vehicle.Config);
            }

            if (_configEditor)
            {
                _configEditor.OnInspectorGUI();
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Vehicle Builder", EditorStyles.boldLabel);
        if (GUILayout.Button("Build Vehicle from Config"))
        {
            if (!vehicle.Config) return;
            Undo.RecordObject(vehicle, "Build Vehicle from Config");
            BuildVehicle(vehicle);
            EditorUtility.SetDirty(vehicle);
        }
    }
    
     public void BuildVehicle(Vehicle vehicle)
    {
        var toDelete = new List<GameObject>();
        foreach (Transform child in vehicle.transform)
        {
            if (child.name.StartsWith("Axle") || child.name.StartsWith("Chassis"))
            {
                toDelete.Add(child.gameObject);
            }
        }

        foreach (var t in toDelete)
        {
            Undo.DestroyObjectImmediate(t);
        }

        BuildChassis(vehicle);
        BuildWheels(vehicle);
    }

    private static void BuildChassis(Vehicle vehicle)
    {
        Undo.RecordObject(vehicle, "Build Chassis");
        GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "Chassis";
        chassis.transform.localScale = new Vector3
        (
            vehicle.Config.WheelbaseWidth, // X length = wheelbase width 
            vehicle.Config.ChassisHeight, // Y = ChassisHeight
            vehicle.Config.NumberOfAxles * vehicle.Config.HoverHeight * 2f
        );
        chassis.transform.SetParent(vehicle.transform, false);
        // offset so chassis base is at hoverheight
        Vector3 offset = Vector3.up * (vehicle.Config.ChassisHeight * .5f);
        chassis.transform.localPosition = offset;
        EditorUtility.SetDirty(vehicle);
    }

    private static void BuildWheels(Vehicle vehicle)
    {
        Undo.RegisterCompleteObjectUndo((Object)vehicle, "Build Wheels");
        var xOffset = vehicle.Config.WheelbaseWidth * .5f;
        var zOffset = vehicle.Config.HoverHeight * 2f;
        var halfTotalZ = vehicle.Config.NumberOfAxles * zOffset * 0.5f;
        for (int i = 0; i < vehicle.Config.NumberOfAxles; ++i)
        {
            float t = vehicle.Config.NumberOfAxles == 1 ? 0f : i / (float)(vehicle.Config.NumberOfAxles - 1);
            float zPos = Mathf.Lerp(halfTotalZ, -halfTotalZ, t);
            for (int j = 0; j < 2; ++j)
            {
                var s = j == 0 ? "Right" : "Left";
                var go = new GameObject($"Axle_{i}_{s}");
                var wheel = go.AddComponent<Wheel>();
                go.transform.SetParent(vehicle.transform, false);
                go.transform.localPosition = new Vector3(xOffset * (j > 0 ? -1f : 1f), 0f, zPos);
                wheel.VisualizeWheel(vehicle.Config.HoverHeight);
            }
        }

        EditorUtility.SetDirty(vehicle);
    }
}

#endif