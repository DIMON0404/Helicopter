using SimulatorModules.Thrust;
using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.Roll
{
    public sealed class RollModule : MonoBehaviour
    {
        [SerializeField] private RollConfig rollConfig;
        
        private IRollApply rollApplyObject;
        private SmoothForceApply smoothForceApply;
        private IThrustProvider thrustProvider;

        public void Init(IRollApply rollApplyParam, IThrustProvider thrustProviderParam)
        {
            rollApplyObject = rollApplyParam;
            smoothForceApply = new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                rollConfig.RollApplyTime, rollConfig.RollResetTime));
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
                rollApplyObject.ApplyRoll(new IRollApply.Roll(smoothForceApply.CurrentValue * rollConfig.RollForce * thrustProvider.CurrentThrustValue));
            }
        }
    }
}