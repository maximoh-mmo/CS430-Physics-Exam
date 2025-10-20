using UnityEngine;

namespace Surface
{
    public static class SurfaceLookup
    {
        private static readonly SurfaceProfile DefaultProfile;
        static SurfaceLookup()
        {
            DefaultProfile = ScriptableObject.CreateInstance<SurfaceProfile>();
        }
        
        public static SurfaceProfile GetProfile(RaycastHit hit)
        {
            if (!hit.collider) return DefaultProfile;
            var surface = hit.collider.GetComponent<Surface>();
            return surface && surface.Profile ? surface.Profile : DefaultProfile;
        }
    }
}