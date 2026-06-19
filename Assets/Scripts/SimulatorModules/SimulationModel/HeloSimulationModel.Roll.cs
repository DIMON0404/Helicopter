using SimulatorModules.Roll;
using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel : IRollApply
    {
        public void ApplyRoll(IRollApply.Roll roll)
        {
            if (roll.RollValue == 0f)
            {
                ApplyAutoLeveling(roll.RollAutoLeveling);
                return;
            }
            
            parts.Model.AddRelativeTorque(Vector3.back * roll.RollValue, ForceMode.Force);
        }
        
        public void ApplyAutoLeveling(IRollApply.RollAutoLeveling autoLeveling)
        {
            Transform modelTransform = parts.Model.transform;
            Vector3 flatForward = Vector3.ProjectOnPlane(modelTransform.right, Vector3.up).normalized;
            float rollAngle = Vector3.SignedAngle(flatForward, modelTransform.right, modelTransform.forward);
            Vector3 angularVelocity = modelTransform.InverseTransformDirection(parts.Model.angularVelocity);

            Vector3 localVelocity = modelTransform.InverseTransformDirection(parts.Model.linearVelocity);
            float speed = Mathf.Abs(localVelocity.x);
            float torqueModifier = 1f / (speed + 1f);
            
            if (MathUtils.ApproximatelyEqual(rollAngle, 0f) && MathUtils.ApproximatelyEqual(angularVelocity.z, 0) && MathUtils.ApproximatelyEqual(torqueModifier, 1f))
            {
                // Autoleveling is not required
                return;
            }

            if (Mathf.Abs(rollAngle) < autoLeveling.DeadZoneAngle && Mathf.Abs(angularVelocity.x) < autoLeveling.DeadZoneVelocity)
            {
                angularVelocity.z = 0f;
                Vector3 transformedVelocity = modelTransform.TransformDirection(angularVelocity);
                parts.Model.angularVelocity = transformedVelocity;

                Vector3 currentAngles = modelTransform.eulerAngles;
                currentAngles.z = 0f;
                parts.Model.MoveRotation(Quaternion.Euler(currentAngles));
                
                // Apply autoleveling deadzone: freeze model
                return;
            }
            
            float rollAngleRad = rollAngle * Mathf.Deg2Rad;
            float torqueMagnitude = parts.Model.mass * Physics.gravity.magnitude * parts.RotorToMassDistance *
                                    Mathf.Sin(rollAngleRad);

            parts.Model.AddRelativeTorque(-torqueMagnitude * torqueModifier * Vector3.forward, ForceMode.Force);
        }
    }
}