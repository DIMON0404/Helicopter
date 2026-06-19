using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel
    {
        private void ApplyGravity()
        {
            parts.Model.AddForce(new Vector3(0f, -simulationConfig.Gravity * parts.Model.mass, 0), ForceMode.Force);
        }
    }
}