using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum Drivetrain
{
    Wheeled,
    Tracked
}

[Serializable]
public enum Drive
{
    FrontWheel,
    RearWheel,
    AllWheel
}

[Serializable]
public class AxleConfig
{
    [Tooltip("Enable steering for this axle (ignored for tracked vehicles).")]
    public bool steeringAxle;

    [Tooltip("Enable drive torque for this axle.")]
    public bool driveAxle;
}

[CreateAssetMenu(fileName = "Vehicle", menuName = "Arcade Vehicle/VehicleConfig", order = 1)]
public class VehicleConfig : ScriptableObject
{
    [Tooltip("Spring force applied when wheel is compressed.")]
    [Min(0f), SerializeField] private float springStrength = 20000f;
    public float SpringStrength => springStrength;

    [Tooltip("Target hover/suspension ride height in meters.")]
    [Range(0.1f, 2f), SerializeField] private float hoverHeight = 0.45f;
    public float HoverHeight => hoverHeight;

    [Tooltip("Damping factor")]
    [Min(0f), SerializeField] private float dampingFactor = 1500f;
    public float DampingFactor => dampingFactor;

    [Tooltip("Extra ray length for ground detection.")]
    [Range(0.01f, 1f), SerializeField] private float raycastExtraLength = 0.25f;
    public float RaycastExtraLength => raycastExtraLength;

    [Tooltip("Maximum vehicle speed in meters per second")]
    [Range(1f, 100f), SerializeField] private float topSpeed = 25f;
    public float TopSpeed => topSpeed;
    
    [Tooltip("Radial acceleration for steering wheel turn speed.")]
    [Range(0.1f, 1000f), SerializeField] private float radialAcceleration = 120f;
    public float RadialAcceleration => radialAcceleration;

    [Tooltip("Maximum angular speed the steering wheel can rotate.")]
    [Range(0.1f, 1000f), SerializeField] private float maxRadialSpeed = 360f;
    public float MaxRadialSpeed => maxRadialSpeed;

    [Tooltip("Maximum steering angle in degrees.")]
    [Range(5f, 70f), SerializeField] private float maxSteeringAngle = 35f;
    public float MaxSteeringAngle => maxSteeringAngle;

    [Tooltip("Cornering stiffness factor for lateral tire forces.")]
    [Range(0f, 20000f), SerializeField] private float corneringStiffness = 6000f;
    public float CorneringStiffness => corneringStiffness;

    [Tooltip("Lateral Drag caused by tracked vehicles  (N per m/s).")]
    [Range(0f, 4000f), SerializeField] private float trackDrag = 250f;
    public float TrackDrag => trackDrag;

    [Tooltip("Lateral friction factor for track skid resistance.")]
    [Range(0.5f, 1.5f), SerializeField] private float trackLateralFriction = 1f;
    public float TrackLateralFriction => trackLateralFriction;

    [Tooltip("Number of axles (each axle holds 2 wheels).")]
    [Min(1), SerializeField] private int numberOfAxles = 2;
    public int NumberOfAxles => numberOfAxles;

    [Tooltip("Wheeled or tracked drivetrain type.")]
    [SerializeField] private Drivetrain drivetrain = Drivetrain.Wheeled;
    public Drivetrain Drivetrain => drivetrain;

    [Tooltip("Which wheels receive drive torque.")]
    [SerializeField] private Drive drivenWheels = Drive.FrontWheel;
    public Drive DrivenWheels => drivenWheels;

    [Tooltip("Axle-specific steering/drive configuration.")]
    [SerializeField] private List<AxleConfig> axleConfigs = new ()
    {
        new AxleConfig{driveAxle = true,steeringAxle = true}, 
        new AxleConfig{driveAxle = false,steeringAxle = false}
    };
    public List<AxleConfig> AxleConfigs => axleConfigs;

    [Tooltip("Defines acceleration falloff with speed.\nX = normalized speed (0–1), Y = normalized acceleration (0–1).")]
    [SerializeField] private AnimationCurve accelerationCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
    public AnimationCurve AccelerationCurve => accelerationCurve;

