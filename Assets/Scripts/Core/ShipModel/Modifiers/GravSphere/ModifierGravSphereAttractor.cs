using Core.Player;
using UnityEngine;
using UnityEngine.VFX;

namespace Core.ShipModel.Modifiers.GravSphere{
    [RequireComponent(typeof(ModifierGravSphere))]
    [RequireComponent(typeof(VisualEffect))]
    public class ModifierGravSphereAttractor : MonoBehaviour, IModifier {
        public void ApplyModifierEffect(Rigidbody ship, ref AppliedEffects effects, ref AppliedEffects directEffects) {
            var distance = transform.position - ship.transform.position;
            var parameters = ship.gameObject.GetComponent<ShipPlayer>().ShipPhysics.FlightParameters;
            var massNorm = parameters.mass / ShipParameters.Defaults.mass;
            directEffects.shipForce += Vector3.Lerp(Vector3.zero, massNorm * centerForce * distance.normalized, 1 - distance.magnitude / attractorRadius);
        }

        public void ApplyInitialEffect(Rigidbody ship, ref AppliedEffects effects, ref AppliedEffects directEffects) {}

        [SerializeField] private float attractorRadius = 1000;
        [SerializeField] private float centerForce = 1000000;
        public float AttractorRadius {
            get => attractorRadius;
            set {
                attractorRadius = value;
            }
        }
        public float CenterForce {
            get => centerForce;
            set {
                centerForce = value;
            }
        }
        
        // for some reason the unity editor insists on resetting the vfx which makes building levels a PITA
        public void OnGUI() {
            AttractorRadius = attractorRadius;
            CenterForce = centerForce;
        }
    }
}
