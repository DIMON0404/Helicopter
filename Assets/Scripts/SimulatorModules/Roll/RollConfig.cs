using UnityEngine;

namespace SimulatorModules.Roll
{
    [CreateAssetMenu(fileName = "RollConfig", menuName = "CreateAsset/RollConfig")]
    public sealed class RollConfig : ScriptableObject
    {
        [SerializeField] private float rollForce;
        [SerializeField] private float rollApplyTime = 1f;
        [SerializeField] private float rollResetTime = 1f;

        public float RollForce => rollForce;
        public float RollApplyTime => rollApplyTime;
        public float RollResetTime => rollResetTime;
    }
}