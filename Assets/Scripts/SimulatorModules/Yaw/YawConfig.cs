using UnityEngine;

namespace SimulatorModules.Yaw
{
    [CreateAssetMenu(fileName = "YawConfig", menuName = "CreateAsset/YawConfig")]
    public sealed class YawConfig : ScriptableObject
    {
        [SerializeField] private float yawForce;
        [SerializeField] private float yawApplyTime = 1f;
        [SerializeField] private float yawResetTime = 1f;

        public float YawForce => yawForce;
        public float YawApplyTime => yawApplyTime;
        public float YawResetTime => yawResetTime;
    }
}