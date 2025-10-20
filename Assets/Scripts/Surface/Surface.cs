using UnityEngine;

namespace Surface
{
    public class Surface : MonoBehaviour
    {
        [SerializeField] private SurfaceProfile profile;
        public SurfaceProfile Profile => profile;
    }
}