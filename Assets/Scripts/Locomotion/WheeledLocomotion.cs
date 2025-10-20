using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Locomotion
{
    public class WheeledLocomotion : Locomotion
    {
        private List<Wheel> _steeredWheels = new();
        private List<Wheel> _drivenWheels = new();
        private Vehicle _vehicle;

        private void Start()
        {

            _vehicle = GetComponent<Vehicle>();
            List<int> indexes = new List<int>();
            if (_vehicle.Config)
            {
                for (var i = 0; i < _vehicle.Config.AxleConfigs.Count; ++i)
                {
                    if (_vehicle.Config.AxleConfigs[i].steeringAxle)
                    {
                        _steeredWheels.AddRange(GetComponentsInChildren<Wheel>().Where(wheel => wheel.name.Contains($"{i}")));
                    }

                    if (_vehicle.Config.AxleConfigs[i].driveAxle)
                    {
                        _drivenWheels.AddRange(GetComponentsInChildren<Wheel>().Where(wheel => wheel.name.Contains($"{i}")));
                    }
                }
            }
        }

        public override void Move(Vector2 direction)
        {
            var dt = Time.deltaTime;
            if (direction.x != 0)
            {
                foreach (var wheel in _steeredWheels)
                {
                    // Turn wheel according to input
                    wheel.SteeringInput(direction.x, dt);
                }
            }
            if (direction.y != 0)
            {
                foreach (var wheel in _drivenWheels)
                {
                    wheel.ApplyThrottle(direction.y);
                }
            }
        }
    }
}