using SimulatorModules.Thrust;
using UI;
using UnityEngine;

namespace SimulatorModules
{
    public sealed class ThrustModule : MonoBehaviour, IThrustProvider
    {
        [SerializeField] private ThrustConfig thrustConfig;
        [SerializeField] private ThrustView thrustView;

        private IThrustApply thrustApplyObject;
        
        private float targetThrustValue = 0f;
        private float currentThrustValue = 0f;

        private bool updateActualValueFlag = true;
        
        public float CurrentThrustValue => currentThrustValue;

        public void Init(IThrustApply thrustApplyParam)
        {
            thrustApplyObject = thrustApplyParam;
        }
        
        public void RiseThrust(float value)
        {
            SetThrustValueAndUpdate(targetThrustValue + (value / thrustConfig.TargetThrustTime));
        }

        public void FallThrust(float value)
        {
            SetThrustValueAndUpdate(targetThrustValue - (value / thrustConfig.TargetThrustTime));
        }

        private void SetThrustValueAndUpdate(float value)
        {
            if (value > 1f && Mathf.Approximately(targetThrustValue, 1f))
            {
                return;
            }

            if (value < 0f && targetThrustValue == 0f)
            {
                return;
            }

            targetThrustValue = Mathf.Clamp01(value);
            thrustView.SetTargetValue(targetThrustValue);
        }

        private void Update()
        {
            if (updateActualValueFlag)
            {
                updateActualValueFlag = false;
                thrustView.SetCurrentValue(currentThrustValue);
            }
        }

        private void FixedUpdate()
        {
            AdjustThrust();

            if (currentThrustValue == 0f)
            {
                return;
            }
            
            thrustApplyObject.ApplyThrust(new IThrustApply.Thrust(currentThrustValue * thrustConfig.ThrustForce));
        }

        private void AdjustThrust()
        {
            if (Mathf.Approximately(currentThrustValue, targetThrustValue))
            {
                return;
            }
            
            updateActualValueFlag = true;
            float sign = Mathf.Sign(targetThrustValue - currentThrustValue);
            float thrustTime = sign > 0 ? thrustConfig.ActualThrustRiseTime : -thrustConfig.ActualThrustFallTime;
            float delta = Time.fixedDeltaTime / thrustTime;

            if ((sign < 0 && currentThrustValue + delta < targetThrustValue) ||
                (sign > 0 && currentThrustValue + delta > targetThrustValue))
            {
                // If result applying delta is out of range, only apply target value
                currentThrustValue = targetThrustValue;
            }
            else
            {
                // Else apply delta
                currentThrustValue += delta;
            }
            
            currentThrustValue = Mathf.Clamp(currentThrustValue, 0, 1);
        }
    }
}