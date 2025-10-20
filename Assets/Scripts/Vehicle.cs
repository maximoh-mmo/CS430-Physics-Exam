using Locomotion;
using Surface;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Vehicle : MonoBehaviour
{
    [SerializeField] private VehicleConfig config;
    private Locomotion.Locomotion _locomotionController;
    public Locomotion.Locomotion LocomotionController => _locomotionController;
    public VehicleConfig Config => config; 
    public Rigidbody  rb;
    private LayerMask _layerMask;
    private float _rayMaxLength;
    private bool _isGrounded;
    private Wheel[] _wheels;
    private float _hoverHeight;

    private SurfaceProfile _surface;
    // Start is called before the first frame update
    void Start()
    {
        var locomotionType = 
            config.Drivetrain == Drivetrain.Wheeled 
                ? typeof(WheeledLocomotion) 
                : typeof(TrackedLocomotion);
        _locomotionController = (Locomotion.Locomotion)gameObject.AddComponent(locomotionType);
        _layerMask = LayerMask.GetMask("Ground");
        _hoverHeight = config.HoverHeight;
        _wheels = GetComponentsInChildren<Wheel>();
        rb = GetComponent<Rigidbody>();
        rb.mass = config.Mass;
        rb.centerOfMass = config.CenterOfGravity;
        _rayMaxLength = _hoverHeight+ config.RaycastExtraLength;
        gameObject.name = config.name;
    }

    void FixedUpdate()
    {
        foreach (var t in _wheels)
        {
            ApplySuspensionForce(t);
        }
    }

    void ApplySuspensionForce(Wheel wheel)
    {
        var springUp = transform.up;

        var rayOrigin = wheel.transform.position;

        Debug.DrawLine(rayOrigin, rayOrigin - springUp * _rayMaxLength, Color.red);

        if (!Physics.Raycast(rayOrigin, -springUp, out RaycastHit hit, _rayMaxLength, _layerMask)) { return; }

        _surface = SurfaceLookup.GetProfile(hit);
        var springCompression = _hoverHeight - hit.distance;
        wheel.WheelMovement(springCompression);
        var springForce = config.SpringStrength * springCompression;
        var relativeVelocity = Vector3.Dot(springUp, rb.GetPointVelocity(rayOrigin));
        var dampingForce = relativeVelocity * config.DampingFactor;
        var totalForce = springForce - dampingForce;
        var wheelLoad = Mathf.Max(0f,springForce - dampingForce);
        rb.AddForceAtPosition(springUp * totalForce, wheel.transform.position);

        if (config.Drivetrain == Drivetrain.Wheeled)
            ApplySteeringForce(wheel, hit.normal, wheelLoad);      
        else
            ApplyLateralResistanceTracked(wheel, hit.normal, wheelLoad);        
        ApplyDriveForce(wheel, hit.normal, wheelLoad);
        
        Debug.DrawLine(rayOrigin, rayOrigin + springUp * totalForce, Color.green);
    }

    void ApplySteeringForce(Wheel wheel, Vector3 surfaceNormal, float wheelLoad)
    {
        var wheelRight = Vector3.Cross(surfaceNormal, wheel.transform.forward);
        var wheelVelocity = rb.GetPointVelocity(wheel.transform.position);

        var sideVel    = Vector3.Dot(wheelVelocity, wheelRight);
        var lateralForce = -sideVel * config.CorneringStiffness;

        var maxLateral = _surface.Grip * wheelLoad;
        lateralForce = Mathf.Clamp(lateralForce, -maxLateral, maxLateral);
        
        Vector3 force = wheelRight * lateralForce;
        rb.AddForceAtPosition(force, wheel.transform.position);
    }
    
    void ApplyLateralResistanceTracked(Wheel wheel, Vector3 surfaceNormal, float wheelLoad)
    {
        Vector3 wheelRight = Vector3.Cross(surfaceNormal, wheel.transform.forward).normalized;
        Vector3 v = rb.GetPointVelocity(wheel.transform.position);
        float sideVel = Vector3.Dot(v, wheelRight);
        float drag = -sideVel * config.TrackDrag; 
        float maxFriction = _surface.Grip * config.TrackLateralFriction * wheelLoad;

        // Final lateral force (clamped)
        float lateralForce = Mathf.Clamp(drag, -maxFriction, maxFriction);

        rb.AddForceAtPosition(wheelRight * lateralForce, wheel.transform.position, ForceMode.Force);
    }
    void ApplyDriveForce(Wheel wheel, Vector3 surfaceNormal, float wheelLoad)
    {
        Vector3 forwardOnSurface = Vector3.ProjectOnPlane(wheel.transform.forward, surfaceNormal).normalized;
        var vehicleForwardSpeed = Vector3.Dot(rb.velocity, transform.forward);
        var speedNorm = Mathf.Clamp01(Mathf.Abs(vehicleForwardSpeed) / config.TopSpeed);
        var accelFactor = config.AccelerationCurve.Evaluate(speedNorm);
        var desiredForce = config.BaseDriveForce * wheel.pendingThrottle;
        desiredForce *= accelFactor;
        desiredForce *= _surface.AccelMultiplier;

        // Scale by wheel load relative to chassis weight
        var loadFactor = wheelLoad / (config.Mass * Physics.gravity.magnitude / (config.NumberOfAxles * 2));

        // Compute final drive force
        Vector3 driveForce = forwardOnSurface * desiredForce * loadFactor;

        // Apply force at wheel position
        rb.AddForceAtPosition(driveForce, wheel.transform.position, ForceMode.Force);
    }
}