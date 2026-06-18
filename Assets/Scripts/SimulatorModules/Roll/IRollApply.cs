namespace SimulatorModules.Roll
{
    public interface IRollApply
    {
        public void ApplyRoll(Roll roll);
        
        public sealed record Roll(float RollValue, RollAutoLeveling RollAutoLeveling);
        
        public sealed record RollAutoLeveling(
            float DampingValue,
            float DeadZoneAngle,
            float DeadZoneVelocity);
    }
}