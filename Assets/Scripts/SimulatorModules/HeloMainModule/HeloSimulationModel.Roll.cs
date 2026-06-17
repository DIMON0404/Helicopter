using SimulatorModules.Roll;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public partial class HeloSimulationModel : IRollApply
    {
        public void ApplyRoll(IRollApply.Roll roll)
        {
            parts.Model.AddRelativeTorque(Vector3.back * roll.RollValue, ForceMode.Force);
        }
    }
}