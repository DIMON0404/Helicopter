using System;
using UI;
using UnityEngine;

namespace SimulatorModules.SimulationModel
{
    public sealed partial class HeloSimulationModel : MonoBehaviour
    {
        [SerializeField] private Parts parts;
        [SerializeField] private SimulationConfig simulationConfig;

        private void Awake()
        {
            parts.Init();
            parts.Model.centerOfMass = parts.MassCenter.localPosition;
        }

        private void FixedUpdate()
        {
            ApplyDamping();
            ApplyDrag();
            HandleTailInfluence();
        }

        public UIStats.Stats CollectStats()
        {
            Rigidbody model = parts.Model;
            Vector3 transformForward = model.transform.forward;
            Vector3 flatForward = Vector3.ProjectOnPlane(transformForward, Vector3.up).normalized;
            float pitchAngle = Vector3.SignedAngle(flatForward, transformForward, model.transform.right);

            Vector3 transformRight = model.transform.right;
            Vector3 flatRight = Vector3.ProjectOnPlane(transformRight, Vector3.up).normalized;
            float rollAngle =  Vector3.SignedAngle(flatRight, transformRight, -model.transform.forward);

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

        [Serializable]
        private sealed class Parts
        {
            [SerializeField] private Rigidbody model;
            [SerializeField] private Transform massCenter;
            [SerializeField] private Transform rotorPoint;
            [SerializeField] private Transform tail;
            [SerializeField] private Vector3 size;
            [SerializeField] private Transform bottomPoint;
            
            public Rigidbody Model => model;
            public Transform MassCenter => massCenter;
            public Transform RotorPoint => rotorPoint;
            public Transform Tail => tail;
            public Transform BottomPoint => bottomPoint;
            public float RotorToMassDistance { get; private set; }
            public Vector3 InertiaTensor {get; private set;}
            
            public void Init()
            {
                RotorToMassDistance = Vector3.Distance(massCenter.position, rotorPoint.position);
                float modifiedMass = model.mass / 12f;
                InertiaTensor = new Vector3(
                    modifiedMass * (size.y * size.y + size.z * size.z),
                    modifiedMass * (size.x * size.x + size.z * size.z),
                    modifiedMass * (size.x * size.x + size.y * size.y));
                model.inertiaTensor = InertiaTensor;
            }
        }
    }
}