using Core.ShipModel.Modifiers.Water;
using NaughtyAttributes;
using UnityEngine;

namespace Core.ShipModel.Modifiers.GravSphere {
    // Controller of boost modifier object, used to set the various params and serialise etc
    [ExecuteAlways]
    public class ModifierGravSphere : MonoBehaviour {
        [SerializeField] private ModifierGravSphereAttractor modifierGravSphereAttractor;
        [Range(500, 50000)] [OnValueChanged("AttractorRadiousChanged")] [SerializeField]
        private float gravSphereRadius;
        [Range(0, 10000000)] [OnValueChanged("CenterForceChanged")] [SerializeField]
        private float gravSphereCenterForce;

        public float GravSphereRadius {
            get => gravSphereRadius;
            set {
                gravSphereRadius = value;
                AttractorRadiousChanged();
            }
        }
        public float GravSphereCenterForce {
            get => gravSphereCenterForce;
            set {
                gravSphereCenterForce = value;
                CenterForceChanged();
            }
        }

        private void Awake() {
            gravSphereRadius = modifierGravSphereAttractor.AttractorRadius;
            gravSphereCenterForce = modifierGravSphereAttractor.CenterForce;
        }

        private void OnEnable() {
            if (Application.isPlaying)
                this.transform.localScale = Vector3.one * gravSphereRadius;
        }

        private void AttractorRadiousChanged() {
            modifierGravSphereAttractor.AttractorRadius = gravSphereRadius;
            this.transform.localScale = Vector3.one * gravSphereRadius;
        }
        private void CenterForceChanged() {
            modifierGravSphereAttractor.CenterForce = gravSphereCenterForce;
        }
    }
}
