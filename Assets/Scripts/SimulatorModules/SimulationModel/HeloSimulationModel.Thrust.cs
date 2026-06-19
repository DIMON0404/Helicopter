using SimulatorModules.Thrust;
using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel : IThrustApply
    {
        public void ApplyThrust(IThrustApply.Thrust thrust)
        {
            float thrustForceMultiplier = 1f;
            if (Physics.Raycast(parts.BottomPoint.position, Vector3.down, out RaycastHit hit, simulationConfig.GroundEffectHeight))
            {
                float heightFactor = 1 - hit.distance / simulationConfig.GroundEffectHeight;
                heightFactor *= heightFactor;
                thrustForceMultiplier = Mathf.Lerp(1f, simulationConfig.GroundEffectMultiplier, heightFactor);
            }

            parts.Model.AddForceAtPosition(thrust.ThrustValue * thrustForceMultiplier * parts.RotorPoint.up,
                parts.RotorPoint.position,
                ForceMode.Force);
            
            RotatePropellers(parts.PropellersParent, thrust.ThrustNormalized);
        }

        private void RotatePropellers(Transform propellersParent, float forceMultiplier)
        {
            float maxAngles = 720f;
            propellersParent.Rotate(propellersParent.up, forceMultiplier * maxAngles * Time.deltaTime, Space.World);
        }
    }
}