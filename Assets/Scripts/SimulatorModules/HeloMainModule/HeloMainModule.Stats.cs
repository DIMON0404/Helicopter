using UI;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public partial class HeloMainModule
    {
        [SerializeField] private UIStats uiStats;

        private void UpdateStats()
        {
            uiStats.UpdateStats(heloSimulationModel.CollectStats());
        }
    }
}