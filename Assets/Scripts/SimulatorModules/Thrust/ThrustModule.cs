using SimulatorModules.Utils;
using UI;
using UnityEngine;

namespace SimulatorModules.Thrust
{
    public sealed class ThrustModule : MonoBehaviour, IThrustProvider
    {
        [SerializeField] private ThrustConfig thrustConfig;
        [SerializeField] private ThrustView thrustView;

        private SmoothForceApply smoothForceApply;
        
        private IThrustApply thrustApplyObject;
        
        public float CurrentThrustValue => smoothForceApply.CurrentValue;

        public void Init(IThrustApply thrustApplyParam)
        {
            thrustApplyObject = thrustApplyParam;
            smoothForceApply = new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                thrustConfig.ActualThrustRiseTime, thrustConfig.ActualThrustFallTime,
                thrustConfig.TargetThrustTime, Mathf.Min(thrustConfig.TargetThrustTime, thrustConfig.ActualThrustFallTime),
                0, 1, 0));
            
            thrustView.SetCurrentValue(CurrentThrustValue);
        }
        
        public void RiseThrust(float value)
        {
            smoothForceApply.ApplyForward(value);
            thrustView.SetTargetValue(smoothForceApply.TargetValue);
        }

        public void FallThrust(float value)
        {
            smoothForceApply.Reset(value);
            thrustView.SetTargetValue(smoothForceApply.TargetValue);
        }

        private void Update()
        {
            if (smoothForceApply.GetAndResetUpdateValueFlag())
            {
                thrustView.SetCurrentValue(CurrentThrustValue);
            }
        }

        private void FixedUpdate()
        {
            smoothForceApply.Advance(Time.fixedDeltaTime);

            if (CurrentThrustValue == 0f)
            {
                return;
            }

            thrustApplyObject.ApplyThrust(new IThrustApply.Thrust(CurrentThrustValue * thrustConfig.ThrustForce, CurrentThrustValue));
        }
    }
}