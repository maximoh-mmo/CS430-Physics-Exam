using System.Collections.Generic;
using System.Linq;
using UnityEngine;

    public class VehicleController : MonoBehaviour
    {
        private List<Vehicle> _vehicles;
        private int _currentVehicleIndex;
        private Vehicle _currentVehicle;
        private FollowCamera _followCamera;
        private Vector2 _input;
        void Start() {
            _vehicles = FindObjectsOfType<Vehicle>().ToList();
            _followCamera = FindObjectOfType<FollowCamera>();
            _currentVehicleIndex = 0;
            if (_vehicles.Count > 0)
            {
                _followCamera.SetTarget(_vehicles[_currentVehicleIndex].transform);
                _currentVehicle = _vehicles[_currentVehicleIndex];
            }
        }

        void CycleTarget()
        {
            _currentVehicleIndex = _currentVehicleIndex < _vehicles.Count - 1 ? ++_currentVehicleIndex : 0;
            _followCamera.SetTarget(_vehicles[_currentVehicleIndex].transform);
            _currentVehicle = _vehicles[_currentVehicleIndex];
        }

        void Update()
        {
            _input = new Vector2(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"));
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                CycleTarget();
            }

            if (_input != Vector2.zero)
            {
                _currentVehicle.LocomotionController.Move(_input);
            }
        }

        private void OnApplicationQuit()
        {
            DebugFileLogger.Close();
        }
    }