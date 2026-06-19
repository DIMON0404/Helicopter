using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    [CreateAssetMenu(fileName = "SimulationConfig", menuName = "CreateAsset/SimulationConfig")]
    public sealed class SimulationConfig : ScriptableObject
    {
        [SerializeField] private Vector3 dampingForce;
        [SerializeField] private Vector3 dragResistance;
        [SerializeField] private float tailYawFactor;
        [SerializeField] private float tailPitchFactor;
        
        [SerializeField] private float groundEffectHeight = 10f;
        [SerializeField] private float groundEffectMultiplier = 1.2f;
        [SerializeField] private float gravity = 9.81f;

        public Vector3 DampingForce => dampingForce;

        public Vector3 DragResistance => dragResistance;

        public float TailYawFactor => tailYawFactor;

        public float TailPitchFactor => tailPitchFactor;

        public float GroundEffectHeight => groundEffectHeight;

        public float GroundEffectMultiplier => groundEffectMultiplier;
        public float Gravity => gravity;
    }
}