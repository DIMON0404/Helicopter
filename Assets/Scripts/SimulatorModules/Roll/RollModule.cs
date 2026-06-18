using System;
using SimulatorModules.Thrust;
using SimulatorModules.Utils;
using UI;
using UnityEngine;

namespace SimulatorModules.Roll
{
    public sealed class RollModule : MonoBehaviour
    {
        [SerializeField] private RollConfig rollConfig;
        [SerializeField] private HorizontalDashboard rollDashboard;
        
        private IRollApply rollApplyObject;
        private SmoothForceApply smoothForceApply;
        private IThrustProvider thrustProvider;
        
        private IRollApply.RollAutoLeveling autoLeveling;
        
        public void Init(IRollApply rollApplyParam, IThrustProvider thrustProviderParam)
        {
            rollApplyObject = rollApplyParam;
            smoothForceApply = new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                rollConfig.RollApplyTime, rollConfig.RollResetTime));
            thrustProvider = thrustProviderParam;
            
            autoLeveling = new IRollApply.RollAutoLeveling(
                rollConfig.RollDamping,
                rollConfig.DeadZoneAngle,
                rollConfig.DeadZoneVelocity);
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

        public void Update()
        {
            if (smoothForceApply.GetAndResetUpdateValueFlag())
            {
                rollDashboard.SetValue(smoothForceApply.CurrentValue);
            }
        }

        private void FixedUpdate()
        {
            smoothForceApply.Advance(Time.fixedDeltaTime);
            rollApplyObject.ApplyRoll(new IRollApply.Roll(
                smoothForceApply.CurrentValue * rollConfig.RollForce * thrustProvider.CurrentThrustValue,
                autoLeveling));
        }
    }
}