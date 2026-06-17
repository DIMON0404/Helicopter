namespace SimulatorModules.Pitch
{
    public interface IPitchApply
    {
        public void ApplyPitch(Pitch pitch);
        
        public void ApplyAutoLeveling(PitchAutoLeveling autoLeveling);
        
        public sealed record Pitch(float PitchValue);

        public sealed record PitchAutoLeveling(
            float DampingValue,
            float DeadZoneAngle,
            float DeadZoneVelocity);
    }
}