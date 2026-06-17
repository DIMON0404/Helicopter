using UnityEngine;

namespace SimulatorModules.Utils
{
    public static class MathUtils
    {
        private const float TOLERANCE = 0.0001f;

        public static bool ApproximatelyEqual(float a, float b, float tolerance = TOLERANCE)
        {
            return Mathf.Abs(a - b) < tolerance;
        }
    }
}