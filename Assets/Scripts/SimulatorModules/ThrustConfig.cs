using UnityEngine;
using UnityEngine.Serialization;

namespace SimulatorModules
{
    [CreateAssetMenu(fileName = "ThrustConfig", menuName = "CreateAsset/ThrustConfig")]
    public sealed class ThrustConfig : ScriptableObject
    {
        [SerializeField] private float targetThrustTime = 1f;
        [SerializeField] private float actualThrustRiseTime = 3f;
        [SerializeField] private float actualThrustFallTime = 1.5f;

        public float TargetThrustTime => targetThrustTime;
        public float ActualThrustRiseTime => actualThrustRiseTime;
        public float ActualThrustFallTime => actualThrustFallTime;
    }
}