    [Tooltip("Base drive force per driven wheel before multipliers.")]
    [Range(0f, 30000f), SerializeField] private float baseDriveForce = 5000f;
    public float BaseDriveForce => baseDriveForce;

    [Tooltip("Vehicle mass in kilograms.")]
    [Min(500f), SerializeField] private float mass = 1400f;
    public float Mass => mass;

    [Tooltip("Offset of center of gravity from transform origin.")]
    [SerializeField] private Vector3 centerOfGravity = new Vector3(0f, -0.3f, 0f);
    public Vector3 CenterOfGravity => centerOfGravity;

    [Tooltip("Height of the chassis body (visual only).")]
    [SerializeField] private float chassisHeight = 1f;
    public float ChassisHeight => chassisHeight;

    [Tooltip("Distance between left and right wheels in meters.")]
    [SerializeField] private float wheelbaseWidth = 1.6f;
    public float WheelbaseWidth => wheelbaseWidth;

    public bool DebugToFile;

    // cached state for validation
    private int _lastNumberOfAxles = -1;
    private int _lastAxleCount = -1;
    private Drivetrain _lastDriveTrainType;
    private Drive _lastDriveType;

    private void OnValidate()
    {
        if (_lastNumberOfAxles == -1 && axleConfigs.Count == 0)
        {
            for (int i = 0; i < numberOfAxles; i++)
            {
                axleConfigs.Add(CreateDefaultAxle(i));
            }
        }
        
        if (_lastNumberOfAxles != -1 && axleConfigs.Count == _lastNumberOfAxles)
        {
            while (axleConfigs.Count > numberOfAxles)
            {
                axleConfigs.RemoveAt(axleConfigs.Count - 1);
            }

            while (axleConfigs.Count < numberOfAxles)
            {
                axleConfigs.Add(CreateDefaultAxle(axleConfigs.Count));
            }
        }
        else if (drivetrain == Drivetrain.Wheeled)
        {
            for (int i = 0; i < axleConfigs.Count; i++)
            {
                axleConfigs[i].steeringAxle = i == 0;
            }
        }
        if (_lastAxleCount != -1 && axleConfigs.Count != _lastAxleCount)
        {
            numberOfAxles = axleConfigs.Count;
        }
            
        if (drivenWheels != _lastDriveType)
        {
            UpdateDrivenAxles();
        }
        if (drivetrain != _lastDriveTrainType)
        {
            UpdateDrivetrain();
        }
        _lastAxleCount = axleConfigs.Count;
        _lastNumberOfAxles = numberOfAxles;
        _lastDriveTrainType = drivetrain;
        _lastDriveType = drivenWheels;
    }
    private void UpdateDrivenAxles()
    {
        for (int i = 0; i < axleConfigs.Count; i++)
        {
            axleConfigs[i].driveAxle = drivenWheels == Drive.AllWheel
                               || (drivenWheels == Drive.FrontWheel && i == 0)
                               || (drivenWheels == Drive.RearWheel && i == numberOfAxles - 1);

        }
    }
        
    private void UpdateDrivetrain()
    {
        if (drivetrain == Drivetrain.Tracked)
        {
            for (int i = 0; i < axleConfigs.Count; i++)
            {
                axleConfigs[i].steeringAxle = false;
            }
        }
        else if (drivetrain == Drivetrain.Wheeled)
        {
            for (int i = 0; i < axleConfigs.Count; i++)
            {
                axleConfigs[i].steeringAxle = i == 0;
            }
        }
    }
    
    private AxleConfig CreateDefaultAxle(int index)
    {
        var config = new AxleConfig();
        if (drivetrain == Drivetrain.Wheeled)
            config.steeringAxle = index == 0;
        config.driveAxle = drivenWheels == Drive.AllWheel
                           || (drivenWheels == Drive.FrontWheel && index == 0)
                           || (drivenWheels == Drive.RearWheel && index == numberOfAxles - 1);
        return config;
    }

}
