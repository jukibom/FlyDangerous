using System;
using Gameplay;

namespace Core.MapData.Serializable {
    public class SerializableModifier {
        public SerializableVector3 position;
        public SerializableVector3 rotation;
        public string type;

        public float? boostTrailLengthMeters;
        public float? attractorRadiusMeters;
        public float? attractorCenterForce;

        public static SerializableModifier FromModifierSpawner(ModifierSpawner modifierSpawner) {
            SerializableModifier serializableModifier = new();
            var transform = modifierSpawner.transform;
            serializableModifier.position = SerializableVector3.FromVector3(transform.localPosition);
            serializableModifier.rotation = SerializableVector3.FromVector3(transform.rotation.eulerAngles);
            serializableModifier.type = modifierSpawner.ModifierData.Name;

            if (modifierSpawner.ModifierData is BoostModifierData boostModifierData &&
                Math.Abs(boostModifierData.BoostLengthMeters - modifierSpawner.BoostTrailLength) > 1)
                serializableModifier.boostTrailLengthMeters = modifierSpawner.BoostTrailLength;
            if (modifierSpawner.ModifierData is GravSphereModifierData gravSphereModifierData) {
                if (Math.Abs(gravSphereModifierData.GravSphereRadiusMeters - modifierSpawner.GravSphereRadius) > 1)
                    serializableModifier.attractorRadiusMeters = modifierSpawner.GravSphereRadius;
                if (Math.Abs(gravSphereModifierData.GravSphereCenterForce - modifierSpawner.GravSphereCenterForce) > 1)
                    serializableModifier.attractorCenterForce = modifierSpawner.GravSphereCenterForce;
            }
            return serializableModifier;
        }

        // convert this object into a string for hash generation purposes (that is, any information pertinent to the level format for competition purposes)
        public static string ToHashString(SerializableModifier modifier) {
            string typeSpecific = "";
            switch (modifier.type) {
                case "Boost":
                    typeSpecific += modifier.boostTrailLengthMeters;
                    break;
                case "GravSphere":
                    typeSpecific += modifier.attractorRadiusMeters;
                    typeSpecific += modifier.attractorCenterForce;
                    break;
            }

            return modifier.position.ToString() + modifier.rotation + modifier.type + typeSpecific;
        }
    }
}