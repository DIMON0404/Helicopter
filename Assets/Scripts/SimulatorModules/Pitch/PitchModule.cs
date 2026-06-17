using SimulatorModules.Thrust;
using SimulatorModules.Utils;
using UI;
using UnityEngine;

namespace SimulatorModules.Pitch
{
    public class PitchModule : MonoBehaviour
    {
        [SerializeField] private PitchConfig pitchConfig;
        [SerializeField] private VerticalDashboard pitchDashboard;
        
        private IPitchApply pitchApplyObject;
        private SmoothForceApply smoothForceApply;
        private IThrustProvider thrustProvider;

        private IPitchApply.PitchAutoLeveling autoLeveling;

        public void Init(IPitchApply pitchApplyParam, IThrustProvider thrustProviderParam)
        {
            pitchApplyObject = pitchApplyParam;
            smoothForceApply =
                new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                    pitchConfig.PitchApplyTime, pitchConfig.PitchResetTime));
            thrustProvider = thrustProviderParam;

            autoLeveling = new IPitchApply.PitchAutoLeveling(
                pitchConfig.PitchDamping,
                pitchConfig.DeadZoneAngle,
                pitchConfig.DeadZoneVelocity);
        }

        public void ApplyForward(float value)
        {
            smoothForceApply.ApplyForward(value);
        }
        
        public void ApplyBackward(float value)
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
                pitchDashboard.SetValue(smoothForceApply.CurrentValue);
            }
        }

        private void FixedUpdate()
        {
            smoothForceApply.Advance(Time.fixedDeltaTime);

            if (smoothForceApply.CurrentValue != 0f)
            {
                pitchApplyObject.ApplyPitch(new IPitchApply.Pitch(smoothForceApply.CurrentValue * pitchConfig.PitchForce * thrustProvider.CurrentThrustValue));
            }
            else
            {
                pitchApplyObject.ApplyAutoLeveling(autoLeveling);
            }
        }
    }
}