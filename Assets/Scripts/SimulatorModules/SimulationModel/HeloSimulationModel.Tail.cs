using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel
    {
        private void HandleTailInfluence()
        {
            float yawForce = simulationConfig.TailYawFactor * parts.Model.mass;
            float pitchForce = simulationConfig.TailPitchFactor * parts.Model.mass;
            Vector3 stabilizationForce = new Vector3(yawForce, pitchForce, 0);
            
            Vector3 tailVelocity = parts.Model.GetPointVelocity(parts.Tail.position);
            Vector3 tailLocalVelocity = parts.Model.transform.InverseTransformDirection(tailVelocity);

            float airFlowFactor = 0f;
            float tailHorizontalSpeed = Mathf.Abs(tailLocalVelocity.z);
            if (tailHorizontalSpeed > 0f)
            {
                float tailVerticalSpeed = Mathf.Abs(tailLocalVelocity.y);
                airFlowFactor = Mathf.Clamp01(tailHorizontalSpeed / (tailHorizontalSpeed + tailVerticalSpeed));
            }

            stabilizationForce.y *= airFlowFactor;
            
            Vector3 appliedLocalForce = -Vector3.Scale(tailLocalVelocity, stabilizationForce);
            Vector3 appliedForce = parts.Model.transform.TransformDirection(appliedLocalForce);
            
            parts.Model.AddForceAtPosition(appliedForce, parts.Tail.position, ForceMode.Force);
        }
    }
}