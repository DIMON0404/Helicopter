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
            ApplyGravity();
            ApplyDrag();
            HandleTailInfluence();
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
            [SerializeField] private Transform propellersParent;
            
            public Rigidbody Model => model;
            public Transform MassCenter => massCenter;
            public Transform RotorPoint => rotorPoint;
            public Transform Tail => tail;
            public Transform BottomPoint => bottomPoint;
            public Transform PropellersParent => propellersParent;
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