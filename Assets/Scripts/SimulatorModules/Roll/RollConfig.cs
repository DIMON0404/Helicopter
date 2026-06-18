using UnityEngine;

namespace SimulatorModules.Roll
{
    [CreateAssetMenu(fileName = "RollConfig", menuName = "CreateAsset/RollConfig")]
    public sealed class RollConfig : ScriptableObject
    {
        [SerializeField] private float rollForce;
        [SerializeField] private float rollApplyTime = 1f;
        [SerializeField] private float rollResetTime = 1f;

        [SerializeField] private float rollDamping = 1f;
        [SerializeField] private float deadZoneAngle = 0f;
        [SerializeField] private float deadZoneVelocity = 0f;
        
        public float RollForce => rollForce;
        public float RollApplyTime => rollApplyTime;
        public float RollResetTime => rollResetTime;
        public float RollDamping => rollDamping;
        public float DeadZoneAngle => deadZoneAngle;
        public float DeadZoneVelocity => deadZoneVelocity;
    }
}