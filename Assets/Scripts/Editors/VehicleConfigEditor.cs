using UnityEditor;
using UnityEngine;

namespace Editors
{
    [CustomEditor(typeof(VehicleConfig))]
    public class VehicleConfigEditor : Editor
    {
        private SerializedProperty _springStrength,
            _hoverHeight,
            _dampingFactor,
            _raycastExtraLength,
            _topSpeed,
            _radialAcceleration,
            _maxRadialSpeed,
            _mass,
            _centerOfGravity,
            _chassisHeight,
            _wheelbaseWidth,
            _numberOfAxles,
            _drivetrain,
            _drivenWheels,
            _axleConfig,
            _maxSteeringAngle,
            _baseDriveForce,
            _accelerationCurve,
            _trackDrag,
            _trackLateralFriction,
            _debugToFile,
            _corneringStiffness;

        private bool _showSuspension, _showVehicle, _showChassis, _showDrivetrain, _showAxles, _showTraction;

        void OnEnable()
        {
            _corneringStiffness = serializedObject.FindProperty("corneringStiffness");
            _maxSteeringAngle = serializedObject.FindProperty("maxSteeringAngle");
            _springStrength = serializedObject.FindProperty("springStrength");
            _centerOfGravity = serializedObject.FindProperty("centerOfGravity");
            _chassisHeight = serializedObject.FindProperty("chassisHeight");
            _dampingFactor = serializedObject.FindProperty("dampingFactor");
            _hoverHeight = serializedObject.FindProperty("hoverHeight");
            _mass = serializedObject.FindProperty("mass");
            _wheelbaseWidth = serializedObject.FindProperty("wheelbaseWidth");
            _numberOfAxles = serializedObject.FindProperty("numberOfAxles");
            _raycastExtraLength = serializedObject.FindProperty("raycastExtraLength");
            _radialAcceleration = serializedObject.FindProperty("radialAcceleration");
            _maxRadialSpeed = serializedObject.FindProperty("maxRadialSpeed");
            _topSpeed = serializedObject.FindProperty("topSpeed");
            _drivetrain = serializedObject.FindProperty("drivetrain");
            _drivenWheels = serializedObject.FindProperty("drivenWheels");
            _axleConfig = serializedObject.FindProperty("axleConfigs");
            _baseDriveForce = serializedObject.FindProperty("baseDriveForce");
            _accelerationCurve = serializedObject.FindProperty("accelerationCurve");
            _trackDrag = serializedObject.FindProperty("trackDrag");
            _trackLateralFriction = serializedObject.FindProperty("trackLateralFriction");
            _debugToFile = serializedObject.FindProperty("DebugToFile");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _showSuspension = EditorGUILayout.Foldout(_showSuspension, "Suspension Setup", true, EditorStyles.foldoutHeader);
            if (_showSuspension)
            {
                EditorGUILayout.PropertyField(_springStrength);
                EditorGUILayout.PropertyField(_hoverHeight);
                EditorGUILayout.PropertyField(_dampingFactor);
                EditorGUILayout.PropertyField(_raycastExtraLength);
            }
            EditorGUILayout.Space();
            _showChassis = EditorGUILayout.Foldout(_showChassis, "Chassis Setup", true, EditorStyles.foldoutHeader);
            if (_showChassis)
            {
                EditorGUILayout.PropertyField(_mass);
                EditorGUILayout.PropertyField(_centerOfGravity);
                EditorGUILayout.PropertyField(_chassisHeight);
                EditorGUILayout.PropertyField(_wheelbaseWidth);
            }
            EditorGUILayout.Space();
            _showDrivetrain = EditorGUILayout.Foldout(_showDrivetrain, "Drivetrain Configuration", true, EditorStyles.foldoutHeader);
            if (_showDrivetrain)
            {
                EditorGUILayout.PropertyField(_numberOfAxles);
                EditorGUILayout.PropertyField(_drivetrain);
                EditorGUILayout.PropertyField(_drivenWheels);
                _showAxles = EditorGUILayout.Foldout(_showAxles, "Axle Configurations", true, EditorStyles.foldoutHeader);
                if (_showAxles)
                {
                    EditorGUI.indentLevel++;
                    for (int i = 0; i < _axleConfig.arraySize; i++)
                    {
                        SerializedProperty axle = _axleConfig.GetArrayElementAtIndex(i);
                        EditorGUILayout.PropertyField(axle, new GUIContent($"Axle {i + 1}"), true);
                    }
                    EditorGUI.indentLevel--;            }
            }
            EditorGUILayout.Space();
            _showVehicle = EditorGUILayout.Foldout(_showVehicle, "Drive & Steering", true, EditorStyles.foldoutHeader);
            if (_showVehicle)
            {
                EditorGUILayout.PropertyField(_topSpeed);
                EditorGUILayout.PropertyField(_maxSteeringAngle);
                EditorGUILayout.PropertyField(_baseDriveForce);
                EditorGUILayout.PropertyField(_accelerationCurve);
                EditorGUILayout.PropertyField(_radialAcceleration);
                EditorGUILayout.PropertyField(_maxRadialSpeed);
            }
            EditorGUILayout.Space();
            _showTraction = EditorGUILayout.Foldout(_showTraction, "Vehicle Traction", true, EditorStyles.foldoutHeader);
            if (_showTraction)
            {
                EditorGUILayout.PropertyField(_corneringStiffness);
                EditorGUILayout.PropertyField(_trackDrag);
                EditorGUILayout.PropertyField(_trackLateralFriction);
                
            }

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_debugToFile);
            serializedObject.ApplyModifiedProperties();
        }
    }
}