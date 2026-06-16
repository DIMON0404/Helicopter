using System;
using SimulatorModules.Thrust;
using UnityEngine;

namespace SimulatorModules.HeloMainModule
{
    public sealed class HeloSimulationModel : MonoBehaviour, IThrustApply
    {
        [SerializeField] private Parts parts;

        private void Awake()
        {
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
            
            public Rigidbody Model => model;
            public Transform MassCenter => massCenter;
            public Transform RotorPoint => rotorPoint;
            
            
        }
    }
}