using UnityEngine;
public class Wheel : MonoBehaviour
{
    private Vector3 _startOffset;
    private Transform _visualization;
    public float steeringAngle = 0f;
    public float pendingThrottle = 0f;
    private float _currentSteerVelocity, _radialAcceleration, _maxRadialSpeed, _maxSteeringAngle;
    private void Start()
    {
        if (_visualization == null)
        {
            Transform[] gos = GetComponentsInChildren<Transform>();
            foreach (Transform go in gos)
            {
                if (go.name.Contains("Wheel"))
                {
                    _visualization = go;
                }
            }
        }

        VehicleConfig config = GetComponentInParent<Vehicle>().Config;
        if (config)
        {
            _maxSteeringAngle = config.MaxSteeringAngle;
            _maxRadialSpeed = config.MaxRadialSpeed;
            _radialAcceleration = config.RadialAcceleration;
        }
        _startOffset = _visualization.localPosition;
    }

    public void WheelMovement(float currentSpringCompression)
    {
        _visualization.localPosition = _startOffset + Vector3.up * currentSpringCompression;
    }
    
    public void VisualizeWheel(float hoverHeight)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = "Wheel Visualization";
        DestroyImmediate(wheel.GetComponent<Collider>());
        wheel.transform.SetParent(transform, false);
        wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
        // Initial Scale resolves to 50cm * 10cm to be used with a further scaling factor
        // to adjust wheel size appropriately 
        wheel.transform.localScale = new Vector3(2f, 0.2f, 2f) * hoverHeight;
        float sign = wheel.transform.parent.name.Contains("Right") ? 1 : -1;
        // offset so wheel appears to be outside chassis
        Vector3 offset = Vector3.right * (wheel.transform.localScale.y * sign);
        wheel.transform.localPosition = offset;
        _visualization = wheel.transform;
    }
    public void SteeringInput(float input, float dt)
    {
        var targetAngle = input * _maxSteeringAngle;
        var delta = targetAngle - steeringAngle;

        _currentSteerVelocity += Mathf.Sign(delta) * _radialAcceleration * dt;
        _currentSteerVelocity = Mathf.Clamp(_currentSteerVelocity, -_maxRadialSpeed, _maxRadialSpeed);

        // Stop oversteer (smooth stop)
        float step = _currentSteerVelocity * dt;
        if (Mathf.Abs(step) > Mathf.Abs(delta))
        {
            step = delta;
            _currentSteerVelocity = 0f;
        }

        steeringAngle += step;

        // Clamp steering within max/min angles
        steeringAngle = Mathf.Clamp(steeringAngle, -_maxSteeringAngle, _maxSteeringAngle);
        // Apply rotation
        transform.localRotation = Quaternion.Euler(0, steeringAngle, 0);
    }

    public void ApplyThrottle(float input)
    {
        pendingThrottle = input;
    }
}