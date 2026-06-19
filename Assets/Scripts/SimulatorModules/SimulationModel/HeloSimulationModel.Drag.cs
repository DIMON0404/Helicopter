using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel
    {
        private void ApplyDrag()
        {
            Vector3 velocity = parts.Model.linearVelocity;
            Vector3 localVelocity = parts.Model.transform.InverseTransformDirection(velocity);
            
            Vector3 localDragForce = -Vector3.Scale(localVelocity, simulationConfig.DragResistance);
            localDragForce = Vector3.Scale(localDragForce, new Vector3(Mathf.Abs(localVelocity.x), Mathf.Abs(localVelocity.y), Mathf.Abs(localVelocity.z)));
            Vector3 dragForce = parts.Model.transform.TransformDirection(localDragForce);
            
            parts.Model.AddForce(dragForce, ForceMode.Force);
        }
    }
}