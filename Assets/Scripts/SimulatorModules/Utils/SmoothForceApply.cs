using UnityEngine;

namespace SimulatorModules.Utils
{
    public class SmoothForceApply
    {
        public float TargetValue { get; private set; } = 0f;
        public float CurrentValue { get; private set; } = 0f;

        private SmoothForceApplyParams forceApplyParams;

        private bool targetValueUpdatedFlag = false;
        private bool currentValueUpdatedFlag = false;

        private float min => forceApplyParams.Min;
        private float max => forceApplyParams.Max;
        private float reset => forceApplyParams.Reset;

        private bool isResetState = false;

        /*
         * 0 = instant
         */
        public sealed record SmoothForceApplyParams(
            float ApplyAdvanceTime = 0f, float ResetAdvanceTime = 0f,
            float ApplyTargetChangeTime = 0f, float ResetTargetChangeTime = 0f,
            float Min = -1f, float Max = 1f, float Reset = 0f,
            float TargetInitValue = 0f, float CurrentInitValue = 0f);
        
        public SmoothForceApply(SmoothForceApplyParams forceApplyParams)
        {
            this.forceApplyParams = forceApplyParams;
            TargetValue = forceApplyParams.TargetInitValue;
            CurrentValue = forceApplyParams.CurrentInitValue;

            if (forceApplyParams.Min > forceApplyParams.Reset || forceApplyParams.Max < forceApplyParams.Reset)
            {
                Debug.LogError("Force apply params Reset value is out of range: " +
                               $"Min: {forceApplyParams.Min}, Max: {forceApplyParams.Max}, Reset: {forceApplyParams.Reset}");
            }
        }

        public void ApplyForward(float value)
        {
            isResetState = false;
            if (forceApplyParams.ApplyTargetChangeTime <= 0)
            {
                SetTargetValue(max);
                return;
            }
            
            SetTargetValue(TargetValue + (value / forceApplyParams.ApplyTargetChangeTime));
        }

        public void ApplyBackward(float value)
        {
            isResetState = false;
            if (forceApplyParams.ApplyTargetChangeTime <= 0)
            {
                SetTargetValue(min);
                return;
            }
            
            SetTargetValue(TargetValue - (value / forceApplyParams.ApplyTargetChangeTime));
        }

        public void Reset(float value)
        {
            isResetState = true;
            if (forceApplyParams.ResetTargetChangeTime <= 0)
            {
                SetTargetValue(reset);
                return;
            }
            
            SetTargetValue(TargetValue - (value / forceApplyParams.ResetTargetChangeTime));
        }
        
        private void SetTargetValue(float value)
        {
            if (value > max && Mathf.Approximately(TargetValue, max))
            {
                return;
            }

            if (value < min && Mathf.Approximately(TargetValue, min))
            {
                return;
            }

            TargetValue = Mathf.Clamp(value, min, max);
            targetValueUpdatedFlag = true;
        }

        public void Advance(float deltaTime)
        {
            if (Mathf.Approximately(CurrentValue, TargetValue))
            {
                return;
            }
            
            currentValueUpdatedFlag = true;
            if (!isResetState && forceApplyParams.ApplyAdvanceTime <= 0)
            {
                // Instant
                CurrentValue = TargetValue;
                return;
            }

            if (isResetState && forceApplyParams.ResetAdvanceTime <= 0)
            {
                // Instant
                CurrentValue = TargetValue;
                return;
            }
            
            float advanceTime = isResetState ? forceApplyParams.ResetAdvanceTime : forceApplyParams.ApplyAdvanceTime;
            float delta = deltaTime / advanceTime;

            float sign = Mathf.Sign(TargetValue - CurrentValue);
            if ((sign > 0 && CurrentValue + delta > TargetValue) ||
                (sign < 0 && CurrentValue - delta < TargetValue))
            {
                // If result applying delta is out of range, only apply target value
                CurrentValue = TargetValue;
            }
            else
            {
                // Else apply delta
                CurrentValue += delta * sign;
            }
            
            CurrentValue = Mathf.Clamp(CurrentValue, min, max);
        }

        public bool GetAndResetUpdateTargetFlag()
        {
            bool currentFlag = targetValueUpdatedFlag;
            targetValueUpdatedFlag = false;
            return currentFlag;
        }
        
        public bool GetAndResetUpdateValueFlag()
        {
            bool currentFlag = currentValueUpdatedFlag;
            currentValueUpdatedFlag = false;
            return currentFlag;
        }
    }
}