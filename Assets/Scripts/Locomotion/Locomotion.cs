using UnityEngine;

namespace Locomotion
{
    public abstract class Locomotion : MonoBehaviour
    {
        public abstract void Move(Vector2 input);
    }
}