using SimulatorModules.Yaw;
using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel : IYawApply
    {
        public void ApplyYaw(IYawApply.Yaw yaw)
        {
            parts.Model.AddRelativeTorque(Vector3.up * yaw.YawValue, ForceMode.Force);
        }
    }
}