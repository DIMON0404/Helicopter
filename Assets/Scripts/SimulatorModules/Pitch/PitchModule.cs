using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.Pitch
{
    public class PitchModule : MonoBehaviour
    {
        [SerializeField] private PitchConfig pitchConfig;
        
        private IPitchApply pitchApplyObject;
        private SmoothForceApply smoothForceApply;

        private IPitchApply.PitchAutoLeveling autoLeveling;

        public void Init(IPitchApply pitchApplyParam)
        {
            pitchApplyObject = pitchApplyParam;
            smoothForceApply =
                new SmoothForceApply(new SmoothForceApply.SmoothForceApplyParams(
                    pitchConfig.PitchApplyTime, pitchConfig.PitchResetTime));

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

        private void FixedUpdate()
        {
            smoothForceApply.Advance(Time.fixedDeltaTime);

            if (smoothForceApply.CurrentValue != 0f)
            {
                pitchApplyObject.ApplyPitch(new IPitchApply.Pitch(smoothForceApply.CurrentValue * pitchConfig.PitchForce));
            }
            else
            {
                pitchApplyObject.ApplyAutoLeveling(autoLeveling);
            }
        }
    }
}