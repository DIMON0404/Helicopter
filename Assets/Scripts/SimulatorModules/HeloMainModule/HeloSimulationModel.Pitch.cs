using SimulatorModules.Pitch;
using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public partial class HeloSimulationModel : IPitchApply
    {
        public void ApplyPitch(IPitchApply.Pitch pitch)
        {
            if (pitch.PitchValue == 0f)
            {
                ApplyAutoLeveling(pitch.PitchAutoLeveling);
                return;
            }
            
            parts.Model.AddRelativeTorque(Vector3.right * pitch.PitchValue, ForceMode.Force);
        }

        public void ApplyAutoLeveling(IPitchApply.PitchAutoLeveling autoLeveling)
        {
            Transform modelTransform = parts.Model.transform;
            Vector3 flatForward = Vector3.ProjectOnPlane(modelTransform.forward, Vector3.up).normalized;
            float pitchAngle = Vector3.SignedAngle(flatForward, modelTransform.forward, modelTransform.right);
            Vector3 angularVelocity = modelTransform.InverseTransformDirection(parts.Model.angularVelocity);

            if (MathUtils.ApproximatelyEqual(pitchAngle, 0f) && MathUtils.ApproximatelyEqual(angularVelocity.x, 0))
            {
                // Autoleveling is not required
                return;
            }

            if (Mathf.Abs(pitchAngle) < autoLeveling.DeadZoneAngle && Mathf.Abs(angularVelocity.x) < autoLeveling.DeadZoneVelocity)
            {
                angularVelocity.x = 0f;
                Vector3 transformedVelocity = modelTransform.TransformDirection(angularVelocity);
                parts.Model.angularVelocity = transformedVelocity;

                Vector3 currentAngles = modelTransform.eulerAngles;
                currentAngles.x = 0f;
                parts.Model.MoveRotation(Quaternion.Euler(currentAngles));
                
                // Apply autoleveling deadzone: freeze model
                return;
            }
            
            float pitchAngleRad = pitchAngle * Mathf.Deg2Rad;
            float torqueMagnitude = parts.Model.mass * Physics.gravity.magnitude * parts.RotorToMassDistance *
                                    Mathf.Sin(pitchAngleRad);

            float dampingTorque = -angularVelocity.x * parts.InertiaTensor.x * autoLeveling.DampingValue; 
            
            parts.Model.AddRelativeTorque(Vector3.right * (-torqueMagnitude + dampingTorque), ForceMode.Force);
        }
    }
}