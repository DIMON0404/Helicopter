using UI;
using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public partial class HeloSimulationModel
    {
        public UIStats.Stats CollectStats()
        {
            Rigidbody model = parts.Model;
            Vector3 transformForward = model.transform.forward;
            Vector3 flatForward = Vector3.ProjectOnPlane(transformForward, Vector3.up).normalized;
            float pitchAngle = Vector3.SignedAngle(flatForward, transformForward, model.transform.right);

            Vector3 transformRight = model.transform.right;
            Vector3 flatRight = Vector3.ProjectOnPlane(transformRight, Vector3.up).normalized;
            float rollAngle = Vector3.SignedAngle(flatRight, transformRight, -model.transform.forward);

            Vector3 transformedVelocity = model.transform.InverseTransformDirection(model.linearVelocity);
            Vector3 transformedAngularVelocity = model.transform.InverseTransformDirection(model.angularVelocity);

            float attitude = Physics.Raycast(parts.BottomPoint.position, Vector3.down, out RaycastHit hit)
                ? hit.distance
                : parts.BottomPoint.position.y;

            UIStats.Stats stats = new UIStats.Stats(
                XPose: parts.MassCenter.position.x,
                YPose: parts.MassCenter.position.z,
                Attitude: attitude,
                AttitudeSpeed: model.linearVelocity.y,
                ForwardSpeed: transformedVelocity.z,
                SideSpeed: transformedVelocity.x,
                PitchAngle: pitchAngle,
                YawAngle: model.transform.eulerAngles.y,
                RollAngle: rollAngle,
                PitchAngleSpeed: transformedAngularVelocity.x * Mathf.Rad2Deg,
                YawAngleSpeed: transformedAngularVelocity.y * Mathf.Rad2Deg,
                RollAngleSpeed: -transformedAngularVelocity.z * Mathf.Rad2Deg
            );

            return stats;
        }
    }
}