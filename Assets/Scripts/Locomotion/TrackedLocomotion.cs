using System.Linq;
using UnityEngine;

namespace Locomotion
{
    public class TrackedLocomotion : Locomotion
    {
        private Wheel[] _leftWheels, _rightWheels;
        private void Start()
        {
            _leftWheels = GetComponentsInChildren<Wheel>().Where(wheel => wheel.name.Contains("Left")).ToArray();
            _rightWheels = GetComponentsInChildren<Wheel>().Where(wheel => wheel.name.Contains("Right")).ToArray();
        }

        public override void Move(Vector2 direction)
        {
            float turnScale = Mathf.Lerp(1.0f, 0.5f, Mathf.Abs(direction.y)); 
            float leftThrottle = direction.y + direction.x * turnScale;
            float rightThrottle = direction.y - direction.x * turnScale;

            leftThrottle = Mathf.Clamp(leftThrottle, -1f, 1f);
            rightThrottle = Mathf.Clamp(rightThrottle, -1f, 1f);

            LeftDrive(leftThrottle);
            RightDrive(rightThrottle);
        }

        private void LeftDrive(float throttle)
        {
            foreach (var wheel in _leftWheels)
            {
                wheel.ApplyThrottle(throttle);
            }
        }

        private void RightDrive(float throttle)
        {
            foreach (var wheel in _rightWheels)
            {
                wheel.ApplyThrottle(throttle);
            }
        
        }
    }
}