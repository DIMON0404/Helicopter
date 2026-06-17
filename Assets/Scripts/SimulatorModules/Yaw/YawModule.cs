using SimulatorModules.Thrust;
using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.Yaw
{
    public sealed class YawModule : MonoBehaviour
    {
        [SerializeField] private YawConfig yawConfig;
        
        private IYawApply yawApplyObject;
        private SmoothForceApply smoothForceApply;
        private IThrustProvider thrustProvider;

        public void Init(IYawApply yawApplyParam, IThrustProvider thrustProviderParam)
        {
            yawApplyObject = yawApplyParam;
            smoothForceApply = new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                yawConfig.YawApplyTime, yawConfig.YawResetTime));
            thrustProvider = thrustProviderParam;
        }
        
        public void ApplyRight(float value)
        {
            smoothForceApply.ApplyForward(value);
        }
        
        public void ApplyLeft(float value)
        {
            smoothForceApply.ApplyBackward(value);
        }

        public void Release(float value)
        {
            smoothForceApply.Reset(value);
        }

        private void FixedUpdate()
        {
            smoothForceApply.Advance(Time.fixedDeltaTime);

            if (smoothForceApply.CurrentValue != 0f)
            {
                yawApplyObject.ApplyYaw(new IYawApply.Yaw(smoothForceApply.CurrentValue * yawConfig.YawForce * thrustProvider.CurrentThrustValue));
            }
        }
    }
}