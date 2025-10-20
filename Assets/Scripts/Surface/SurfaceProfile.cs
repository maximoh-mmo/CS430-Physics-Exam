using UnityEngine;

namespace Surface
{
    [CreateAssetMenu(fileName = "Surface", menuName = "Arcade Vehicle/Surface Property", order = 1)]
    public class SurfaceProfile : ScriptableObject
    {
        [Header("Grip affects lateral steering forces")] 
        [SerializeField, Range(0f, 2f)] private float grip = 1.0f;
        public float Grip => grip;
        [Header("Acceleration multiplier affects drive force")]
        [SerializeField, Range(0f, 2f)] private float accelMultiplier = 1.0f;
        public float AccelMultiplier => accelMultiplier;
    }
}