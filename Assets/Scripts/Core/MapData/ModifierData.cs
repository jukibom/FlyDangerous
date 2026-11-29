namespace Core.MapData {
    public enum ModifierMode {
        Boost,
        GravSphere
    }

    public class ModifierData {
        public string Name { get; set; }
        public virtual ModifierMode ModifierMode { get; set; }
    }

    public class BoostModifierData : ModifierData {
        public override ModifierMode ModifierMode => ModifierMode.Boost;
        public float BoostLengthMeters { get; set; }
    }

    public class GravSphereModifierData : ModifierData {
        public override ModifierMode ModifierMode => ModifierMode.GravSphere;
        public float GravSphereRadiusMeters { get; set; }
        public float GravSphereCenterForce { get; set; }
    }
}