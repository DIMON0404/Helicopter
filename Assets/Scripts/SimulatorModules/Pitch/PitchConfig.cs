using UnityEngine;

namespace SimulatorModules.Pitch
{
    [CreateAssetMenu(fileName = "PitchConfig", menuName = "CreateAsset/PitchConfig")]
    public class PitchConfig : ScriptableObject
    {
        [SerializeField] private float pitchForce;
        [SerializeField] private float pitchApplyTime = 1f;
        [SerializeField] private float pitchResetTime = 1f;

        [SerializeField] private float pitchDamping = 1f;
        [SerializeField] private float deadZoneAngle = 0f;
        [SerializeField] private float deadZoneVelocity = 0f;
        
        public float PitchForce => pitchForce;
        public float PitchApplyTime => pitchApplyTime;
        public float PitchResetTime => pitchResetTime;
        public float PitchDamping => pitchDamping;
        public float DeadZoneAngle => deadZoneAngle;
        public float DeadZoneVelocity => deadZoneVelocity;
    }
}