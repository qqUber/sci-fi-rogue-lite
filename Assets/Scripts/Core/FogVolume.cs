using UnityEngine;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Stub for FogVolume to resolve compilation errors.
    /// This should be replaced with the actual volumetric fog implementation or package.
    /// </summary>
    [System.Serializable]
    public class FogVolume
    {
        public Color fogColor = Color.gray;
        public float density = 0.01f;
        public float startDistance = 0f;
        public float endDistance = 100f;
    }
}
