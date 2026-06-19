using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel
    {
        private void ApplyDamping()
        {
            Vector3 dampingForce = simulationConfig.DampingForce;
            var modelTransform = parts.Model.transform;
            
            Vector3 angularVelocity = modelTransform.InverseTransformDirection(parts.Model.angularVelocity);
            Vector3 dampingTorqueRaw = Vector3.Scale(angularVelocity, dampingForce);
            Vector3 dampingTorque = Vector3.Scale(dampingTorqueRaw, parts.InertiaTensor);
            
            parts.Model.AddRelativeTorque(-dampingTorque, ForceMode.Force);
        }
    }
}