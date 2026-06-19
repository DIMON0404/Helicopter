using System;
using SimulatorModules.Thrust;
using UI;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public sealed partial class HeloSimulationModel : MonoBehaviour, IThrustApply
    {
        [SerializeField] private Parts parts;

        private void Awake()
        {
            parts.Init();
            parts.Model.centerOfMass = parts.MassCenter.localPosition;
        }

        private void FixedUpdate()
        {
            ApplyDamping();
            HandleTailInfluence();
        }

        public void ApplyThrust(IThrustApply.Thrust thrust)
        {
            parts.Model.AddForceAtPosition(parts.RotorPoint.up * thrust.ThrustValue, parts.RotorPoint.position, ForceMode.Force);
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
            
            UIStats.Stats stats = new UIStats.Stats(
                XPose: parts.MassCenter.position.x,
                YPose: parts.MassCenter.position.z,
                Attitude: parts.MassCenter.position.y,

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
            
            public Rigidbody Model => model;
            public Transform MassCenter => massCenter;
            public Transform RotorPoint => rotorPoint;
            public Transform Tail => tail;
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