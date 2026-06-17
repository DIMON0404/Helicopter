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

        public void ApplyThrust(IThrustApply.Thrust thrust)
        {
            parts.Model.AddForceAtPosition(parts.RotorPoint.up * thrust.ThrustValue, parts.RotorPoint.position, ForceMode.Force);
        }

        public UIStats.Stats CollectStats()
        {
            Vector3 transformForward = parts.Model.transform.forward;
            Vector3 flatForward = Vector3.ProjectOnPlane(transformForward, Vector3.up).normalized;
            float pitchAngle = Vector3.SignedAngle(flatForward, transformForward, Vector3.right);

            Vector3 transformRight = parts.Model.transform.right;
            Vector3 flatRight = Vector3.ProjectOnPlane(transformRight, Vector3.up).normalized;
            float rollAngle =  Vector3.SignedAngle(flatRight, transformRight, Vector3.back);
            
            UIStats.Stats stats = new UIStats.Stats(
                Attitude: parts.MassCenter.position.y,
                PitchAngle: pitchAngle,
                YawAngle: parts.Model.transform.eulerAngles.y,
                RollAngle: rollAngle
            );

            return stats;
        }

        [Serializable]
        private sealed class Parts
        {
            [SerializeField] private Rigidbody model;
            [SerializeField] private Transform massCenter;
            [SerializeField] private Transform rotorPoint;
            [SerializeField] private Vector3 size;
            
            public Rigidbody Model => model;
            public Transform MassCenter => massCenter;
            public Transform RotorPoint => rotorPoint;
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