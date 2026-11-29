using System;
using System.Collections.Generic;
using System.Linq;
using Core.MapData;
using Core.MapData.Serializable;
using Core.ShipModel.Modifiers.Boost;
using Core.ShipModel.Modifiers.GravSphere;
using JetBrains.Annotations;
using NaughtyAttributes;
using UnityEngine;

namespace Gameplay {
    public class ModifierSpawner : MonoBehaviour {
        [Dropdown("GetModifierTypes")] [OnValueChanged("RefreshFromModifierData")] [SerializeField]
        private string modifierType;

        [SerializeField] private ModifierBoost modifierBoost;
        [SerializeField] private ModifierGravSphere modifierGravSphere;

        [ShowIf("ShowBoostAttributes")] [Range(1000, 50000)] [OnValueChanged("SetModifierAttributes")] [SerializeField]
        private float boostTrailLength = 15000;
        [ShowIf("ShowGravSphereAttributes")] [Range(1000, 50000)] [OnValueChanged("SetModifierAttributes")] [SerializeField]
        private float gravSphereRadius = 15000;
        [ShowIf("ShowGravSphereAttributes")] [Range(0, 50000)] [OnValueChanged("SetModifierAttributes")] [SerializeField]
        private float gravSphereCenterForce = 15000;

        private ModifierData _modifierData;

        public float BoostTrailLength => boostTrailLength;
        public float GravSphereRadius => gravSphereRadius;
        public float GravSphereCenterForce => gravSphereCenterForce;

        public ModifierData ModifierData {
            get {
                if (_modifierData == null) _modifierData = ModifierType.FromString(modifierType).ModifierData;
                return _modifierData;
            }
            private set {
                _modifierData = value;
                modifierType = ModifierType.FromString(_modifierData.Name).Name;

                if (_modifierData is BoostModifierData boostModifierData) boostTrailLength = boostModifierData.BoostLengthMeters;

                if (_modifierData is GravSphereModifierData gravSphereModifierData) {
                    gravSphereRadius = gravSphereModifierData.GravSphereRadiusMeters;
                    gravSphereCenterForce = gravSphereModifierData.GravSphereCenterForce;
                }

                ResetAll();
            }
        }

        public void Deserialize(SerializableModifier serializedData) {
            var serializedModifierType = ModifierType.FromString(serializedData.type);
            ModifierData = serializedModifierType.ModifierData;

            var modifierTransform = transform;
            modifierTransform.position = serializedData.position.ToVector3();
            modifierTransform.rotation = Quaternion.Euler(serializedData.rotation.ToVector3());

            // overrides
            if (ModifierData is BoostModifierData boostModifierData)
                boostTrailLength = serializedData.boostTrailLengthMeters != null &&
                                   Math.Abs(serializedData.boostTrailLengthMeters.Value - boostModifierData.BoostLengthMeters) > 0.01f
                    ? serializedData.boostTrailLengthMeters.Value
                    : boostModifierData.BoostLengthMeters;
            if (ModifierData is GravSphereModifierData gravSphereModifierData) {
                gravSphereRadius = serializedData.attractorRadiusMeters != null &&
                                   Math.Abs(serializedData.attractorRadiusMeters.Value - gravSphereModifierData.GravSphereRadiusMeters) > 0.01f
                    ? serializedData.attractorRadiusMeters.Value
                    : gravSphereModifierData.GravSphereRadiusMeters;
                gravSphereCenterForce = serializedData.attractorCenterForce != null &&
                                   Math.Abs(serializedData.attractorCenterForce.Value - gravSphereModifierData.GravSphereCenterForce) > 0.01f
                    ? serializedData.attractorCenterForce.Value
                    : gravSphereModifierData.GravSphereCenterForce;
            }

            ResetAll();
            SetModifierAttributes();
        }

        [UsedImplicitly]
        private List<string> GetModifierTypes() {
            return ModifierType.List().Select(b => b.Name).ToList();
        }

        [UsedImplicitly]
        private void RefreshFromModifierData() {
            ModifierData = ModifierType.FromString(modifierType).ModifierData;
            ResetAll();
        }

        [UsedImplicitly]
        private bool ShowBoostAttributes() {
            return modifierType.Equals(ModifierType.BoostModifierType.Name);
        }

        [Button("Reset to type default")]
        private void ResetAll() {
            modifierBoost.gameObject.SetActive(false);
            modifierGravSphere.gameObject.SetActive(false);

            switch (modifierType) {
                case "Boost":
                    modifierBoost.gameObject.SetActive(true);
                    break;
                case "GravSphere":
                    modifierGravSphere.gameObject.SetActive(true);
                    break;
            }
        }

        private void SetModifierAttributes() {
            switch (modifierType) {
                case "Boost":
                    modifierBoost.BoostStreamLengthMeters = boostTrailLength;
                    break;
                case "GravSphere":
                    modifierGravSphere.GravSphereRadius = gravSphereRadius;
                    modifierGravSphere.GravSphereCenterForce = gravSphereCenterForce;
                    break;
            }
        }
    }
}