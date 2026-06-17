using System;
using SimulatorModules.Thrust;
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