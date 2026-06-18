namespace SimulatorModules.Pitch
{
    public interface IPitchApply
    {
        public void ApplyPitch(Pitch pitch);
        
        public sealed record Pitch(float PitchValue, PitchAutoLeveling PitchAutoLeveling);

        public sealed record PitchAutoLeveling(
            float DampingValue,
            float DeadZoneAngle,
            float DeadZoneVelocity);
    }
}