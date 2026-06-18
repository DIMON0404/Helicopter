using SimulatorModules.Roll;
using SimulatorModules.Utils;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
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

            if (MathUtils.ApproximatelyEqual(rollAngle, 0f) && MathUtils.ApproximatelyEqual(angularVelocity.z, 0))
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

            float dampingTorque = -angularVelocity.z * parts.InertiaTensor.z * autoLeveling.DampingValue; 
            
            parts.Model.AddRelativeTorque(Vector3.forward * (-torqueMagnitude + dampingTorque), ForceMode.Force);
        }
    }
}